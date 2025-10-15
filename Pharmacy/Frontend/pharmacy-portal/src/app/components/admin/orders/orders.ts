import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { Order, OrderStatus } from '../../../models';
import { OrderService } from '../../../services';

@Component({
  selector: 'app-admin-orders',
  imports: [CommonModule, FormsModule],
  templateUrl: './orders.html',
  styleUrl: './orders.css'
})
export class AdminOrders implements OnInit {
  orders: Order[] = [];
  filteredOrders: Order[] = [];
  selectedStatus: string = 'all';

  constructor(
    private orderService: OrderService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.orderService.getAll().subscribe({
      next: (orders) => {
        this.orders = orders;
        this.filterOrders();
      },
      error: (err) => {
        console.error('Error loading orders:', err);
        this.toastr.error('Failed to load orders', 'Error');
      }
    });
  }

  filterOrders(): void {
    if (this.selectedStatus === 'all') {
      this.filteredOrders = this.orders;
    } else if (this.selectedStatus === 'cancellation-requests') {
      this.filteredOrders = this.orders.filter(order => order.status === 5); // CancellationRequested
    } else {
      const statusValue = parseInt(this.selectedStatus);
      this.filteredOrders = this.orders.filter(order => order.status === statusValue);
    }
  }

  onStatusFilterChange(): void {
    this.filterOrders();
  }

  getStatusClass(status: number): string {
    const classes = {
      0: 'bg-warning', // Placed
      1: 'bg-info',    // Verified
      2: 'bg-primary', // Shipped
      3: 'bg-success', // Delivered
      4: 'bg-danger',  // Cancelled
      5: 'bg-warning text-dark' // CancellationRequested
    };
    return classes[status as keyof typeof classes] || 'bg-secondary';
  }

  getStatusText(status: number): string {
    const statusTexts = {
      0: 'Placed',
      1: 'Verified',
      2: 'Shipped',
      3: 'Delivered',
      4: 'Cancelled',
      5: 'Cancellation Requested'
    };
    return statusTexts[status as keyof typeof statusTexts] || 'Unknown';
  }

  approveCancellation(orderId: number): void {
    if (confirm('Are you sure you want to approve this cancellation request?')) {
      console.log('Approving cancellation for order:', orderId);
      console.log('User role:', localStorage.getItem('userRole'));
      console.log('Auth token exists:', !!localStorage.getItem('token'));
      
      this.orderService.approveCancellation(orderId).subscribe({
        next: (response) => {
          console.log('Cancellation approval successful:', response);
          this.toastr.success('Cancellation approved successfully', 'Success');
          this.loadOrders();
        },
        error: (err) => {
          console.error('Cancellation approval failed:', err);
          console.error('Error status:', err.status);
          console.error('Error message:', err.error);
          console.error('Full error object:', JSON.stringify(err, null, 2));
          const errorMessage = err.error?.message || 'Failed to approve cancellation';
          this.toastr.error(errorMessage, 'Error');
        }
      });
    }
  }

  onStatusChange(orderId: number, event: Event): void {
    const target = event.target as HTMLSelectElement;
    const newStatus = parseInt(target.value);
    this.updateOrderStatus(orderId, newStatus);
  }

  updateOrderStatus(orderId: number, newStatus: number): void {
    const statusName = this.getStatusText(newStatus);
    
    if (confirm(`Are you sure you want to update this order to ${statusName}?`)) {
      this.orderService.updateStatus(orderId, newStatus).subscribe({
        next: (response) => {
          this.toastr.success(`Order #${orderId} updated to ${statusName}`, 'Success');
          this.loadOrders();
        },
        error: (err) => {
          console.error('Status update failed:', err);
          this.toastr.error(err.error?.message || 'Failed to update order status', 'Error');
        }
      });
    }
  }
}