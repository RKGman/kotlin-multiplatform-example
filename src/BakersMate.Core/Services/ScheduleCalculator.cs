using System.Text.Json;
using BakersMate.Data;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BakersMate.Core.Services;

public class ScheduleCalculator : IScheduleCalculator
{
    private readonly BakersMateDbContext _context;
    private readonly ILogger<ScheduleCalculator> _logger;

    public ScheduleCalculator(BakersMateDbContext context, ILogger<ScheduleCalculator> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ScheduleCalculationResult> CalculateScheduleAsync(Guid productId, DateTime deliveryDate)
    {
        // Load product with steps from database
        var product = await _context.Products
            .Include(p => p.Steps)
            .FirstOrDefaultAsync(p => p.Id == productId && !p.IsDeleted);

        if (product == null)
        {
            _logger.LogWarning("Product {ProductId} not found", productId);
            return new ScheduleCalculationResult
            {
                EstimatedStartDate = deliveryDate,
                TotalDuration = TimeSpan.Zero,
                ActiveDuration = TimeSpan.Zero,
                PassiveDuration = TimeSpan.Zero,
                TotalSteps = 0,
                IsFeasible = false,
                ProductName = null
            };
        }

        var steps = product.Steps
            .OrderBy(s => s.StepOrder)
            .Select(s => new ProductStepResponse
            {
                StepId = s.Id,
                StepOrder = s.StepOrder,
                StepName = s.StepName,
                DurationHours = s.DurationHours,
                DurationMinutes = s.DurationMinutes,
                IsActiveWork = s.IsActiveWork,
                TemperatureMin = s.TemperatureMin,
                TemperatureMax = s.TemperatureMax,
                EquipmentNeeded = s.EquipmentNeeded,
                EquipmentCapacity = s.EquipmentCapacity,
                Instructions = s.Instructions
            })
            .ToList();

        return CalculateScheduleFromSteps(steps, deliveryDate, product.ProductName);
    }

    public Task<ScheduleCalculationResult> CalculateScheduleFromSnapshotAsync(string snapshotJson, DateTime deliveryDate)
    {
        if (string.IsNullOrWhiteSpace(snapshotJson))
        {
            _logger.LogWarning("Empty snapshot JSON provided");
            return Task.FromResult(new ScheduleCalculationResult
            {
                EstimatedStartDate = deliveryDate,
                TotalDuration = TimeSpan.Zero,
                ActiveDuration = TimeSpan.Zero,
                PassiveDuration = TimeSpan.Zero,
                TotalSteps = 0,
                IsFeasible = false,
                ProductName = null
            });
        }

        try
        {
            var snapshot = JsonSerializer.Deserialize<ProductTemplateSnapshot>(
                snapshotJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (snapshot == null)
            {
                _logger.LogWarning("Failed to deserialize snapshot");
                return Task.FromResult(new ScheduleCalculationResult
                {
                    EstimatedStartDate = deliveryDate,
                    TotalDuration = TimeSpan.Zero,
                    ActiveDuration = TimeSpan.Zero,
                    PassiveDuration = TimeSpan.Zero,
                    TotalSteps = 0,
                    IsFeasible = false,
                    ProductName = null
                });
            }

            _logger.LogDebug("Using product snapshot for {ProductName} ({ProductId})", snapshot.ProductName, snapshot.ProductId);
            return Task.FromResult(CalculateScheduleFromSteps(snapshot.Steps, deliveryDate, snapshot.ProductName));
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to deserialize product snapshot");
            return Task.FromResult(new ScheduleCalculationResult
            {
                EstimatedStartDate = deliveryDate,
                TotalDuration = TimeSpan.Zero,
                ActiveDuration = TimeSpan.Zero,
                PassiveDuration = TimeSpan.Zero,
                TotalSteps = 0,
                IsFeasible = false,
                ProductName = null
            });
        }
    }

    public async Task<bool> IsDeliveryDateFeasibleAsync(Guid productId, DateTime deliveryDate)
    {
        var result = await CalculateScheduleAsync(productId, deliveryDate);

        // Feasible if the estimated start date is in the future (or at least not in the past)
        var isFeasible = result.EstimatedStartDate >= DateTime.UtcNow;

        _logger.LogDebug(
            "Feasibility check for product {ProductId}: delivery {DeliveryDate}, start {StartDate}, feasible: {IsFeasible}",
            productId,
            deliveryDate,
            result.EstimatedStartDate,
            isFeasible
        );

        return isFeasible;
    }

    private ScheduleCalculationResult CalculateScheduleFromSteps(
        List<ProductStepResponse> steps,
        DateTime deliveryDate,
        string? productName)
    {
        if (steps == null || steps.Count == 0)
        {
            _logger.LogWarning("No steps provided for schedule calculation");
            return new ScheduleCalculationResult
            {
                EstimatedStartDate = deliveryDate,
                TotalDuration = TimeSpan.Zero,
                ActiveDuration = TimeSpan.Zero,
                PassiveDuration = TimeSpan.Zero,
                TotalSteps = 0,
                IsFeasible = false,
                ProductName = productName
            };
        }

        // Calculate durations
        var (totalDuration, activeDuration, passiveDuration) = CalculateDurations(steps);

        // Calculate start date by working backward from delivery date
        var estimatedStartDate = deliveryDate.Subtract(totalDuration);

        // Check if feasible (start date must be in the future)
        var isFeasible = estimatedStartDate >= DateTime.UtcNow;

        _logger.LogInformation(
            "Schedule calculated for {ProductName}: {StepCount} steps, total {TotalHours:F2}h (active {ActiveHours:F2}h, passive {PassiveHours:F2}h), start {StartDate}",
            productName ?? "Unknown Product",
            steps.Count,
            totalDuration.TotalHours,
            activeDuration.TotalHours,
            passiveDuration.TotalHours,
            estimatedStartDate
        );

        return new ScheduleCalculationResult
        {
            EstimatedStartDate = estimatedStartDate,
            TotalDuration = totalDuration,
            ActiveDuration = activeDuration,
            PassiveDuration = passiveDuration,
            TotalSteps = steps.Count,
            IsFeasible = isFeasible,
            ProductName = productName
        };
    }

    private (TimeSpan total, TimeSpan active, TimeSpan passive) CalculateDurations(List<ProductStepResponse> steps)
    {
        var totalMinutes = 0;
        var activeMinutes = 0;

        foreach (var step in steps)
        {
            var stepMinutes = (step.DurationHours * 60) + step.DurationMinutes;
            totalMinutes += stepMinutes;

            if (step.IsActiveWork)
            {
                activeMinutes += stepMinutes;
            }
        }

        var total = TimeSpan.FromMinutes(totalMinutes);
        var active = TimeSpan.FromMinutes(activeMinutes);
        var passive = total - active;

        return (total, active, passive);
    }
}
