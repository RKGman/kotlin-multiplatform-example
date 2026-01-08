using BakersMate.Domain.DTOs;

namespace BakersMate.Domain.Interfaces;

public interface IAuthService
{
    Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);
    Task<ApiResponse<ForgotPasswordResponse>> ForgotPasswordAsync(ForgotPasswordRequest request);
    Task<ApiResponse<ResetPasswordResponse>> ResetPasswordAsync(ResetPasswordRequest request);
    Task<ApiResponse<LogoutResponse>> LogoutAsync(string token);
    Task<bool> EmailExistsAsync(string email);
    string GenerateJwtToken(Guid userId, string email, int expiryHours);
}
