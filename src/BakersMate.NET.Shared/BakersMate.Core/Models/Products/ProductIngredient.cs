using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Products;

/// <summary>
/// Represents an ingredient used in a product with quantity
/// </summary>
public class ProductIngredient
{
    /// <summary>
    /// Unique identifier for this product ingredient
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Reference to the ingredient ID
    /// </summary>
    [JsonPropertyName("ingredientId")]
    public string IngredientId { get; set; } = string.Empty;

    /// <summary>
    /// Ingredient name (denormalized for convenience)
    /// </summary>
    [JsonPropertyName("ingredientName")]
    public string IngredientName { get; set; } = string.Empty;

    /// <summary>
    /// Quantity of ingredient
    /// </summary>
    [JsonPropertyName("quantity")]
    public decimal Quantity { get; set; }

    /// <summary>
    /// Unit of measurement (e.g., "grams", "cups")
    /// </summary>
    [JsonPropertyName("unit")]
    public string Unit { get; set; } = string.Empty;

    /// <summary>
    /// Optional notes about this ingredient
    /// </summary>
    [JsonPropertyName("notes")]
    public string? Notes { get; set; }
}
