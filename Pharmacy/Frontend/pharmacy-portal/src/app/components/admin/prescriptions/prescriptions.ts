import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Prescription, UserRole } from '../../../models';
import { PrescriptionService, AuthService } from '../../../services';
import { PrescriptionStatus } from '../../../models/prescription-status.enum';

@Component({
  selector: 'app-admin-prescriptions',
  imports: [CommonModule, FormsModule],
  templateUrl: './prescriptions.html',
  styleUrl: './prescriptions.css'
})
export class AdminPrescriptions implements OnInit {
  prescriptions: Prescription[] = [];
  filteredPrescriptions: Prescription[] = [];
  selectedStatus: string = 'all';
  loading = false;
  PrescriptionStatus = PrescriptionStatus;
  isAdmin = false;
  isPharmacist = false;

  constructor(
    private prescriptionService: PrescriptionService,
    private authService: AuthService,
    private toastr: ToastrService
  ) {
    this.isAdmin = this.authService.hasRole(UserRole.Admin);
    this.isPharmacist = this.authService.hasRole(UserRole.Pharmacist);
  }

  ngOnInit(): void {
    this.loadPrescriptions();
  }

  loadPrescriptions(): void {
    console.log('Refresh button clicked - Loading prescriptions...');
    this.loading = true;
    this.prescriptionService.getAll().subscribe({
      next: (prescriptions) => {
        console.log('Prescriptions loaded successfully:', prescriptions.length);
        this.prescriptions = prescriptions;
        this.filterPrescriptions();
        this.loading = false;
        this.toastr.success('Prescriptions refreshed', 'Success');
      },
      error: (err) => {
        console.error('Failed to load prescriptions:', err);
        this.loading = false;
        this.toastr.error('Failed to load prescriptions', 'Error');
      }
    });
  }

  filterPrescriptions(): void {
    console.log('Filtering prescriptions:', { selectedStatus: this.selectedStatus, totalPrescriptions: this.prescriptions.length });
    
    if (this.selectedStatus === 'all') {
      this.filteredPrescriptions = this.prescriptions;
    } else if (this.selectedStatus === '0') {
      // Pending
      this.filteredPrescriptions = this.prescriptions.filter(p => p.status === 'Pending');
    } else if (this.selectedStatus === '1') {
      // Approved/Verified
      this.filteredPrescriptions = this.prescriptions.filter(p => p.status === 'Verified');
    } else if (this.selectedStatus === '2') {
      // Rejected
      this.filteredPrescriptions = this.prescriptions.filter(p => p.status === 'Rejected');
    } else {
      this.filteredPrescriptions = [];
    }
    
    console.log('Filtered results:', this.filteredPrescriptions.length);
  }

  onStatusFilterChange(): void {
    this.filterPrescriptions();
  }

  approvePrescription(id: number): void {
    this.showRemarksModal(id, true);
  }

  rejectPrescription(id: number): void {
    this.showRemarksModal(id, false);
  }

  showRemarksModal(id: number, isApproval: boolean): void {
    const action = isApproval ? 'approve' : 'reject';
    const title = isApproval ? 'Approve Prescription' : 'Reject Prescription';
    const placeholder = isApproval ? 'Enter approval remarks (optional)' : 'Enter rejection reason (required)';
    
    const remarks = prompt(`${title}\n\n${placeholder}:`);
    
    if (isApproval || (!isApproval && remarks && remarks.trim())) {
      this.prescriptionService.verify(id, isApproval, remarks?.trim()).subscribe({
        next: () => {
          this.toastr.success(`Prescription ${action}d successfully`, 'Success');
          this.loadPrescriptions();
        },
        error: (err) => this.toastr.error(`Failed to ${action} prescription`, 'Error')
      });
    } else if (!isApproval) {
      this.toastr.warning('Rejection reason is required', 'Warning');
    }
  }

  getCleanFileName(fileName: string): string {
    // Remove GUID prefix (e.g., "9d5edc80-8b5b-44f6-8456-88e44d9f35b5_Presc1.pdf" -> "Presc1.pdf")
    const parts = fileName.split('_');
    return parts.length > 1 ? parts.slice(1).join('_') : fileName;
  }

  downloadPrescription(prescriptionId: number): void {
    console.log('Downloading prescription ID:', prescriptionId);
    this.prescriptionService.downloadFile(prescriptionId).subscribe({
      next: (blob) => {
        if (blob.size === 0) {
          this.toastr.error('File is empty or not found', 'Error');
          return;
        }
        const url = window.URL.createObjectURL(blob);
        window.open(url, '_blank');
        setTimeout(() => window.URL.revokeObjectURL(url), 5000);
      },
      error: (err) => {
        console.error('File download failed:', err);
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

  getStatusBadgeClass(prescription: any): string {
    if (prescription.status === 'Verified') return 'badge bg-success';
    if (prescription.status === 'Rejected') return 'badge bg-danger';
    return 'badge bg-warning';
  }

  getStatusText(prescription: any): string {
    return prescription.status || 'Pending';
  }
}