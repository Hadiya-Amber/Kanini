import { Component, OnInit } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { CategoryService } from '../../services';
import { Category } from '../../models';

@Component({
  selector: 'app-home',
  imports: [RouterLink, CommonModule],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit {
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
      next: (categories) => {
        this.categories = categories.slice(0, 6);
      },
      error: (err) => {
        console.error('Failed to load categories:', err);
      }
    });
  }

  navigateToCategory(categoryId: number): void {
    this.router.navigate(['/medicines'], { queryParams: { category: categoryId } });
  }

  onCategoryHover(event: any): void {
    event.target.style.transform = 'translateY(-8px)';
    event.target.style.boxShadow = '0 8px 32px rgba(67, 160, 71, 0.2)';
  }

  onCategoryLeave(event: any): void {
    event.target.style.transform = 'translateY(0)';
    event.target.style.boxShadow = '0 4px 20px rgba(0,0,0,0.08)';
  }
}
