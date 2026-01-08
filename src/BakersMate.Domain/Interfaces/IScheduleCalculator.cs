using BakersMate.Domain.DTOs;

namespace BakersMate.Domain.Interfaces;

public interface IScheduleCalculator
{
    Task<ScheduleCalculationResult> CalculateScheduleAsync(Guid productId, DateTime deliveryDate);
    Task<ScheduleCalculationResult> CalculateScheduleFromSnapshotAsync(string snapshotJson, DateTime deliveryDate);
    Task<bool> IsDeliveryDateFeasibleAsync(Guid productId, DateTime deliveryDate);
}
