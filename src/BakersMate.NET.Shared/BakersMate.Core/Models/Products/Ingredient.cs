using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Products;

/// <summary>
/// Represents a system ingredient (from pre-defined list)
/// </summary>
public class Ingredient
{
    /// <summary>
    /// Unique ingredient identifier
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Ingredient name
    /// </summary>
    [JsonPropertyName("ingredientName")]
    public string IngredientName { get; set; } = string.Empty;

    /// <summary>
    /// Ingredient category (e.g., "Flour", "Sugar", "Fat")
    /// </summary>
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Default unit of measurement
    /// </summary>
    [JsonPropertyName("defaultUnit")]
    public string DefaultUnit { get; set; } = string.Empty;
}
