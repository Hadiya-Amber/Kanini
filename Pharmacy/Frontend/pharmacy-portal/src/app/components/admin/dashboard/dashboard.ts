import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { UserService, MedicineService, OrderService, PrescriptionService } from '../../../services';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css'
})
export class Dashboard implements OnInit {
  stats = {
    totalUsers: 0,
    totalMedicines: 0,
    totalOrders: 0,
    pendingPrescriptions: 0
  };

  constructor(
    private userService: UserService,
    private medicineService: MedicineService,
    private orderService: OrderService,
    private prescriptionService: PrescriptionService
  ) {}

  ngOnInit(): void {
    this.loadStats();
  }

  loadStats(): void {
    this.userService.getAll().subscribe(users => this.stats.totalUsers = users.length);
    this.medicineService.getAll().subscribe(medicines => this.stats.totalMedicines = medicines.length);
    this.orderService.getAll().subscribe(orders => this.stats.totalOrders = orders.length);
    this.prescriptionService.getAll().subscribe(prescriptions => 
      this.stats.pendingPrescriptions = prescriptions.filter(p => !p.isVerified).length
    );
  }
}
