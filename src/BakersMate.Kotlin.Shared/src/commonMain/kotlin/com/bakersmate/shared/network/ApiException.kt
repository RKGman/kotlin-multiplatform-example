package com.bakersmate.shared.network

/**
 * Exception thrown when an API request fails
 *
 * @param message The error message
 * @param statusCode The HTTP status code if available
 * @param cause The underlying exception that caused this error
 */
class ApiException(
    message: String,
    val statusCode: Int? = null,
    cause: Throwable? = null
) : Exception(message, cause) {
    override fun toString(): String {
        return if (statusCode != null) {
            "ApiException(statusCode=$statusCode, message=$message)"
        } else {
            "ApiException(message=$message)"
        }
    }
}
