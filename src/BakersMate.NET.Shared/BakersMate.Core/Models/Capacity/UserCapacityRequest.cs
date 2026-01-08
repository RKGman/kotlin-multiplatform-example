using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Capacity;

/// <summary>
/// Request model for saving/updating user capacity settings
/// </summary>
public class UserCapacityRequest
{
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
}
