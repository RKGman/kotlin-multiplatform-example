namespace BakersMate.Domain.DTOs;

public class ProductIngredientResponse
{
    public Guid IngredientId { get; set; }
    public string IngredientName { get; set; } = string.Empty;
    public string? CustomIngredientName { get; set; }
    public decimal QuantityPerYield { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal? BakersPercentage { get; set; }
    public string Category { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsKeyIngredient { get; set; }
    public string? Notes { get; set; }
}
