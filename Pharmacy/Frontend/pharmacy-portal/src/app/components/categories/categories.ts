import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { Category } from '../../models';
import { CategoryService } from '../../services';

@Component({
  selector: 'app-categories',
  imports: [CommonModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css'
})
export class Categories implements OnInit {
  categories: Category[] = [];

  constructor(
    private categoryService: CategoryService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.categoryService.getAll().subscribe({
      next: (categories) => this.categories = categories,
      error: (err) => console.error('Error loading categories:', err)
    });
  }

  viewMedicines(categoryId: number): void {
    this.router.navigate(['/medicines'], { queryParams: { category: categoryId } });
  }

  onCategoryHover(event: any): void {
    event.target.style.transform = 'translateY(-8px)';
    event.target.style.boxShadow = '0 12px 40px rgba(67, 160, 71, 0.15)';
  }

  onCategoryLeave(event: any): void {
    event.target.style.transform = 'translateY(0)';
    event.target.style.boxShadow = '0 4px 20px rgba(0,0,0,0.08)';
  }
}
