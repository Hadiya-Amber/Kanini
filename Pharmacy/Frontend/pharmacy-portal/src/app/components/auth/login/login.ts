import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../../services';
import { UserRole } from '../../../models';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  loginForm: FormGroup;
  loading = false;
  error = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private toastr: ToastrService
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.loading = true;
      this.error = '';
      
      console.log('Login attempt:', this.loginForm.value);
      
      this.authService.login(this.loginForm.value).subscribe({
        next: (response) => {
          console.log('Login success:', response);
          this.toastr.success('Login successful!', 'Welcome');
          
          // Redirect based on user role
          const userRole = this.authService.getUserRole();
          if (userRole === UserRole.Admin) {
            this.router.navigate(['/admin/dashboard']);
          } else if (userRole === UserRole.Pharmacist) {
            this.router.navigate(['/admin/prescriptions']);
          } else {
            this.router.navigate(['/']);
          }
        },
        error: (err) => {
          console.error('Login error:', err);
          console.error('Login error status:', err.status);
          console.error('Login error body:', err.error);
          console.error('Login error details:', JSON.stringify(err.error, null, 2));
          
          let errorMessage = 'Login failed';
          
          if (err.status === 0) {
            errorMessage = 'Cannot connect to server. Please check if the backend is running on port 7164.';
          } else if (err.status === 401) {
            errorMessage = err.error?.message || 'Invalid email or password. Please check your credentials.';
          } else if (err.error?.message) {
            errorMessage = err.error.message;
          }
          
          this.toastr.error(errorMessage, 'Login Failed');
          this.loading = false;
        }
      });
    }
  }
}
