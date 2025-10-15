import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { User, UserRole } from '../../../models';
import { UserService, AuthService } from '../../../services';

@Component({
  selector: 'app-users',
  imports: [CommonModule, FormsModule],
  templateUrl: './users.html',
  styleUrl: './users.css'
})
export class Users implements OnInit {
  users: User[] = [];
  showCreateForm = false;
  newPharmacist = {
    name: '',
    email: '',
    phone: '',
    password: ''
  };

  constructor(
    private userService: UserService,
    private authService: AuthService,
    private toastr: ToastrService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.userService.getAll().subscribe({
      next: (users) => this.users = users.filter(user => user.role !== UserRole.Admin),
      error: (err) => this.toastr.error('Failed to load users', 'Error')
    });
  }

  getRoleClass(role: UserRole): string {
    const classes = {
      [UserRole.Admin]: 'bg-danger',
      [UserRole.Pharmacist]: 'bg-warning',
      [UserRole.Customer]: 'bg-primary'
    };
    return classes[role] || 'bg-secondary';
  }

  getRoleText(role: UserRole): string {
    return UserRole[role];
  }

  viewUser(id: number): void {
    const user = this.users.find(u => u.id === id);
    if (user) {
      const formHtml = `
        <!DOCTYPE html>
        <html>
        <head>
          <title>User Details - ${user.name}</title>
          <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet">
          <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons@1.7.2/font/bootstrap-icons.css" rel="stylesheet">
        </head>
        <body>
          <div class="container py-4">
            <div class="card">
              <div class="card-header bg-primary text-white">
                <h4 class="mb-0"><i class="bi bi-person me-2"></i>User Details</h4>
              </div>
              <div class="card-body">
                <form>
                  <div class="row">
                    <div class="col-md-6 mb-3">
                      <label class="form-label">Name</label>
                      <input type="text" class="form-control" value="${user.name}" readonly>
                    </div>
                    <div class="col-md-6 mb-3">
                      <label class="form-label">Email</label>
                      <input type="email" class="form-control" value="${user.email}" readonly>
                    </div>
                  </div>
                  <div class="row">
                    <div class="col-md-6 mb-3">
                      <label class="form-label">Role</label>
                      <input type="text" class="form-control" value="${UserRole[user.role]}" readonly>
                    </div>
                    <div class="col-md-6 mb-3">
                      <label class="form-label">Phone</label>
                      <input type="text" class="form-control" value="${user.phone || 'Not provided'}" readonly>
                    </div>
                  </div>
                  <div class="mb-3">
                    <label class="form-label">Created Date</label>
                    <input type="text" class="form-control" value="${new Date(user.createdDate).toLocaleDateString()}" readonly>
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
      
      const newWindow = window.open('', '_blank', 'width=600,height=500,scrollbars=yes,resizable=yes');
      if (newWindow) {
        newWindow.document.write(formHtml);
        newWindow.document.close();
      }
    } else {
      this.toastr.error('User not found', 'Error');
    }
  }

  editUser(id: number): void {
    this.router.navigate(['/admin/users/edit', id]);
  }

  deleteUser(id: number): void {
    if (confirm('Are you sure you want to delete this user?')) {
      this.userService.delete(id).subscribe({
        next: () => {
          this.toastr.success('User deleted successfully', 'Success');
          this.loadUsers();
        },
        error: (err) => this.toastr.error('Failed to delete user', 'Error')
      });
    }
  }

  createPharmacist(): void {
    this.showCreateForm = true;
  }

  submitPharmacist(): void {
    if (!this.newPharmacist.name.trim()) {
      this.toastr.error('Name is required', 'Validation Error');
      return;
    }
    
    if (!this.newPharmacist.email.trim()) {
      this.toastr.error('Email is required', 'Validation Error');
      return;
    }
    
    const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!emailRegex.test(this.newPharmacist.email.trim())) {
      this.toastr.error('Please enter a valid email address', 'Validation Error');
      return;
    }
    
    if (!this.newPharmacist.phone.trim()) {
      this.toastr.error('Phone is required', 'Validation Error');
      return;
    }
    
    const phoneRegex = /^[0-9]{10}$/;
    if (!phoneRegex.test(this.newPharmacist.phone.replace(/\D/g, ''))) {
      this.toastr.error('Please enter a valid 10-digit phone number', 'Validation Error');
      return;
    }
    
    if (!this.newPharmacist.password || this.newPharmacist.password.length < 6) {
      this.toastr.error('Password must be at least 6 characters', 'Validation Error');
      return;
    }
    
    const pharmacistData = {
      name: this.newPharmacist.name.trim(),
      email: this.newPharmacist.email.trim(),
      phone: this.newPharmacist.phone.replace(/\D/g, ''),
      password: this.newPharmacist.password,
      role: UserRole.Pharmacist
    };
    
    this.authService.registerPharmacist(pharmacistData).subscribe({
      next: () => {
        this.toastr.success('Pharmacist created successfully', 'Success');
        this.cancelCreate();
        this.loadUsers();
      },
      error: (err) => {
        console.error('Create pharmacist error:', err);
        const errorMessage = err.error?.message || 'Failed to create pharmacist';
        this.toastr.error(errorMessage, 'Error');
      }
    });
  }

  cancelCreate(): void {
    this.showCreateForm = false;
    this.newPharmacist = {
      name: '',
      email: '',
      phone: '',
      password: ''
    };
  }
}
