package com.bakersmate.shared.services

import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.orders.CreateOrderRequest
import com.bakersmate.shared.dto.orders.Order
import com.bakersmate.shared.dto.orders.UpdateOrderRequest
import com.bakersmate.shared.network.ApiClient

/**
 * Order management service for CRUD operations and order status management
 *
 * This service handles all order-related operations including creating, reading,
 * updating orders, and managing order status transitions (start, complete, cancel, revert).
 * All operations require authentication and use the token from AuthService.
 *
 * @param apiClient The API client for making authenticated HTTP requests
 */
class OrderService(
    private val apiClient: ApiClient
) {
    /**
     * Get all orders for the authenticated user
     *
     * Optionally filter orders by customer name search query.
     *
     * @param searchQuery Optional search string to filter orders by customer name (case-insensitive)
     * @return ApiResponse containing list of orders
     */
    suspend fun getAllOrders(searchQuery: String? = null): ApiResponse<List<Order>> {
        val queryParams = if (searchQuery != null) {
            mapOf("search" to searchQuery)
        } else {
            emptyMap()
        }

        return apiClient.get(
            endpoint = "/api/orders",
            queryParams = queryParams
        )
    }

    /**
     * Get a specific order by ID
     *
     * @param orderId The unique identifier of the order
     * @return ApiResponse containing the order details
     */
    suspend fun getOrderById(orderId: String): ApiResponse<Order> {
        return apiClient.get(
            endpoint = "/api/orders/$orderId"
        )
    }

    /**
     * Create a new order
     *
     * @param request The order creation request with customer details, product, and delivery date
     * @return ApiResponse containing the created order
     */
    suspend fun createOrder(request: CreateOrderRequest): ApiResponse<Order> {
        return apiClient.post<Order, CreateOrderRequest>(
            endpoint = "/api/orders",
            body = request
        )
    }

    /**
     * Update an existing order
     *
     * @param orderId The unique identifier of the order to update
     * @param request The order update request with modified fields
     * @return ApiResponse containing the updated order
     */
    suspend fun updateOrder(orderId: String, request: UpdateOrderRequest): ApiResponse<Order> {
        return apiClient.put<Order, UpdateOrderRequest>(
            endpoint = "/api/orders/$orderId",
            body = request
        )
    }

    /**
     * Start an order (change status to InProgress)
     *
     * Marks an order as in progress, indicating work has begun.
     *
     * @param orderId The unique identifier of the order to start
     * @return ApiResponse containing the updated order
     */
    suspend fun startOrder(orderId: String): ApiResponse<Order> {
        return apiClient.patch(
            endpoint = "/api/orders/$orderId/inprogress"
        )
    }

    /**
     * Mark an order as complete
     *
     * Marks an order as completed, indicating all work is finished.
     *
     * @param orderId The unique identifier of the order to complete
     * @return ApiResponse containing the updated order
     */
    suspend fun markOrderAsComplete(orderId: String): ApiResponse<Order> {
        return apiClient.patch(
            endpoint = "/api/orders/$orderId/complete"
        )
    }

    /**
     * Cancel an order
     *
     * Marks an order as cancelled, indicating it will not be fulfilled.
     *
     * @param orderId The unique identifier of the order to cancel
     * @return ApiResponse containing the updated order
     */
    suspend fun cancelOrder(orderId: String): ApiResponse<Order> {
        return apiClient.patch(
            endpoint = "/api/orders/$orderId/cancel"
        )
    }

    /**
     * Revert an order back to Pending status
     *
     * Returns an order to pending status, useful for undoing status changes.
     *
     * @param orderId The unique identifier of the order to revert
     * @return ApiResponse containing the updated order
     */
    suspend fun revertToPending(orderId: String): ApiResponse<Order> {
        return apiClient.patch(
            endpoint = "/api/orders/$orderId/pending"
        )
    }

    /**
     * Delete an order
     *
     * Permanently removes an order from the system.
     *
     * @param orderId The unique identifier of the order to delete
     * @return ApiResponse indicating deletion success
     */
    suspend fun deleteOrder(orderId: String): ApiResponse<Order> {
        return apiClient.delete(
            endpoint = "/api/orders/$orderId"
        )
    }
}
