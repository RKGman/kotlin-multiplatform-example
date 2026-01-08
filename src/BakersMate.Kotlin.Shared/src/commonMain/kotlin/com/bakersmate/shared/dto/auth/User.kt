package com.bakersmate.shared.dto.auth
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class User(
    val userId: String,
    val email: String,
    val token: String
)
