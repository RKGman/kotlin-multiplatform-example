package com.bakersmate.shared.dto.auth
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class ResetPasswordResponse(
    val userId: String,
    val email: String,
    val token: String,
    val expiresInHours: Int,
    val message: String
)
