package com.bakersmate.shared.storage

import com.bakersmate.shared.dto.auth.User
import kotlinx.browser.localStorage
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json
import kotlin.js.JsExport

/**
 * JavaScript/Web implementation of SecureStorage using localStorage.
 *
 * Note: localStorage is not encrypted. For production applications,
 * consider additional security measures for sensitive data.
 */
@JsExport
actual class SecureStorage {
    private val json = Json {
        ignoreUnknownKeys = true
        encodeDefaults = true
    }

    actual fun saveToken(token: String) {
        localStorage.setItem(KEY_TOKEN, token)
    }

    actual fun getToken(): String? {
        return localStorage.getItem(KEY_TOKEN)
    }

    actual fun saveUser(user: User) {
        val userJson = json.encodeToString(user)
        localStorage.setItem(KEY_USER, userJson)
    }

    actual fun getUser(): User? {
        val userJson = localStorage.getItem(KEY_USER) ?: return null
        return try {
            json.decodeFromString<User>(userJson)
        } catch (e: Exception) {
            null
        }
    }

    actual fun clear() {
        localStorage.removeItem(KEY_TOKEN)
        localStorage.removeItem(KEY_USER)
    }

    companion object {
        private const val KEY_TOKEN = "bakersmate_auth_token"
        private const val KEY_USER = "bakersmate_user_data"
    }
}
