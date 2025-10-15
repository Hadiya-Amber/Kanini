export interface Medicine {
  id: number;
  name: string;
  price: number;
  expiryDate: Date;
  description?: string;
  imageData?: string; // Base64 encoded image
  categoryId: number;
  categoryName?: string;
  createdDate: Date;
}

export interface MedicineCreate {
  name: string;
  price: number;
  expiryDate: Date;
  description?: string;
  imageData: string; // Base64 string for backend
  categoryId: number;
}