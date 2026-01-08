package com.bakersmate.shared.storage

import android.content.Context
import android.content.SharedPreferences
import com.bakersmate.shared.dto.auth.User
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json

/**
 * Android implementation of SecureStorage using SharedPreferences.
 *
 * For production applications, consider using EncryptedSharedPreferences
 * for enhanced security of sensitive data like tokens.
 *
 * @param context Android application context
 */
actual class SecureStorage(context: Context) {
    private val sharedPreferences: SharedPreferences = context.getSharedPreferences(
        PREFS_NAME,
        Context.MODE_PRIVATE
    )

    private val json = Json {
        ignoreUnknownKeys = true
        encodeDefaults = true
    }

    actual fun saveToken(token: String) {
        sharedPreferences.edit().putString(KEY_TOKEN, token).apply()
    }

    actual fun getToken(): String? {
        return sharedPreferences.getString(KEY_TOKEN, null)
    }

    actual fun saveUser(user: User) {
        val userJson = json.encodeToString(user)
        sharedPreferences.edit().putString(KEY_USER, userJson).apply()
    }

    actual fun getUser(): User? {
        val userJson = sharedPreferences.getString(KEY_USER, null) ?: return null
        return try {
            json.decodeFromString<User>(userJson)
        } catch (e: Exception) {
            null
        }
    }

    actual fun clear() {
        sharedPreferences.edit()
            .remove(KEY_TOKEN)
            .remove(KEY_USER)
            .apply()
    }

    companion object {
        private const val PREFS_NAME = "bakersmate_secure_storage"
        private const val KEY_TOKEN = "auth_token"
        private const val KEY_USER = "user_data"
    }
}
