import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Medicine } from '../../models';
import { MedicineService, CartService, AuthService } from '../../services';

@Component({
  selector: 'app-medicines',
  imports: [CommonModule, FormsModule],
  templateUrl: './medicines.html',
  styleUrl: './medicines.css'
})
export class Medicines implements OnInit {
  medicines: Medicine[] = [];
  filteredMedicines: Medicine[] = [];
  selectedCategoryId: number | null = null;
  searchTerm: string = '';

  constructor(
    private medicineService: MedicineService,
    private cartService: CartService,
    private authService: AuthService,
    private toastr: ToastrService,
    private route: ActivatedRoute,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.route.queryParams.subscribe(params => {
      this.selectedCategoryId = params['category'] ? +params['category'] : null;
      this.loadMedicines();
    });
  }

  loadMedicines(): void {
    if (this.selectedCategoryId) {
      this.medicineService.getByCategory(this.selectedCategoryId).subscribe({
        next: (medicines) => {
          this.medicines = medicines;
          this.applySearch();
        },
        error: (err) => this.toastr.error('Failed to load medicines', 'Error')
      });
    } else {
      this.medicineService.getAll().subscribe({
        next: (medicines) => {
          this.medicines = medicines;
          this.applySearch();
        },
        error: (err) => this.toastr.error('Failed to load medicines', 'Error')
      });
    }
  }

  onSearch(): void {
    this.applySearch();
  }

  applySearch(): void {
    if (!this.searchTerm.trim()) {
      this.filteredMedicines = this.medicines;
    } else {
      this.filteredMedicines = this.medicines.filter(medicine =>
        medicine.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        (medicine.description && medicine.description.toLowerCase().includes(this.searchTerm.toLowerCase()))
      );
    }
  }

  addToCart(medicine: Medicine): void {
    if (!this.authService.isAuthenticated()) {
      this.toastr.warning('Please login to add items to cart', 'Login Required');
      this.router.navigate(['/login']);
      return;
    }
    this.cartService.addToCart(medicine);
    this.toastr.success(`${medicine.name} added to cart!`, 'Cart Updated');
  }

  get isAuthenticated(): boolean {
    return this.authService.isAuthenticated();
  }

  onCardHover(event: any): void {
    event.target.style.transform = 'translateY(-8px)';
    event.target.style.boxShadow = '0 12px 40px rgba(67, 160, 71, 0.15)';
  }

  onCardLeave(event: any): void {
    event.target.style.transform = 'translateY(0)';
    event.target.style.boxShadow = '0 4px 20px rgba(0,0,0,0.08)';
  }
}
