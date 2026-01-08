namespace BakersMate.Domain.DTOs;

public class UserCapacityResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public List<string> WorkingDays { get; set; } = new();
    public string WorkingHoursStart { get; set; } = string.Empty;
    public string WorkingHoursEnd { get; set; } = string.Empty;
    public decimal MaxActiveWorkHoursPerDay { get; set; }
    public int NumberOfOvens { get; set; }
    public int OvenCapacity { get; set; }
    public int NumberOfMixingBowls { get; set; }
    public int NumberOfProofingBaskets { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
}
