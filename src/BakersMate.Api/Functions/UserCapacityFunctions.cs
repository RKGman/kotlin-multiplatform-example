using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Interfaces;
using FluentValidation;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace BakersMate.Api.Functions;

public class UserCapacityFunctions
{
    private readonly IUserCapacityService _userCapacityService;
    private readonly IValidator<UserCapacityRequest> _validator;
    private readonly ILogger<UserCapacityFunctions> _logger;

    public UserCapacityFunctions(
        IUserCapacityService userCapacityService,
        IValidator<UserCapacityRequest> validator,
        ILogger<UserCapacityFunctions> logger)
    {
        _userCapacityService = userCapacityService;
        _validator = validator;
        _logger = logger;
    }

    [Function("GetUserCapacity")]
    public async Task<HttpResponseData> GetUserCapacity(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "user/capacity")] HttpRequestData req)
    {
        _logger.LogInformation("GetUserCapacity function processing a request");

        try
        {
            // Extract user ID from JWT token
            var userId = ExtractUserIdFromToken(req);
            if (userId == null)
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Unauthorized",
                    new List<string> { "Invalid or missing authentication token" }
                ));
                return unauthorizedResponse;
            }

            // Get user capacity
            var result = await _userCapacityService.GetUserCapacityAsync(userId.Value);

            var response = req.CreateResponse(result.Success ? HttpStatusCode.OK : HttpStatusCode.InternalServerError);
            await response.WriteAsJsonAsync(result);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing GetUserCapacity request");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An error occurred while processing your request",
                new List<string> { ex.Message }
            ));
            return errorResponse;
        }
    }

    [Function("SaveUserCapacity")]
    public async Task<HttpResponseData> SaveUserCapacity(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "user/capacity")] HttpRequestData req)
    {
        _logger.LogInformation("SaveUserCapacity function processing a request");

        try
        {
            // Extract user ID from JWT token
            var userId = ExtractUserIdFromToken(req);
            if (userId == null)
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Unauthorized",
                    new List<string> { "Invalid or missing authentication token" }
                ));
                return unauthorizedResponse;
            }

            // Parse request body
            UserCapacityRequest? capacityRequest;
            try
            {
                capacityRequest = await req.ReadFromJsonAsync<UserCapacityRequest>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse request body");
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid request body",
                    new List<string> { "Request body must be a valid JSON object" }
                ));
                return badRequestResponse;
            }

            if (capacityRequest == null)
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid request body",
                    new List<string> { "Request body is required" }
                ));
                return badRequestResponse;
            }

            // Validate request
            var validationResult = await _validator.ValidateAsync(capacityRequest);
            if (!validationResult.IsValid)
            {
                var validationResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await validationResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Validation failed",
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                ));
                return validationResponse;
            }

            // Save user capacity
            var result = await _userCapacityService.SaveUserCapacityAsync(userId.Value, capacityRequest);

            var response = req.CreateResponse(result.Success ? HttpStatusCode.OK : HttpStatusCode.InternalServerError);
            await response.WriteAsJsonAsync(result);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing SaveUserCapacity request");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An error occurred while processing your request",
                new List<string> { ex.Message }
            ));
            return errorResponse;
        }
    }

    private Guid? ExtractUserIdFromToken(HttpRequestData req)
    {
        try
        {
            // Check for authorization header
            if (!req.Headers.Contains("Authorization"))
            {
                _logger.LogWarning("Authorization header missing");
                return null;
            }

            // Extract JWT token
            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                _logger.LogWarning("Invalid authorization header format");
                return null;
            }

            var token = authHeader.Substring("Bearer ".Length).Trim();

            // Parse JWT to get user ID
            var handler = new JwtSecurityTokenHandler();
            JwtSecurityToken jwtToken;
            try
            {
                jwtToken = handler.ReadJwtToken(token);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Invalid JWT token format");
                return null;
            }

            // Extract user ID from token claims
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "nameid" ||
                c.Type == JwtRegisteredClaimNames.Sub ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                _logger.LogWarning("User ID claim not found or invalid in token");
                return null;
            }

            return userId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error extracting user ID from token");
            return null;
        }
    }
}
