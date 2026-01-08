package com.bakersmate.shared.network

import io.ktor.client.*
import io.ktor.client.plugins.contentnegotiation.*
import io.ktor.client.plugins.logging.*
import io.ktor.client.plugins.defaultRequest
import io.ktor.client.plugins.HttpTimeout
import io.ktor.serialization.kotlinx.json.*
import kotlinx.serialization.json.Json

/**
 * Factory for creating configured HttpClient instances
 */
object HttpClientFactory {
    /**
     * Create a new HttpClient with standard configuration
     *
     * @param enableLogging Enable request/response logging for debugging
     * @return Configured HttpClient instance
     */
    fun create(enableLogging: Boolean = false): HttpClient {
        return HttpClient {
            // Timeout configuration
            install(HttpTimeout) {
                requestTimeoutMillis = 30000  // 30 seconds
                connectTimeoutMillis = 10000  // 10 seconds
                socketTimeoutMillis = 30000   // 30 seconds
            }

            // Content negotiation for JSON serialization
            install(ContentNegotiation) {
                json(Json {
                    prettyPrint = true
                    isLenient = true
                    ignoreUnknownKeys = true
                    encodeDefaults = true
                })
            }

            // Set default headers to ensure proper content negotiation
            defaultRequest {
                headers.append("Accept", "application/json")
            }

            // Optional logging for development/debugging
            if (enableLogging) {
                install(Logging) {
                    logger = Logger.DEFAULT
                    level = LogLevel.BODY
                }
            }
        }
    }
}
