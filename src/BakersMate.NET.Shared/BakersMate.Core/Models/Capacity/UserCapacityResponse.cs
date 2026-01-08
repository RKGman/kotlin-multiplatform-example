using System;
using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Capacity;

/// <summary>
/// Response model for user capacity settings
/// </summary>
public class UserCapacityResponse
{
    /// <summary>
    /// User identifier
    /// </summary>
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Maximum number of orders the user can handle
    /// </summary>
    [JsonPropertyName("maxOrders")]
    public int MaxOrders { get; set; }

    /// <summary>
    /// Maximum production capacity per day
    /// </summary>
    [JsonPropertyName("maxProductionPerDay")]
    public int MaxProductionPerDay { get; set; }

    /// <summary>
    /// Additional capacity notes
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    /// <summary>
    /// When the capacity settings were created
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the capacity settings were last updated
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}
