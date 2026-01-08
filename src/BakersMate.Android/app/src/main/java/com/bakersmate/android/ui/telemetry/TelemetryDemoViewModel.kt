package com.bakersmate.android.ui.telemetry

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.telemetry.ConnectivityMonitor
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

/**
 * Event log entry for display in the UI
 */
data class EventLogEntry(
    val timestamp: Long,
    val eventType: String,
    val eventName: String,
    val properties: Map<String, String>
)

/**
 * UI state for the Telemetry Demo screen
 */
data class TelemetryDemoUiState(
    val queueSize: Int = 0,
    val isOnline: Boolean = false,
    val isFlushInProgress: Boolean = false,
    val lastFlushStatus: String? = null,
    val eventLog: List<EventLogEntry> = emptyList(),
    val error: String? = null
)

/**
 * ViewModel for Telemetry Demo screen
 *
 * Demonstrates telemetry tracking with:
 * - Real-time queue size monitoring
 * - Real-time connectivity status
 * - Manual event tracking
 * - Manual flush capability
 * - Event log for debugging
 */
class TelemetryDemoViewModel(
    private val sdk: BakersMateSDK,
    private val connectivityMonitor: ConnectivityMonitor
) : ViewModel() {

    private val _uiState = MutableStateFlow(TelemetryDemoUiState())
    val uiState: StateFlow<TelemetryDemoUiState> = _uiState.asStateFlow()

    private val eventLog = mutableListOf<EventLogEntry>()
    private var eventCounter = 0

    init {
        // Start observing connectivity
        observeConnectivity()

        // Initial queue size check
        refreshQueueSize()
    }

    /**
     * Track a test event and add it to the log
     */
    fun trackTestEvent() {
        eventCounter++
        val eventName = "test_event_$eventCounter"
        val properties = mapOf(
            "counter" to eventCounter.toString(),
            "timestamp" to System.currentTimeMillis().toString()
        )

        // Add to local log
        val logEntry = EventLogEntry(
            timestamp = System.currentTimeMillis(),
            eventType = "user_action",
            eventName = eventName,
            properties = properties
        )
        eventLog.add(0, logEntry) // Add to beginning
        if (eventLog.size > 50) {
            eventLog.removeAt(eventLog.size - 1) // Keep max 50 events
        }

        // Track in telemetry service
        sdk.telemetry.trackEvent(
            eventType = "user_action",
            eventName = eventName,
            properties = properties
        )

        // Update UI
        updateUiState()

        // Refresh queue size after a short delay (to allow async operation to complete)
        viewModelScope.launch {
            kotlinx.coroutines.delay(100)
            refreshQueueSize()
        }
    }

    /**
     * Manually flush all pending telemetry events
     */
    fun manualFlush() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(
                isFlushInProgress = true,
                lastFlushStatus = null,
                error = null
            )

            try {
                val success = sdk.telemetry.flush()

                _uiState.value = _uiState.value.copy(
                    isFlushInProgress = false,
                    lastFlushStatus = if (success) {
                        "Flush successful"
                    } else {
                        "Flush failed or already in progress"
                    }
                )

                // Refresh queue size after flush
                refreshQueueSize()
            } catch (e: Exception) {
                _uiState.value = _uiState.value.copy(
                    isFlushInProgress = false,
                    error = e.message ?: "Unknown error during flush"
                )
            }
        }
    }

    /**
     * Clear all pending events
     */
    fun clearEvents() {
        viewModelScope.launch {
            try {
                sdk.telemetry.clearEvents()
                eventLog.clear()
                eventCounter = 0

                _uiState.value = _uiState.value.copy(
                    lastFlushStatus = "Events cleared",
                    error = null
                )

                refreshQueueSize()
            } catch (e: Exception) {
                _uiState.value = _uiState.value.copy(
                    error = e.message ?: "Unknown error during clear"
                )
            }
        }
    }

    /**
     * Refresh the current queue size
     */
    fun refreshQueueSize() {
        viewModelScope.launch {
            try {
                val queueSize = sdk.telemetry.getQueueSize()
                _uiState.value = _uiState.value.copy(
                    queueSize = queueSize,
                    error = null
                )
            } catch (e: Exception) {
                _uiState.value = _uiState.value.copy(
                    error = e.message ?: "Unknown error getting queue size"
                )
            }
        }
    }

    /**
     * Observe connectivity changes in real-time
     */
    private fun observeConnectivity() {
        viewModelScope.launch {
            connectivityMonitor.observeConnectivity().collect { isOnline ->
                _uiState.value = _uiState.value.copy(isOnline = isOnline)
            }
        }
    }

    /**
     * Update UI state with current event log
     */
    private fun updateUiState() {
        _uiState.value = _uiState.value.copy(
            eventLog = eventLog.toList()
        )
    }
}
