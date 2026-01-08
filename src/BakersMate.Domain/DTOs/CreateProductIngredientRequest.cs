namespace BakersMate.Domain.DTOs;

public class CreateProductIngredientRequest
{
    public string IngredientId { get; set; } = string.Empty; // Changed from Guid to string to support flexible IDs from client
    public string? CustomIngredientName { get; set; } // Required if IngredientId is "Other"
    public decimal QuantityPerYield { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal? BakersPercentage { get; set; }
    public string Category { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsKeyIngredient { get; set; } = false;
    public string? Notes { get; set; }
}
