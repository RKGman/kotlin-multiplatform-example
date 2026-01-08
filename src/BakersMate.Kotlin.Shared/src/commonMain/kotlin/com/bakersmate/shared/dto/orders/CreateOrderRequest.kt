package com.bakersmate.shared.dto.orders
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class CreateOrderRequest(
    val customerName: String,
    val customerPhone: String,
    val customerEmail: String,
    val productId: String,
    val quantity: Int,
    val requestedDeliveryDate: String,
    val notes: String? = null
)
