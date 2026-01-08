package com.bakersmate.shared.dto.auth
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class ForgotPasswordResponse(
    val message: String,
    val resetToken: String? = null,
    val tokenExpiry: String? = null
)
