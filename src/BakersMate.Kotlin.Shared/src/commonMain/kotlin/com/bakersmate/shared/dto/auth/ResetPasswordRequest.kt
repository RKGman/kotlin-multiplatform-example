package com.bakersmate.shared.dto.auth
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class ResetPasswordRequest(
    val token: String,
    val newPassword: String
)
