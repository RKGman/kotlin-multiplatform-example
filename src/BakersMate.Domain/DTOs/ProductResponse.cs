namespace BakersMate.Domain.DTOs;

public class ProductResponse
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? YieldDescription { get; set; }
    public int DefaultBatchCapacity { get; set; }
    public bool IsSystemTemplate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public int ActiveOrderCount { get; set; }
}
