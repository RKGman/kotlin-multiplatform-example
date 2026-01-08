package com.bakersmate.shared.network

// Actual implementation for JS using js() function to call native JavaScript
actual fun toJsonString(obj: Any?): String {
    return js("JSON.stringify(obj)") as String
}
