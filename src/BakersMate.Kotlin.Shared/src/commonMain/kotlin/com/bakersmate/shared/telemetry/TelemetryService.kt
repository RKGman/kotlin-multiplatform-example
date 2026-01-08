package com.bakersmate.shared.telemetry

import com.bakersmate.shared.dto.telemetry.TelemetryBatch
import com.bakersmate.shared.dto.telemetry.TelemetryResponse
import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.services.AuthService
import kotlinx.coroutines.*
import kotlinx.coroutines.flow.collect
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock

/**
 * Telemetry service for collecting and sending usage analytics
 *
 * This service provides offline-first telemetry tracking with automatic queueing,
 * persistence, and intelligent flushing. Events are queued locally and sent in batches
 * when internet connectivity is available.
 *
 * **Key Features**:
 * - Offline queueing with persistent storage
 * - Automatic flush when online (queue >= 10 events)
 * - Manual flush capability
 * - Retry with exponential backoff (1s, 2s, 4s)
 * - Max queue size of 1000 events (drops oldest)
 * - Thread-safe queue operations
 * - Auto-includes user ID from authentication state
 *
 * **Usage Example**:
 * ```kotlin
 * telemetryService.trackEvent("user_action", "button_click", mapOf("button" to "submit"))
 * ```
 *
 * @param apiClient The API client for sending telemetry to the backend
 * @param authService The authentication service for retrieving current user ID
 * @param storage Platform-specific storage for persisting queued events
 * @param connectivityMonitor Platform-specific connectivity monitoring
 * @param deviceInfo Platform-specific device information
 */
