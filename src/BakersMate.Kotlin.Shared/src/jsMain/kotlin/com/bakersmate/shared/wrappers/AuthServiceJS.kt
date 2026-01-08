package com.bakersmate.shared.wrappers

import com.bakersmate.shared.dto.auth.*
import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.services.AuthService
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.promise
import kotlin.js.JsExport
import kotlin.js.Promise

/**
 * JavaScript wrapper for AuthService
 * Exposes suspend functions as Promise-returning functions with full type safety
 *
 * All DTOs are @JsExport annotated, so they are automatically converted to
 * JavaScript objects with proper TypeScript definitions
 */
@JsExport
class AuthServiceJS(private val service: AuthService) {

    /**
     * Login with email and password
     * @return Promise resolving to ApiResponse<LoginResponse> with full type safety
     */
    fun login(request: LoginRequest): Promise<ApiResponse<LoginResponse>> = GlobalScope.promise {
        service.login(request)
    }

    /**
     * Register a new user account
     * @return Promise resolving to ApiResponse<RegisterResponse> with full type safety
     */
    fun register(request: RegisterRequest): Promise<ApiResponse<RegisterResponse>> = GlobalScope.promise {
        service.register(request)
    }

    /**
     * Logout the current user
     * @return Promise resolving to ApiResponse<LogoutResponse> with full type safety
     */
    fun logout(): Promise<ApiResponse<LogoutResponse>> = GlobalScope.promise {
        service.logout()
    }

    /**
     * Request a password reset email
     * @return Promise resolving to ApiResponse<ForgotPasswordResponse> with full type safety
     */
    fun forgotPassword(request: ForgotPasswordRequest): Promise<ApiResponse<ForgotPasswordResponse>> = GlobalScope.promise {
        service.forgotPassword(request)
    }

    /**
     * Reset password using reset token
     * @return Promise resolving to ApiResponse<ResetPasswordResponse> with full type safety
     */
    fun resetPassword(request: ResetPasswordRequest): Promise<ApiResponse<ResetPasswordResponse>> = GlobalScope.promise {
        service.resetPassword(request)
    }

    /**
     * Get the current authenticated user
     * @return User object or null if not authenticated
     */
    fun getCurrentUser(): User? {
        return service.getCurrentUser()
    }

    /**
     * Check if a user is currently authenticated
     * @return true if authenticated, false otherwise
     */
    fun isAuthenticated(): Boolean {
        return service.isAuthenticated
    }

    /**
     * Get the current authentication token
     * @return JWT token string or null if not authenticated
     */
    fun getToken(): String? {
        return service.getToken()
    }
}
