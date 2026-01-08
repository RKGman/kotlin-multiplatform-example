using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Products;

/// <summary>
/// Request model for creating a product step
/// </summary>
public class CreateProductStepRequest
{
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
