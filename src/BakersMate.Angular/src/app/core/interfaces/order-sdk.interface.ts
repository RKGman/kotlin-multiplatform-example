import { Order, CreateOrderRequest, UpdateOrderRequest, OrderStatus } from '../../models/order.model';
import { ApiResponse } from '../../models/api-response.model';

/**
 * Order SDK Interface
 * Matches the Kotlin SDK OrderService API
 */
export interface IOrderSDK {
  /**
   * Get all orders
   */
  getOrders(searchQuery?: string): Promise<ApiResponse<Order[]>>;

  /**
   * Get orders filtered by status
   */
  getOrdersByStatus(status: OrderStatus): Promise<ApiResponse<Order[]>>;

  /**
   * Get orders filtered by product
   */
  getOrdersByProduct(productId: string): Promise<ApiResponse<Order[]>>;

  /**
   * Get a specific order by ID
   */
  getOrderById(orderId: string): Promise<ApiResponse<Order>>;

  /**
   * Create a new order
   */
  createOrder(request: CreateOrderRequest): Promise<ApiResponse<Order>>;

  /**
   * Update an existing order
   */
  updateOrder(orderId: string, request: UpdateOrderRequest): Promise<ApiResponse<Order>>;

  /**
   * Delete an order
   */
  deleteOrder(orderId: string): Promise<ApiResponse<void>>;

  /**
   * Start an order (change status to InProgress)
   */
  startOrder(orderId: string): Promise<ApiResponse<Order>>;

  /**
   * Complete an order (change status to Completed)
   */
  completeOrder(orderId: string): Promise<ApiResponse<Order>>;

  /**
   * Cancel an order (change status to Cancelled)
   */
  cancelOrder(orderId: string): Promise<ApiResponse<Order>>;

  /**
   * Revert an order to previous status
   */
  revertOrder(orderId: string): Promise<ApiResponse<Order>>;
}
