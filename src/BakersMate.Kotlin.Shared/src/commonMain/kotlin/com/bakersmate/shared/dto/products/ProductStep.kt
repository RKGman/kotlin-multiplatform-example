package com.bakersmate.shared.dto.products
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class ProductStep(
    val stepId: String? = null,
    val stepOrder: Int,
    val stepName: String,
    val durationHours: Int,
    val durationMinutes: Int,
    val isActiveWork: Boolean,
    val temperatureMin: Double? = null,
    val temperatureMax: Double? = null,
    val equipmentNeeded: String? = null,
    val equipmentCapacity: Int? = null,
    val instructions: String? = null
)
