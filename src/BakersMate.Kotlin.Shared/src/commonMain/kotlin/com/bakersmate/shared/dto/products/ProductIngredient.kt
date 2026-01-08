package com.bakersmate.shared.dto.products
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class ProductIngredient(
    val ingredientId: String,
    val ingredientName: String,
    val customIngredientName: String? = null,
    val quantityPerYield: Double,
    val unit: String,
    val bakersPercentage: Double? = null,
    val category: String,
    val sortOrder: Int,
    val isKeyIngredient: Boolean,
    val notes: String? = null
)
