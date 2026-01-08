using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BakersMate.Core.Models.Common;
using BakersMate.Core.Models.Products;
using BakersMate.Core.Network;

namespace BakersMate.Core.Services;

/// <summary>
/// Service for managing products with CRUD operations and filtering
/// </summary>
public class ProductService
{
    private readonly ApiClient _apiClient;

    /// <summary>
    /// Initialize ProductService with dependencies
    /// </summary>
    /// <param name="apiClient">API client for HTTP requests</param>
    public ProductService(ApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    /// <summary>
    /// Get all products for the current user
    /// </summary>
    /// <returns>API response with list of products</returns>
    public async Task<ApiResponse<List<Product>>> GetProductsAsync()
    {
        return await _apiClient.GetAsync<List<Product>>("/api/products");
    }

    /// <summary>
    /// Get products filtered by search query
    /// </summary>
    /// <param name="searchQuery">Search query for product name or description</param>
    /// <returns>API response with filtered list of products</returns>
    public async Task<ApiResponse<List<Product>>> SearchProductsAsync(string searchQuery)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "search", searchQuery }
        };
        return await _apiClient.GetAsync<List<Product>>("/api/products", queryParams);
    }

    /// <summary>
    /// Get products filtered by ingredient
    /// </summary>
    /// <param name="ingredientId">Ingredient ID to filter by</param>
    /// <returns>API response with filtered list of products</returns>
    public async Task<ApiResponse<List<Product>>> GetProductsByIngredientAsync(Guid ingredientId)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "ingredientId", ingredientId.ToString() }
        };
        return await _apiClient.GetAsync<List<Product>>("/api/products", queryParams);
    }

    /// <summary>
    /// Get products filtered by multiple criteria
    /// </summary>
    /// <param name="filters">Dictionary of filter key-value pairs</param>
    /// <returns>API response with filtered list of products</returns>
    public async Task<ApiResponse<List<Product>>> GetProductsWithFiltersAsync(Dictionary<string, string> filters)
    {
        return await _apiClient.GetAsync<List<Product>>("/api/products", filters);
    }

    /// <summary>
    /// Get a specific product by ID with full details
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <returns>API response with product details including ingredients and steps</returns>
    public async Task<ApiResponse<ProductDetail>> GetProductByIdAsync(Guid productId)
    {
        return await _apiClient.GetAsync<ProductDetail>($"/api/products/{productId}");
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    /// <param name="request">Create product request</param>
    /// <returns>API response with created product</returns>
    public async Task<ApiResponse<Product>> CreateProductAsync(CreateProductRequest request)
    {
        return await _apiClient.PostAsync<Product>("/api/products", request);
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    /// <param name="productId">Product ID to update</param>
    /// <param name="name">New product name</param>
    /// <param name="description">New product description</param>
    /// <returns>API response with updated product</returns>
    public async Task<ApiResponse<Product>> UpdateProductAsync(Guid productId, string name, string? description = null)
    {
        var body = new
        {
            name = name,
            description = description
        };
        return await _apiClient.PutAsync<Product>($"/api/products/{productId}", body);
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    /// <param name="productId">Product ID to delete</param>
    /// <returns>API response with deletion result</returns>
    public async Task<ApiResponse<object>> DeleteProductAsync(Guid productId)
    {
        return await _apiClient.DeleteAsync<object>($"/api/products/{productId}");
    }

    /// <summary>
    /// Add an ingredient to a product
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="request">Ingredient request with ingredient ID and quantity</param>
    /// <returns>API response with updated product details</returns>
    public async Task<ApiResponse<ProductDetail>> AddIngredientAsync(Guid productId, CreateProductIngredientRequest request)
    {
        return await _apiClient.PostAsync<ProductDetail>($"/api/products/{productId}/ingredients", request);
    }

    /// <summary>
    /// Update an ingredient in a product
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="ingredientId">Ingredient ID to update</param>
    /// <param name="quantityInGrams">New quantity in grams</param>
    /// <returns>API response with updated product details</returns>
    public async Task<ApiResponse<ProductDetail>> UpdateIngredientAsync(Guid productId, Guid ingredientId, double quantityInGrams)
    {
        var body = new
        {
            quantityInGrams = quantityInGrams
        };
        return await _apiClient.PutAsync<ProductDetail>($"/api/products/{productId}/ingredients/{ingredientId}", body);
    }

    /// <summary>
    /// Remove an ingredient from a product
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="ingredientId">Ingredient ID to remove</param>
    /// <returns>API response with updated product details</returns>
    public async Task<ApiResponse<ProductDetail>> RemoveIngredientAsync(Guid productId, Guid ingredientId)
    {
        return await _apiClient.DeleteAsync<ProductDetail>($"/api/products/{productId}/ingredients/{ingredientId}");
    }

    /// <summary>
    /// Add a step to a product
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="request">Step request with instruction and order number</param>
    /// <returns>API response with updated product details</returns>
    public async Task<ApiResponse<ProductDetail>> AddStepAsync(Guid productId, CreateProductStepRequest request)
    {
        return await _apiClient.PostAsync<ProductDetail>($"/api/products/{productId}/steps", request);
    }

    /// <summary>
    /// Update a step in a product
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="stepId">Step ID to update</param>
    /// <param name="instruction">New instruction text</param>
    /// <param name="orderNumber">New order number</param>
    /// <returns>API response with updated product details</returns>
    public async Task<ApiResponse<ProductDetail>> UpdateStepAsync(Guid productId, Guid stepId, string instruction, int orderNumber)
    {
        var body = new
        {
            instruction = instruction,
            orderNumber = orderNumber
        };
        return await _apiClient.PutAsync<ProductDetail>($"/api/products/{productId}/steps/{stepId}", body);
    }

    /// <summary>
    /// Remove a step from a product
    /// </summary>
    /// <param name="productId">Product ID</param>
    /// <param name="stepId">Step ID to remove</param>
    /// <returns>API response with updated product details</returns>
    public async Task<ApiResponse<ProductDetail>> RemoveStepAsync(Guid productId, Guid stepId)
    {
        return await _apiClient.DeleteAsync<ProductDetail>($"/api/products/{productId}/steps/{stepId}");
    }

    /// <summary>
    /// Get all system ingredients
    /// </summary>
    /// <returns>API response with list of system ingredients</returns>
    public async Task<ApiResponse<List<Ingredient>>> GetSystemIngredientsAsync()
    {
        return await _apiClient.GetAsync<List<Ingredient>>("/api/ingredients");
    }

    /// <summary>
    /// Search system ingredients by name
    /// </summary>
    /// <param name="searchQuery">Search query for ingredient name</param>
    /// <returns>API response with filtered list of ingredients</returns>
    public async Task<ApiResponse<List<Ingredient>>> SearchIngredientsAsync(string searchQuery)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "search", searchQuery }
        };
        return await _apiClient.GetAsync<List<Ingredient>>("/api/ingredients", queryParams);
    }

    /// <summary>
    /// Get a specific ingredient by ID
    /// </summary>
    /// <param name="ingredientId">Ingredient ID</param>
    /// <returns>API response with ingredient details</returns>
    public async Task<ApiResponse<Ingredient>> GetIngredientByIdAsync(Guid ingredientId)
    {
        return await _apiClient.GetAsync<Ingredient>($"/api/ingredients/{ingredientId}");
    }
}
