package com.bakersmate.shared.wrappers

import com.bakersmate.shared.dto.capacity.UserCapacityRequest
import com.bakersmate.shared.dto.capacity.UserCapacityResponse
import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.services.CapacityService
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.promise
import kotlin.js.JsExport
import kotlin.js.Promise

/**
 * JavaScript wrapper for CapacityService
 * Exposes suspend functions as Promise-returning functions with full type safety
 *
 * All DTOs are @JsExport annotated, so they are automatically converted to
 * JavaScript objects with proper TypeScript definitions
 */
@JsExport
class CapacityServiceJS(private val service: CapacityService) {

    /**
     * Get the current user's capacity settings
     * @return Promise resolving to ApiResponse<UserCapacityResponse> with full type safety
     */
    fun getUserCapacity(): Promise<ApiResponse<UserCapacityResponse>> = GlobalScope.promise {
        service.getUserCapacity()
    }

    /**
     * Save or update the current user's capacity settings
     * @return Promise resolving to ApiResponse<UserCapacityResponse> with full type safety
     */
    fun saveUserCapacity(request: UserCapacityRequest): Promise<ApiResponse<UserCapacityResponse>> = GlobalScope.promise {
        service.saveUserCapacity(request)
    }

    /**
     * Helper function to create UserCapacityRequest from JavaScript values
     * Converts JavaScript array to Kotlin List internally
     */
    fun createUserCapacityRequest(
        workingDays: Array<String>,
        workingHoursStart: String,
        workingHoursEnd: String,
        maxActiveWorkHoursPerDay: Double,
        numberOfOvens: Int,
        ovenCapacity: Int,
        numberOfMixingBowls: Int,
        numberOfProofingBaskets: Int
    ): UserCapacityRequest {
        return UserCapacityRequest(
            workingDays = workingDays.toList(),
            workingHoursStart = workingHoursStart,
            workingHoursEnd = workingHoursEnd,
            maxActiveWorkHoursPerDay = maxActiveWorkHoursPerDay,
            numberOfOvens = numberOfOvens,
            ovenCapacity = ovenCapacity,
            numberOfMixingBowls = numberOfMixingBowls,
            numberOfProofingBaskets = numberOfProofingBaskets
        )
    }
}
