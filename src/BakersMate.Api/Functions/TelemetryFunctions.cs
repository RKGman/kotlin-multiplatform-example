using System.Net;
using System.Text.Json;
using BakersMate.Domain.DTOs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace BakersMate.Api.Functions;

public class TelemetryFunctions
{
    private readonly ILogger<TelemetryFunctions> _logger;

    public TelemetryFunctions(ILogger<TelemetryFunctions> logger)
    {
        _logger = logger;
    }

    [Function("ReceiveTelemetry")]
    public async Task<HttpResponseData> ReceiveTelemetry(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "telemetry")] HttpRequestData req)
    {
        _logger.LogInformation("Processing telemetry batch request");

        try
        {
            // Parse request body
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var batch = JsonSerializer.Deserialize<TelemetryBatch>(requestBody, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (batch == null || batch.Events == null || !batch.Events.Any())
            {
                _logger.LogWarning("Received empty or invalid telemetry batch");
                var badResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResponse.WriteAsJsonAsync(new
                {
                    success = false,
                    message = "Empty or invalid telemetry batch",
                    data = (object?)null,
                    errors = new[] { "Empty or invalid telemetry batch" }
                });
                return badResponse;
            }

            // Log to console
            _logger.LogInformation($"[TELEMETRY] Received {batch.Events.Count} events from {batch.Platform} (Device: {batch.DeviceId})");

            // Log to local file
            var logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "logs", "telemetry.log");
            Directory.CreateDirectory(Path.GetDirectoryName(logFilePath)!);

            using (var writer = new StreamWriter(logFilePath, append: true))
            {
                await writer.WriteLineAsync($"\n=== Telemetry Batch Received at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC ===");
                await writer.WriteLineAsync($"Platform: {batch.Platform}");
                await writer.WriteLineAsync($"Device ID: {batch.DeviceId}");
                await writer.WriteLineAsync($"App Version: {batch.AppVersion}");
                await writer.WriteLineAsync($"Event Count: {batch.Events.Count}");

                foreach (var evt in batch.Events)
                {
                    var eventJson = JsonSerializer.Serialize(evt, new JsonSerializerOptions { WriteIndented = true });
                    await writer.WriteLineAsync($"\n{eventJson}");

                    // Also log summary to console
                    _logger.LogInformation(
                        $"  - [{evt.EventType}] {evt.EventName} at {evt.Timestamp} (User: {evt.UserId ?? "anonymous"})"
                    );
                }
            }

            // Create success response wrapped in standard ApiResponse format
            var telemetryResponse = new
            {
                success = true,
                receivedCount = batch.Events.Count,
                message = "Telemetry logged successfully"
            };

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new
            {
                success = true,
                message = "Telemetry batch received",
                data = telemetryResponse,
                errors = (string[]?)null
            });

            return response;
        }
        catch (JsonException ex)
        {
            _logger.LogError($"Invalid JSON in telemetry request: {ex.Message}");
            var errorResponse = req.CreateResponse(HttpStatusCode.BadRequest);
            await errorResponse.WriteAsJsonAsync(new
            {
                success = false,
                message = "Invalid JSON format",
                data = (object?)null,
                errors = new[] { ex.Message }
            });
            return errorResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error processing telemetry: {ex.Message}");
            var errorResponse = req.CreateResponse(HttpStatusCode.InternalServerError);
            await errorResponse.WriteAsJsonAsync(new
            {
                success = false,
                message = "Error processing telemetry",
                data = (object?)null,
                errors = new[] { ex.Message }
            });
            return errorResponse;
        }
    }
}
