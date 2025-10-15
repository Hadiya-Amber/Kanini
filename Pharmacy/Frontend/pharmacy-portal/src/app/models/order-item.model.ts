export interface OrderItem {
  id: number;
  medicineId: number;
  medicineName?: string;
  price: number;
  quantity: number;
}

export interface OrderItemCreate {
  medicineId: number;
  quantity: number;
}