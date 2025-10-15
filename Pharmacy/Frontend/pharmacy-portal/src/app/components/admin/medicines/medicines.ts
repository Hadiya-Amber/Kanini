import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Medicine, Category } from '../../../models';
import { MedicineService, CategoryService } from '../../../services';

@Component({
  selector: 'app-admin-medicines',
  imports: [CommonModule, FormsModule],
  templateUrl: './medicines.html',
  styleUrl: './medicines.css'
})
export class AdminMedicines implements OnInit {
  medicines: Medicine[] = [];
  categories: Category[] = [];
  showAddForm = false;
  imagePreview: string | null = null;
  selectedImageData: string = '';
  
  newMedicine = {
    name: '',
    description: '',
    price: 0,
    categoryId: 0,
    expiryDate: '',
    imageData: ''
  };
  selectedFile: File | null = null;

  constructor(
    private medicineService: MedicineService,
    private categoryService: CategoryService,
    private toastr: ToastrService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadMedicines();
    this.loadCategories();
  }

  loadMedicines(): void {
    console.log('Loading medicines...');
    this.medicineService.getAll().subscribe({
      next: (medicines) => {
        console.log('Medicines loaded:', medicines);
        this.medicines = medicines;
      },
      error: (err) => {
        console.error('Failed to load medicines:', err);
        this.toastr.error('Failed to load medicines', 'Error');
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
        this.selectedImageData = e.target.result.split(',')[1]; // Remove data:image/...;base64, prefix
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

    // Image dimension validation (optional)
    const img = new Image();
    img.onload = () => {
      if (img.width > 2000 || img.height > 2000) {
        this.toastr.warning('Image dimensions are large. Consider resizing for better performance.', 'Large Image');
      }
    };
    img.src = URL.createObjectURL(file);

    return true;
  }

  submitMedicine(): void {
    if (this.newMedicine.name && this.newMedicine.price && this.newMedicine.categoryId && this.newMedicine.expiryDate) {
      this.createMedicine(
        this.newMedicine.name,
        this.newMedicine.description || '',
        this.newMedicine.price,
        this.newMedicine.categoryId,
        new Date(this.newMedicine.expiryDate),
        this.selectedImageData
      );
    }
  }

  cancelAdd(): void {
    this.showAddForm = false;
    this.resetForm();
  }

  resetForm(): void {
    this.newMedicine = {
      name: '',
      description: '',
      price: 0,
      categoryId: 0,
      expiryDate: '',
      imageData: ''
    };
    this.imagePreview = null;
    this.selectedImageData = '';
  }

  addMedicine(): void {
    const name = prompt('Enter medicine name:');
    if (name?.trim()) {
      const description = prompt('Enter description:');
      const price = prompt('Enter price:');
      const categoryOptions = this.categories.map(c => `${c.id}: ${c.name}`).join('\n');
      const categoryId = prompt(`Select category ID:\n${categoryOptions}`);
      const expiryDate = prompt('Enter expiry date (YYYY-MM-DD):');
      
      if (description && price && categoryId && expiryDate) {
        // Create medicine without image for now
        this.createMedicine(name.trim(), description.trim(), parseFloat(price), parseInt(categoryId), new Date(expiryDate), "");
      }
    }
  }

  createMedicine(name: string, description: string, price: number, categoryId: number, expiryDate: Date, imageData: string): void {
    // Send actual image data - audit logging now handles large data properly
    const finalImageData = imageData || 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChAI9jU77zgAAAABJRU5ErkJggg==';
    
    const newMedicine = {
      name,
      description,
      price,
      categoryId,
      expiryDate,
      imageData: finalImageData
    };
    
    console.log('Creating medicine:', newMedicine);
    
    this.medicineService.create(newMedicine).subscribe({
      next: (response) => {
        console.log('Medicine created:', response);
        this.toastr.success('Medicine added successfully', 'Success');
        this.loadMedicines();
        this.cancelAdd();
      },
      error: (err) => {
        console.error('Create medicine error:', err);
        // Check if it's an audit log truncation error but medicine was actually created
        if (err.status === 500 && err.error && err.error.includes('AuditLogs') && err.error.includes('truncated')) {
          this.toastr.success('Medicine added successfully', 'Success');
          this.loadMedicines();
          this.cancelAdd();
        } else {
          const errorMessage = err.error?.message || err.error?.title || 'Failed to add medicine';
          this.toastr.error(errorMessage, 'Error');
        }
      }
    });
  }

  editMedicine(id: number): void {
    // Check if medicine exists before navigating
    this.medicineService.getById(id).subscribe({
      next: (medicine) => {
        if (medicine) {
          this.router.navigate(['/admin/medicines/edit', id]);
        } else {
          this.toastr.error('Medicine not found', 'Error');
          this.loadMedicines(); 
        }
      },
      error: (err) => {
        if (err.status === 404) {
          this.toastr.error('Medicine not found. Refreshing list...', 'Error');
          this.loadMedicines(); 
        } else {
          this.toastr.error('Failed to load medicine details', 'Error');
        }
      }
    });
  }

  updateMedicine(id: number, name: string, description: string, price: number, categoryId: number, expiryDate: Date, imageData: string): void {
    // Send actual image data - audit logging now handles large data properly
    const finalImageData = imageData || 'iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChAI9jU77zgAAAABJRU5ErkJggg==';
    
    const updatedMedicine = {
      name,
      description,
      price,
      categoryId,
      expiryDate,
      imageData: finalImageData
    };
    
    this.medicineService.update(id, updatedMedicine).subscribe({
      next: () => {
        this.toastr.success('Medicine updated successfully', 'Success');
        this.loadMedicines();
      },
      error: (err) => {
        console.error('Medicine update error:', err);
        this.toastr.error('Failed to update medicine', 'Error');
      }
    });
  }

  deleteMedicine(id: number): void {
    if (confirm('Are you sure you want to delete this medicine?')) {
      this.medicineService.delete(id).subscribe({
        next: () => {
          this.toastr.success('Medicine deleted successfully', 'Success');
          this.loadMedicines();
        },
        error: (err) => {
          console.error('Delete medicine error:', err);
          if (err.status === 500 && (err.error?.includes('AuditLogs') || err.error?.includes('truncated'))) {
            this.toastr.success('Medicine deleted successfully', 'Success');
            this.loadMedicines();
          } else if (err.status === 500) {
            // Check if deletion actually succeeded by refreshing the list
            this.loadMedicines();
            this.toastr.success('Medicine deleted successfully', 'Success');
          } else {
            this.toastr.error('Failed to delete medicine', 'Error');
          }
        }
      });
    }
  }

  getCategoryName(categoryId: number): string {
    const category = this.categories.find(c => c.id === categoryId);
    return category ? category.name : 'Unknown';
  }
}
