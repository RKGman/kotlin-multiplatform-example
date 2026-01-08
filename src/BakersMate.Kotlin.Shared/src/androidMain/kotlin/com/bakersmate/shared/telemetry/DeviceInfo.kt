package com.bakersmate.shared.telemetry

import android.content.Context
import android.content.SharedPreferences
import android.os.Build

/**
 * Android implementation of DeviceInfo
 *
 * Uses Build APIs for device/OS info and PackageManager for app version.
 * Device ID is a UUID stored in SharedPreferences.
 *
 * @param context Android application context
 */
actual class DeviceInfo(private val context: Context) {
    private val sharedPreferences: SharedPreferences = context.getSharedPreferences(
        "bakersmate_device_info",
        Context.MODE_PRIVATE
    )

    actual val deviceId: String by lazy {
        // Generate UUID once and persist
        sharedPreferences.getString(KEY_DEVICE_ID, null) ?: run {
            val uuid = generateUUID()
            sharedPreferences.edit().putString(KEY_DEVICE_ID, uuid).apply()
            uuid
        }
    }

    actual val appVersion: String by lazy {
        try {
            val packageInfo = context.packageManager.getPackageInfo(context.packageName, 0)
            packageInfo.versionName ?: "unknown"
        } catch (e: Exception) {
            "unknown"
        }
    }

    actual val platform: String = "android"

    actual val osVersion: String = "Android ${Build.VERSION.RELEASE}"

    companion object {
        private const val KEY_DEVICE_ID = "device_id"
    }
}
