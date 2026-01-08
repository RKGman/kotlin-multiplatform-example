using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Authentication;

/// <summary>
/// Response model for logout
/// </summary>
public class LogoutResponse
{
    /// <summary>
    /// Message confirming logout
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}
