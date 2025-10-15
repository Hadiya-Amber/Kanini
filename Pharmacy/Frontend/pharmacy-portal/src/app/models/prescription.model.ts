import { PrescriptionStatus } from './prescription-status.enum';

export interface Prescription {
  id: number;
  userId: number;
  userEmail?: string;
  fileName: string;
  fileUrl: string;
  uploadedDate: string;
  notes?: string; // User notes when uploading
  status: string; // "Pending", "Verified", "Rejected"
  isVerified: boolean;
  verifiedById?: number;
  verifiedByName?: string;
  verifiedAt?: string;
  remarks?: string; // Pharmacist remarks when verifying
}

export interface PrescriptionCreate {
  fileName: string;
  fileUrl: string;
  remarks?: string;
}

export interface PrescriptionVerify {
  isVerified: boolean;
  remarks?: string;
}