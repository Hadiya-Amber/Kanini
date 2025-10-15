import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';
import { UserService, AuthService } from '../../services';

@Component({
  selector: 'app-profile',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container py-4">
      <div class="row justify-content-center">
        <div class="col-md-8">
          <div class="card">
            <div class="card-header bg-primary text-white">
              <h4 class="mb-0"><i class="bi bi-person-circle me-2"></i>My Profile</h4>
            </div>
            <div class="card-body">
              <div *ngIf="!user" class="text-center py-4">
                <div class="spinner-border text-primary" role="status">
                  <span class="visually-hidden">Loading...</span>
                </div>
                <p class="mt-2">Loading profile...</p>
              </div>
              <form (ngSubmit)="updateProfile()" #profileForm="ngForm" *ngIf="user">
                <div class="row">
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Name *</label>
                    <input type="text" class="form-control" [(ngModel)]="user.name" name="name" #nameField="ngModel" required minlength="2" maxlength="50" pattern="[a-zA-Z\s]+" [class.is-invalid]="nameField.invalid && nameField.touched">
                    <div *ngIf="nameField.invalid && nameField.touched" class="invalid-feedback">
                      <div *ngIf="nameField.errors?.['required']">Name is required</div>
                      <div *ngIf="nameField.errors?.['pattern']">Numbers cannot be used in name. Only letters and spaces are allowed</div>
                      <div *ngIf="nameField.errors?.['minlength']">Name must be at least 2 characters long</div>
                      <div *ngIf="nameField.errors?.['maxlength']">Name cannot exceed 50 characters</div>
                    </div>
                  </div>
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Email *</label>
                    <input type="email" class="form-control" [(ngModel)]="user.email" name="email" required readonly>
                  </div>
                </div>
                <div class="row">
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Phone</label>
                    <input type="tel" class="form-control" [(ngModel)]="user.phone" name="phone" pattern="[0-9]{10}" title="Phone must be exactly 10 digits">
                  </div>
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Date of Birth</label>
                    <input type="date" class="form-control" [(ngModel)]="dateOfBirth" name="dateOfBirth" min="1900-01-01" max="2006-12-31" title="Must be 18+ years old">
                  </div>
                </div>
                <div class="row">
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Gender</label>
                    <select class="form-control" [(ngModel)]="user.gender" name="gender">
                      <option value="">Select Gender</option>
                      <option value="Male">Male</option>
                      <option value="Female">Female</option>
                      <option value="Other">Other</option>
                    </select>
                  </div>
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Emergency Contact</label>
                    <input type="tel" class="form-control" [(ngModel)]="user.emergencyContact" name="emergencyContact" pattern="[0-9]{10}" title="Emergency contact must be exactly 10 digits">
                  </div>
                </div>
                <div class="row">
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Preferred Payment Method</label>
                    <select class="form-control" [(ngModel)]="user.preferredPaymentMethod" name="preferredPaymentMethod">
                      <option value="">Select Payment Method</option>
                      <option value="Credit Card">Credit Card</option>
                      <option value="Debit Card">Debit Card</option>
                      <option value="Cash">Cash</option>
                      <option value="Insurance">Insurance</option>
                    </select>
                  </div>
                  <div class="col-md-6 mb-3">
                    <label class="form-label">Profile Image</label>
                    <input type="file" class="form-control" (change)="onImageSelected($event)" accept="image/*">
                    <div *ngIf="imagePreview" class="mt-2">
                      <img [src]="imagePreview" alt="Profile" style="max-width: 100px; max-height: 100px; border-radius: 50%;">
                    </div>
                  </div>
                </div>
                <div class="mb-3">
                  <label class="form-label">Health Notes (Allergies, Medical Conditions)</label>
                  <textarea class="form-control" rows="3" [(ngModel)]="user.healthNotes" name="healthNotes" maxlength="500" placeholder="Enter any allergies, ongoing treatments, or medical conditions... (max 500 characters)"></textarea>
                </div>
                <div class="d-flex gap-2">
                  <button type="submit" class="btn btn-primary" [disabled]="!profileForm.form.valid || loading">
                    <i class="bi bi-check-circle me-2"></i>Update Profile
                  </button>
                  <button type="button" class="btn btn-secondary" (click)="loadProfile()">
                    <i class="bi bi-arrow-clockwise me-2"></i>Reset
                  </button>
                </div>
              </form>
            </div>
          </div>
        </div>
      </div>
    </div>
  `
})
export class Profile implements OnInit {
  user: any = null;
  dateOfBirth: string = '';
  imagePreview: string | null = null;
  selectedImageData: string = '';
  loading = false;

  constructor(
    private userService: UserService,
    private authService: AuthService,
    private toastr: ToastrService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.userService.getProfile().subscribe({
      next: (user) => {
        this.user = {
          name: user.name || '',
          email: user.email || '',
          phone: user.phone || '',
          gender: user.gender || '',
          emergencyContact: user.emergencyContact || '',
          preferredPaymentMethod: user.preferredPaymentMethod || '',
          healthNotes: user.healthNotes || '',
          profileImageUrl: user.profileImageUrl || ''
        };
        this.dateOfBirth = user.dateOfBirth ? new Date(user.dateOfBirth).toISOString().split('T')[0] : '';
        if (user.profileImageUrl) {
          this.imagePreview = user.profileImageUrl;
        }
      },
      error: (err) => {
        console.error('Profile load error:', err);
        this.toastr.error('Failed to load profile', 'Error');
      }
    });
  }

  onImageSelected(event: any): void {
    const file = event.target.files[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.imagePreview = e.target.result;
        this.selectedImageData = e.target.result.split(',')[1];
      };
      reader.readAsDataURL(file);
    }
  }

  updateProfile(): void {
    if (!this.user) return;
    
    this.loading = true;
    const updatedUser = {
      name: this.user.name,
      phone: this.user.phone || null,
      dateOfBirth: this.dateOfBirth ? new Date(this.dateOfBirth).toISOString() : null,
      gender: this.user.gender || null,
      emergencyContact: this.user.emergencyContact || null,
      preferredPaymentMethod: this.user.preferredPaymentMethod || null,
      healthNotes: this.user.healthNotes || null,
      profileImageUrl: this.selectedImageData ? `data:image/jpeg;base64,${this.selectedImageData}` : this.user.profileImageUrl || null
    };

    this.userService.updateProfile(updatedUser).subscribe({
      next: () => {
        this.toastr.success('Profile updated successfully', 'Success');
        this.loading = false;
        // Redirect to home after successful update
        setTimeout(() => {
          this.router.navigate(['/']);
        }, 1500);
      },
      error: (err) => {
        console.error('Profile update error:', err);
        this.toastr.error('Failed to update profile', 'Error');
        this.loading = false;
      }
    });
  }
}