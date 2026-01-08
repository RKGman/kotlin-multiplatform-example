namespace BakersMate.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    // Customer Information
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;

    // Order Details
    public string ProductType { get; set; } = string.Empty; // Legacy field - will be deprecated
    public Guid? ProductId { get; set; } // New field - references Product template
    public string? ProductSnapshotJson { get; set; } // Snapshot of product template at order creation
    public int Quantity { get; set; }
    public DateTime RequestedDeliveryDate { get; set; }
    public DateTime EstimatedStartDate { get; set; }

    // Order Status
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public string Notes { get; set; } = string.Empty;

    // Timestamps
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public DateTime? CompletedDate { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public Product? Product { get; set; } // Nullable during transition period
}

public enum OrderStatus
{
    Pending = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}
