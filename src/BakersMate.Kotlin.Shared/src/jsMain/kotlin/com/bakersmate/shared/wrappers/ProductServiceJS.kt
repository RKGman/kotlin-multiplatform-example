package com.bakersmate.shared.wrappers

import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.products.CreateProductRequest
import com.bakersmate.shared.dto.products.CreateProductStepRequest
import com.bakersmate.shared.dto.products.CreateProductIngredientRequest
import com.bakersmate.shared.dto.products.Ingredient
import com.bakersmate.shared.dto.products.Product
import com.bakersmate.shared.dto.products.ProductDetail
import com.bakersmate.shared.services.ProductService
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.promise
import kotlin.js.JsExport
import kotlin.js.Promise

/**
 * JavaScript wrapper for ProductService
 * Exposes suspend functions as Promise-returning functions with full type safety
 *
 * All DTOs are @JsExport annotated, so they are automatically converted to
 * JavaScript objects with proper TypeScript definitions
 */
@JsExport
class ProductServiceJS(private val service: ProductService) {

    /**
     * Get all products with optional filtering
     * @return Promise resolving to ApiResponse<List<Product>> with full type safety
     */
    fun getAllProducts(
        search: String? = null,
        category: String? = null,
        isActive: Boolean? = null
    ): Promise<ApiResponse<List<Product>>> = GlobalScope.promise {
        service.getAllProducts(search, category, isActive)
    }

    /**
     * Get a single product by ID with full details
     * @return Promise resolving to ApiResponse<ProductDetail> with full type safety
     */
    fun getProductById(productId: String): Promise<ApiResponse<ProductDetail>> = GlobalScope.promise {
        service.getProductById(productId)
    }

    /**
     * Create a new product
     * @return Promise resolving to ApiResponse<Product> with full type safety
     */
    fun createProduct(request: CreateProductRequest): Promise<ApiResponse<Product>> = GlobalScope.promise {
        service.createProduct(request)
    }

    /**
     * Update an existing product
     * @return Promise resolving to ApiResponse<Product> with full type safety
     */
    fun updateProduct(productId: String, request: CreateProductRequest): Promise<ApiResponse<Product>> = GlobalScope.promise {
        service.updateProduct(productId, request)
    }

    /**
     * Duplicate an existing product
     * @return Promise resolving to ApiResponse<Product> with full type safety
     */
    fun duplicateProduct(productId: String): Promise<ApiResponse<Product>> = GlobalScope.promise {
        service.duplicateProduct(productId)
    }

    /**
     * Delete a product
     * @return Promise resolving to ApiResponse<Product> with full type safety
     */
    fun deleteProduct(productId: String): Promise<ApiResponse<Product>> = GlobalScope.promise {
        service.deleteProduct(productId)
    }

    /**
     * Update product active status
     * @return Promise resolving to ApiResponse<Product> with full type safety
     */
    fun updateProductStatus(productId: String, isActive: Boolean): Promise<ApiResponse<Product>> = GlobalScope.promise {
        service.updateProductStatus(productId, isActive)
    }

    /**
     * Get all available system ingredients
     * @return Array of Ingredient objects
     */
    fun getAllIngredients(): Array<Ingredient> {
        return service.getAllIngredients().toTypedArray()
    }

    /**
     * Helper function to create CreateProductStepRequest from JavaScript values
     */
    fun createProductStepRequest(
        stepOrder: Int,
        stepName: String,
        durationHours: Int,
        durationMinutes: Int,
        isActiveWork: Boolean,
        temperatureMin: Double?,
        temperatureMax: Double?,
        equipmentNeeded: String?,
        equipmentCapacity: Int?,
        instructions: String?
    ): CreateProductStepRequest {
        return CreateProductStepRequest(
            stepOrder = stepOrder,
            stepName = stepName,
            durationHours = durationHours,
            durationMinutes = durationMinutes,
            isActiveWork = isActiveWork,
            temperatureMin = temperatureMin,
            temperatureMax = temperatureMax,
            equipmentNeeded = equipmentNeeded,
            equipmentCapacity = equipmentCapacity,
            instructions = instructions
        )
    }

    /**
     * Helper function to create CreateProductIngredientRequest from JavaScript values
     */
    fun createProductIngredientRequest(
        ingredientId: String,
        customIngredientName: String?,
        quantityPerYield: Double,
        unit: String,
        bakersPercentage: Double?,
        category: String,
        sortOrder: Int,
        isKeyIngredient: Boolean,
        notes: String?
    ): CreateProductIngredientRequest {
        return CreateProductIngredientRequest(
            ingredientId = ingredientId,
            customIngredientName = customIngredientName,
            quantityPerYield = quantityPerYield,
            unit = unit,
            bakersPercentage = bakersPercentage,
            category = category,
            sortOrder = sortOrder,
            isKeyIngredient = isKeyIngredient,
            notes = notes
        )
    }

    /**
     * Helper function to create CreateProductRequest from JavaScript values
     * Converts JavaScript arrays to Kotlin Lists internally
     */
    fun createProductRequest(
        productName: String,
        description: String?,
        category: String,
        yieldDescription: String?,
        defaultBatchCapacity: Int,
        steps: Array<CreateProductStepRequest>,
        ingredients: Array<CreateProductIngredientRequest>
    ): CreateProductRequest {
        return CreateProductRequest(
            productName = productName,
            description = description,
            category = category,
            yieldDescription = yieldDescription,
            defaultBatchCapacity = defaultBatchCapacity,
            steps = steps.toList(),
            ingredients = ingredients.toList()
        )
    }
}
