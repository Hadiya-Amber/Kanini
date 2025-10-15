
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Prescription, PrescriptionStatus, UserRole } from '../../models';
import { PrescriptionService, AuthService } from '../../services';

@Component({
  selector: 'app-prescriptions',
  imports: [CommonModule, FormsModule],
  templateUrl: './prescriptions.html',
  styleUrl: './prescriptions.css'
})
export class Prescriptions implements OnInit {
  prescriptions: Prescription[] = [];
  selectedFile: File | null = null;
  uploading = false;
  isPharmacist = false;
  isCustomer = false;
  notes: string = '';
  currentFileUrl: string = '';

  constructor(
    private prescriptionService: PrescriptionService,
    private authService: AuthService,
    private toastr: ToastrService
  ) {
    this.isPharmacist = this.authService.hasRole(UserRole.Pharmacist);
    this.isCustomer = this.authService.hasRole(UserRole.Customer);
    console.log('Prescription component roles:', { isPharmacist: this.isPharmacist, isCustomer: this.isCustomer });
  }

  ngOnInit(): void {
    this.loadPrescriptions();
    // Auto-refresh every 30 seconds for real-time updates
    setInterval(() => {
      this.loadPrescriptions();
    }, 30000);
  }

  loadPrescriptions(): void {
    console.log('Loading prescriptions...');
    this.prescriptionService.getAll().subscribe({
      next: (prescriptions) => {
        console.log('Prescriptions loaded:', prescriptions);
        if (prescriptions.length > 0) {
          console.log('First prescription full object:', JSON.stringify(prescriptions[0], null, 2));
          console.log('All prescription properties:', Object.keys(prescriptions[0]));
          console.log('Raw prescription data:', prescriptions);
          prescriptions.forEach((p, index) => {
            console.log(`Prescription ${index}:`, {
              id: p.id,
              fileName: p.fileName,
              fileUrl: p.fileUrl,
              allProps: Object.keys(p),
              fullObject: p
            });
          });
        }
        this.prescriptions = prescriptions;
      },
      error: (err) => {
        console.error('Failed to load prescriptions:', err);
        this.toastr.error('Failed to load prescriptions', 'Error');
      }
    });
  }

  onFileSelect(event: any): void {
    const file = event.target.files[0];
    if (file && this.validatePrescriptionFile(file)) {
      this.selectedFile = file;
      console.log('File selected:', this.selectedFile);
    } else {
      // Clear the file input if validation fails
      event.target.value = '';
      this.selectedFile = null;
    }
  }

  validatePrescriptionFile(file: File): boolean {
    // File type validation - only PDF files
    const allowedTypes = ['application/pdf'];
    if (!allowedTypes.includes(file.type)) {
      this.toastr.error('Only PDF files are allowed for prescriptions', 'Invalid File Type');
      return false;
    }

    // File size validation - max 10MB
    const maxSize = 10 * 1024 * 1024; // 10MB in bytes
    if (file.size > maxSize) {
      this.toastr.error('File size must be less than 10MB', 'File Too Large');
      return false;
    }

    // File name validation
    if (file.name.length > 100) {
      this.toastr.error('File name is too long (max 100 characters)', 'Invalid File Name');
      return false;
    }

    return true;
  }

