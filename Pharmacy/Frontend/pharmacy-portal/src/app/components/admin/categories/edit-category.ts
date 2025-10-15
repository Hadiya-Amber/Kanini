import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Category } from '../../../models';
import { CategoryService } from '../../../services';

@Component({
  selector: 'app-edit-category',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container py-4">
      <div class="card">
        <div class="card-header bg-primary text-white">
          <h4 class="mb-0"><i class="bi bi-grid me-2"></i>Edit Category</h4>
        </div>
        <div class="card-body">
          <form (ngSubmit)="updateCategory()" #categoryForm="ngForm" *ngIf="category">
            <div class="row">
              <div class="col-md-6 mb-3">
                <label class="form-label">Category Name *</label>
                <input type="text" class="form-control" [(ngModel)]="category.name" name="name" required>
              </div>
              <div class="col-md-6 mb-3">
                <label class="form-label">Description *</label>
                <input type="text" class="form-control" [(ngModel)]="category.description" name="description" required>
              </div>
            </div>
            <div class="d-flex gap-2">
              <button type="submit" class="btn btn-primary" [disabled]="!categoryForm.form.valid || loading">
                <i class="bi bi-check-circle me-2"></i>Update Category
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
export class EditCategory implements OnInit {
  category: any = null;
  loading = false;

  constructor(
    private categoryService: CategoryService,
    private router: Router,
    private route: ActivatedRoute,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    this.loadCategory(id);
  }

  loadCategory(id: number): void {
    this.categoryService.getById(id).subscribe({
      next: (category) => {
        this.category = category;
      },
      error: (err) => {
        this.toastr.error('Failed to load category', 'Error');
        this.goBack();
      }
    });
  }

  updateCategory(): void {
    if (!this.category) return;
    
    this.loading = true;
    const updatedCategory = {
      name: this.category.name,
      description: this.category.description
    };

    this.categoryService.update(this.category.id, updatedCategory).subscribe({
      next: () => {
        this.toastr.success('Category updated successfully', 'Success');
        this.goBack();
      },
      error: (err) => {
        this.toastr.error('Failed to update category', 'Error');
        this.loading = false;
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/admin/categories']);
  }
}