using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Authentication;

/// <summary>
/// Response model for forgot password request
/// </summary>
public class ForgotPasswordResponse
{
    /// <summary>
    /// Message confirming the reset email was sent
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
