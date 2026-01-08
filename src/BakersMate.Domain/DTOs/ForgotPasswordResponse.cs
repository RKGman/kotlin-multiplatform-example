namespace BakersMate.Domain.DTOs;

public class ForgotPasswordResponse
{
    public string Message { get; set; } = string.Empty;

    // NOTE: In production, the reset token should ONLY be sent via email
    // This is included here for testing purposes without email infrastructure
    public string? ResetToken { get; set; }

    public DateTime? TokenExpiry { get; set; }
}
