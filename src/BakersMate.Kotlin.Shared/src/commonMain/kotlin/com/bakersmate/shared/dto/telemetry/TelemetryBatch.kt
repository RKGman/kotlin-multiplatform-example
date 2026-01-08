package com.bakersmate.shared.dto.telemetry

import kotlinx.serialization.Serializable
import kotlin.js.JsExport

/**
 * Batch of telemetry events sent to the backend in a single request
 *
 * Groups multiple events together with device metadata for efficient transmission.
 * This matches the expected format of the Azure Functions telemetry endpoint.
 *
 * @param events List of telemetry events in this batch
 * @param deviceId Unique device identifier (UUID, persisted across app sessions)
 * @param appVersion Application version string (e.g., "1.0.0")
 * @param platform Platform origin: "android", "ios", "web"
 */
@Serializable
@JsExport
data class TelemetryBatch(
    val events: List<TelemetryEvent>,
    val deviceId: String,
    val appVersion: String,
    val platform: String
)
