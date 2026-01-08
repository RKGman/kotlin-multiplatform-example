using System.Text.Json;
using BakersMate.Data;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Entities;
using BakersMate.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BakersMate.Core.Services;

public class OrderService : IOrderService
{
    private readonly BakersMateDbContext _context;
    private readonly ILogger<OrderService> _logger;
    private readonly IScheduleCalculator _scheduleCalculator;

    public OrderService(
        BakersMateDbContext context,
        ILogger<OrderService> logger,
        IScheduleCalculator scheduleCalculator)
    {
        _context = context;
        _logger = logger;
        _scheduleCalculator = scheduleCalculator;
    }

    public async Task<ApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request, Guid userId)
    {
        try
        {
            // Validate the request
            var validationErrors = ValidateOrderRequest(request);
            if (validationErrors.Any())
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order validation failed",
                    validationErrors
                );
            }

            // Load the product template with steps
            var product = await _context.Products
                .Include(p => p.Steps)
                .FirstOrDefaultAsync(p => p.Id == request.ProductId && p.IsActive);

            if (product == null)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Invalid product",
                    new List<string> { "The selected product template does not exist or is no longer available" }
                );
            }

            // Use product name as ProductType if not provided
            var productType = string.IsNullOrWhiteSpace(request.ProductType)
                ? product.ProductName
                : request.ProductType;

            // Calculate schedule using the template-aware calculator
            var scheduleResult = await _scheduleCalculator.CalculateScheduleAsync(
                request.ProductId,
                request.RequestedDeliveryDate
            );

            // Check if delivery date is feasible
            if (!scheduleResult.IsFeasible)
            {
                var earliestDelivery = DateTime.UtcNow.Add(scheduleResult.TotalDuration);
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Delivery date is too soon",
                    new List<string>
                    {
                        $"The requested delivery date requires starting {scheduleResult.EstimatedStartDate:yyyy-MM-dd HH:mm}, which has already passed.",
                        $"This product requires {scheduleResult.TotalDuration.TotalHours:F1} hours of preparation time.",
                        $"Earliest possible delivery date is {earliestDelivery:yyyy-MM-dd HH:mm}"
                    }
                );
            }

            // Create product template snapshot
            var snapshot = new ProductTemplateSnapshot
            {
                ProductId = product.Id,
                ProductName = product.ProductName,
                Category = product.Category,
                YieldDescription = product.YieldDescription,
                DefaultBatchCapacity = product.DefaultBatchCapacity,
                SnapshotDate = DateTime.UtcNow,
                Steps = product.Steps
                    .OrderBy(s => s.StepOrder)
                    .Select(s => new ProductStepResponse
                    {
                        StepId = s.Id,
                        StepOrder = s.StepOrder,
                        StepName = s.StepName,
                        DurationHours = s.DurationHours,
                        DurationMinutes = s.DurationMinutes,
                        IsActiveWork = s.IsActiveWork,
                        TemperatureMin = s.TemperatureMin,
                        TemperatureMax = s.TemperatureMax,
                        EquipmentNeeded = s.EquipmentNeeded,
                        EquipmentCapacity = s.EquipmentCapacity,
                        Instructions = s.Instructions
                    })
                    .ToList()
            };

            // Serialize snapshot to JSON
            var snapshotJson = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions
            {
                WriteIndented = false
            });

            // Create the order entity
            var order = new Order
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CustomerName = request.CustomerName.Trim(),
                CustomerPhone = request.CustomerPhone.Trim(),
                CustomerEmail = request.CustomerEmail.Trim().ToLowerInvariant(),
                ProductType = productType,
                ProductId = request.ProductId,
                ProductSnapshotJson = snapshotJson,
                Quantity = request.Quantity,
                RequestedDeliveryDate = request.RequestedDeliveryDate,
                EstimatedStartDate = scheduleResult.EstimatedStartDate,
                Status = OrderStatus.Pending,
                Notes = request.Notes?.Trim() ?? string.Empty,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow
            };

            // Save to database
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} created successfully for user {UserId}", order.Id, userId);

            // Return response
            var response = MapToOrderResponse(order);
            response.Message = "Order created successfully";

            return ApiResponse<OrderResponse>.SuccessResponse(response, "Order created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating order for user {UserId}", userId);
            return ApiResponse<OrderResponse>.ErrorResponse(
                "Failed to create order",
                new List<string> { "An unexpected error occurred while creating the order" }
            );
        }
    }

    public async Task<ApiResponse<OrderResponse>> GetOrderByIdAsync(Guid orderId, Guid userId)
    {
        try
        {
            var order = await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order not found",
                    new List<string> { "The requested order does not exist or you do not have permission to view it" }
                );
            }

            var response = MapToOrderResponse(order);
            return ApiResponse<OrderResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving order {OrderId} for user {UserId}", orderId, userId);
            return ApiResponse<OrderResponse>.ErrorResponse(
                "Failed to retrieve order",
                new List<string> { "An unexpected error occurred while retrieving the order" }
            );
        }
    }

    public async Task<ApiResponse<List<OrderResponse>>> GetAllOrdersAsync(Guid userId, string? searchQuery = null)
    {
        try
        {
            var query = _context.Orders
                .Where(o => o.UserId == userId);

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                var trimmedSearch = searchQuery.Trim();
                query = query.Where(o => o.CustomerName.Contains(trimmedSearch));
            }

            var orders = await query
                .OrderBy(o => o.RequestedDeliveryDate)
                .ToListAsync();

            var responses = orders.Select(MapToOrderResponse).ToList();

            _logger.LogInformation(
                "Retrieved {OrderCount} orders for user {UserId} with search query: {SearchQuery}",
                responses.Count,
                userId,
                searchQuery ?? "none"
            );

            return ApiResponse<List<OrderResponse>>.SuccessResponse(responses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving orders for user {UserId} with search query: {SearchQuery}", userId, searchQuery);
            return ApiResponse<List<OrderResponse>>.ErrorResponse(
                "Failed to retrieve orders",
                new List<string> { "An unexpected error occurred while retrieving orders" }
            );
        }
    }

    public async Task<ApiResponse<OrderResponse>> UpdateOrderAsync(Guid orderId, UpdateOrderRequest request, Guid userId)
    {
        try
        {
            // Validate the request
            var validationErrors = ValidateUpdateOrderRequest(request);
            if (validationErrors.Any())
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order validation failed",
                    validationErrors
                );
            }

            // Find the existing order
            var order = await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order not found",
                    new List<string> { "The requested order does not exist or you do not have permission to update it" }
                );
            }

            // Determine which product to use for schedule calculation
            var productIdForSchedule = request.ProductId != Guid.Empty ? request.ProductId : order.ProductId ?? Guid.Empty;

            // Ensure we have a valid ProductId
            if (productIdForSchedule == Guid.Empty)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Invalid product",
                    new List<string> { "A valid product must be specified for the order" }
                );
            }

            var productType = request.ProductType;
            string? snapshotJson = null;

            // If ProductId is being changed, load new product and create snapshot
            if (request.ProductId != Guid.Empty && request.ProductId != order.ProductId)
            {
                var product = await _context.Products
                    .Include(p => p.Steps)
                    .FirstOrDefaultAsync(p => p.Id == request.ProductId && p.IsActive);

                if (product == null)
                {
                    return ApiResponse<OrderResponse>.ErrorResponse(
                        "Invalid product",
                        new List<string> { "The selected product template does not exist or is no longer available" }
                    );
                }

                // Use product name as ProductType if not provided
                productType = string.IsNullOrWhiteSpace(request.ProductType)
                    ? product.ProductName
                    : request.ProductType;

                // Create new snapshot for the new product
                var snapshot = new ProductTemplateSnapshot
                {
                    ProductId = product.Id,
                    ProductName = product.ProductName,
                    Category = product.Category,
                    YieldDescription = product.YieldDescription,
                    DefaultBatchCapacity = product.DefaultBatchCapacity,
                    SnapshotDate = DateTime.UtcNow,
                    Steps = product.Steps
                        .OrderBy(s => s.StepOrder)
                        .Select(s => new ProductStepResponse
                        {
                            StepId = s.Id,
                            StepOrder = s.StepOrder,
                            StepName = s.StepName,
                            DurationHours = s.DurationHours,
                            DurationMinutes = s.DurationMinutes,
                            IsActiveWork = s.IsActiveWork,
                            TemperatureMin = s.TemperatureMin,
                            TemperatureMax = s.TemperatureMax,
                            EquipmentNeeded = s.EquipmentNeeded,
                            EquipmentCapacity = s.EquipmentCapacity,
                            Instructions = s.Instructions
                        })
                        .ToList()
                };

                snapshotJson = JsonSerializer.Serialize(snapshot, new JsonSerializerOptions
                {
                    WriteIndented = false
                });
            }
            else if (string.IsNullOrWhiteSpace(productType))
            {
                productType = order.ProductType; // Keep existing if not provided
            }

            // Calculate schedule using the template-aware calculator
            var scheduleResult = await _scheduleCalculator.CalculateScheduleAsync(
                productIdForSchedule,
                request.RequestedDeliveryDate
            );

            // Check if new delivery date is feasible
            if (!scheduleResult.IsFeasible)
            {
                var earliestDelivery = DateTime.UtcNow.Add(scheduleResult.TotalDuration);
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Delivery date is too soon",
                    new List<string>
                    {
                        $"The requested delivery date requires starting {scheduleResult.EstimatedStartDate:yyyy-MM-dd HH:mm}, which has already passed.",
                        $"This product requires {scheduleResult.TotalDuration.TotalHours:F1} hours of preparation time.",
                        $"Earliest possible delivery date is {earliestDelivery:yyyy-MM-dd HH:mm}"
                    }
                );
            }

            // Update order fields
            order.CustomerName = request.CustomerName.Trim();
            order.CustomerPhone = request.CustomerPhone.Trim();
            order.CustomerEmail = request.CustomerEmail.Trim().ToLowerInvariant();
            order.ProductType = productType;
            if (request.ProductId != Guid.Empty)
            {
                order.ProductId = request.ProductId;
            }
            if (snapshotJson != null)
            {
                order.ProductSnapshotJson = snapshotJson;
            }
            order.Quantity = request.Quantity;
            order.RequestedDeliveryDate = request.RequestedDeliveryDate;
            order.EstimatedStartDate = scheduleResult.EstimatedStartDate;
            order.Notes = request.Notes?.Trim() ?? string.Empty;
            order.UpdatedDate = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} updated successfully for user {UserId}", orderId, userId);

            // Return response
            var response = MapToOrderResponse(order);
            response.Message = "Order updated successfully";

            return ApiResponse<OrderResponse>.SuccessResponse(response, "Order updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating order {OrderId} for user {UserId}", orderId, userId);
            return ApiResponse<OrderResponse>.ErrorResponse(
                "Failed to update order",
                new List<string> { "An unexpected error occurred while updating the order" }
            );
        }
    }

    public async Task<ApiResponse<OrderResponse>> MarkOrderAsInProgressAsync(Guid orderId, Guid userId)
    {
        try
        {
            // Find the existing order
            var order = await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order not found",
                    new List<string> { "The requested order does not exist or you do not have permission to update it" }
                );
            }

            // Check if order is already in progress
            if (order.Status == OrderStatus.InProgress)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order already in progress",
                    new List<string> { "This order is already marked as in progress" }
                );
            }

            // Check if order is completed
            if (order.Status == OrderStatus.Completed)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Cannot start completed order",
                    new List<string> { "A completed order cannot be started" }
                );
            }

            // Check if order is cancelled
            if (order.Status == OrderStatus.Cancelled)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Cannot start cancelled order",
                    new List<string> { "A cancelled order cannot be started" }
                );
            }

            // Mark order as in progress
            order.Status = OrderStatus.InProgress;
            order.UpdatedDate = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} marked as in progress for user {UserId}", orderId, userId);

            // Return response
            var response = MapToOrderResponse(order);
            response.Message = "Order started successfully";

            return ApiResponse<OrderResponse>.SuccessResponse(response, "Order started successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking order {OrderId} as in progress for user {UserId}", orderId, userId);
            return ApiResponse<OrderResponse>.ErrorResponse(
                "Failed to start order",
                new List<string> { "An unexpected error occurred while starting the order" }
            );
        }
    }

    public async Task<ApiResponse<OrderResponse>> MarkOrderAsCompleteAsync(Guid orderId, Guid userId)
    {
        try
        {
            // Find the existing order
            var order = await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order not found",
                    new List<string> { "The requested order does not exist or you do not have permission to update it" }
                );
            }

            // Check if order is already completed
            if (order.Status == OrderStatus.Completed)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order already completed",
                    new List<string> { "This order has already been marked as completed" }
                );
            }

            // Check if order is cancelled
            if (order.Status == OrderStatus.Cancelled)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Cannot complete cancelled order",
                    new List<string> { "A cancelled order cannot be marked as completed" }
                );
            }

            // Mark order as completed
            order.Status = OrderStatus.Completed;
            order.UpdatedDate = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} marked as completed for user {UserId}", orderId, userId);

            // Return response
            var response = MapToOrderResponse(order);
            response.Message = "Order marked as completed successfully";

            return ApiResponse<OrderResponse>.SuccessResponse(response, "Order marked as completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error marking order {OrderId} as complete for user {UserId}", orderId, userId);
            return ApiResponse<OrderResponse>.ErrorResponse(
                "Failed to mark order as complete",
                new List<string> { "An unexpected error occurred while marking the order as complete" }
            );
        }
    }

    public async Task<ApiResponse<OrderResponse>> CancelOrderAsync(Guid orderId, Guid userId)
    {
        try
        {
            // Find the existing order
            var order = await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order not found",
                    new List<string> { "The requested order does not exist or you do not have permission to update it" }
                );
            }

            // Check if order is already cancelled
            if (order.Status == OrderStatus.Cancelled)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order already cancelled",
                    new List<string> { "This order has already been cancelled" }
                );
            }

            // Check if order is completed
            if (order.Status == OrderStatus.Completed)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Cannot cancel completed order",
                    new List<string> { "A completed order cannot be cancelled" }
                );
            }

            // Mark order as cancelled
            order.Status = OrderStatus.Cancelled;
            order.UpdatedDate = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} cancelled for user {UserId}", orderId, userId);

            // Return response
            var response = MapToOrderResponse(order);
            response.Message = "Order cancelled successfully";

            return ApiResponse<OrderResponse>.SuccessResponse(response, "Order cancelled successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cancelling order {OrderId} for user {UserId}", orderId, userId);
            return ApiResponse<OrderResponse>.ErrorResponse(
                "Failed to cancel order",
                new List<string> { "An unexpected error occurred while cancelling the order" }
            );
        }
    }

    public async Task<ApiResponse<OrderResponse>> RevertToPendingAsync(Guid orderId, Guid userId)
    {
        try
        {
            // Find the existing order
            var order = await _context.Orders
                .Where(o => o.Id == orderId && o.UserId == userId)
                .FirstOrDefaultAsync();

            if (order == null)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order not found",
                    new List<string> { "The requested order does not exist or you do not have permission to update it" }
                );
            }

            // Check if order is already pending
            if (order.Status == OrderStatus.Pending)
            {
                return ApiResponse<OrderResponse>.ErrorResponse(
                    "Order already pending",
                    new List<string> { "This order is already in pending status" }
                );
            }

            // Mark order as pending
            order.Status = OrderStatus.Pending;
            order.UpdatedDate = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync();

            _logger.LogInformation("Order {OrderId} reverted to pending for user {UserId}", orderId, userId);

            // Return response
            var response = MapToOrderResponse(order);
            response.Message = "Order reverted to pending successfully";

            return ApiResponse<OrderResponse>.SuccessResponse(response, "Order reverted to pending successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error reverting order {OrderId} to pending for user {UserId}", orderId, userId);
            return ApiResponse<OrderResponse>.ErrorResponse(
                "Failed to revert order to pending",
                new List<string> { "An unexpected error occurred while reverting the order to pending" }
            );
        }
    }

    private List<string> ValidateOrderRequest(CreateOrderRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            errors.Add("Customer name is required");
        }
        else if (request.CustomerName.Length > 200)
        {
            errors.Add("Customer name must be 200 characters or less");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerPhone))
        {
            errors.Add("Customer phone is required");
        }
        else if (request.CustomerPhone.Length > 50)
        {
            errors.Add("Customer phone must be 50 characters or less");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail))
        {
            errors.Add("Customer email is required");
        }
        else if (!IsValidEmail(request.CustomerEmail))
        {
            errors.Add("Customer email is not valid");
        }
        else if (request.CustomerEmail.Length > 255)
        {
            errors.Add("Customer email must be 255 characters or less");
        }

        // ProductId is now required (ProductType is legacy)
        if (request.ProductId == Guid.Empty)
        {
            errors.Add("Product is required");
        }

        // ProductType is optional for backward compatibility
        if (!string.IsNullOrWhiteSpace(request.ProductType) && request.ProductType.Length > 100)
        {
            errors.Add("Product type must be 100 characters or less");
        }

        if (request.Quantity <= 0)
        {
            errors.Add("Quantity must be greater than 0");
        }

        if (request.Quantity > 1000)
        {
            errors.Add("Quantity must be 1000 or less");
        }

        if (request.RequestedDeliveryDate == default)
        {
            errors.Add("Requested delivery date is required");
        }

        if (request.Notes?.Length > 1000)
        {
            errors.Add("Notes must be 1000 characters or less");
        }

        return errors;
    }

    private List<string> ValidateUpdateOrderRequest(UpdateOrderRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.CustomerName))
        {
            errors.Add("Customer name is required");
        }
        else if (request.CustomerName.Length > 200)
        {
            errors.Add("Customer name must be 200 characters or less");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerPhone))
        {
            errors.Add("Customer phone is required");
        }
        else if (request.CustomerPhone.Length > 50)
        {
            errors.Add("Customer phone must be 50 characters or less");
        }

        if (string.IsNullOrWhiteSpace(request.CustomerEmail))
        {
            errors.Add("Customer email is required");
        }
        else if (!IsValidEmail(request.CustomerEmail))
        {
            errors.Add("Customer email is not valid");
        }
        else if (request.CustomerEmail.Length > 255)
        {
            errors.Add("Customer email must be 255 characters or less");
        }

        // ProductId is optional for updates - if not provided, existing product is kept
        // ProductType is also optional for backward compatibility
        if (!string.IsNullOrWhiteSpace(request.ProductType) && request.ProductType.Length > 100)
        {
            errors.Add("Product type must be 100 characters or less");
        }

        if (request.Quantity <= 0)
        {
            errors.Add("Quantity must be greater than 0");
        }

        if (request.Quantity > 1000)
        {
            errors.Add("Quantity must be 1000 or less");
        }

        if (request.RequestedDeliveryDate == default)
        {
            errors.Add("Requested delivery date is required");
        }

        if (request.Notes?.Length > 1000)
        {
            errors.Add("Notes must be 1000 characters or less");
        }

        return errors;
    }

    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }

    private OrderResponse MapToOrderResponse(Order order)
    {
        return new OrderResponse
        {
            OrderId = order.Id,
            CustomerName = order.CustomerName,
            CustomerPhone = order.CustomerPhone,
            CustomerEmail = order.CustomerEmail,
            ProductType = order.ProductType,
            ProductId = order.ProductId,
            Quantity = order.Quantity,
            RequestedDeliveryDate = order.RequestedDeliveryDate,
            EstimatedStartDate = order.EstimatedStartDate,
            Status = order.Status.ToString(),
            Notes = order.Notes,
            CreatedDate = order.CreatedDate,
            UpdatedDate = order.UpdatedDate
        };
    }
}
