package com.bakersmate.shared.dto.orders
import kotlin.js.JsExport

import kotlinx.serialization.Serializable

@Serializable
@JsExport
data class Order(
    val orderId: String,
    val customerName: String,
    val customerPhone: String,
    val customerEmail: String,
    val productId: String? = null,
    val productType: String,
    val quantity: Int,
    val requestedDeliveryDate: String,
    val estimatedStartDate: String,
    val status: String,
    val notes: String? = null,
    val createdDate: String,
    val updatedDate: String,
    val message: String? = null
)
