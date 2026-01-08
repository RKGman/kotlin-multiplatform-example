package com.bakersmate.shared.dto.telemetry

import kotlinx.serialization.Serializable
import kotlin.js.JsExport

/**
 * Telemetry event DTO matching backend contract
 *
 * Represents a single telemetry event to be sent to the backend.
 * This model matches the expected format of the Azure Functions telemetry endpoint.
 *
 * @param eventId Unique identifier for this event (UUID)
 * @param eventType Type of event: "page_view", "api_call", "error", "user_action"
 * @param eventName Name/description of the event
 * @param timestamp ISO 8601 formatted timestamp (e.g., "2024-01-15T10:30:00Z")
 * @param properties Additional event-specific properties as key-value pairs
 * @param userId User ID if authenticated, null for anonymous events
 * @param sessionId Session identifier for grouping related events
 * @param platform Platform origin: "android", "ios", "web"
 */
@Serializable
@JsExport
data class TelemetryEvent(
    val eventId: String,
    val eventType: String,
    val eventName: String,
    val timestamp: String,
    val properties: Map<String, String> = emptyMap(),
    val userId: String? = null,
    val sessionId: String? = null,
    val platform: String
)
