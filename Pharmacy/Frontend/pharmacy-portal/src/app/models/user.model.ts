import { UserRole } from './user-role.enum';

export interface User {
  id: number;
  name: string;
  email: string;
  role: UserRole;
  phone?: string;
  profileImageUrl?: string;
  dateOfBirth?: Date;
  gender?: string;
  emergencyContact?: string;
  preferredPaymentMethod?: string;
  healthNotes?: string;
  createdDate: Date;
}

export interface UserCreate {
  name: string;
  email: string;
  password: string;
  role: UserRole;
  phone?: string;
  dateOfBirth?: Date;
  gender?: string;
  emergencyContact?: string;
  preferredPaymentMethod?: string;
  healthNotes?: string;
}

export interface UserLogin {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  name: string;
  role: string;
}