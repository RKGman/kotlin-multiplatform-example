package com.bakersmate.shared.telemetry

import kotlinx.cinterop.ExperimentalForeignApi
import platform.Foundation.*
import platform.UIKit.UIDevice

/**
 * iOS implementation of DeviceInfo
 *
 * Uses UIDevice for device/OS info and Bundle for app version.
 * Device ID is a UUID stored in NSUserDefaults.
 */
@OptIn(ExperimentalForeignApi::class)
actual class DeviceInfo {
    private val userDefaults = NSUserDefaults.standardUserDefaults

    actual val deviceId: String by lazy {
        // Generate UUID once and persist
        userDefaults.stringForKey(KEY_DEVICE_ID) ?: run {
            val uuid = generateUUID()
            userDefaults.setObject(uuid, KEY_DEVICE_ID)
            userDefaults.synchronize()
            uuid
        }
    }

    actual val appVersion: String by lazy {
        NSBundle.mainBundle.infoDictionary?.get("CFBundleShortVersionString") as? String ?: "unknown"
    }

    actual val platform: String = "ios"

    actual val osVersion: String = "${UIDevice.currentDevice.systemName} ${UIDevice.currentDevice.systemVersion}"

    companion object {
        private const val KEY_DEVICE_ID = "bakersmate_device_id"
    }
}
