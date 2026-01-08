package com.bakersmate.shared.telemetry

import java.text.SimpleDateFormat
import java.util.*

/**
 * Android implementation: Get current time in milliseconds
 */
actual fun getCurrentTimeMillis(): Long {
    return System.currentTimeMillis()
}

/**
 * Android implementation: Format timestamp as ISO 8601 string
 */
actual fun formatIso8601(millis: Long): String {
    val dateFormat = SimpleDateFormat("yyyy-MM-dd'T'HH:mm:ss'Z'", Locale.US)
    dateFormat.timeZone = TimeZone.getTimeZone("UTC")
    return dateFormat.format(Date(millis))
}

/**
 * Android implementation: Generate UUID
 */
actual fun generateUUID(): String {
    return UUID.randomUUID().toString()
}