class TelemetryService(
    private val apiClient: ApiClient,
    private val authService: AuthService,
    private val storage: TelemetryStorage,
    private val connectivityMonitor: ConnectivityMonitor,
    private val deviceInfo: DeviceInfo
) {
    // Configuration
    private val maxQueueSize = 1000
    private val autoFlushThreshold = 10
    private val maxRetries = 3
    private val baseDelayMs = 1000L

    // Coroutine scope for background operations
    private val flushScope = CoroutineScope(Dispatchers.Default + SupervisorJob())

    // State
    private val eventQueue = mutableListOf<TelemetryEvent>()
    private val queueMutex = Mutex()
    private val flushMutex = Mutex()
    private var sessionId: String = generateUUID()
    private var isFlushInProgress = false
    private var lastConnectivityFlushTime = 0L
    private val connectivityFlushDebounceMs = 2000L

    init {
        // Load persisted events from storage on initialization
        loadPersistedEvents()

        // Observe connectivity changes and auto-flush when online
        observeConnectivity()

        // Try to flush if we're already online and have events
        flushScope.launch {
            tryAutoFlush()
        }
    }

    /**
     * Track a telemetry event
     *
     * Adds the event to the queue and persists it to storage.
     * If the queue reaches the auto-flush threshold and device is online,
     * the events will be automatically sent to the server.
     *
     * This is a non-blocking operation that returns immediately.
     *
     * @param eventType Type of event: "page_view", "api_call", "error", "user_action"
     * @param eventName Name/description of the event
     * @param properties Additional event-specific properties as key-value pairs
     */
    fun trackEvent(
        eventType: String,
        eventName: String,
        properties: Map<String, String> = emptyMap()
    ) {
        flushScope.launch {
            val event = TelemetryEvent(
                eventType = eventType,
                eventName = eventName,
                properties = properties,
                timestampMillis = getCurrentTimeMillis()
            )
            addEventToQueue(event)
        }
    }

    /**
     * Manually flush all pending events to the server
     *
     * Sends all queued events to the telemetry endpoint.
     * If the device is offline or the request fails, events remain in the queue.
     * Retries up to 3 times with exponential backoff (1s, 2s, 4s).
     *
     * This is a suspending function that waits for the flush to complete.
     * If another flush is in progress, this will wait for it to complete.
     *
     * @return true if flush succeeded, false otherwise
     */
    suspend fun flush(): Boolean {
        return flushQueue(waitForLock = true)
    }

    /**
     * Clear all pending events
     *
     * Removes all queued events from memory and storage.
     * Useful for testing or implementing user privacy controls.
     */
    suspend fun clearEvents() {
        queueMutex.withLock {
            eventQueue.clear()
            storage.clearEvents()
        }
    }

    /**
     * Get the current number of queued events
     *
     * @return Number of events waiting to be sent
     */
    suspend fun getQueueSize(): Int {
        return queueMutex.withLock {
            eventQueue.size
        }
    }

    /**
     * Dispose the telemetry service
     *
     * Cancels background operations.
     * Note: Call flush() before dispose() if you want to ensure events are sent.
     * Call this when the SDK is being disposed.
     */
    fun dispose() {
        flushScope.cancel()
    }

    // Private implementation methods

    private suspend fun addEventToQueue(event: TelemetryEvent) {
        queueMutex.withLock {
            // Drop oldest event if queue is at capacity
            if (eventQueue.size >= maxQueueSize) {
                eventQueue.removeAt(0) // FIFO: remove oldest
                println("[TelemetryService] Queue at capacity, dropped oldest event")
            }

            eventQueue.add(event)

            // Persist queue to storage
            try {
                storage.saveEvents(eventQueue)
            } catch (e: Exception) {
                println("[TelemetryService] Failed to persist events: ${e.message}")
            }
        }

        // Check if we should auto-flush (outside the lock)
        tryAutoFlush()
    }

    private suspend fun tryAutoFlush() {
        val shouldFlush = queueMutex.withLock {
            eventQueue.size >= autoFlushThreshold
        }

        if (shouldFlush && connectivityMonitor.isOnline() && !isFlushInProgress) {
            flushQueue(waitForLock = false)
        }
    }

    private suspend fun flushQueue(waitForLock: Boolean = false): Boolean {
        // Prevent concurrent flushes
        val lockAcquired = if (waitForLock) {
            flushMutex.lock()
            true
        } else {
            flushMutex.tryLock()
        }

        if (!lockAcquired) {
            println("[TelemetryService] Flush already in progress, skipping")
            return false
        }

        try {
            isFlushInProgress = true

            // Atomically remove events from queue BEFORE sending
            // This prevents duplicate flushes from seeing the same events
            val eventsToSend = queueMutex.withLock {
                if (eventQueue.isEmpty()) {
                    return true
                }

                val snapshot = eventQueue.toList()
                eventQueue.clear()

                // Persist empty queue immediately
                try {
                    storage.saveEvents(eventQueue)
                } catch (e: Exception) {
                    println("[TelemetryService] Failed to persist cleared queue: ${e.message}")
                }

                snapshot
            }

            // Convert internal events to DTOs with user ID and session ID
            val userId = authService.getCurrentUser()?.userId
            val dtoEvents = eventsToSend.map { event ->
                event.toDto(
                    eventId = generateUUID(),
                    userId = userId, // Auto-included from AuthService
                    sessionId = sessionId,
                    platform = deviceInfo.platform
                )
            }

            // Create batch
            val batch = TelemetryBatch(
                events = dtoEvents,
                deviceId = deviceInfo.deviceId,
                appVersion = deviceInfo.appVersion,
                platform = deviceInfo.platform
            )

            // Send to API with retry
            var attempt = 0
            var success = false

            while (attempt <= maxRetries && !success) {
                try {
                    val response = apiClient.post<TelemetryResponse, TelemetryBatch>(
                        endpoint = "/api/telemetry",
                        body = batch
                    )

                    if (response.success && response.data != null) {
                        println("[TelemetryService] Flushed ${eventsToSend.size} events successfully")
                        success = true
                    } else {
                        // API returned error
                        throw Exception(response.message)
                    }
                } catch (e: Exception) {
                    attempt++
                    println("[TelemetryService] Flush attempt $attempt failed: ${e.message}")

                    if (attempt <= maxRetries) {
                        // Exponential backoff: 1s, 2s, 4s
                        val delayMs = baseDelayMs * (1 shl (attempt - 1))
                        delay(delayMs)
                    }
                }
            }

            // If flush failed after all retries, restore events to queue
            if (!success) {
                queueMutex.withLock {
                    eventQueue.addAll(0, eventsToSend) // Add back to front to preserve order
                    try {
                        storage.saveEvents(eventQueue)
                    } catch (e: Exception) {
                        println("[TelemetryService] Failed to restore events after failed flush: ${e.message}")
                    }
                }
                println("[TelemetryService] Restored ${eventsToSend.size} events to queue after failed flush")
            }

            return success
        } finally {
            isFlushInProgress = false
            flushMutex.unlock()
        }
    }

    private fun loadPersistedEvents() {
        flushScope.launch {
            try {
                val persisted = storage.loadEvents()
                if (persisted.isNotEmpty()) {
                    queueMutex.withLock {
                        eventQueue.addAll(persisted)
                        println("[TelemetryService] Loaded ${persisted.size} persisted events")
                    }
                    // Try to flush loaded events
                    tryAutoFlush()
                }
            } catch (e: Exception) {
                println("[TelemetryService] Failed to load persisted events: ${e.message}")
            }
        }
    }

    private fun observeConnectivity() {
        flushScope.launch {
            connectivityMonitor.observeConnectivity().collect { isOnline ->
                if (isOnline) {
                    val now = getCurrentTimeMillis()
                    val timeSinceLastFlush = now - lastConnectivityFlushTime

                    // Debounce: only flush if enough time has passed since last connectivity flush
                    if (timeSinceLastFlush >= connectivityFlushDebounceMs) {
                        lastConnectivityFlushTime = now
                        println("[TelemetryService] Connectivity restored, attempting flush")
                        tryAutoFlush()
                    } else {
                        println("[TelemetryService] Connectivity change detected, but debouncing (${timeSinceLastFlush}ms since last flush)")
                    }
                }
            }
        }
    }
}
