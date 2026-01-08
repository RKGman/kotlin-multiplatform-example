using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Authentication;

/// <summary>
/// Request model for forgot password (request reset token)
/// </summary>
public class ForgotPasswordRequest
{
    /// <summary>
    /// User's email address
    /// </summary>
    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;
}
