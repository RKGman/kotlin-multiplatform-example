using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Products;

/// <summary>
/// Request model for creating a new product
/// </summary>
public class CreateProductRequest
{
    /// <summary>
    /// Product name
    /// </summary>
    [JsonPropertyName("productName")]
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Product category
    /// </summary>
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Product description
    /// </summary>
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Whether the product is active
    /// </summary>
    [JsonPropertyName("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// List of ingredients
    /// </summary>
    [JsonPropertyName("ingredients")]
    public List<CreateProductIngredientRequest> Ingredients { get; set; } = new();

    /// <summary>
    /// List of preparation steps
    /// </summary>
    [JsonPropertyName("steps")]
    public List<CreateProductStepRequest> Steps { get; set; } = new();
}
