namespace BakersMate.Domain.Entities;

public class UserCapacity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }

    // Working Days (stored as comma-separated values: "Mon,Tue,Wed,Thu,Fri")
    public string WorkingDays { get; set; } = string.Empty;

    // Working Hours
    public TimeSpan WorkingHoursStart { get; set; }
    public TimeSpan WorkingHoursEnd { get; set; }

    // Maximum Active Work Hours Per Day
    public decimal MaxActiveWorkHoursPerDay { get; set; }

    // Equipment
    public int NumberOfOvens { get; set; }
    public int OvenCapacity { get; set; } // loaves per oven
    public int NumberOfMixingBowls { get; set; }
    public int NumberOfProofingBaskets { get; set; }

    // Timestamps
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    // Navigation Properties
    public User User { get; set; } = null!;
}
