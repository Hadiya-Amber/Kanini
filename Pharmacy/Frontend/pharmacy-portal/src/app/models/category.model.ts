export interface Category {
  id: number;
  name: string;
  description?: string;
  imageUrl?: string;
  createdDate: Date;
}

export interface CategoryCreate {
  name: string;
  description?: string;
  imageUrl?: string;
}