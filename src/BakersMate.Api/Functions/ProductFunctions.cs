using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Interfaces;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace BakersMate.Api.Functions;

public class ProductFunctions
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductFunctions> _logger;

    public ProductFunctions(IProductService productService, ILogger<ProductFunctions> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    [Function("GetAllProducts")]
    public async Task<HttpResponseData> GetAllProducts(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products")] HttpRequestData req)
    {
        _logger.LogInformation("GetAllProducts function processing a request");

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

            // Extract query parameters
            var query = System.Web.HttpUtility.ParseQueryString(req.Url.Query);
            var search = query["search"];
            var category = query["category"];
            var isActiveParam = query["isActive"];
            bool? isActive = null;
            if (!string.IsNullOrEmpty(isActiveParam) && bool.TryParse(isActiveParam, out var parsedIsActive))
            {
                isActive = parsedIsActive;
            }

            // Get all products with filters
            var result = await _productService.GetAllProductsAsync(userId, search, category, isActive);

            var response = req.CreateResponse(result.Success ? HttpStatusCode.OK : HttpStatusCode.BadRequest);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting all products");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An unexpected error occurred while retrieving products",
                new List<string> { ex.Message }
            ));

            return errorResponse;
        }
    }

    [Function("GetProductById")]
    public async Task<HttpResponseData> GetProductById(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products/{productId}")] HttpRequestData req,
        string productId)
    {
        _logger.LogInformation($"GetProductById function processing request for product: {productId}");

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

            // Validate product ID
            if (!Guid.TryParse(productId, out var productGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid product ID",
                    new List<string> { "Product ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Get product by ID
            var result = await _productService.GetProductByIdAsync(productGuid, userId);

            var statusCode = result.Success ? HttpStatusCode.OK : HttpStatusCode.NotFound;
            var response = req.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while getting product: {productId}");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An unexpected error occurred while retrieving the product",
                new List<string> { ex.Message }
            ));

            return errorResponse;
        }
    }

    [Function("CreateProduct")]
    public async Task<HttpResponseData> CreateProduct(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "products")] HttpRequestData req)
    {
        _logger.LogInformation("CreateProduct function processing a request");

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
            var request = await req.ReadFromJsonAsync<CreateProductRequest>();
            if (request == null)
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid request",
                    new List<string> { "Request body is required" }
                ));
                return badRequestResponse;
            }

            // Create product
            var result = await _productService.CreateProductAsync(request, userId);

            var statusCode = result.Success ? HttpStatusCode.Created : HttpStatusCode.BadRequest;
            var response = req.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating product");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An unexpected error occurred while creating the product",
                new List<string> { ex.Message }
            ));

            return errorResponse;
        }
    }

    [Function("UpdateProduct")]
    public async Task<HttpResponseData> UpdateProduct(
        [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "products/{productId}")] HttpRequestData req,
        string productId)
    {
        _logger.LogInformation($"UpdateProduct function processing request for product: {productId}");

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

            // Validate product ID
            if (!Guid.TryParse(productId, out var productGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid product ID",
                    new List<string> { "Product ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Parse request body
            var request = await req.ReadFromJsonAsync<UpdateProductRequest>();
            if (request == null)
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid request",
                    new List<string> { "Request body is required" }
                ));
                return badRequestResponse;
            }

            // Update product
            var result = await _productService.UpdateProductAsync(productGuid, request, userId);

            var statusCode = result.Success ? HttpStatusCode.OK : HttpStatusCode.BadRequest;
            var response = req.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while updating product: {productId}");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An unexpected error occurred while updating the product",
                new List<string> { ex.Message }
            ));

            return errorResponse;
        }
    }

    [Function("DuplicateProduct")]
    public async Task<HttpResponseData> DuplicateProduct(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "products/{productId}/duplicate")] HttpRequestData req,
        string productId)
    {
        _logger.LogInformation($"DuplicateProduct function processing request for product: {productId}");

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

            // Validate product ID
            if (!Guid.TryParse(productId, out var productGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid product ID",
                    new List<string> { "Product ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Duplicate product
            var result = await _productService.DuplicateProductAsync(productGuid, userId);

            var statusCode = result.Success ? HttpStatusCode.Created : HttpStatusCode.BadRequest;
            var response = req.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while duplicating product: {productId}");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An unexpected error occurred while duplicating the product",
                new List<string> { ex.Message }
            ));

            return errorResponse;
        }
    }

    [Function("DeleteProduct")]
    public async Task<HttpResponseData> DeleteProduct(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "products/{productId}")] HttpRequestData req,
        string productId)
    {
        _logger.LogInformation($"DeleteProduct function processing request for product: {productId}");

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

            // Validate product ID
            if (!Guid.TryParse(productId, out var productGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid product ID",
                    new List<string> { "The product ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Delete product
            var result = await _productService.DeleteProductAsync(productGuid, userId);

            var statusCode = result.Success ? HttpStatusCode.OK :
                            (result.Message.Contains("not found") ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest);
            var response = req.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while deleting product: {productId}");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An unexpected error occurred while deleting the product",
                new List<string> { ex.Message }
            ));

            return errorResponse;
        }
    }

    [Function("UpdateProductStatus")]
    public async Task<HttpResponseData> UpdateProductStatus(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "products/{productId}/status")] HttpRequestData req,
        string productId)
    {
        _logger.LogInformation($"UpdateProductStatus function processing request for product: {productId}");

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

            // Validate product ID
            if (!Guid.TryParse(productId, out var productGuid))
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid product ID",
                    new List<string> { "The product ID must be a valid GUID" }
                ));
                return badRequestResponse;
            }

            // Read request body to get isActive status
            var requestBody = await req.ReadAsStringAsync();
            var statusRequest = System.Text.Json.JsonSerializer.Deserialize<UpdateStatusRequest>(requestBody, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (statusRequest == null)
            {
                var badRequestResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badRequestResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                    "Invalid request body",
                    new List<string> { "Request body must contain 'isActive' field" }
                ));
                return badRequestResponse;
            }

            // Update product status
            var result = await _productService.UpdateProductStatusAsync(productGuid, userId, statusRequest.IsActive);

            var statusCode = result.Success ? HttpStatusCode.OK :
                            (result.Message.Contains("not found") ? HttpStatusCode.NotFound : HttpStatusCode.BadRequest);
            var response = req.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(result);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error occurred while updating product status: {productId}");

            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(ApiResponse<object>.ErrorResponse(
                "An unexpected error occurred while updating the product status",
                new List<string> { ex.Message }
            ));

            return errorResponse;
        }
    }

    // Helper class for status update request
    private class UpdateStatusRequest
    {
        public bool IsActive { get; set; }
    }
}
