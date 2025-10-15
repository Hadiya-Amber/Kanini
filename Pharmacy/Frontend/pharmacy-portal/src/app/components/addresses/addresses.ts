import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Address, AddressCreate } from '../../models';
import { AddressService, AuthService } from '../../services';

@Component({
  selector: 'app-addresses',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './addresses.html',
  styleUrl: './addresses.css'
})
export class Addresses implements OnInit {
  addresses: Address[] = [];
  showAddForm = false;
  editingId: number | null = null;
  addressForm: FormGroup;

  constructor(
    private addressService: AddressService,
    private authService: AuthService,
    private toastr: ToastrService,
    private fb: FormBuilder
  ) {
    this.addressForm = this.fb.group({
      label: ['', [Validators.required, Validators.minLength(2)]],
      street: ['', [Validators.required, Validators.minLength(5)]],
      city: ['', [Validators.required, Validators.minLength(2)]],
      state: ['', [Validators.required, Validators.minLength(2)]],
      postalCode: ['', [Validators.required, Validators.pattern(/^[0-9]{6}$/)]],
      country: ['India', Validators.required],
      isDefault: [false]
    });
  }

  ngOnInit(): void {
    this.loadAddresses();
  }

  loadAddresses(): void {
    const userId = this.authService.getCurrentUserId();
    if (userId) {
      const userIdNum = parseInt(userId);
      if (!isNaN(userIdNum)) {
        this.addressService.getByUserId(userIdNum).subscribe({
          next: (addresses) => this.addresses = addresses,
          error: (err) => this.toastr.error('Failed to load addresses', 'Error')
        });
      }
    }
  }

  addAddress(): void {
    if (this.addressForm.valid) {
      const userId = this.authService.getCurrentUserId();
      const isAuth = this.authService.isAuthenticated();
      const token = this.authService.getToken();
      
      console.log('Auth check:', { userId, isAuth, hasToken: !!token });
      console.log('LocalStorage userId:', localStorage.getItem('userId'));
      console.log('LocalStorage token:', localStorage.getItem('token'));
      
      if (!userId) {
        this.toastr.error('Please login to add addresses', 'Authentication Required');
        return;
      }
      
      const addressData = {
        userId: parseInt(userId),
        label: this.addressForm.value.label,
        street: this.addressForm.value.street,
        city: this.addressForm.value.city,
        state: this.addressForm.value.state,
        postalCode: this.addressForm.value.postalCode,
        country: this.addressForm.value.country,
        isDefault: this.addressForm.value.isDefault
      };
      
      console.log('Sending address data:', JSON.stringify(addressData, null, 2));
      
      this.addressService.create(addressData).subscribe({
        next: () => {
          this.toastr.success('Address added successfully', 'Success');
          this.resetForm();
          this.loadAddresses();
        },
        error: (err) => {
          console.error('Address creation failed:', err);
          console.error('Error response:', JSON.stringify(err.error, null, 2));
          this.toastr.error('Failed to add address', 'Error');
        }
      });
    }
  }

  editAddress(address: Address): void {
    this.editingId = address.id;
    this.addressForm.patchValue(address);
    this.showAddForm = true;
  }

  updateAddress(): void {
    if (this.editingId && this.addressForm.valid) {
      const userId = this.authService.getCurrentUserId();
      if (userId) {
        const addressData = {
          ...this.addressForm.value,
          userId: parseInt(userId)
        };
        this.addressService.update(this.editingId, addressData).subscribe({
          next: () => {
            this.toastr.success('Address updated successfully', 'Success');
            this.resetForm();
            this.loadAddresses();
          },
          error: (err) => this.toastr.error('Failed to update address', 'Error')
        });
      }
    }
  }

  deleteAddress(id: number): void {
    if (confirm('Are you sure you want to delete this address?')) {
      this.addressService.delete(id).subscribe({
        next: () => {
          this.toastr.success('Address deleted successfully', 'Success');
          this.loadAddresses();
        },
        error: (err) => this.toastr.error('Failed to delete address', 'Error')
      });
    }
  }

  setDefault(id: number): void {
    this.addressService.setDefault(id).subscribe({
      next: () => {
        this.toastr.success('Default address updated', 'Success');
        this.loadAddresses();
      },
      error: (err) => this.toastr.error('Failed to set default address', 'Error')
    });
  }

  resetForm(): void {
    this.addressForm.reset({
      label: '',
      street: '',
      city: '',
      state: '',
      postalCode: '',
      country: 'India',
      isDefault: false
    });
    this.showAddForm = false;
    this.editingId = null;
  }

  viewAddress(address: Address): void {
    const formHtml = `
      <!DOCTYPE html>
      <html>
      <head>
        <title>Address Details - ${address.label}</title>
        <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
        <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.7.2/font/bootstrap-icons.css" rel="stylesheet">
      </head>
      <body>
        <div class="container py-4">
          <div class="card">
            <div class="card-header bg-primary text-white">
              <h4 class="mb-0"><i class="bi bi-geo-alt me-2"></i>Address Details</h4>
            </div>
            <div class="card-body">
              <form>
                <div class="row">
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Label</label>
                    <input type="text" class="form-control" value="${address.label}" readonly>
                  </div>
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Country</label>
                    <input type="text" class="form-control" value="${address.country}" readonly>
                  </div>
                </div>
                <div class="mb-3">
                  <label class="form-label">Street Address</label>
                  <input type="text" class="form-control" value="${address.street}" readonly>
                </div>
                <div class="row">
                  <div class="col-md-4 mb-3">
                    <label class="form-label">City</label>
                    <input type="text" class="form-control" value="${address.city}" readonly>
                  </div>
                  <div class="col-md-4 mb-3">
                    <label class="form-label">State</label>
                    <input type="text" class="form-control" value="${address.state}" readonly>
                  </div>
                  <div class="col-md-4 mb-3">
                    <label class="form-label">Postal Code</label>
                    <input type="text" class="form-control" value="${address.postalCode}" readonly>
                  </div>
                </div>
                <div class="form-check mb-3">
                  <input class="form-check-input" type="checkbox" ${address.isDefault ? 'checked' : ''} disabled>
                  <label class="form-check-label">Default Address</label>
                </div>
                <button type="button" class="btn btn-secondary" onclick="window.close()">
                  <i class="bi bi-x-circle me-2"></i>Close
                </button>
              </form>
            </div>
          </div>
        </div>
      </body>
      </html>
    `;
    
    const newWindow = window.open('', '_blank', 'width=600,height=500,scrollbars=yes,resizable=yes');
    if (newWindow) {
      newWindow.document.write(formHtml);
      newWindow.document.close();
    }
  }

  onSubmit(): void {
    if (this.editingId) {
      this.updateAddress();
    } else {
      this.addAddress();
    }
  }
}