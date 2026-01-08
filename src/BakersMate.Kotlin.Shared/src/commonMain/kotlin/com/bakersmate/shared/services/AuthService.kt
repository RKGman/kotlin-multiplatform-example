package com.bakersmate.shared.services

import com.bakersmate.shared.dto.auth.*
import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.storage.SecureStorage
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow

/**
 * Authentication service for managing user authentication and session state
 *
 * This service handles all authentication operations and maintains the current user state
 * across all platforms. It automatically persists authentication tokens and user data
 * to secure storage.
 *
 * @param apiClient The API client for making HTTP requests
 * @param storage The secure storage for persisting tokens and user data
 */
class AuthService(
    private val apiClient: ApiClient,
    private val storage: SecureStorage
) {
    // Private mutable state flow for internal updates
    private val _currentUser = MutableStateFlow<User?>(null)

    /**
     * Observable state flow of the currently authenticated user
     * Emits null when no user is authenticated
     */
    val currentUser: StateFlow<User?> = _currentUser.asStateFlow()

    /**
     * Check if a user is currently authenticated
     */
    val isAuthenticated: Boolean
        get() = _currentUser.value != null && storage.getToken() != null

    init {
        // Initialize current user from storage on service creation
        loadUserFromStorage()
    }

    /**
     * Register a new user account
     *
     * On successful registration, the user is automatically logged in and
     * the token and user data are persisted to secure storage.
     *
     * @param request Registration request with email, password, and user details
     * @return ApiResponse containing the registration result with user and token
     */
    suspend fun register(request: RegisterRequest): ApiResponse<RegisterResponse> {
        val response = apiClient.post<RegisterResponse, RegisterRequest>(
            endpoint = "/api/auth/register",
            body = request
        )

        // If registration successful, automatically save token and user
        if (response.success && response.data != null) {
            val user = User(
                userId = response.data.userId,
                email = response.data.email,
                token = response.data.token
            )
            saveAuthData(response.data.token, user)
        }

        return response
    }

    /**
     * Log in an existing user
     *
     * On successful login, the token and user data are persisted to secure storage
     * and the currentUser state is updated.
     *
     * @param request Login request with email and password
     * @return ApiResponse containing the login result with user and token
     */
    suspend fun login(request: LoginRequest): ApiResponse<LoginResponse> {
        val response = apiClient.post<LoginResponse, LoginRequest>(
            endpoint = "/api/auth/login",
            body = request
        )

        // If login successful, save token and user
        if (response.success && response.data != null) {
            val user = User(
                userId = response.data.userId,
                email = response.data.email,
                token = response.data.token
            )
            saveAuthData(response.data.token, user)
        }

        return response
    }

    /**
     * Log out the current user
     *
     * Clears the authentication token and user data from secure storage
     * and resets the currentUser state to null.
     *
     * @return ApiResponse indicating logout success
     */
    suspend fun logout(): ApiResponse<LogoutResponse> {
        // Call logout endpoint (may fail if offline, but we still clear local data)
        val response = apiClient.post<LogoutResponse, Map<String, String>>(
            endpoint = "/api/auth/logout",
            body = emptyMap<String, String>()
        )

        // Always clear local auth data, regardless of API response
        clearAuthData()

        return response
    }

    /**
     * Request a password reset email
     *
     * Sends a password reset link to the specified email address.
     *
     * @param request Forgot password request with email address
     * @return ApiResponse indicating if the reset email was sent
     */
    suspend fun forgotPassword(request: ForgotPasswordRequest): ApiResponse<ForgotPasswordResponse> {
        return apiClient.post<ForgotPasswordResponse, ForgotPasswordRequest>(
            endpoint = "/api/auth/forgot-password",
            body = request
        )
    }

    /**
     * Reset password using a reset token
     *
     * Resets the user's password using the token from the reset email.
     *
     * @param request Reset password request with token and new password
     * @return ApiResponse indicating if the password was reset successfully
     */
    suspend fun resetPassword(request: ResetPasswordRequest): ApiResponse<ResetPasswordResponse> {
        return apiClient.post<ResetPasswordResponse, ResetPasswordRequest>(
            endpoint = "/api/auth/reset-password",
            body = request
        )
    }

    /**
     * Get the current authentication token
     *
     * @return The current JWT token or null if not authenticated
     */
    fun getToken(): String? {
        return storage.getToken()
    }

    /**
     * Get the current user
     *
     * @return The current user or null if not authenticated
     */
    fun getCurrentUser(): User? {
        return _currentUser.value
    }

    /**
     * Refresh the current user from storage
     *
     * Useful for reloading user data after app restart or when storage is updated externally
     */
    fun refreshUser() {
        loadUserFromStorage()
    }

    /**
     * Save authentication data to secure storage and update state
     *
     * @param token JWT authentication token
     * @param user User information
     */
    private fun saveAuthData(token: String, user: User) {
        storage.saveToken(token)
        storage.saveUser(user)
        _currentUser.value = user
    }

    /**
     * Clear authentication data from secure storage and reset state
     */
    private fun clearAuthData() {
        storage.clear()
        _currentUser.value = null
    }

    /**
     * Load user from secure storage and update current user state
     */
    private fun loadUserFromStorage() {
        val user = storage.getUser()
        val token = storage.getToken()

        // Only set current user if both user and token exist
        _currentUser.value = if (user != null && token != null) user else null
    }
}
