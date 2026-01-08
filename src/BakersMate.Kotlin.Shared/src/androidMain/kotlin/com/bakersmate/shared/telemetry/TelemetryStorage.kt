package com.bakersmate.shared.telemetry

import android.content.Context
import android.content.SharedPreferences
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json

/**
 * Android implementation of TelemetryStorage using SharedPreferences
 *
 * Stores telemetry events as a JSON array in SharedPreferences.
 * For production applications, consider using EncryptedSharedPreferences
 * if telemetry data contains sensitive information.
 *
 * @param context Android application context
 */
actual class TelemetryStorage(context: Context) {
    private val sharedPreferences: SharedPreferences = context.getSharedPreferences(
        PREFS_NAME,
        Context.MODE_PRIVATE
    )

    private val json = Json {
        ignoreUnknownKeys = true
        encodeDefaults = true
    }

    actual fun saveEvents(events: List<TelemetryEvent>) {
        val eventsJson = json.encodeToString(events)
        sharedPreferences.edit().putString(KEY_EVENTS, eventsJson).apply()
    }

    actual fun loadEvents(): List<TelemetryEvent> {
        val eventsJson = sharedPreferences.getString(KEY_EVENTS, null) ?: return emptyList()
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
        sharedPreferences.edit().remove(KEY_EVENTS).apply()
    }

    companion object {
        private const val PREFS_NAME = "bakersmate_telemetry"
        private const val KEY_EVENTS = "telemetry_events"
    }
}
