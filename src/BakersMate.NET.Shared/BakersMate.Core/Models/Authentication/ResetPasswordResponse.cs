using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Authentication;

/// <summary>
/// Response model for successful password reset
/// </summary>
public class ResetPasswordResponse
{
    /// <summary>
    /// Message confirming password was reset
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
