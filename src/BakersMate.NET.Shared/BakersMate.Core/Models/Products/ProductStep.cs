using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Products;

/// <summary>
/// Represents a step in the product preparation process
/// </summary>
public class ProductStep
{
    /// <summary>
    /// Unique identifier for this step
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Step number (order)
    /// </summary>
    [JsonPropertyName("stepNumber")]
    public int StepNumber { get; set; }

    /// <summary>
    /// Instruction text for this step
    /// </summary>
    [JsonPropertyName("instruction")]
    public string Instruction { get; set; } = string.Empty;

    /// <summary>
    /// Estimated duration in minutes
    /// </summary>
    [JsonPropertyName("durationMinutes")]
    public int? DurationMinutes { get; set; }
}