  uploadPrescription(): void {
    console.log('Upload button clicked!');
    console.log('Selected file:', this.selectedFile);
    
    if (this.selectedFile) {
      this.uploading = true;
      const formData = new FormData();
      formData.append('FileName', this.selectedFile.name);
      formData.append('FileContent', this.selectedFile);
      if (this.notes.trim()) {
        formData.append('Notes', this.notes.trim());
      }
      
      console.log('Starting upload...');
      console.log('FormData entries:', Array.from(formData.entries()));
      
      this.prescriptionService.upload(formData).subscribe({
        next: (response) => {
          console.log('Upload successful:', response);
          this.uploading = false;
          this.selectedFile = null;
          this.notes = '';
          // Clear the file input
          const fileInput = document.querySelector('input[type="file"]') as HTMLInputElement;
          if (fileInput) fileInput.value = '';
          
          this.toastr.success('Prescription uploaded successfully!', 'Success');
          this.loadPrescriptions();
        },
        error: (err) => {
          console.error('Upload failed:', err);
          console.error('Error details:', {
            status: err.status,
            statusText: err.statusText,
            error: err.error,
            message: err.message
          });
          this.uploading = false;
          this.toastr.error('Failed to upload prescription', 'Error');
        }
      });
    } else {
      console.log('No file selected');
      this.toastr.warning('Please select a file first', 'Warning');
    }
  }

  verifyPrescription(id: number, isVerified: boolean): void {
    const action = isVerified ? 'approve' : 'reject';
    const title = isVerified ? 'Approve Prescription' : 'Reject Prescription';
    const placeholder = isVerified ? 'Enter approval remarks (optional)' : 'Enter rejection reason (required)';
    
    const remarks = prompt(`${title}\n\n${placeholder}:`);
    
    if (isVerified || (!isVerified && remarks && remarks.trim())) {
      console.log(`Verifying prescription ${id} with isVerified: ${isVerified}`);
      
      this.prescriptionService.verify(id, isVerified, remarks?.trim()).subscribe({
        next: (response) => {
          console.log('Verification response:', response);
          this.toastr.success(`Prescription ${isVerified ? 'approved' : 'rejected'}`, 'Success');
          this.loadPrescriptions();
        },
        error: (err) => {
          console.error('Verification failed:', err);
          this.toastr.error('Failed to update prescription status', 'Error');
        }
      });
    } else if (!isVerified) {
      this.toastr.warning('Rejection reason is required', 'Warning');
    }
  }

  getStatusClass(prescription: any): string {
    if (!prescription) return 'bg-secondary';
    if (prescription.status === 'Verified') return 'bg-success';
    if (prescription.status === 'Rejected') return 'bg-danger';
    return 'bg-warning'; 
  }

  getStatusText(prescription: any): string {
    if (!prescription) return 'Unknown';
    return prescription.status || 'Pending';
  }

  getFileName(filePath: string | undefined): string {
    if (!filePath) return 'Unknown';
    // Extract filename from path, remove GUID prefix if present
    const fileName = filePath.split('\\').pop()?.split('/').pop() || filePath;
    // Remove GUID prefix (format: guid_filename.ext)
    const cleanName = fileName.replace(/^[a-f0-9]{8}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{12}_/, '');
    return cleanName;
  }

  viewFile(prescriptionId: number): void {
    console.log('viewFile called with prescription ID:', prescriptionId);
    console.log('Making request to:', `https://localhost:7164/api/prescription/download/${prescriptionId}`);
    
    this.prescriptionService.downloadFile(prescriptionId).subscribe({
      next: (blob) => {
        console.log('File downloaded successfully, blob size:', blob.size);
        if (blob.size === 0) {
          this.toastr.error('File is empty or not found', 'Error');
          return;
        }
        const url = window.URL.createObjectURL(blob);
        console.log('Created blob URL:', url);
        window.open(url, '_blank');
        setTimeout(() => window.URL.revokeObjectURL(url), 5000);
      },
      error: (err) => {
        console.error('File download failed:', err);
        console.error('Error status:', err.status);
        console.error('Error message:', err.message);
        console.error('Full error:', JSON.stringify(err, null, 2));
        
        let errorMessage = 'Failed to download prescription file';
        if (err.status === 404) {
          errorMessage = 'Prescription file not found';
        } else if (err.status === 401 || err.status === 403) {
          errorMessage = 'Not authorized to view this file';
        }
        
        this.toastr.error(errorMessage, 'Error');
      }
    });
  }

  isPdf(url: string): boolean {
    return url.toLowerCase().includes('.pdf');
  }
}