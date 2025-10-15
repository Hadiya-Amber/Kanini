import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { Order, OrderStatus, UserRole } from '../../models';
import { OrderService, AuthService } from '../../services';

@Component({
  selector: 'app-orders',
  imports: [CommonModule],
  templateUrl: './orders.html',
  styleUrl: './orders.css'
})
export class Orders implements OnInit {
  orders: Order[] = [];
  isAdmin = false;
  isPharmacist = false;

  constructor(
    private orderService: OrderService,
    private authService: AuthService,
    private toastr: ToastrService
  ) {
    this.isAdmin = this.authService.hasRole(UserRole.Admin);
    this.isPharmacist = this.authService.hasRole(UserRole.Pharmacist);
    console.log('Orders component roles:', { isAdmin: this.isAdmin, isPharmacist: this.isPharmacist });
    console.log('User role from storage:', localStorage.getItem('userRole'));
  }

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    console.log('Loading orders...');
    console.log('Auth token:', localStorage.getItem('token'));
    console.log('User role:', localStorage.getItem('userRole'));
    console.log('User name:', localStorage.getItem('userName'));
    
    this.orderService.getAll().subscribe({
      next: (orders) => {
        // Temporary fix: assign default status to orders without status
        this.orders = orders.map(order => ({
          ...order,
          status: order.status !== undefined ? order.status : 0 // Default to Placed (0)
        }));
        
        console.log('Orders loaded:', orders);
        console.log('Orders after status fix:', this.orders);
        if (orders.length > 0) {
          console.log('First order full JSON:', JSON.stringify(orders[0], null, 2));
          console.log('First order properties:', Object.keys(orders[0]));
          console.log('Status property exists?', 'status' in orders[0]);
        }
      },
      error: (err) => {
        console.error('Error loading orders:', err);
        console.error('Error status:', err.status);
        console.error('Error headers:', err.headers);
        this.toastr.error('Failed to load orders', 'Error');
      }
    });
  }

  getStatusClass(status: OrderStatus): string {
    if (status === undefined || status === null) {
      console.log('Status is undefined/null:', status);
      return 'bg-warning'; 
    }
    const classes = {
      0: 'bg-warning',
      1: 'bg-info',   
      2: 'bg-primary', 
      3: 'bg-success', 
      4: 'bg-danger',  
      5: 'bg-warning text-dark' 
    };
    return classes[status as keyof typeof classes] || 'bg-warning';
  }

  getStatusText(status: OrderStatus): string {
    console.log('Getting status text for:', status, 'type:', typeof status);
    if (status === undefined || status === null) {
      console.log('Status text is undefined/null:', status);
      return 'Pending'; 
    }
    const statusTexts = {
      0: 'Placed',
      1: 'Verified',
      2: 'Shipped',
      3: 'Delivered',
      4: 'Cancelled',
      5: 'Cancellation Requested'
    };
    const statusText = statusTexts[status as keyof typeof statusTexts] || 'Pending';
    console.log('Status text result:', statusText);
    return statusText;
  }

  viewOrder(id: number): void {
    this.orderService.getById(id).subscribe({
      next: (order) => {
        const formHtml = `
          <!DOCTYPE html>
          <html>
          <head>
            <title>Order Details - #${order.id}</title>
            <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
            <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.7.2/font/bootstrap-icons.css" rel="stylesheet">
          </head>
          <body>
            <div class="container py-4">
              <div class="card">
                <div class="card-header bg-primary text-white">
                  <h4 class="mb-0"><i class="bi bi-cart-check me-2"></i>Order Details</h4>
                </div>
                <div class="card-body">
                  <form>
                    <div class="row">
                      <div class="col-md-6 mb-3">
                        <label class="form-label">Order ID</label>
                        <input type="text" class="form-control" value="#${order.id}" readonly>
                      </div>
                      <div class="col-md-6 mb-3">
                        <label class="form-label">Order Date</label>
                        <input type="text" class="form-control" value="${new Date(order.orderDate).toLocaleDateString()}" readonly>
                      </div>
                    </div>
                    <div class="row">
                      <div class="col-md-6 mb-3">
                        <label class="form-label">Total Amount</label>
                        <input type="text" class="form-control" value="₹${order.totalAmount}" readonly>
                      </div>
                      <div class="col-md-6 mb-3">
                        <label class="form-label">Status</label>
                        <input type="text" class="form-control" value="${this.getStatusText(order.status)}" readonly>
                      </div>
                    </div>
                    <div class="mb-3">
                      <label class="form-label">Order Items</label>
                      <div class="table-responsive">
                        <table class="table table-sm">
                          <thead>
                            <tr>
                              <th>Medicine</th>
                              <th>Quantity</th>
                              <th>Price</th>
                            </tr>
                          </thead>
                          <tbody>
                            ${order.items?.map(item => `
                              <tr>
                                <td>${item.medicineName || 'N/A'}</td>
                                <td>${item.quantity}</td>
                                <td>₹${item.price || 0}</td>
                              </tr>
                            `).join('') || '<tr><td colspan="3">No items found</td></tr>'}
                          </tbody>
                        </table>
                      </div>
                    </div>
                    <button type="button" class="btn btn-secondary" onclick="window.close()">
                      <i class="bi bi-x-circle me-2"></i>Close
                    </button>
                  </form>
                </div>
              </div>
            </div>
          </body>
          </html>
        `;
        
        const newWindow = window.open('', '_blank', 'width=700,height=600,scrollbars=yes,resizable=yes');
        if (newWindow) {
          newWindow.document.write(formHtml);
          newWindow.document.close();
        }
      },
      error: (err) => {
        console.error('Error loading order details:', err);
        this.toastr.error('Failed to load order details', 'Error');
      }
    });
  }

  // Role-based permission checks
  canVerify(order: any): boolean {
    return this.isPharmacist && order.status === 0; 
  }

  canShip(order: any): boolean {
    return this.isAdmin && order.status === 1; 
  }

  canDeliver(order: any): boolean {
    return this.isAdmin && order.status === 2; 
  }

  canRequestCancellation(order: any): boolean {
    return !this.isAdmin && !this.isPharmacist && (order.status === 0 || order.status === 1);
  }

  canApproveCancellation(order: any): boolean {
    return this.isAdmin && order.status === 5;
  }

  requestCancellation(orderId: number): void {
    if (confirm('Are you sure you want to request cancellation for this order?')) {
      this.orderService.requestCancellation(orderId).subscribe({
        next: (response) => {
          this.toastr.success('Cancellation request sent to admin', 'Success');
          this.loadOrders(); 
        },
        error: (err) => {
          console.error('Cancellation request failed:', err);
          this.toastr.error(err.error?.message || 'Failed to request cancellation', 'Error');
        }
      });
    }
  }

  approveCancellation(orderId: number): void {
    if (confirm('Are you sure you want to approve this cancellation request?')) {
      this.orderService.approveCancellation(orderId).subscribe({
        next: (response) => {
          this.toastr.success('Cancellation approved successfully', 'Success');
          this.loadOrders();
        },
        error: (err) => {
          console.error('Cancellation approval failed:', err);
          this.toastr.error(err.error?.message || 'Failed to approve cancellation', 'Error');
        }
      });
    }
  }

  canDirectCancel(order: any): boolean {
    return this.isAdmin && order.status < 4;
  }

  // Update order status
  updateStatus(orderId: number, newStatus: number): void {
    const statusNames = ['Placed', 'Verified', 'Shipped', 'Delivered', 'Cancelled', 'Cancellation Requested'];
    const statusName = statusNames[newStatus];
    
    console.log('Updating order status:', { orderId, newStatus, statusName });
    console.log('Request body being sent:', JSON.stringify({ status: newStatus }));
    
    if (confirm(`Are you sure you want to mark this order as ${statusName}?`)) {
      // Call backend API to update status
      this.orderService.updateStatus(orderId, newStatus).subscribe({
        next: (response) => {
          console.log('Status update successful:', response);
          this.toastr.success(`Order #${orderId} marked as ${statusName}`, 'Success');
          this.loadOrders(); 
        },
        error: (err) => {
          console.error('Status update failed:', err);
          console.error('Error details:', {
            status: err.status,
            statusText: err.statusText,
            error: err.error,
            message: err.message
          });
          console.error('Backend error message:', err.error?.message || err.error);
          if (err.error?.message) {
            this.toastr.error(err.error.message, 'Backend Error');
          }
          this.toastr.error('Failed to update order status', 'Error');
        }
      });
    }
  }
}
