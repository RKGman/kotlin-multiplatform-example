package com.bakersmate.shared.dto.auth
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class LoginRequest(
    val email: String,
    val password: String,
    val rememberMe: Boolean
)
