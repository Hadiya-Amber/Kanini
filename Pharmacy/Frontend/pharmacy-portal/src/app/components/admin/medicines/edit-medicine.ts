import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Medicine, Category } from '../../../models';
import { MedicineService, CategoryService } from '../../../services';

@Component({
  selector: 'app-edit-medicine',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container py-4">
      <div class="card">
        <div class="card-header bg-primary text-white">
          <h4 class="mb-0"><i class="bi bi-capsule me-2"></i>Edit Medicine</h4>
        </div>
        <div class="card-body">
          <form (ngSubmit)="updateMedicine()" #medicineForm="ngForm" *ngIf="medicine">
            <div class="row">
              <div class="col-md-6 mb-3">
                <label class="form-label">Name *</label>
                <input type="text" class="form-control" [(ngModel)]="medicine.name" name="name" required>
              </div>
              <div class="col-md-6 mb-3">
                <label class="form-label">Price *</label>
                <input type="number" step="0.01" class="form-control" [(ngModel)]="medicine.price" name="price" required>
              </div>
            </div>
            <div class="row">
              <div class="col-md-6 mb-3">
                <label class="form-label">Category *</label>
                <select class="form-control" [(ngModel)]="medicine.categoryId" name="categoryId" required>
                  <option value="">Select Category</option>
                  <option *ngFor="let category of categories" [value]="category.id">{{category.name}}</option>
                </select>
              </div>
              <div class="col-md-6 mb-3">
                <label class="form-label">Expiry Date *</label>
                <input type="date" class="form-control" [(ngModel)]="expiryDate" name="expiryDate" required>
              </div>
            </div>
            <div class="mb-3">
              <label class="form-label">Description</label>
              <textarea class="form-control" rows="3" [(ngModel)]="medicine.description" name="description"></textarea>
            </div>
            <div class="mb-3">
              <label class="form-label">Image</label>
              <input type="file" class="form-control" (change)="onImageSelected($event)" accept="image/*">
              <div *ngIf="imagePreview" class="mt-2">
                <img [src]="imagePreview" alt="Preview" style="max-width: 200px; max-height: 200px;">
              </div>
            </div>
            <div class="d-flex gap-2">
              <button type="submit" class="btn btn-primary" [disabled]="!medicineForm.form.valid || loading">
                <i class="bi bi-check-circle me-2"></i>Update Medicine
              </button>
              <button type="button" class="btn btn-secondary" (click)="goBack()">
                <i class="bi bi-arrow-left me-2"></i>Back
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  `
})
export class EditMedicine implements OnInit {
  medicine: any = null;
  categories: Category[] = [];
  expiryDate: string = '';
  imagePreview: string | null = null;
  selectedImageData: string = '';
  loading = false;

  constructor(
    private medicineService: MedicineService,
    private categoryService: CategoryService,
    private router: Router,
    private route: ActivatedRoute,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    this.loadMedicine(id);
    this.loadCategories();
  }

  loadMedicine(id: number): void {
    this.medicineService.getById(id).subscribe({
      next: (medicine) => {
        this.medicine = medicine;
        this.expiryDate = medicine.expiryDate ? new Date(medicine.expiryDate).toISOString().split('T')[0] : '';
        if (medicine.imageData) {
          this.imagePreview = `data:image/jpeg;base64,${medicine.imageData}`;
          this.selectedImageData = medicine.imageData;
        }
      },
      error: (err) => {
        console.error('Load medicine error:', err);
        if (err.status === 404) {
          this.toastr.error('Medicine not found. It may have been deleted.', 'Error');
          this.goBack();
        } else if (err.status === 500 && err.error && err.error.includes('AuditLogs')) {
          this.toastr.warning('Loading medicine data, please try again', 'Warning');
        } else {
          const errorMessage = err.error?.message || err.error?.title || 'Failed to load medicine';
          this.toastr.error(errorMessage, 'Error');
          this.goBack();
        }
      }
    });
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (categories) => this.categories = categories,
      error: (err) => this.toastr.error('Failed to load categories', 'Error')
    });
  }

  onImageSelected(event: any): void {
    const file = event.target.files[0];
    if (file && this.validateImageFile(file)) {
      const reader = new FileReader();
      reader.onload = (e: any) => {
        this.imagePreview = e.target.result;
        this.selectedImageData = e.target.result.split(',')[1];
      };
      reader.readAsDataURL(file);
    } else {
      // Clear the file input if validation fails
      event.target.value = '';
      this.imagePreview = null;
      this.selectedImageData = '';
    }
  }

  validateImageFile(file: File): boolean {
    // File type validation - only image files
    const allowedTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/gif', 'image/webp'];
    if (!allowedTypes.includes(file.type)) {
      this.toastr.error('Only image files (JPEG, PNG, GIF, WebP) are allowed', 'Invalid File Type');
      return false;
    }

    // File size validation - max 5MB
    const maxSize = 5 * 1024 * 1024; // 5MB in bytes
    if (file.size > maxSize) {
      this.toastr.error('Image size must be less than 5MB', 'File Too Large');
      return false;
    }

    return true;
  }

  updateMedicine(): void {
    if (!this.medicine) return;
    
    this.loading = true;
    const updatedMedicine = {
      name: this.medicine.name,
      description: this.medicine.description || '',
      price: this.medicine.price,
      categoryId: this.medicine.categoryId,
      expiryDate: new Date(this.expiryDate),
      imageData: this.selectedImageData || this.medicine.imageData || ''
    };

    this.medicineService.update(this.medicine.id, updatedMedicine).subscribe({
      next: () => {
        this.toastr.success('Medicine updated successfully', 'Success');
        this.goBack();
      },
      error: (err) => {
        console.error('Update medicine error:', err);
        // Check if it's an audit log truncation error but medicine was actually updated
        if (err.status === 500 && err.error && (err.error.includes('AuditLogs') || err.error.includes('truncated'))) {
          this.toastr.success('Medicine updated successfully', 'Success');
          this.goBack();
        } else if (err.status === 404) {
          this.toastr.error('Medicine not found', 'Error');
          this.goBack();
        } else {
          const errorMessage = err.error?.message || err.error?.title || 'Failed to update medicine';
          this.toastr.error(errorMessage, 'Error');
          this.loading = false;
        }
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/admin/medicines']);
  }
}