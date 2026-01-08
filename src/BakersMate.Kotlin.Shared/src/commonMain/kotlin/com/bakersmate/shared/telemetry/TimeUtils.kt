package com.bakersmate.shared.telemetry

/**
 * Get current time in milliseconds since epoch
 *
 * Platform-specific implementation to get current timestamp.
 * - Android: System.currentTimeMillis()
 * - iOS: NSDate().timeIntervalSince1970 * 1000
 * - JS: Date.now()
 *
 * @return Current time in milliseconds since Unix epoch
 */
expect fun getCurrentTimeMillis(): Long

/**
 * Format timestamp as ISO 8601 string
 *
 * Converts milliseconds since epoch to ISO 8601 format: "2024-01-15T10:30:00Z"
 *
 * @param millis Timestamp in milliseconds since Unix epoch
 * @return ISO 8601 formatted timestamp string
 */
expect fun formatIso8601(millis: Long): String

/**
 * Generate a UUID string
 *
 * Platform-specific UUID generation.
 * - Android: java.util.UUID.randomUUID()
 * - iOS: NSUUID().UUIDString
 * - JS: Custom UUID v4 implementation
 *
 * @return UUID string in standard format (e.g., "550e8400-e29b-41d4-a716-446655440000")
 */
expect fun generateUUID(): String
