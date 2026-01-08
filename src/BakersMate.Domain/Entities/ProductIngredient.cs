namespace BakersMate.Domain.Entities;

public class ProductIngredient
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Guid IngredientId { get; set; }
    public string? CustomIngredientName { get; set; } // For "Other" ingredients
    public decimal QuantityPerYield { get; set; } // Amount needed per 1 unit of yield
    public string Unit { get; set; } = string.Empty;
    public decimal? BakersPercentage { get; set; } // Optional, for bread recipes
    public string Category { get; set; } = string.Empty; // For shopping list grouping
    public int SortOrder { get; set; } = 0;
    public bool IsKeyIngredient { get; set; } = false; // Affects fermentation time calculations
    public string? Notes { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    // Navigation Properties
    public Product Product { get; set; } = null!;
    public Ingredient Ingredient { get; set; } = null!;
}
