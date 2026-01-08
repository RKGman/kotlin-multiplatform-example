namespace BakersMate.Domain.DTOs;

public class OrderResponse
{
    public Guid OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string ProductType { get; set; } = string.Empty;
    public Guid? ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime RequestedDeliveryDate { get; set; }
    public DateTime EstimatedStartDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public string Message { get; set; } = string.Empty;
}
