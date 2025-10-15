import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../../services';
import { UserRole } from '../../../models';

@Component({
  selector: 'app-register',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  registerForm: FormGroup;
  loading = false;
  error = '';
  success = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private toastr: ToastrService
  ) {
    this.registerForm = this.fb.group({
      firstName: ['', [Validators.required, Validators.minLength(2), Validators.pattern(/^[a-zA-Z\s]+$/)]],
      lastName: ['', [Validators.required, Validators.minLength(2), Validators.pattern(/^[a-zA-Z\s]+$/)]],
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      role: [2, Validators.required],
      phone: ['', [Validators.required, Validators.pattern(/^[0-9]{10}$/)]],
      dateOfBirth: [null],
      gender: [null],
      emergencyContact: [null, Validators.pattern(/^[0-9]{10}$/)]
    });
  }

  onSubmit(): void {
    // Mark all fields as touched to show validation errors
    this.registerForm.markAllAsTouched();
    
    if (this.registerForm.valid) {
      this.loading = true;
      this.error = '';
      this.success = '';
      
      // Format data to match backend DTO expectations
      const formData = {
        name: `${this.registerForm.value.firstName?.trim()} ${this.registerForm.value.lastName?.trim()}`.trim(),
        email: this.registerForm.value.email?.trim(),
        password: this.registerForm.value.password,
        role: 'Customer', // Backend expects string role
        phone: this.registerForm.value.phone?.trim(),
        dateOfBirth: this.registerForm.value.dateOfBirth || null,
        gender: this.registerForm.value.gender?.trim() || null,
        emergencyContact: this.registerForm.value.emergencyContact?.trim() || null,
        preferredPaymentMethod: null,
        healthNotes: null
      };
      
      console.log('Register form data:', formData);
      console.log('Form valid:', this.registerForm.valid);
      

      
      console.log('Sending to:', 'https://localhost:7164/api/Auth/register-customer');
      console.log('Data being sent:', JSON.stringify(formData, null, 2));
      
      this.authService.registerCustomer(formData).subscribe({
        next: (response) => {
          console.log('Register success:', response);
          this.toastr.success('Registration successful! Redirecting to login...', 'Success');
          this.loading = false;
          setTimeout(() => this.router.navigate(['/login']), 2000);
        },
        error: (err) => {
          console.error('Register error full:', err);
          console.error('Error status:', err.status);
          console.error('Error message:', err.error);
          console.error('Error details:', JSON.stringify(err.error, null, 2));
          
          let errorMessage = 'Registration failed';
          
          if (err.status === 0) {
            errorMessage = 'Cannot connect to server. Please check if the backend is running on port 7164.';
          } else if (err.status === 400) {
            errorMessage = err.error?.message || err.error?.title || 'Invalid registration data. Please check all fields.';
          } else if (err.error?.message) {
            errorMessage = err.error.message;
          }
          
          this.toastr.error(errorMessage, 'Registration Error');
          this.loading = false;
        }
      });
    } else {
      this.toastr.error('Please fill in all required fields correctly', 'Form Invalid');
      console.log('Form is invalid:', this.registerForm.errors);
      console.log('Form controls status:', {
        firstName: this.registerForm.get('firstName')?.errors,
        lastName: this.registerForm.get('lastName')?.errors,
        email: this.registerForm.get('email')?.errors,
        password: this.registerForm.get('password')?.errors,
        phone: this.registerForm.get('phone')?.errors
      });
    }
  }
}
