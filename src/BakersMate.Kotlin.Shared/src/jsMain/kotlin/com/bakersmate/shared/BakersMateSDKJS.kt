package com.bakersmate.shared

import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.network.HttpClientFactory
import com.bakersmate.shared.services.AuthService
import com.bakersmate.shared.services.CapacityService
import com.bakersmate.shared.services.OrderService
import com.bakersmate.shared.services.ProductService
import com.bakersmate.shared.storage.SecureStorage
import com.bakersmate.shared.wrappers.AuthServiceJS
import com.bakersmate.shared.wrappers.CapacityServiceJS
import com.bakersmate.shared.wrappers.OrderServiceJS
import com.bakersmate.shared.wrappers.ProductServiceJS
import kotlin.js.JsExport

/**
 * JavaScript-specific BakersMate SDK
 *
 * This version exposes JavaScript-friendly Promise-based wrappers
 * instead of Kotlin suspend functions.
 */
@JsExport
class BakersMateSDKJS(
    private val baseUrl: String,
    private val storage: SecureStorage,
    enableLogging: Boolean = false
) {
    private val apiClient: ApiClient

    /**
     * Authentication service (JS wrapper)
     */
    val auth: AuthServiceJS

    /**
     * Order management service (JS wrapper)
     */
    val orders: OrderServiceJS

    /**
     * Product management service (JS wrapper)
     */
    val products: ProductServiceJS

    /**
     * Capacity management service (JS wrapper)
     */
    val capacity: CapacityServiceJS

    init {
        // Create shared ApiClient
        apiClient = ApiClient(
            baseUrl = baseUrl,
            httpClient = HttpClientFactory.create(enableLogging),
            tokenProvider = { 
                val t = storage.getToken()
                println("[BakersMateSDKJS] Token provider called. Token found: ${t != null}")
                t
            }
        )

        // Create Kotlin services
        val authService = AuthService(apiClient, storage)
        val orderService = OrderService(apiClient)
        val productService = ProductService(apiClient)
        val capacityService = CapacityService(apiClient)

        // Wrap services with JS-friendly wrappers
        auth = AuthServiceJS(authService)
        orders = OrderServiceJS(orderService)
        products = ProductServiceJS(productService)
        capacity = CapacityServiceJS(capacityService)
    }

    /**
     * Clean up resources
     */
    fun dispose() {
        apiClient.close()
    }

    companion object {
        const val VERSION = "1.0.0-SNAPSHOT"

        fun create(storage: SecureStorage): BakersMateSDKJS {
            return BakersMateSDKJS(
                baseUrl = "https://api.bakersmate.com",
                storage = storage,
                enableLogging = false
            )
        }

        fun createForDevelopment(storage: SecureStorage, port: Int = 5000): BakersMateSDKJS {
            return BakersMateSDKJS(
                baseUrl = "http://localhost:$port",
                storage = storage,
                enableLogging = true
            )
        }
    }
}
