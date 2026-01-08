package com.bakersmate.shared.network

import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json

// Actual implementation for Android using Kotlin serialization
actual fun toJsonString(obj: Any?): String {
    return if (obj == null) {
        "null"
    } else {
        // For Android, we still use Kotlin serialization
        // This is less of an issue since Android uses actual Kotlin objects
        Json.encodeToString(obj)
    }
}
