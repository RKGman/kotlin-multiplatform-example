namespace BakersMate.Domain.DTOs;

public class ProductStepResponse
{
    public Guid StepId { get; set; }
    public int StepOrder { get; set; }
    public string StepName { get; set; } = string.Empty;
    public int DurationHours { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActiveWork { get; set; }
    public decimal? TemperatureMin { get; set; }
    public decimal? TemperatureMax { get; set; }
    public string? EquipmentNeeded { get; set; }
    public int? EquipmentCapacity { get; set; }
    public string? Instructions { get; set; }
}
