package com.bakersmate.shared

import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.network.HttpClientFactory
import com.bakersmate.shared.services.AuthService
import com.bakersmate.shared.services.CapacityService
import com.bakersmate.shared.services.OrderService
import com.bakersmate.shared.services.ProductService
import com.bakersmate.shared.storage.SecureStorage
import com.bakersmate.shared.telemetry.ConnectivityMonitor
import com.bakersmate.shared.telemetry.DeviceInfo
import com.bakersmate.shared.telemetry.TelemetryService
import com.bakersmate.shared.telemetry.TelemetryStorage
import kotlin.js.JsExport

/**
 * BakersMate Shared SDK - Unified entry point for all services
 *
 * This class provides a single initialization point for the BakersMate shared library.
 * It manages all service instances and their dependencies, ensuring proper configuration
 * and token management across all API calls.
 *
 * **Telemetry (Automatic)**:
 * The SDK automatically initializes telemetry tracking. Access via `sdk.telemetry`.
 * Events are queued offline and automatically flushed when online (queue >= 10 events).
 *
 * **Note**: Telemetry can be separated into an opt-in module in future versions if needed.
 *
 * **Example Usage (Android)**:
 * ```kotlin
 * val sdk = BakersMateSDK(
 *     baseUrl = "https://api.bakersmate.com",
 *     storage = SecureStorage(applicationContext),
 *     telemetryStorage = TelemetryStorage(applicationContext),
 *     connectivityMonitor = ConnectivityMonitor(applicationContext),
 *     deviceInfo = DeviceInfo(applicationContext),
 *     enableLogging = BuildConfig.DEBUG
 * )
 *
 * // Use services
 * val loginResponse = sdk.auth.login(LoginRequest(email, password))
 * val orders = sdk.orders.getAllOrders()
 *
 * // Track telemetry
 * sdk.telemetry.trackEvent("user_action", "button_click", mapOf("button" to "submit"))
 * ```
 *
 * **Example Usage (iOS)**:
 * ```swift
 * let sdk = BakersMateSDK(
 *     baseUrl: "https://api.bakersmate.com",
 *     storage: SecureStorage(),
 *     telemetryStorage: TelemetryStorage(),
 *     connectivityMonitor: ConnectivityMonitor(),
 *     deviceInfo: DeviceInfo(),
 *     enableLogging: true
 * )
 *
 * // Use services
 * let loginResponse = await sdk.auth.login(request: LoginRequest(...))
 * ```
 *
 * **Example Usage (Web/JS)**:
 * ```kotlin
 * val sdk = BakersMateSDK(
 *     baseUrl = "https://api.bakersmate.com",
 *     storage = SecureStorage(),
 *     telemetryStorage = TelemetryStorage(),
 *     connectivityMonitor = ConnectivityMonitor(),
 *     deviceInfo = DeviceInfo(),
 *     enableLogging = true
 * )
 * ```
 *
 * @param baseUrl The base URL of the BakersMate API (e.g., "https://api.bakersmate.com")
 * @param storage Platform-specific secure storage implementation for tokens and user data
 * @param telemetryStorage Platform-specific storage for telemetry queue persistence
 * @param connectivityMonitor Platform-specific connectivity monitoring for auto-flush
 * @param deviceInfo Platform-specific device information for telemetry metadata
 * @param enableLogging Enable HTTP request/response logging for debugging (default: false)
 */
@JsExport
class BakersMateSDK(
    private val baseUrl: String,
    private val storage: SecureStorage,
    private val telemetryStorage: TelemetryStorage,
    private val connectivityMonitor: ConnectivityMonitor,
    private val deviceInfo: DeviceInfo,
    enableLogging: Boolean = false
) {
    /**
     * Shared HTTP client used by all services
     *
     * Configured with automatic token injection from AuthService
     */
    private val apiClient: ApiClient

    /**
     * Authentication service
     *
     * Handles user registration, login, logout, password reset, and session management.
     * Automatically persists tokens and user data to SecureStorage.
     */
    val auth: AuthService

    /**
     * Order management service
     *
     * Handles order CRUD operations and status management.
     * All operations are authenticated using the token from AuthService.
     */
    val orders: OrderService

    /**
     * Product management service
     *
     * Handles product template CRUD operations, filtering, and local ingredient data.
     * All operations are authenticated using the token from AuthService.
     */
    val products: ProductService

    /**
     * User capacity service
     *
     * Handles user capacity settings for workload management.
     * All operations are authenticated using the token from AuthService.
     */
    val capacity: CapacityService

    /**
     * Telemetry service (automatically initialized)
     *
     * Handles usage analytics and event tracking with offline queueing.
     * Events are automatically flushed when online (queue >= 10 events).
     * User ID is auto-included from authentication state.
     *
     * **Example**:
     * ```kotlin
     * sdk.telemetry.trackEvent("user_action", "button_click", mapOf("button" to "submit"))
     * ```
     */
    val telemetry: TelemetryService

    init {
        // Create shared ApiClient with token provider from AuthService
        // Note: We create a lambda that will be called for each request to get the current token
        apiClient = ApiClient(
            baseUrl = baseUrl,
            httpClient = HttpClientFactory.create(enableLogging),
            tokenProvider = { storage.getToken() }
        )

        // Initialize auth service first (needed by telemetry for user ID)
        auth = AuthService(apiClient, storage)

        // Initialize telemetry service (depends on auth for user ID)
        telemetry = TelemetryService(
            apiClient = apiClient,
            authService = auth,
            storage = telemetryStorage,
            connectivityMonitor = connectivityMonitor,
            deviceInfo = deviceInfo
        )

        // Initialize other services
        orders = OrderService(apiClient)
        products = ProductService(apiClient)
        capacity = CapacityService(apiClient)
    }

    /**
     * Clean up resources and close HTTP client
     *
     * Attempts to flush pending telemetry events before closing.
     * Call this method when the SDK is no longer needed to release resources.
     * After calling dispose(), the SDK should not be used.
     *
     * Note: For best results, manually call `telemetry.flush()` before dispose()
     * to ensure all events are sent.
     */
    fun dispose() {
        // Dispose telemetry (cancels background operations)
        telemetry.dispose()

        // Close HTTP client
        apiClient.close()
    }

    companion object {
        /**
         * SDK version
         */
        const val VERSION = "1.0.0-SNAPSHOT"
    }
}
