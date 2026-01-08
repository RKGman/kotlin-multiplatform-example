package com.bakersmate.shared.dto.products
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class ProductDetail(
    val productId: String,
    val productName: String,
    val description: String? = null,
    val category: String,
    val yieldDescription: String? = null,
    val defaultBatchCapacity: Int,
    val isSystemTemplate: Boolean,
    val isActive: Boolean,
    val createdDate: String,
    val updatedDate: String,
    val activeOrderCount: Int,
    val steps: List<ProductStep>,
    val ingredients: List<ProductIngredient>
)
