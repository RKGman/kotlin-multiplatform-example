package com.bakersmate.shared.telemetry

import kotlinx.cinterop.ExperimentalForeignApi
import kotlinx.coroutines.channels.awaitClose
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.callbackFlow
import platform.Network.*
import platform.darwin.dispatch_queue_create

/**
 * iOS implementation of ConnectivityMonitor using NWPathMonitor
 *
 * Uses the Network framework's NWPathMonitor to observe network path changes.
 */
@OptIn(ExperimentalForeignApi::class)
actual class ConnectivityMonitor {
    private val monitor = NWPathMonitor()
    private val queue = dispatch_queue_create("com.bakersmate.connectivity", null)

    actual fun isOnline(): Boolean {
        val path = monitor.currentPath
        return path?.status == nw_path_status_satisfied
    }

    actual fun observeConnectivity(): Flow<Boolean> = callbackFlow {
        monitor.pathUpdateHandler = { path ->
            val isOnline = path?.status == nw_path_status_satisfied
            trySend(isOnline)
        }

        monitor.start(queue)

        // Emit initial connectivity state
        trySend(isOnline())

        awaitClose {
            monitor.cancel()
        }
    }
}
