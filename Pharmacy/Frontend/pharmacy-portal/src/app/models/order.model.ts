import { OrderStatus } from './order-status.enum';
import { OrderItem, OrderItemCreate } from './order-item.model';

export interface Order {
  id: number;
  userId: number;
  orderDate: Date;
  totalAmount: number;
  status: number; // Backend sends status as number
  isDeleted: boolean;
  items?: OrderItem[];
}

export interface OrderCreate {
  prescriptionId?: number | object;
  items: OrderItemCreate[];
}

export interface OrderUpdate {
  status: OrderStatus;
}

export interface OrderStatusUpdateResponse {
  success: boolean;
  message: string;
}