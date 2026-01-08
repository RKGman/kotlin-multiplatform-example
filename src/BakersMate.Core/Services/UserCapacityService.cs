using BakersMate.Data;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Entities;
using BakersMate.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BakersMate.Core.Services;

public class UserCapacityService : IUserCapacityService
{
    private readonly BakersMateDbContext _context;
    private readonly ILogger<UserCapacityService> _logger;

    public UserCapacityService(BakersMateDbContext context, ILogger<UserCapacityService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<UserCapacityResponse>> GetUserCapacityAsync(Guid userId)
    {
        try
        {
            var capacity = await _context.UserCapacities
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (capacity == null)
            {
                return new ApiResponse<UserCapacityResponse>
                {
                    Success = true,
                    Data = null,
                    Message = "No capacity configuration found for user"
                };
            }

            var response = new UserCapacityResponse
            {
                Id = capacity.Id,
                UserId = capacity.UserId,
                WorkingDays = capacity.WorkingDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                WorkingHoursStart = capacity.WorkingHoursStart.ToString(@"hh\:mm"),
                WorkingHoursEnd = capacity.WorkingHoursEnd.ToString(@"hh\:mm"),
                MaxActiveWorkHoursPerDay = capacity.MaxActiveWorkHoursPerDay,
                NumberOfOvens = capacity.NumberOfOvens,
                OvenCapacity = capacity.OvenCapacity,
                NumberOfMixingBowls = capacity.NumberOfMixingBowls,
                NumberOfProofingBaskets = capacity.NumberOfProofingBaskets,
                CreatedDate = capacity.CreatedDate,
                UpdatedDate = capacity.UpdatedDate
            };

            return new ApiResponse<UserCapacityResponse>
            {
                Success = true,
                Data = response,
                Message = "User capacity retrieved successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user capacity for user {UserId}", userId);
            return new ApiResponse<UserCapacityResponse>
            {
                Success = false,
                Data = null,
                Message = "An error occurred while retrieving user capacity"
            };
        }
    }

    public async Task<ApiResponse<UserCapacityResponse>> SaveUserCapacityAsync(Guid userId, UserCapacityRequest request)
    {
        try
        {
            // Validate and parse time strings
            if (!TimeSpan.TryParse(request.WorkingHoursStart, out var startTime))
            {
                return new ApiResponse<UserCapacityResponse>
                {
                    Success = false,
                    Data = null,
                    Message = "Invalid working hours start time format"
                };
            }

            if (!TimeSpan.TryParse(request.WorkingHoursEnd, out var endTime))
            {
                return new ApiResponse<UserCapacityResponse>
                {
                    Success = false,
                    Data = null,
                    Message = "Invalid working hours end time format"
                };
            }

            // Convert working days list to CSV
            var workingDaysCsv = string.Join(",", request.WorkingDays);

            // Check if capacity already exists (UPSERT pattern)
            var existingCapacity = await _context.UserCapacities
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (existingCapacity != null)
            {
                // Update existing capacity
                existingCapacity.WorkingDays = workingDaysCsv;
                existingCapacity.WorkingHoursStart = startTime;
                existingCapacity.WorkingHoursEnd = endTime;
                existingCapacity.MaxActiveWorkHoursPerDay = request.MaxActiveWorkHoursPerDay;
                existingCapacity.NumberOfOvens = request.NumberOfOvens;
                existingCapacity.OvenCapacity = request.OvenCapacity;
                existingCapacity.NumberOfMixingBowls = request.NumberOfMixingBowls;
                existingCapacity.NumberOfProofingBaskets = request.NumberOfProofingBaskets;
                existingCapacity.UpdatedDate = DateTime.UtcNow;
            }
            else
            {
                // Create new capacity
                var newCapacity = new UserCapacity
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    WorkingDays = workingDaysCsv,
                    WorkingHoursStart = startTime,
                    WorkingHoursEnd = endTime,
                    MaxActiveWorkHoursPerDay = request.MaxActiveWorkHoursPerDay,
                    NumberOfOvens = request.NumberOfOvens,
                    OvenCapacity = request.OvenCapacity,
                    NumberOfMixingBowls = request.NumberOfMixingBowls,
                    NumberOfProofingBaskets = request.NumberOfProofingBaskets,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                _context.UserCapacities.Add(newCapacity);
                existingCapacity = newCapacity;
            }

            await _context.SaveChangesAsync();

            var response = new UserCapacityResponse
            {
                Id = existingCapacity.Id,
                UserId = existingCapacity.UserId,
                WorkingDays = existingCapacity.WorkingDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
                WorkingHoursStart = existingCapacity.WorkingHoursStart.ToString(@"hh\:mm"),
                WorkingHoursEnd = existingCapacity.WorkingHoursEnd.ToString(@"hh\:mm"),
                MaxActiveWorkHoursPerDay = existingCapacity.MaxActiveWorkHoursPerDay,
                NumberOfOvens = existingCapacity.NumberOfOvens,
                OvenCapacity = existingCapacity.OvenCapacity,
                NumberOfMixingBowls = existingCapacity.NumberOfMixingBowls,
                NumberOfProofingBaskets = existingCapacity.NumberOfProofingBaskets,
                CreatedDate = existingCapacity.CreatedDate,
                UpdatedDate = existingCapacity.UpdatedDate
            };

            return new ApiResponse<UserCapacityResponse>
            {
                Success = true,
                Data = response,
                Message = "User capacity saved successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving user capacity for user {UserId}", userId);
            return new ApiResponse<UserCapacityResponse>
            {
                Success = false,
                Data = null,
                Message = "An error occurred while saving user capacity"
            };
        }
    }
}
