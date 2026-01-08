using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Products;

/// <summary>
/// Represents a product with full details (ingredients and steps)
/// </summary>
public class ProductDetail
{
    /// <summary>
    /// Unique product identifier
    /// </summary>
    [JsonPropertyName("productId")]
    public string ProductId { get; set; } = string.Empty;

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
    public bool IsActive { get; set; }

    /// <summary>
    /// List of ingredients
    /// </summary>
    [JsonPropertyName("ingredients")]
    public List<ProductIngredient> Ingredients { get; set; } = new();

    /// <summary>
    /// List of preparation steps
    /// </summary>
    [JsonPropertyName("steps")]
    public List<ProductStep> Steps { get; set; } = new();

    /// <summary>
    /// User ID who created the product
    /// </summary>
    [JsonPropertyName("userId")]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// When the product was created
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the product was last updated
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}
