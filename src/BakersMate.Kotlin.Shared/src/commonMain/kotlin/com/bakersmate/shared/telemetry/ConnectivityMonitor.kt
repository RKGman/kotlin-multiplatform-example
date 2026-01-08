package com.bakersmate.shared.telemetry

import kotlinx.coroutines.flow.Flow

/**
 * Platform-specific connectivity monitoring
 *
 * Provides real-time network connectivity status and observable connectivity changes.
 * Used by TelemetryService to automatically flush events when connectivity is restored.
 *
 * **Platform Implementations**:
 * - **Android**: ConnectivityManager with NetworkCallback
 * - **iOS**: Network framework's NWPathMonitor
 * - **JavaScript**: navigator.onLine with online/offline event listeners
 *
 * All implementations emit connectivity status changes through a Flow.
 */
expect class ConnectivityMonitor {
    /**
     * Check if device is currently online
     *
     * @return true if device has internet connectivity, false otherwise
     */
    fun isOnline(): Boolean

    /**
     * Observe connectivity changes as a Flow
     *
     * Emits true when device comes online, false when it goes offline.
     * The Flow emits the initial connectivity state immediately upon collection.
     *
     * **Important**: The Flow is hot and will continue emitting until cancelled.
     * Make sure to collect in an appropriate CoroutineScope.
     *
     * @return Flow that emits connectivity status (true = online, false = offline)
     */
    fun observeConnectivity(): Flow<Boolean>
}
