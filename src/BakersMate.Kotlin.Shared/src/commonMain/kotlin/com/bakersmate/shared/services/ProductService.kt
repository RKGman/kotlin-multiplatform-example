package com.bakersmate.shared.services

import com.bakersmate.shared.data.SystemIngredients
import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.products.CreateProductRequest
import com.bakersmate.shared.dto.products.Ingredient
import com.bakersmate.shared.dto.products.Product
import com.bakersmate.shared.dto.products.ProductDetail
import com.bakersmate.shared.network.ApiClient

/**
 * Product management service for CRUD operations and filtering
 *
 * This service handles all product-related operations including creating, reading,
 * updating, and deleting product templates. It also provides local ingredient data
 * for building product recipes. All product operations require authentication.
 *
 * @param apiClient The API client for making authenticated HTTP requests
 */
class ProductService(
    private val apiClient: ApiClient
) {
    /**
     * Get all products for the authenticated user
     *
     * Supports filtering by search query, category, and active status.
     *
     * @param search Optional search string to filter products by name
     * @param category Optional category to filter products
     * @param isActive Optional filter for active/inactive products
     * @return ApiResponse containing list of products
     */
    suspend fun getAllProducts(
        search: String? = null,
        category: String? = null,
        isActive: Boolean? = null
    ): ApiResponse<List<Product>> {
        val queryParams = buildMap {
            search?.let { put("search", it) }
            category?.let { put("category", it) }
            isActive?.let { put("isActive", it.toString()) }
        }

        return apiClient.get(
            endpoint = "/api/products",
            queryParams = queryParams
        )
    }

    /**
     * Get a specific product by ID with full details
     *
     * Returns complete product information including steps and ingredients.
     *
     * @param productId The unique identifier of the product
     * @return ApiResponse containing the product details
     */
    suspend fun getProductById(productId: String): ApiResponse<ProductDetail> {
        return apiClient.get(
            endpoint = "/api/products/$productId"
        )
    }

    /**
     * Create a new product template
     *
     * @param request The product creation request with details, steps, and ingredients
     * @return ApiResponse containing the created product
     */
    suspend fun createProduct(request: CreateProductRequest): ApiResponse<Product> {
        return apiClient.post<Product, CreateProductRequest>(
            endpoint = "/api/products",
            body = request
        )
    }

    /**
     * Update an existing product template
     *
     * @param productId The unique identifier of the product to update
     * @param request The product update request with modified fields
     * @return ApiResponse containing the updated product
     */
    suspend fun updateProduct(productId: String, request: CreateProductRequest): ApiResponse<Product> {
        return apiClient.put<Product, CreateProductRequest>(
            endpoint = "/api/products/$productId",
            body = request
        )
    }

    /**
     * Duplicate an existing product template
     *
     * Creates a copy of the product with all steps and ingredients.
     * The new product will have a modified name (e.g., "Copy of Original Name").
     *
     * @param productId The unique identifier of the product to duplicate
     * @return ApiResponse containing the duplicated product
     */
    suspend fun duplicateProduct(productId: String): ApiResponse<Product> {
        return apiClient.post<Product, Map<String, String>>(
            endpoint = "/api/products/$productId/duplicate",
            body = emptyMap<String, String>()
        )
    }

    /**
     * Delete a product template
     *
     * Permanently removes a product template. System templates cannot be deleted.
     * Products with active orders cannot be deleted.
     *
     * @param productId The unique identifier of the product to delete
     * @return ApiResponse indicating deletion success
     */
    suspend fun deleteProduct(productId: String): ApiResponse<Product> {
        return apiClient.delete(
            endpoint = "/api/products/$productId"
        )
    }

    /**
     * Update product active status
     *
     * Activate or deactivate a product template without deleting it.
     *
     * @param productId The unique identifier of the product
     * @param isActive Whether the product should be active
     * @return ApiResponse containing the updated product
     */
    suspend fun updateProductStatus(productId: String, isActive: Boolean): ApiResponse<Product> {
        return apiClient.patchWithBody<Product, Map<String, Boolean>>(
            endpoint = "/api/products/$productId/status",
            body = mapOf("isActive" to isActive)
        )
    }

    /**
     * Get all system ingredients
     *
     * Returns the complete list of system ingredients available for use in product recipes.
     * This data is stored locally and does not require an API call.
     *
     * @return List of all system ingredients
     */
    fun getAllIngredients(): List<Ingredient> {
        return SystemIngredients.ALL_INGREDIENTS
    }
}
