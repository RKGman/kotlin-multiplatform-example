using System;
using System.Threading.Tasks;
using BakersMate.Core.Models.Capacity;
using BakersMate.Core.Models.Common;
using BakersMate.Core.Network;

namespace BakersMate.Core.Services;

/// <summary>
/// Service for managing user capacity settings
/// </summary>
public class CapacityService
{
    private readonly ApiClient _apiClient;

    /// <summary>
    /// Initialize CapacityService with dependencies
    /// </summary>
    /// <param name="apiClient">API client for HTTP requests</param>
    public CapacityService(ApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    /// <summary>
    /// Get current user's capacity settings
    /// </summary>
    /// <returns>API response with capacity settings</returns>
    public async Task<ApiResponse<UserCapacityResponse>> GetCapacityAsync()
    {
        return await _apiClient.GetAsync<UserCapacityResponse>("/api/capacity");
    }

    /// <summary>
    /// Get capacity settings for a specific user (admin only)
    /// </summary>
    /// <param name="userId">User ID to retrieve capacity for</param>
    /// <returns>API response with capacity settings</returns>
    public async Task<ApiResponse<UserCapacityResponse>> GetCapacityByUserIdAsync(string userId)
    {
        return await _apiClient.GetAsync<UserCapacityResponse>($"/api/capacity/{userId}");
    }

    /// <summary>
    /// Create or update capacity settings for current user
    /// </summary>
    /// <param name="request">Capacity settings request</param>
    /// <returns>API response with updated capacity settings</returns>
    public async Task<ApiResponse<UserCapacityResponse>> SaveCapacityAsync(UserCapacityRequest request)
    {
        return await _apiClient.PostAsync<UserCapacityResponse>("/api/capacity", request);
    }

    /// <summary>
    /// Update capacity settings for current user
    /// </summary>
    /// <param name="request">Capacity settings request</param>
    /// <returns>API response with updated capacity settings</returns>
    public async Task<ApiResponse<UserCapacityResponse>> UpdateCapacityAsync(UserCapacityRequest request)
    {
        return await _apiClient.PutAsync<UserCapacityResponse>("/api/capacity", request);
    }

    /// <summary>
    /// Update specific capacity fields
    /// </summary>
    /// <param name="maxOrders">Maximum number of orders (optional)</param>
    /// <param name="maxProductionPerDay">Maximum production per day (optional)</param>
    /// <param name="notes">Additional notes (optional)</param>
    /// <returns>API response with updated capacity settings</returns>
    public async Task<ApiResponse<UserCapacityResponse>> UpdateCapacityFieldsAsync(
        int? maxOrders = null,
        int? maxProductionPerDay = null,
        string? notes = null)
    {
        object body;

        if (maxOrders.HasValue && maxProductionPerDay.HasValue && notes != null)
        {
            body = new { maxOrders = maxOrders.Value, maxProductionPerDay = maxProductionPerDay.Value, notes = notes };
        }
        else if (maxOrders.HasValue && maxProductionPerDay.HasValue)
        {
            body = new { maxOrders = maxOrders.Value, maxProductionPerDay = maxProductionPerDay.Value };
        }
        else if (maxOrders.HasValue && notes != null)
        {
            body = new { maxOrders = maxOrders.Value, notes = notes };
        }
        else if (maxProductionPerDay.HasValue && notes != null)
        {
            body = new { maxProductionPerDay = maxProductionPerDay.Value, notes = notes };
        }
        else if (maxOrders.HasValue)
        {
            body = new { maxOrders = maxOrders.Value };
        }
        else if (maxProductionPerDay.HasValue)
        {
            body = new { maxProductionPerDay = maxProductionPerDay.Value };
        }
        else if (notes != null)
        {
            body = new { notes = notes };
        }
        else
        {
            body = new { };
        }

        return await _apiClient.PatchAsync<UserCapacityResponse>("/api/capacity", body);
    }

    /// <summary>
    /// Delete capacity settings for current user
    /// </summary>
    /// <returns>API response with deletion result</returns>
    public async Task<ApiResponse<object>> DeleteCapacityAsync()
    {
        return await _apiClient.DeleteAsync<object>("/api/capacity");
    }

    /// <summary>
    /// Check if current user has capacity settings configured
    /// </summary>
    /// <returns>True if capacity is configured, false otherwise</returns>
    public async Task<bool> HasCapacityConfiguredAsync()
    {
        var response = await GetCapacityAsync();
        return response.Success && response.Data != null;
    }

    /// <summary>
    /// Get remaining capacity for current user based on active orders
    /// </summary>
    /// <returns>API response with remaining capacity information</returns>
    public async Task<ApiResponse<object>> GetRemainingCapacityAsync()
    {
        return await _apiClient.GetAsync<object>("/api/capacity/remaining");
    }
}
