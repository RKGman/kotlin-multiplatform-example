package com.bakersmate.shared.telemetry

/**
 * Platform-specific device information
 *
 * Provides device metadata to include with telemetry events for analysis and debugging.
 * All information is collected once and cached for the lifetime of the instance.
 *
 * **Platform Implementations**:
 * - **Android**: Uses Build APIs and PackageManager
 * - **iOS**: Uses UIDevice and Bundle
 * - **JavaScript**: Uses navigator API and build configuration
 *
 * The deviceId is a persistent UUID that survives app restarts but resets on app uninstall.
 */
expect class DeviceInfo {
    /**
     * Unique device identifier
     *
     * A UUID generated on first app launch and persisted across app sessions.
     * Resets when the app is uninstalled or app data is cleared.
     *
     * @return Persistent device UUID (e.g., "550e8400-e29b-41d4-a716-446655440000")
     */
    val deviceId: String

    /**
     * Application version
     *
     * The version string from the app's build configuration.
     *
     * @return Version string (e.g., "1.0.0", "2.1.0-beta")
     */
    val appVersion: String

    /**
     * Platform identifier
     *
     * Identifies which platform the app is running on.
     *
     * @return Platform name: "android", "ios", or "web"
     */
    val platform: String

    /**
     * Operating system version
     *
     * The OS/browser version the app is running on.
     *
     * @return OS version (e.g., "Android 14", "iOS 17.2", user agent for web)
     */
    val osVersion: String
}
