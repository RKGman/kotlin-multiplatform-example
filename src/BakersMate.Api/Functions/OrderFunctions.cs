using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BakersMate.Api.Functions;

public class OrderFunctions
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrderFunctions> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public OrderFunctions(IOrderService orderService, ILogger<OrderFunctions> logger, IOptions<JsonSerializerOptions> jsonOptions)
    {
        _orderService = orderService;
        _logger = logger;
        _jsonOptions = jsonOptions.Value;
    }

    [Function("CreateOrder")]
    public async Task<HttpResponseData> CreateOrder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "orders")] HttpRequestData req)
    {
        _logger.LogInformation("CreateOrder function processing a request");

        try
        {
            // Check for authorization header
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            // Extract and validate JWT token
            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid authorization header",
                    new List<string> { "Authorization header must be in the format 'Bearer {token}'" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "The provided token is not valid" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Parse request body
            CreateOrderRequest? orderRequest;
            try
            {
                orderRequest = await req.ReadFromJsonAsync<CreateOrderRequest>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse request body");
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid request body",
                    new List<string> { "Request body must be valid JSON" }
                ));
                return badRequestResponse;
            }

            if (orderRequest == null)
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Request body is required",
                    new List<string> { "Order details must be provided" }
                ));
                return badRequestResponse;
            }

            // Create the order
            var result = await _orderService.CreateOrderAsync(orderRequest, userId);

            if (!result.Success)
            {
                var errorResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await errorResponse.WriteAsJsonAsync(result);
                return errorResponse;
            }

            // Return success response
            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteStringAsync(JsonSerializer.Serialize(result, _jsonOptions));
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in CreateOrder function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }

    [Function("GetOrder")]
    public async Task<HttpResponseData> GetOrder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "orders/{orderId}")] HttpRequestData req,
        string orderId)
    {
        _logger.LogInformation("GetOrder function processing request for order {OrderId}", orderId);

        try
        {
            // Extract user ID from token (same logic as CreateOrder)
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            var token = authHeader?.Substring("Bearer ".Length).Trim();

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "nameid" ||
                c.Type == JwtRegisteredClaimNames.Sub ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Validate order ID
            if (!Guid.TryParse(orderId, out var orderGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid order ID",
                    new List<string> { "Order ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Get the order
            var result = await _orderService.GetOrderByIdAsync(orderGuid, userId);

            if (!result.Success)
            {
                var notFoundResponse = req.CreateResponse(HttpStatusCode.NotFound);
                await notFoundResponse.WriteAsJsonAsync(result);
                return notFoundResponse;
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");
            await response.WriteStringAsync(JsonSerializer.Serialize(result, _jsonOptions));
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetOrder function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }

    [Function("GetAllOrders")]
    public async Task<HttpResponseData> GetAllOrders(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "orders")] HttpRequestData req)
    {
        _logger.LogInformation("GetAllOrders function processing request");

        try
        {
            // Extract user ID from token (same logic as CreateOrder)
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            var token = authHeader?.Substring("Bearer ".Length).Trim();

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            var userIdClaim = jwtToken.Claims.FirstOrDefault(c =>
                c.Type == ClaimTypes.NameIdentifier ||
                c.Type == "nameid" ||
                c.Type == JwtRegisteredClaimNames.Sub ||
                c.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier");

            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Extract search query parameter (optional)
            var queryParams = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
            var searchQuery = queryParams["search"];

            _logger.LogInformation("GetAllOrders request with search query: {SearchQuery}", searchQuery ?? "none");

            // Get all orders with optional search
            var result = await _orderService.GetAllOrdersAsync(userId, searchQuery);

            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");
            await response.WriteStringAsync(JsonSerializer.Serialize(result, _jsonOptions));
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in GetAllOrders function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }

    [Function("UpdateOrder")]
    public async Task<HttpResponseData> UpdateOrder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "orders/{orderId}")] HttpRequestData req,
        string orderId)
    {
        _logger.LogInformation("UpdateOrder function processing request for order {OrderId}", orderId);

        try
        {
            // Check for authorization header
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            // Extract and validate JWT token
            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid authorization header",
                    new List<string> { "Authorization header must be in the format 'Bearer {token}'" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "The provided token is not valid" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Validate order ID
            if (!Guid.TryParse(orderId, out var orderGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid order ID",
                    new List<string> { "Order ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Parse request body
            UpdateOrderRequest? updateRequest;
            try
            {
                updateRequest = await req.ReadFromJsonAsync<UpdateOrderRequest>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse request body");
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid request body",
                    new List<string> { "Request body must be valid JSON" }
                ));
                return badRequestResponse;
            }

            if (updateRequest == null)
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Request body is required",
                    new List<string> { "Order update details must be provided" }
                ));
                return badRequestResponse;
            }

            // Update the order
            var result = await _orderService.UpdateOrderAsync(orderGuid, updateRequest, userId);

            if (!result.Success)
            {
                // Determine appropriate HTTP status code
                var statusCode = result.Message?.Contains("not found") == true
                    ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;

                var errorResponse = req.CreateResponse(statusCode);
                await errorResponse.WriteAsJsonAsync(result);
                return errorResponse;
            }

            // Return success response
            var response = req.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");
            await response.WriteStringAsync(JsonSerializer.Serialize(result, _jsonOptions));
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in UpdateOrder function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }

    [Function("MarkOrderAsInProgress")]
    public async Task<HttpResponseData> MarkOrderAsInProgress(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "orders/{orderId}/inprogress")] HttpRequestData req,
        string orderId)
    {
        _logger.LogInformation("MarkOrderAsInProgress function processing request for order {OrderId}", orderId);

        try
        {
            // Check for authorization header
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            // Extract and validate JWT token
            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid authorization header",
                    new List<string> { "Authorization header must be in the format 'Bearer {token}'" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "The provided token is not valid" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Validate order ID
            if (!Guid.TryParse(orderId, out var orderGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid order ID",
                    new List<string> { "Order ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Mark the order as in progress
            var result = await _orderService.MarkOrderAsInProgressAsync(orderGuid, userId);

            if (!result.Success)
            {
                var statusCode = result.Message?.Contains("not found") == true
                    ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;

                var errorResponse = req.CreateResponse(statusCode);
                await errorResponse.WriteAsJsonAsync(result);
                return errorResponse;
            }

            // Return success response
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in MarkOrderAsInProgress function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }

    [Function("MarkOrderAsComplete")]
    public async Task<HttpResponseData> MarkOrderAsComplete(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "orders/{orderId}/complete")] HttpRequestData req,
        string orderId)
    {
        _logger.LogInformation("MarkOrderAsComplete function processing request for order {OrderId}", orderId);

        try
        {
            // Check for authorization header
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            // Extract and validate JWT token
            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid authorization header",
                    new List<string> { "Authorization header must be in the format 'Bearer {token}'" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "The provided token is not valid" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Validate order ID
            if (!Guid.TryParse(orderId, out var orderGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid order ID",
                    new List<string> { "Order ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Mark the order as complete
            var result = await _orderService.MarkOrderAsCompleteAsync(orderGuid, userId);

            if (!result.Success)
            {
                // Determine appropriate HTTP status code
                var statusCode = result.Message?.Contains("not found") == true
                    ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;

                var errorResponse = req.CreateResponse(statusCode);
                await errorResponse.WriteAsJsonAsync(result);
                return errorResponse;
            }

            // Return success response
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in MarkOrderAsComplete function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }

    [Function("CancelOrder")]
    public async Task<HttpResponseData> CancelOrder(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "orders/{orderId}/cancel")] HttpRequestData req,
        string orderId)
    {
        _logger.LogInformation("CancelOrder function processing request for order {OrderId}", orderId);

        try
        {
            // Check for authorization header
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            // Extract and validate JWT token
            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid authorization header",
                    new List<string> { "Authorization header must be in the format 'Bearer {token}'" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "The provided token is not valid" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Validate order ID
            if (!Guid.TryParse(orderId, out var orderGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid order ID",
                    new List<string> { "Order ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Cancel the order
            var result = await _orderService.CancelOrderAsync(orderGuid, userId);

            if (!result.Success)
            {
                var statusCode = result.Message?.Contains("not found") == true
                    ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;

                var errorResponse = req.CreateResponse(statusCode);
                await errorResponse.WriteAsJsonAsync(result);
                return errorResponse;
            }

            // Return success response
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in CancelOrder function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }

    [Function("RevertOrderToPending")]
    public async Task<HttpResponseData> RevertOrderToPending(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "orders/{orderId}/pending")] HttpRequestData req,
        string orderId)
    {
        _logger.LogInformation("RevertOrderToPending function processing request for order {OrderId}", orderId);

        try
        {
            // Check for authorization header
            if (!req.Headers.Contains("Authorization"))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Authorization header missing",
                    new List<string> { "Authorization header is required" }
                ));
                return unauthorizedResponse;
            }

            // Extract and validate JWT token
            var authHeader = req.Headers.GetValues("Authorization").FirstOrDefault();
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            {
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid authorization header",
                    new List<string> { "Authorization header must be in the format 'Bearer {token}'" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token",
                    new List<string> { "The provided token is not valid" }
                ));
                return unauthorizedResponse;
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
                var unauthorizedResponse = req.CreateResponse(HttpStatusCode.Unauthorized);
                await unauthorizedResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid token claims",
                    new List<string> { "Token does not contain a valid user ID" }
                ));
                return unauthorizedResponse;
            }

            // Validate order ID
            if (!Guid.TryParse(orderId, out var orderGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid order ID",
                    new List<string> { "Order ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Revert the order to pending
            var result = await _orderService.RevertToPendingAsync(orderGuid, userId);

            if (!result.Success)
            {
                var statusCode = result.Message?.Contains("not found") == true
                    ? HttpStatusCode.NotFound
                    : HttpStatusCode.BadRequest;

                var errorResponse = req.CreateResponse(statusCode);
                await errorResponse.WriteAsJsonAsync(result);
                return errorResponse;
            }

            // Return success response
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(result);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in RevertOrderToPending function");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "Internal server error",
                new List<string> { "An unexpected error occurred" }
            ));
            return errorResponse;
        }
    }
}
