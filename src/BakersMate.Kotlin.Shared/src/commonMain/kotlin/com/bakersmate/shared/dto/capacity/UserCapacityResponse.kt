package com.bakersmate.shared.dto.capacity
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class UserCapacityResponse(
    val id: String,
    val userId: String,
    val workingDays: List<String>,
    val workingHoursStart: String,
    val workingHoursEnd: String,
    val maxActiveWorkHoursPerDay: Double,
    val numberOfOvens: Int,
    val ovenCapacity: Int,
    val numberOfMixingBowls: Int,
    val numberOfProofingBaskets: Int,
    val createdDate: String,
    val updatedDate: String
)
