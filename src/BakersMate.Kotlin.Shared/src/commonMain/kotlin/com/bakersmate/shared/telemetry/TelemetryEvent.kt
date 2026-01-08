package com.bakersmate.shared.telemetry

import kotlinx.serialization.Serializable
import com.bakersmate.shared.dto.telemetry.TelemetryEvent as TelemetryEventDto

/**
 * Internal telemetry event model for queuing and storage
 *
 * This is a simplified internal model used for queueing events before they are sent.
 * It gets converted to TelemetryEventDto (DTO) when flushing to the API.
 *
 * The separation allows us to defer expensive operations like UUID generation and
 * timestamp formatting until the events are actually being sent.
 *
 * @param eventType Type of event: "page_view", "api_call", "error", "user_action"
 * @param eventName Name/description of the event
 * @param properties Additional event-specific properties as key-value pairs
 * @param timestampMillis Timestamp in milliseconds since Unix epoch (auto-captured on creation)
 */
@Serializable
data class TelemetryEvent(
    val eventType: String,
    val eventName: String,
    val properties: Map<String, String> = emptyMap(),
    val timestampMillis: Long = getCurrentTimeMillis()
) {
    /**
     * Convert internal event to DTO format for API transmission
     *
     * Enriches the event with additional metadata:
     * - Unique event ID (UUID)
     * - User ID from authentication state
     * - Session ID for grouping related events
     * - Platform identifier
     * - ISO 8601 formatted timestamp
     *
     * @param eventId Unique identifier for this event (UUID)
     * @param userId User ID if authenticated, null for anonymous events
     * @param sessionId Session identifier for grouping related events
     * @param platform Platform origin: "android", "ios", "web"
     * @return TelemetryEventDto ready to be sent to the API
     */
    fun toDto(
        eventId: String,
        userId: String?,
        sessionId: String?,
        platform: String
    ): TelemetryEventDto {
        return TelemetryEventDto(
            eventId = eventId,
            eventType = eventType,
            eventName = eventName,
            timestamp = formatIso8601(timestampMillis),
            properties = properties,
            userId = userId,
            sessionId = sessionId,
            platform = platform
        )
    }
}
