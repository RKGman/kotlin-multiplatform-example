namespace BakersMate.Domain.DTOs;

public class CreateOrderRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string? ProductType { get; set; } // Legacy field - optional when ProductId is provided
    public Guid ProductId { get; set; } // Product template ID
    public int Quantity { get; set; }
    public DateTime RequestedDeliveryDate { get; set; }
    public string Notes { get; set; } = string.Empty;
}
