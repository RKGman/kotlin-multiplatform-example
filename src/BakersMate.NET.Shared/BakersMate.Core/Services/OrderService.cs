using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BakersMate.Core.Models.Common;
using BakersMate.Core.Models.Orders;
using BakersMate.Core.Network;

namespace BakersMate.Core.Services;

/// <summary>
/// Service for managing orders with CRUD operations and status management
/// </summary>
public class OrderService
{
    private readonly ApiClient _apiClient;

    /// <summary>
    /// Initialize OrderService with dependencies
    /// </summary>
    /// <param name="apiClient">API client for HTTP requests</param>
    public OrderService(ApiClient apiClient)
    {
        _apiClient = apiClient ?? throw new ArgumentNullException(nameof(apiClient));
    }

    /// <summary>
    /// Get all orders for the current user
    /// </summary>
    /// <returns>API response with list of orders</returns>
    public async Task<ApiResponse<List<Order>>> GetOrdersAsync()
    {
        return await _apiClient.GetAsync<List<Order>>("/api/orders");
    }

    /// <summary>
    /// Get orders filtered by status
    /// </summary>
    /// <param name="status">Order status to filter by</param>
    /// <returns>API response with filtered list of orders</returns>
    public async Task<ApiResponse<List<Order>>> GetOrdersByStatusAsync(OrderStatus status)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "status", status.ToString() }
        };
        return await _apiClient.GetAsync<List<Order>>("/api/orders", queryParams);
    }

    /// <summary>
    /// Get orders filtered by product
    /// </summary>
    /// <param name="productId">Product ID to filter by</param>
    /// <returns>API response with filtered list of orders</returns>
    public async Task<ApiResponse<List<Order>>> GetOrdersByProductAsync(Guid productId)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "productId", productId.ToString() }
        };
        return await _apiClient.GetAsync<List<Order>>("/api/orders", queryParams);
    }

    /// <summary>
    /// Get a specific order by ID
    /// </summary>
    /// <param name="orderId">Order ID</param>
    /// <returns>API response with order details</returns>
    public async Task<ApiResponse<Order>> GetOrderByIdAsync(Guid orderId)
    {
        return await _apiClient.GetAsync<Order>($"/api/orders/{orderId}");
    }

    /// <summary>
    /// Create a new order
    /// </summary>
    /// <param name="request">Create order request</param>
    /// <returns>API response with created order</returns>
    public async Task<ApiResponse<Order>> CreateOrderAsync(CreateOrderRequest request)
    {
        return await _apiClient.PostAsync<Order>("/api/orders", request);
    }

    /// <summary>
    /// Update an existing order
    /// </summary>
    /// <param name="orderId">Order ID to update</param>
    /// <param name="request">Update order request</param>
    /// <returns>API response with updated order</returns>
    public async Task<ApiResponse<Order>> UpdateOrderAsync(Guid orderId, UpdateOrderRequest request)
    {
        return await _apiClient.PutAsync<Order>($"/api/orders/{orderId}", request);
    }

    /// <summary>
    /// Delete an order
    /// </summary>
    /// <param name="orderId">Order ID to delete</param>
    /// <returns>API response with deletion result</returns>
    public async Task<ApiResponse<object>> DeleteOrderAsync(Guid orderId)
    {
        return await _apiClient.DeleteAsync<object>($"/api/orders/{orderId}");
    }

    /// <summary>
    /// Start an order (change status to InProgress)
    /// </summary>
    /// <param name="orderId">Order ID to start</param>
    /// <returns>API response with updated order</returns>
    public async Task<ApiResponse<Order>> StartOrderAsync(Guid orderId)
    {
        return await _apiClient.PatchAsync<Order>($"/api/orders/{orderId}/start");
    }

    /// <summary>
    /// Complete an order (change status to Completed)
    /// </summary>
    /// <param name="orderId">Order ID to complete</param>
    /// <returns>API response with updated order</returns>
    public async Task<ApiResponse<Order>> CompleteOrderAsync(Guid orderId)
    {
        return await _apiClient.PatchAsync<Order>($"/api/orders/{orderId}/complete");
    }

    /// <summary>
    /// Cancel an order (change status to Cancelled)
    /// </summary>
    /// <param name="orderId">Order ID to cancel</param>
    /// <returns>API response with updated order</returns>
    public async Task<ApiResponse<Order>> CancelOrderAsync(Guid orderId)
    {
        return await _apiClient.PatchAsync<Order>($"/api/orders/{orderId}/cancel");
    }

    /// <summary>
    /// Revert an order to previous status
    /// </summary>
    /// <param name="orderId">Order ID to revert</param>
    /// <returns>API response with updated order</returns>
    public async Task<ApiResponse<Order>> RevertOrderAsync(Guid orderId)
    {
        return await _apiClient.PatchAsync<Order>($"/api/orders/{orderId}/revert");
    }
}
