package com.bakersmate.shared.network

import com.bakersmate.shared.dto.common.ApiResponse
import io.ktor.client.*
import io.ktor.client.call.*
import io.ktor.client.request.delete as ktorDelete
import io.ktor.client.request.get as ktorGet
import io.ktor.client.request.patch as ktorPatch
import io.ktor.client.request.post as ktorPost
import io.ktor.client.request.put as ktorPut
import io.ktor.client.request.header
import io.ktor.client.request.parameter
import io.ktor.client.request.setBody
import io.ktor.client.request.HttpRequestBuilder
import io.ktor.client.statement.*
import io.ktor.http.*
import kotlinx.serialization.json.Json
import kotlinx.serialization.decodeFromString

/**
 * API Client for making HTTP requests to the BakersMate API
 *
 * @param baseUrl The base URL of the API (e.g., "https://api.bakersmate.com")
 * @param httpClient The configured HttpClient instance
 * @param tokenProvider Function that provides the current authentication token
 */
class ApiClient(
    @PublishedApi internal val baseUrl: String,
    @PublishedApi internal val httpClient: HttpClient = HttpClientFactory.create(),
    @PublishedApi internal val tokenProvider: () -> String? = { null }
) {
    /**
     * Make a GET request
     *
     * @param endpoint The API endpoint (e.g., "/api/orders")
     * @param queryParams Query parameters to include in the request
     * @return ApiResponse with the deserialized data
     */
    suspend inline fun <reified T> get(
        endpoint: String,
        queryParams: Map<String, String> = emptyMap()
    ): ApiResponse<T> {
        return try {
            val response = httpClient.ktorGet("$baseUrl$endpoint") {
                addAuthHeader()
                header("Accept", "application/json")
                queryParams.forEach { (key, value) ->
                    parameter(key, value)
                }
            }
            try {
                // First try normal deserialization
                response.body<ApiResponse<T>>()
            } catch (deserializationError: Exception) {
                // If that fails (e.g., missing Content-Type), try manual JSON parsing
                try {
                    val responseText = response.bodyAsText()
                    val json = Json {
                        isLenient = true
                        ignoreUnknownKeys = true
                        encodeDefaults = true
                    }
                    json.decodeFromString<ApiResponse<T>>(responseText)
                } catch (jsonError: Exception) {
                    ApiResponse(
                        success = false,
                        message = "Failed to parse response: ${jsonError.message}",
                        data = null,
                        errors = listOf(deserializationError.toString(), jsonError.toString())
                    )
                }
            }
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                message = e.message ?: "An unknown error occurred",
                data = null,
                errors = listOf(e.toString())
            )
        }
    }

    /**
     * Make a POST request
     *
     * @param endpoint The API endpoint
     * @param body The request body to send
     * @param token Optional token to use instead of tokenProvider
     * @return ApiResponse with the deserialized data
     */
    suspend inline fun <reified T, reified R> post(
        endpoint: String,
        body: R?,
        token: String? = null
    ): ApiResponse<T> {
        return try {
            val response = httpClient.ktorPost("$baseUrl$endpoint") {
                addAuthHeader(token)
                header("Content-Type", "application/json")
                header("Accept", "application/json")
                if (body != null) {
                    setBody(body)
                }
            }
            try {
                response.body<ApiResponse<T>>()
            } catch (deserializationError: Exception) {
                try {
                    val responseText = response.bodyAsText()
                    val json = Json {
                        isLenient = true
                        ignoreUnknownKeys = true
                        encodeDefaults = true
                    }
                    json.decodeFromString<ApiResponse<T>>(responseText)
                } catch (jsonError: Exception) {
                    ApiResponse(
                        success = false,
                        message = "Failed to parse response: ${jsonError.message}",
                        data = null,
                        errors = listOf(deserializationError.toString(), jsonError.toString())
                    )
                }
            }
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                message = e.message ?: "An unknown error occurred",
                data = null,
                errors = listOf(e.toString())
            )
        }
    }

    /**
     * Make a PUT request
     *
     * @param endpoint The API endpoint
     * @param body The request body to send
     * @return ApiResponse with the deserialized data
     */
    suspend inline fun <reified T, reified R> put(
        endpoint: String,
        body: R?
    ): ApiResponse<T> {
        return try {
            val response = httpClient.ktorPut("$baseUrl$endpoint") {
                addAuthHeader()
                header("Content-Type", "application/json")
                header("Accept", "application/json")
                if (body != null) {
                    setBody(body)
                }
            }
            try {
                response.body<ApiResponse<T>>()
            } catch (deserializationError: Exception) {
                try {
                    val responseText = response.bodyAsText()
                    val json = Json {
                        isLenient = true
                        ignoreUnknownKeys = true
                        encodeDefaults = true
                    }
                    json.decodeFromString<ApiResponse<T>>(responseText)
                } catch (jsonError: Exception) {
                    ApiResponse(
                        success = false,
                        message = "Failed to parse response: ${jsonError.message}",
                        data = null,
                        errors = listOf(deserializationError.toString(), jsonError.toString())
                    )
                }
            }
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                message = e.message ?: "An unknown error occurred",
                data = null,
                errors = listOf(e.toString())
            )
        }
    }

    /**
     * Make a PATCH request
     *
     * @param endpoint The API endpoint
     * @return ApiResponse with the deserialized data
     */
    suspend inline fun <reified T> patch(
        endpoint: String
    ): ApiResponse<T> {
        return try {
            val response = httpClient.ktorPatch("$baseUrl$endpoint") {
                addAuthHeader()
                header("Accept", "application/json")
            }
            try {
                response.body<ApiResponse<T>>()
            } catch (deserializationError: Exception) {
                try {
                    val responseText = response.bodyAsText()
                    val json = Json {
                        isLenient = true
                        ignoreUnknownKeys = true
                        encodeDefaults = true
                    }
                    json.decodeFromString<ApiResponse<T>>(responseText)
                } catch (jsonError: Exception) {
                    ApiResponse(
                        success = false,
                        message = "Failed to parse response: ${jsonError.message}",
                        data = null,
                        errors = listOf(deserializationError.toString(), jsonError.toString())
                    )
                }
            }
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                message = e.message ?: "An unknown error occurred",
                data = null,
                errors = listOf(e.toString())
            )
        }
    }

    /**
     * Make a PATCH request with a body
     *
     * @param endpoint The API endpoint
     * @param body The request body to send
     * @return ApiResponse with the deserialized data
     */
    suspend inline fun <reified T, reified R> patchWithBody(
        endpoint: String,
        body: R?
    ): ApiResponse<T> {
        return try {
            val response = httpClient.ktorPatch("$baseUrl$endpoint") {
                addAuthHeader()
                header("Content-Type", "application/json")
                header("Accept", "application/json")
                if (body != null) {
                    setBody(body)
                }
            }
            try {
                response.body<ApiResponse<T>>()
            } catch (deserializationError: Exception) {
                try {
                    val responseText = response.bodyAsText()
                    val json = Json {
                        isLenient = true
                        ignoreUnknownKeys = true
                        encodeDefaults = true
                    }
                    json.decodeFromString<ApiResponse<T>>(responseText)
                } catch (jsonError: Exception) {
                    ApiResponse(
                        success = false,
                        message = "Failed to parse response: ${jsonError.message}",
                        data = null,
                        errors = listOf(deserializationError.toString(), jsonError.toString())
                    )
                }
            }
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                message = e.message ?: "An unknown error occurred",
                data = null,
                errors = listOf(e.toString())
            )
        }
    }

    /**
     * Make a DELETE request
     *
     * @param endpoint The API endpoint
     * @return ApiResponse with the deserialized data
     */
    suspend inline fun <reified T> delete(
        endpoint: String
    ): ApiResponse<T> {
        return try {
            val response = httpClient.ktorDelete("$baseUrl$endpoint") {
                addAuthHeader()
                header("Accept", "application/json")
            }
            try {
                response.body<ApiResponse<T>>()
            } catch (deserializationError: Exception) {
                try {
                    val responseText = response.bodyAsText()
                    val json = Json {
                        isLenient = true
                        ignoreUnknownKeys = true
                        encodeDefaults = true
                    }
                    json.decodeFromString<ApiResponse<T>>(responseText)
                } catch (jsonError: Exception) {
                    ApiResponse(
                        success = false,
                        message = "Failed to parse response: ${jsonError.message}",
                        data = null,
                        errors = listOf(deserializationError.toString(), jsonError.toString())
                    )
                }
            }
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                message = e.message ?: "An unknown error occurred",
                data = null,
                errors = listOf(e.toString())
            )
        }
    }

    /**
     * Add authentication header if token is available
     *
     * @param explicitToken Optional explicit token to use (overrides tokenProvider)
     */
    @PublishedApi
    internal fun HttpRequestBuilder.addAuthHeader(explicitToken: String? = null) {
        val token = explicitToken ?: tokenProvider()
        if (token != null) {
            println("[ApiClient] Adding auth header (token length: ${token.length})")
            header("Authorization", "Bearer $token")
        } else {
            println("[ApiClient] No token available for auth header")
        }
    }

    /**
     * Close the HTTP client and release resources
     */
    fun close() {
        httpClient.close()
    }
}
