using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Products;

/// <summary>
/// Request model for creating a product ingredient
/// </summary>
public class CreateProductIngredientRequest
{
    /// <summary>
    /// Reference to the ingredient ID from system ingredients
    /// </summary>
    [JsonPropertyName("ingredientId")]
    public string IngredientId { get; set; } = string.Empty;

    /// <summary>
    /// Ingredient name
    /// </summary>
    [JsonPropertyName("ingredientName")]
    public string IngredientName { get; set; } = string.Empty;

    /// <summary>
    /// Quantity of ingredient
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }

    /// <summary>
    /// Unit of measurement
    /// </summary>
    [JsonPropertyName("unit")]
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// Optional notes about this ingredient
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
}
