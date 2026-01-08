using BakersMate.Domain.DTOs;

namespace BakersMate.Domain.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request, Guid userId);
    Task<ApiResponse<OrderResponse>> GetOrderByIdAsync(Guid orderId, Guid userId);
    Task<ApiResponse<List<OrderResponse>>> GetAllOrdersAsync(Guid userId, string? searchQuery = null);
    Task<ApiResponse<OrderResponse>> UpdateOrderAsync(Guid orderId, UpdateOrderRequest request, Guid userId);
    Task<ApiResponse<OrderResponse>> MarkOrderAsInProgressAsync(Guid orderId, Guid userId);
    Task<ApiResponse<OrderResponse>> MarkOrderAsCompleteAsync(Guid orderId, Guid userId);
    Task<ApiResponse<OrderResponse>> CancelOrderAsync(Guid orderId, Guid userId);
    Task<ApiResponse<OrderResponse>> RevertToPendingAsync(Guid orderId, Guid userId);
}
