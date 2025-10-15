import { Component, signal, OnInit, HostListener } from '@angular/core';
import { RouterOutlet, RouterLink, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { CartService, AuthService, UserService } from './services';
import { UserRole } from './models';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, CommonModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  protected readonly title = signal('pharmacy-portal');
  cartItemCount = 0;
  isAuthenticated = false;
  isAdmin = false;
  isPharmacist = false;
  currentUser: any = null;
  userProfileImage: string | null = null;

  constructor(
    private cartService: CartService,
    private authService: AuthService,
    private userService: UserService,
    private router: Router,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.cartService.cart$.subscribe(cart => {
      this.cartItemCount = cart.totalItems;
    });

    this.authService.currentUser$.subscribe(user => {
      this.currentUser = user;
      this.isAuthenticated = this.authService.isAuthenticated();
      this.isAdmin = this.authService.hasRole(UserRole.Admin);
      this.isPharmacist = this.authService.hasRole(UserRole.Pharmacist);
      console.log('Auth state:', { user, isAuthenticated: this.isAuthenticated, isAdmin: this.isAdmin, isPharmacist: this.isPharmacist, userRole: this.authService.getUserRole() });
      
      // Load profile image when user is authenticated
      if (this.isAuthenticated) {
        this.loadUserProfile();
      } else {
        this.userProfileImage = null;
      }
      
      // Initialize tooltips after auth state changes
      setTimeout(() => this.initializeTooltips(), 100);
    });

    // Subscribe to profile updates
    this.userService.profileUpdated$.subscribe(() => {
      if (this.isAuthenticated) {
        this.loadUserProfile();
      }
    });
  }

  private initializeTooltips(): void {
    try {
      if (typeof (window as any).bootstrap !== 'undefined') {
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
          return new (window as any).bootstrap.Tooltip(tooltipTriggerEl);
        });
      }
    } catch (error) {
      console.warn('Bootstrap tooltips not available:', error);
    }
  }
  
  private loadUserProfile(): void {
    this.userService.getProfile().subscribe({
      next: (profile) => {
        this.userProfileImage = profile.profileImageUrl || null;
      },
      error: (err) => {
        console.error('Failed to load user profile:', err);
        this.userProfileImage = null;
      }
    });
  }

  refreshProfileImage(): void {
    if (this.isAuthenticated) {
      this.loadUserProfile();
    }
  }

  logout(): void {
    // Don't clear cart on logout - preserve items for next login
    this.authService.logout();
    this.toastr.success('Logged out successfully', 'Goodbye!');
    this.router.navigate(['/']);
  }
}
