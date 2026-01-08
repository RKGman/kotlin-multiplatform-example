namespace BakersMate.Domain.DTOs;

public class ScheduleCalculationResult
{
    public DateTime EstimatedStartDate { get; set; }
    public TimeSpan TotalDuration { get; set; }
    public TimeSpan ActiveDuration { get; set; }
    public TimeSpan PassiveDuration { get; set; }
    public int TotalSteps { get; set; }
    public bool IsFeasible { get; set; }
    public string? ProductName { get; set; }
}
