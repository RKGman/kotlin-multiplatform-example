namespace BakersMate.Domain.Entities;

public class ProductStep
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int StepOrder { get; set; }
    public string StepName { get; set; } = string.Empty;
    public int DurationHours { get; set; } = 0;
    public int DurationMinutes { get; set; } = 0;
    public bool IsActiveWork { get; set; } = true; // False for passive waiting (fermentation, cooling)
    public decimal? TemperatureMin { get; set; } // Optional, in Fahrenheit
    public decimal? TemperatureMax { get; set; }
    public string? EquipmentNeeded { get; set; }
    public int? EquipmentCapacity { get; set; } // How many units can process simultaneously (e.g., oven fits 2 loaves)
    public string? Instructions { get; set; }
    public Guid? DependsOnStepId { get; set; } // Optional dependency on another step
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    // Navigation Properties
    public Product Product { get; set; } = null!;
    public ProductStep? DependsOnStep { get; set; } // The step this depends on
}
