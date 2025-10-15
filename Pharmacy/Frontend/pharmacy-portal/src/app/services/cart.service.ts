import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { Cart, CartItem, Medicine } from '../models';
import { AuthService } from './auth.service';

@Injectable({
  providedIn: 'root'
})
export class CartService {
  private cartSubject = new BehaviorSubject<Cart>({ items: [], totalItems: 0, totalAmount: 0 });
  public cart$ = this.cartSubject.asObservable();

  constructor(private authService: AuthService) {
    this.loadCart();
    
    // Subscribe to auth changes to load cart when user logs in
    this.authService.currentUser$.subscribe(user => {
      if (user && this.authService.isAuthenticated()) {
        this.loadCart(); // Load cart when user logs in
      } else if (!user) {
        // Clear cart display when user logs out (but keep in localStorage)
        this.cartSubject.next({ items: [], totalItems: 0, totalAmount: 0 });
      }
    });
  }

  addToCart(medicine: Medicine, quantity: number = 1): void {
    const cart = this.cartSubject.value;
    const existingItem = cart.items.find(item => item.medicine.id === medicine.id);

    if (existingItem) {
      existingItem.quantity += quantity;
      existingItem.subtotal = existingItem.quantity * existingItem.medicine.price;
    } else {
      cart.items.push({
        medicine,
        quantity,
        subtotal: medicine.price * quantity
      });
    }

    this.updateCart(cart);
  }

  removeFromCart(medicineId: number): void {
    const cart = this.cartSubject.value;
    cart.items = cart.items.filter(item => item.medicine.id !== medicineId);
    this.updateCart(cart);
  }

  updateQuantity(medicineId: number, quantity: number): void {
    const cart = this.cartSubject.value;
    const item = cart.items.find(item => item.medicine.id === medicineId);
    
    if (item) {
      item.quantity = quantity;
      item.subtotal = item.quantity * item.medicine.price;
      this.updateCart(cart);
    }
  }

  clearCart(): void {
    this.updateCart({ items: [], totalItems: 0, totalAmount: 0 });
  }

  private updateCart(cart: Cart): void {
    cart.totalItems = cart.items.reduce((total, item) => total + item.quantity, 0);
    cart.totalAmount = cart.items.reduce((total, item) => total + item.subtotal, 0);
    
    this.cartSubject.next(cart);
    this.saveCart(cart);
  }

  private saveCart(cart: Cart): void {
    const userId = this.authService.getCurrentUserId();
    if (userId) {
      localStorage.setItem(`cart_${userId}`, JSON.stringify(cart));
    }
  }

  private loadCart(): void {
    const userId = this.authService.getCurrentUserId();
    if (userId) {
      const saved = localStorage.getItem(`cart_${userId}`);
      if (saved) {
        this.cartSubject.next(JSON.parse(saved));
      }
    }
  }

  // Clear cart permanently (used after successful order)
  clearUserCart(): void {
    const userId = this.authService.getCurrentUserId();
    if (userId) {
      localStorage.removeItem(`cart_${userId}`);
    }
    this.cartSubject.next({ items: [], totalItems: 0, totalAmount: 0 });
  }
}