import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { User, UserRole } from '../../../models';
import { UserService } from '../../../services';

@Component({
  selector: 'app-edit-user',
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container py-4">
      <div class="card">
        <div class="card-header bg-primary text-white">
          <h4 class="mb-0"><i class="bi bi-person-gear me-2"></i>Edit User</h4>
        </div>
        <div class="card-body">
          <form (ngSubmit)="updateUser()" #userForm="ngForm" *ngIf="user">
            <div class="row">
              <div class="col-md-6 mb-3">
                <label class="form-label">Name *</label>
                <input type="text" class="form-control" [(ngModel)]="user.name" name="name" required pattern="[a-zA-Z\s]+" title="Name should only contain letters and spaces">
              </div>
              <div class="col-md-6 mb-3">
                <label class="form-label">Email *</label>
                <input type="email" class="form-control" [(ngModel)]="user.email" name="email" required>
              </div>
            </div>
            <div class="row">
              <div class="col-md-6 mb-3">
                <label class="form-label">Phone</label>
                <input type="text" class="form-control" [(ngModel)]="user.phone" name="phone">
              </div>
              <div class="col-md-6 mb-3">
                <label class="form-label">Role</label>
                <select class="form-control" [(ngModel)]="user.role" name="role" [disabled]="user.role === UserRole.Admin">
                  <option [value]="UserRole.Customer">Customer</option>
                  <option [value]="UserRole.Pharmacist">Pharmacist</option>
                  <option [value]="UserRole.Admin">Admin</option>
                </select>
              </div>
            </div>
            <div class="row">
              <div class="col-md-6 mb-3">
                <label class="form-label">Date of Birth</label>
                <input type="date" class="form-control" [(ngModel)]="dateOfBirth" name="dateOfBirth">
              </div>
              <div class="col-md-6 mb-3">
                <label class="form-label">Gender</label>
                <select class="form-control" [(ngModel)]="user.gender" name="gender">
                  <option value="">Select Gender</option>
                  <option value="Male">Male</option>
                  <option value="Female">Female</option>
                  <option value="Other">Other</option>
                </select>
              </div>
            </div>
            <div class="mb-3">
              <label class="form-label">Emergency Contact</label>
              <input type="text" class="form-control" [(ngModel)]="user.emergencyContact" name="emergencyContact">
            </div>
            <div class="d-flex gap-2">
              <button type="submit" class="btn btn-primary" [disabled]="!userForm.form.valid || loading">
                <i class="bi bi-check-circle me-2"></i>Update User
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
export class EditUser implements OnInit {
  user: any = null;
  dateOfBirth: string = '';
  loading = false;
  UserRole = UserRole;

  constructor(
    private userService: UserService,
    private router: Router,
    private route: ActivatedRoute,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.params['id'];
    this.loadUser(id);
  }

  loadUser(id: number): void {
    this.userService.getById(id).subscribe({
      next: (user) => {
        this.user = user;
        this.dateOfBirth = user.dateOfBirth ? new Date(user.dateOfBirth).toISOString().split('T')[0] : '';
      },
      error: (err) => {
        this.toastr.error('Failed to load user', 'Error');
        this.goBack();
      }
    });
  }

  updateUser(): void {
    if (!this.user) return;
    
    this.loading = true;
    const updatedUser = {
      name: this.user.name,
      email: this.user.email,
      phone: this.user.phone || '',
      role: this.user.role,
      dateOfBirth: this.dateOfBirth ? new Date(this.dateOfBirth) : undefined,
      gender: this.user.gender,
      emergencyContact: this.user.emergencyContact,
      password: 'unchanged'
    };

    this.userService.update(this.user.id, updatedUser).subscribe({
      next: () => {
        this.toastr.success('User updated successfully', 'Success');
        this.goBack();
      },
      error: (err) => {
        this.toastr.error('Failed to update user', 'Error');
        this.loading = false;
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/admin/users']);
  }
}