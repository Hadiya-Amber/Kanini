import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order, OrderCreate, OrderStatus, OrderStatusUpdateResponse } from '../models';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private apiUrl = 'https://localhost:7164/api/order';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  getById(id: number): Observable<Order> {
    return this.http.get<Order>(`${this.apiUrl}/${id}`);
  }

  create(order: OrderCreate): Observable<any> {
    return this.http.post<any>(this.apiUrl, order);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  updateStatus(orderId: number, newStatus: number): Observable<any> {
    return this.http.put(`${this.apiUrl}/${orderId}/status`, newStatus);
  }

  requestCancellation(orderId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${orderId}/request-cancellation`, {});
  }

  approveCancellation(orderId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${orderId}/approve-cancellation`, {});
  }
}