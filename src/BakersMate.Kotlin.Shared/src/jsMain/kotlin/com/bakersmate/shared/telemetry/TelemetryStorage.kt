package com.bakersmate.shared.telemetry

import kotlinx.browser.localStorage
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json
import kotlin.js.JsExport

/**
 * JavaScript implementation of TelemetryStorage using browser localStorage
 *
 * Stores telemetry events as a JSON string in browser localStorage.
 * Note: localStorage is not encrypted and has size limits (~5MB in most browsers).
 */
@JsExport
actual class TelemetryStorage {
    private val json = Json {
        ignoreUnknownKeys = true
        encodeDefaults = true
    }

    actual fun saveEvents(events: List<TelemetryEvent>) {
        val eventsJson = json.encodeToString(events)
        localStorage.setItem(KEY_EVENTS, eventsJson)
    }

    actual fun loadEvents(): List<TelemetryEvent> {
        val eventsJson = localStorage.getItem(KEY_EVENTS) ?: return emptyList()
        return try {
            json.decodeFromString<List<TelemetryEvent>>(eventsJson)
        } catch (e: Exception) {
            // If deserialization fails, return empty list and clear corrupted data
            console.log("[TelemetryStorage] Failed to load events: ${e.message}")
            clearEvents()
            emptyList()
        }
    }

    actual fun clearEvents() {
        localStorage.removeItem(KEY_EVENTS)
    }

    companion object {
        private const val KEY_EVENTS = "bakersmate_telemetry_events"
    }
}
