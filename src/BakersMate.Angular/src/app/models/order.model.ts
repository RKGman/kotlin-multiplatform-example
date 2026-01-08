export enum OrderStatus {
  Pending = 'Pending',
  InProgress = 'InProgress',
  Completed = 'Completed',
  Cancelled = 'Cancelled'
}

export interface Order {
  orderId: string;
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  productId: string;
  productType: string;
  quantity: number;
  requestedDeliveryDate: string;
  estimatedStartDate: string;
  status: string;
  notes: string;
  createdDate: string;
  updatedDate: string;
  message?: string;
}

export interface CreateOrderRequest {
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  productId: string;
  quantity: number;
  requestedDeliveryDate: string;
  notes?: string;
}

export interface UpdateOrderRequest {
  customerName: string;
  customerPhone: string;
  customerEmail: string;
  productId: string;
  quantity: number;
  requestedDeliveryDate: string;
  notes: string;
}
