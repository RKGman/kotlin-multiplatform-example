namespace BakersMate.Domain.DTOs;

public class UserCapacityRequest
{
    public List<string> WorkingDays { get; set; } = new();
    public string WorkingHoursStart { get; set; } = string.Empty; // Format: "HH:mm"
    public string WorkingHoursEnd { get; set; } = string.Empty; // Format: "HH:mm"
    public decimal MaxActiveWorkHoursPerDay { get; set; }
    public int NumberOfOvens { get; set; }
    public int OvenCapacity { get; set; }
    public int NumberOfMixingBowls { get; set; }
    public int NumberOfProofingBaskets { get; set; }
}
