package com.bakersmate.shared.dto.products
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class CreateProductRequest(
    val productName: String,
    val description: String? = null,
    val category: String,
    val yieldDescription: String? = null,
    val defaultBatchCapacity: Int,
    val steps: List<CreateProductStepRequest>,
    val ingredients: List<CreateProductIngredientRequest>
)
