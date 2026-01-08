namespace BakersMate.Domain.DTOs;

public class TelemetryEvent
{
    public string EventId { get; set; } = string.Empty;
    public string EventType { get; set; } = string.Empty; // "page_view", "api_call", "error", "user_action"
    public string EventName { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public Dictionary<string, object> Properties { get; set; } = new();
    public string? UserId { get; set; }
    public string? SessionId { get; set; }
    public string Platform { get; set; } = string.Empty; // "android", "ios", "web"
}
