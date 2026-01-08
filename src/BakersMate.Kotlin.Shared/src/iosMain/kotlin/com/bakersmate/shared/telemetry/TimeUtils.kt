package com.bakersmate.shared.telemetry

import kotlinx.cinterop.ExperimentalForeignApi
import platform.Foundation.*

/**
 * iOS implementation: Get current time in milliseconds
 */
@OptIn(ExperimentalForeignApi::class)
actual fun getCurrentTimeMillis(): Long {
    return (NSDate().timeIntervalSince1970 * 1000).toLong()
}

/**
 * iOS implementation: Format timestamp as ISO 8601 string
 */
@OptIn(ExperimentalForeignApi::class)
actual fun formatIso8601(millis: Long): String {
    val date = NSDate.dateWithTimeIntervalSince1970(millis / 1000.0)
    val formatter = NSISO8601DateFormatter()
    return formatter.stringFromDate(date)
}

/**
 * iOS implementation: Generate UUID
 */
@OptIn(ExperimentalForeignApi::class)
actual fun generateUUID(): String {
    return NSUUID().UUIDString
}
