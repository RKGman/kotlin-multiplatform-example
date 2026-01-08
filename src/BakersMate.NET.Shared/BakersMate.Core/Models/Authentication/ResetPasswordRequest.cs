using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Authentication;

/// <summary>
/// Request model for resetting password with token
/// </summary>
public class ResetPasswordRequest
{
    /// <summary>
    /// Password reset token from email
    /// </summary>
    [JsonPropertyName("token")]
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// New password
    /// </summary>
    [JsonPropertyName("newPassword")]
    public string NewPassword { get; set; } = string.Empty;

    /// <summary>
    /// Confirmation of new password
    /// </summary>
    [JsonPropertyName("confirmPassword")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
