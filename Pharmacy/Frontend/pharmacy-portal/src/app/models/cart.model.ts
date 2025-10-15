import { Medicine } from './medicine.model';

export interface CartItem {
  medicine: Medicine;
  quantity: number;
  subtotal: number;
}

export interface Cart {
  items: CartItem[];
  totalItems: number;
  totalAmount: number;
}

export interface AddToCartRequest {
  medicineId: number;
  quantity: number;
}