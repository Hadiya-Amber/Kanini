import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Category } from '../../../models';
import { CategoryService } from '../../../services';

@Component({
  selector: 'app-admin-categories',
  imports: [CommonModule, FormsModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css'
})
export class AdminCategories implements OnInit {
  categories: Category[] = [];
  showAddForm = false;
  newCategory = {
    name: '',
    description: ''
  };

  constructor(
    private categoryService: CategoryService,
    private toastr: ToastrService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (categories) => this.categories = categories,
      error: (err) => this.toastr.error('Failed to load categories', 'Error')
    });
  }

  addCategory(): void {
    this.showAddForm = true;
  }

  submitCategory(): void {
    if (!this.newCategory.name.trim()) {
      this.toastr.error('Category name is required', 'Validation Error');
      return;
    }
    
    if (!this.newCategory.description.trim()) {
      this.toastr.error('Description is required', 'Validation Error');
      return;
    }
    
    const categoryData = {
      name: this.newCategory.name.trim(),
      description: this.newCategory.description.trim()
    };
    
    this.categoryService.create(categoryData).subscribe({
      next: () => {
        this.toastr.success('Category added successfully', 'Success');
        this.cancelAdd();
        this.loadCategories();
      },
      error: (err) => this.toastr.error('Failed to add category', 'Error')
    });
  }

  cancelAdd(): void {
    this.showAddForm = false;
    this.newCategory = {
      name: '',
      description: ''
    };
  }

  editCategory(id: number): void {
    this.router.navigate(['/admin/categories/edit', id]);
  }

  deleteCategory(id: number): void {
    if (confirm('Are you sure you want to delete this category?')) {
      this.categoryService.delete(id).subscribe({
        next: () => {
          this.toastr.success('Category deleted successfully', 'Success');
          this.loadCategories();
        },
        error: (err) => this.toastr.error('Failed to delete category', 'Error')
      });
    }
  }
}
