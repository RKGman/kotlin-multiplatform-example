package com.bakersmate.shared.wrappers

import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.orders.CreateOrderRequest
import com.bakersmate.shared.dto.orders.Order
import com.bakersmate.shared.dto.orders.UpdateOrderRequest
import com.bakersmate.shared.services.OrderService
import kotlinx.coroutines.GlobalScope
import kotlinx.coroutines.promise
import kotlin.js.JsExport
import kotlin.js.Promise

/**
 * JavaScript wrapper for OrderService
 * Exposes suspend functions as Promise-returning functions with full type safety
 *
 * All DTOs are @JsExport annotated, so they are automatically converted to
 * JavaScript objects with proper TypeScript definitions
 */
@JsExport
class OrderServiceJS(private val service: OrderService) {

    /**
     * Get all orders with optional search filtering
     * @return Promise resolving to ApiResponse<List<Order>> with full type safety
     */
    fun getAllOrders(searchQuery: String? = null): Promise<ApiResponse<List<Order>>> = GlobalScope.promise {
        service.getAllOrders(searchQuery)
    }

    /**
     * Get a single order by ID
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun getOrderById(orderId: String): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.getOrderById(orderId)
    }

    /**
     * Create a new order
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun createOrder(request: CreateOrderRequest): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.createOrder(request)
    }

    /**
     * Update an existing order
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun updateOrder(orderId: String, request: UpdateOrderRequest): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.updateOrder(orderId, request)
    }

    /**
     * Start processing an order
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun startOrder(orderId: String): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.startOrder(orderId)
    }

    /**
     * Mark an order as complete
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun markOrderAsComplete(orderId: String): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.markOrderAsComplete(orderId)
    }

    /**
     * Cancel an order
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun cancelOrder(orderId: String): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.cancelOrder(orderId)
    }

    /**
     * Revert an order to pending status
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun revertToPending(orderId: String): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.revertToPending(orderId)
    }

    /**
     * Delete an order
     * @return Promise resolving to ApiResponse<Order> with full type safety
     */
    fun deleteOrder(orderId: String): Promise<ApiResponse<Order>> = GlobalScope.promise {
        service.deleteOrder(orderId)
    }

    /**
     * Helper function to create CreateOrderRequest from JavaScript values
     */
    fun createOrderRequest(
        customerName: String,
        customerPhone: String,
        customerEmail: String,
        productId: String,
        quantity: Int,
        requestedDeliveryDate: String,
        notes: String?
    ): CreateOrderRequest {
        return CreateOrderRequest(
            customerName = customerName,
            customerPhone = customerPhone,
            customerEmail = customerEmail,
            productId = productId,
            quantity = quantity,
            requestedDeliveryDate = requestedDeliveryDate,
            notes = notes
        )
    }

    /**
     * Helper function to create UpdateOrderRequest from JavaScript values
     */
    fun updateOrderRequest(
        customerName: String,
        customerPhone: String,
        customerEmail: String,
        productId: String,
        quantity: Int,
        requestedDeliveryDate: String,
        notes: String
    ): UpdateOrderRequest {
        return UpdateOrderRequest(
            customerName = customerName,
            customerPhone = customerPhone,
            customerEmail = customerEmail,
            productId = productId,
            quantity = quantity,
            requestedDeliveryDate = requestedDeliveryDate,
            notes = notes
        )
    }
}
