namespace BakersMate.Domain.DTOs;

public class ProductTemplateSnapshot
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? YieldDescription { get; set; }
    public int DefaultBatchCapacity { get; set; }
    public DateTime SnapshotDate { get; set; }
    public List<ProductStepResponse> Steps { get; set; } = new();
}
