package com.bakersmate.shared.storage

import com.bakersmate.shared.dto.auth.User
import kotlinx.cinterop.ExperimentalForeignApi
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json
import platform.Foundation.NSUserDefaults

/**
 * iOS implementation of SecureStorage using NSUserDefaults.
 *
 * For production applications, consider using Keychain Services
 * for enhanced security of sensitive data like tokens.
 */
@OptIn(ExperimentalForeignApi::class)
actual class SecureStorage {
    private val userDefaults = NSUserDefaults.standardUserDefaults

    private val json = Json {
        ignoreUnknownKeys = true
        encodeDefaults = true
    }

    actual fun saveToken(token: String) {
        userDefaults.setObject(token, KEY_TOKEN)
        userDefaults.synchronize()
    }

    actual fun getToken(): String? {
        return userDefaults.stringForKey(KEY_TOKEN)
    }

    actual fun saveUser(user: User) {
        val userJson = json.encodeToString(user)
        userDefaults.setObject(userJson, KEY_USER)
        userDefaults.synchronize()
    }

    actual fun getUser(): User? {
        val userJson = userDefaults.stringForKey(KEY_USER) ?: return null
        return try {
            json.decodeFromString<User>(userJson)
        } catch (e: Exception) {
            null
        }
    }

    actual fun clear() {
        userDefaults.removeObjectForKey(KEY_TOKEN)
        userDefaults.removeObjectForKey(KEY_USER)
        userDefaults.synchronize()
    }

    companion object {
        private const val KEY_TOKEN = "bakersmate_auth_token"
        private const val KEY_USER = "bakersmate_user_data"
    }
}
