package com.bakersmate.shared.telemetry

/**
 * Platform-specific storage for telemetry events
 *
 * Provides persistent storage for queued telemetry events that haven't been sent yet.
 * This allows events to survive app restarts and be sent when connectivity is restored.
 *
 * **Platform Implementations**:
 * - **Android**: SharedPreferences (stored as JSON array)
 * - **iOS**: NSUserDefaults (stored as JSON string)
 * - **JavaScript**: localStorage (stored as JSON string)
 *
 * All implementations use kotlinx-serialization for JSON encoding/decoding.
 */
expect class TelemetryStorage {
    /**
     * Save events to persistent storage
     *
     * Overwrites any previously stored events with the new list.
     * Events are serialized to JSON format.
     *
     * @param events List of telemetry events to persist
     */
    fun saveEvents(events: List<TelemetryEvent>)

    /**
     * Load events from persistent storage
     *
     * Deserializes the stored JSON back into a list of events.
     * Returns an empty list if no events are stored or if deserialization fails.
     *
     * @return List of previously stored telemetry events, or empty list if none found
     */
    fun loadEvents(): List<TelemetryEvent>

    /**
     * Clear all stored events
     *
     * Removes all telemetry events from persistent storage.
     * Useful after successfully flushing events to the server.
     */
    fun clearEvents()
}
