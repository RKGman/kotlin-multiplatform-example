package com.bakersmate.shared.dto.telemetry

import kotlinx.serialization.Serializable
import kotlin.js.JsExport

/**
 * Response from the telemetry API endpoint
 *
 * Returned by the Azure Functions telemetry endpoint after receiving a batch.
 * This response is wrapped in the standard ApiResponse<T> envelope.
 *
 * @param success Whether the telemetry batch was received successfully
 * @param receivedCount Number of events received and processed
 * @param message Descriptive message about the operation result
 */
@Serializable
@JsExport
data class TelemetryResponse(
    val success: Boolean,
    val receivedCount: Int,
    val message: String
)
