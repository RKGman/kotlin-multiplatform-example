using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace BakersMate.Core.Models.Common;

/// <summary>
/// Generic wrapper for all API responses
/// </summary>
/// <typeparam name="T">The type of data being returned</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates if the request was successful
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// The response data (null if request failed)
    /// </summary>
    [JsonPropertyName("data")]
    public T? Data { get; set; }

    /// <summary>
    /// List of error messages (empty if successful)
    /// </summary>
    [JsonPropertyName("errors")]
    public List<string>? Errors { get; set; }

    /// <summary>
    /// HTTP status code
    /// </summary>
    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    /// <summary>
    /// Optional message from the server
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
