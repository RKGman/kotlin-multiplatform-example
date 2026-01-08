package com.bakersmate.shared.dto.products
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class Ingredient(
    val id: String,
    val ingredientName: String,
    val category: String,
    val defaultUnit: String
)
