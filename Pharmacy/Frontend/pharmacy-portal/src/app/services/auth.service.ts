import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { tap } from 'rxjs/operators';
import { UserLogin, LoginResponse, UserRole } from '../models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'https://localhost:7164/api';
  private currentUserSubject = new BehaviorSubject<any>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    const token = localStorage.getItem('token');
    if (token) {
      this.setCurrentUser();
    }
  }

  login(credentials: UserLogin): Observable<any> {
    console.log('Auth service login URL:', `${this.apiUrl}/Auth/login`);
    return this.http.post<any>(`${this.apiUrl}/Auth/login`, credentials)
      .pipe(tap(response => {
        console.log('Login response:', response);
        localStorage.setItem('token', response.token);
        
        // Extract userId from JWT token
        const userId = this.extractUserIdFromToken(response.token);
        console.log('Extracted userId from token:', userId);
        
        localStorage.setItem('userId', userId || response.userId || response.id);
        localStorage.setItem('userName', response.name);
        localStorage.setItem('userRole', response.role);
        console.log('Stored userId:', localStorage.getItem('userId'));
        this.setCurrentUser();
      }));
  }

  registerCustomer(userData: any): Observable<any> {
    console.log('Auth service register customer URL:', `${this.apiUrl}/Auth/register-customer`);
    console.log('Register customer data being sent:', JSON.stringify(userData, null, 2));
    
    return this.http.post(`${this.apiUrl}/Auth/register-customer`, userData).pipe(
      tap({
        next: (response) => console.log('Register customer response:', response),
        error: (error) => {
          console.error('Register customer HTTP error:', error);
          console.error('Error body:', error.error);
        }
      })
    );
  }

  registerPharmacist(userData: any): Observable<any> {
    console.log('Auth service register pharmacist URL:', `${this.apiUrl}/Auth/register-pharmacist`);
    console.log('Register pharmacist data being sent:', JSON.stringify(userData, null, 2));
    
    return this.http.post(`${this.apiUrl}/Auth/register-pharmacist`, userData).pipe(
      tap({
        next: (response) => console.log('Register pharmacist response:', response),
        error: (error) => {
          console.error('Register pharmacist HTTP error:', error);
          console.error('Error body:', error.error);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('userId');
    localStorage.removeItem('userName');
    localStorage.removeItem('userRole');
    this.currentUserSubject.next(null);
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('token');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  getUserRole(): UserRole | null {
    const role = localStorage.getItem('userRole');
    if (role) {
      // Handle both string and numeric role values
      if (typeof role === 'string' && isNaN(Number(role))) {
        return UserRole[role as keyof typeof UserRole];
      } else {
        return Number(role) as UserRole;
      }
    }
    return null;
  }

  hasRole(role: UserRole): boolean {
    const userRole = this.getUserRole();
    console.log('Checking role:', { userRole, expectedRole: role, match: userRole === role });
    return userRole === role;
  }

  getCurrentUserId(): string | null {
    return localStorage.getItem('userId');
  }

  private extractUserIdFromToken(token: string): string | null {
    try {
      const payload = JSON.parse(atob(token.split('.')[1]));
      return payload.nameid || payload.sub || payload.userId;
    } catch (error) {
      console.error('Error extracting userId from token:', error);
      return null;
    }
  }

  private setCurrentUser(): void {
    const user = {
      name: localStorage.getItem('userName'),
      role: localStorage.getItem('userRole')
    };
    this.currentUserSubject.next(user);
  }
}