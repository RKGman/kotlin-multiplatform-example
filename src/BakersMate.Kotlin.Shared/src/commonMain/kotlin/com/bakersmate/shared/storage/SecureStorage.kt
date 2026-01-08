package com.bakersmate.shared.storage

import com.bakersmate.shared.dto.auth.User

/**
 * Platform-specific secure storage interface for persisting authentication tokens and user data.
 *
 * Implementations:
 * - Android: Uses SharedPreferences (or EncryptedSharedPreferences for enhanced security)
 * - iOS: Uses NSUserDefaults (or Keychain for sensitive data)
 * - JS/Web: Uses localStorage
 */
expect class SecureStorage {
    /**
     * Save authentication token to secure storage.
     * @param token JWT authentication token
     */
    fun saveToken(token: String)

    /**
     * Retrieve authentication token from secure storage.
     * @return JWT token or null if not found
     */
    fun getToken(): String?

    /**
     * Save user data to secure storage.
     * @param user User object containing user information
     */
    fun saveUser(user: User)

    /**
     * Retrieve user data from secure storage.
     * @return User object or null if not found
     */
    fun getUser(): User?

    /**
     * Clear all stored data (token and user).
     * Used during logout.
     */
    fun clear()
}
