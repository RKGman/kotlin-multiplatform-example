package com.bakersmate.shared.telemetry

import kotlin.js.Date
import kotlin.random.Random

/**
 * JavaScript implementation: Get current time in milliseconds
 */
actual fun getCurrentTimeMillis(): Long {
    return Date.now().toLong()
}

/**
 * JavaScript implementation: Format timestamp as ISO 8601 string
 */
actual fun formatIso8601(millis: Long): String {
    val date = Date(millis.toDouble())
    return date.toISOString()
}

/**
 * JavaScript implementation: Generate UUID v4
 *
 * Simple UUID v4 implementation since JS doesn't have native UUID support
 */
actual fun generateUUID(): String {
    // UUID v4 format: xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx
    return "xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx".replace(Regex("[xy]")) { match ->
        val r = Random.nextInt(16)
        val v = if (match.value == "x") r else (r and 0x3 or 0x8)
        v.toString(16)
    }
}
