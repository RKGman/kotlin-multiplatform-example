package com.bakersmate.shared.services

import com.bakersmate.shared.dto.capacity.UserCapacityRequest
import com.bakersmate.shared.dto.capacity.UserCapacityResponse
import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.network.ApiClient

/**
 * User capacity management service
 *
 * This service handles user capacity settings which define how much work
 * a user can take on. Capacity settings are used for scheduling and workload
 * management. All operations require authentication.
 *
 * @param apiClient The API client for making authenticated HTTP requests
 */
class CapacityService(
    private val apiClient: ApiClient
) {
    /**
     * Get the current user's capacity settings
     *
     * Returns the authenticated user's baking capacity configuration,
     * including batch limits and production capabilities.
     *
     * @return ApiResponse containing the user's capacity settings
     */
    suspend fun getUserCapacity(): ApiResponse<UserCapacityResponse> {
        return apiClient.get(
            endpoint = "/api/user/capacity"
        )
    }

    /**
     * Save or update the user's capacity settings
     *
     * Updates the authenticated user's capacity configuration.
     * This affects scheduling and workload calculations.
     *
     * @param request The capacity settings to save
     * @return ApiResponse containing the updated capacity settings
     */
    suspend fun saveUserCapacity(request: UserCapacityRequest): ApiResponse<UserCapacityResponse> {
        return apiClient.put<UserCapacityResponse, UserCapacityRequest>(
            endpoint = "/api/user/capacity",
            body = request
        )
    }
}
