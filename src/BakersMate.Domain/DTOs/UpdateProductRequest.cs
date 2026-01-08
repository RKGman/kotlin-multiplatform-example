namespace BakersMate.Domain.DTOs;

public class UpdateProductRequest
{
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? YieldDescription { get; set; }
    public int DefaultBatchCapacity { get; set; } = 1;

    public List<CreateProductStepRequest> Steps { get; set; } = new List<CreateProductStepRequest>();
    public List<CreateProductIngredientRequest> Ingredients { get; set; } = new List<CreateProductIngredientRequest>();
}
