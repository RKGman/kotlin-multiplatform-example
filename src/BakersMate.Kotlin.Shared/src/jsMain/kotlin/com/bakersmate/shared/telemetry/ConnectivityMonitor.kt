package com.bakersmate.shared.telemetry

import kotlinx.browser.window
import kotlinx.coroutines.channels.awaitClose
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.callbackFlow
import org.w3c.dom.events.Event
import kotlin.js.JsExport

/**
 * JavaScript implementation of ConnectivityMonitor using navigator.onLine
 *
 * Uses browser online/offline events to observe connectivity changes.
 * Note: navigator.onLine may not be 100% reliable in all browsers.
 */
@JsExport
actual class ConnectivityMonitor {
    actual fun isOnline(): Boolean {
        return window.navigator.onLine
    }

    actual fun observeConnectivity(): Flow<Boolean> = callbackFlow {
        val onlineHandler: (Event) -> Unit = {
            trySend(true)
        }

        val offlineHandler: (Event) -> Unit = {
            trySend(false)
        }

        window.addEventListener("online", onlineHandler)
        window.addEventListener("offline", offlineHandler)

        // Emit initial connectivity state
        trySend(isOnline())

        awaitClose {
            window.removeEventListener("online", onlineHandler)
            window.removeEventListener("offline", offlineHandler)
        }
    }
}
