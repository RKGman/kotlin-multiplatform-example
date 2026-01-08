package com.bakersmate.shared.dto.capacity
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class UserCapacityRequest(
    val workingDays: List<String>,
    val workingHoursStart: String, // Format: "HH:mm"
    val workingHoursEnd: String,   // Format: "HH:mm"
    val maxActiveWorkHoursPerDay: Double,
    val numberOfOvens: Int,
    val ovenCapacity: Int,
    val numberOfMixingBowls: Int,
    val numberOfProofingBaskets: Int
)
