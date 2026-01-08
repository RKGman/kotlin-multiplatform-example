package com.bakersmate.shared.telemetry

import kotlinx.browser.localStorage
import kotlinx.browser.window
import kotlin.js.JsExport

/**
 * JavaScript implementation of DeviceInfo
 *
 * Uses navigator API for device/OS info.
 * Device ID is a UUID stored in localStorage.
 * App version is hardcoded for now (should be injected from build config).
 */
@JsExport
actual class DeviceInfo {
    actual val deviceId: String by lazy {
        // Generate UUID once and persist
        localStorage.getItem(KEY_DEVICE_ID) ?: run {
            val uuid = generateUUID()
            localStorage.setItem(KEY_DEVICE_ID, uuid)
            uuid
        }
    }

    // TODO: Inject from build configuration
    actual val appVersion: String = "1.0.0"

    actual val platform: String = "web"

    actual val osVersion: String by lazy {
        window.navigator.userAgent
    }

    companion object {
        private const val KEY_DEVICE_ID = "bakersmate_device_id"
    }
}
