namespace BakersMate.Domain.DTOs;

public class ResetPasswordResponse
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public int ExpiresInHours { get; set; }
    public string Message { get; set; } = string.Empty;
}
