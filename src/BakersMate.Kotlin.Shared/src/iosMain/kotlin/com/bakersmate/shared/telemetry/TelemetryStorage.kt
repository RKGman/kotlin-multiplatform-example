package com.bakersmate.shared.telemetry

import kotlinx.cinterop.ExperimentalForeignApi
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json
import platform.Foundation.NSUserDefaults

/**
 * iOS implementation of TelemetryStorage using NSUserDefaults
 *
 * Stores telemetry events as a JSON string in NSUserDefaults.
 * For sensitive telemetry data, consider using Keychain instead.
 */
@OptIn(ExperimentalForeignApi::class)
actual class TelemetryStorage {
    private val userDefaults = NSUserDefaults.standardUserDefaults

    private val json = Json {
        ignoreUnknownKeys = true
        encodeDefaults = true
    }

    actual fun saveEvents(events: List<TelemetryEvent>) {
        val eventsJson = json.encodeToString(events)
        userDefaults.setObject(eventsJson, KEY_EVENTS)
        userDefaults.synchronize()
    }

    actual fun loadEvents(): List<TelemetryEvent> {
        val eventsJson = userDefaults.stringForKey(KEY_EVENTS) ?: return emptyList()
        return try {
            json.decodeFromString<List<TelemetryEvent>>(eventsJson)
        } catch (e: Exception) {
            // If deserialization fails, return empty list and clear corrupted data
            println("[TelemetryStorage] Failed to load events: ${e.message}")
            clearEvents()
            emptyList()
        }
    }

    actual fun clearEvents() {
        userDefaults.removeObjectForKey(KEY_EVENTS)
        userDefaults.synchronize()
    }

    companion object {
        private const val KEY_EVENTS = "bakersmate_telemetry_events"
    }
}
