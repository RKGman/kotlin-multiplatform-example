namespace BakersMate.Domain.DTOs;

public class TelemetryBatch
{
    public List<TelemetryEvent> Events { get; set; } = new();
    public string DeviceId { get; set; } = string.Empty;
    public string AppVersion { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty; // "android", "ios", "web"
}
