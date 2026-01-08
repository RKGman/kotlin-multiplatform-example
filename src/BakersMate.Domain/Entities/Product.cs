namespace BakersMate.Domain.Entities;

public class Product
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty; // Bread, Cake, Pastry, Cookie, Other
    public string? YieldDescription { get; set; } // e.g., "1 loaf", "12 cookies"
    public int DefaultBatchCapacity { get; set; } = 1; // How many can be made in parallel
    public bool IsSystemTemplate { get; set; } = false; // True for sourdough and other pre-configured templates
    public bool IsActive { get; set; } = true; // Can be toggled on/off, product remains visible with "Show Inactive"
    public bool IsDeleted { get; set; } = false; // Soft delete flag, product hidden from all queries
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
    public ICollection<ProductStep> Steps { get; set; } = new List<ProductStep>();
    public ICollection<ProductIngredient> Ingredients { get; set; } = new List<ProductIngredient>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
