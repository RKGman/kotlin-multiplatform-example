using BakersMate.Domain.DTOs;

namespace BakersMate.Domain.Interfaces;

public interface IUserCapacityService
{
    Task<ApiResponse<UserCapacityResponse>> GetUserCapacityAsync(Guid userId);
    Task<ApiResponse<UserCapacityResponse>> SaveUserCapacityAsync(Guid userId, UserCapacityRequest request);
}
