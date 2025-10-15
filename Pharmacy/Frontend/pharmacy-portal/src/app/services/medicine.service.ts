import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Medicine, MedicineCreate } from '../models';

@Injectable({
  providedIn: 'root'
})
export class MedicineService {
  private apiUrl = 'https://localhost:7164/api/Medicines';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Medicine[]> {
    return this.http.get<Medicine[]>(this.apiUrl);
  }

  getById(id: number): Observable<Medicine> {
    return this.http.get<Medicine>(`${this.apiUrl}/${id}`);
  }

  getByCategory(categoryId: number): Observable<Medicine[]> {
    return this.http.get<Medicine[]>(`${this.apiUrl}/ByCategory/${categoryId}`);
  }

  getByCategoryName(categoryName: string): Observable<Medicine[]> {
    return this.http.get<Medicine[]>(`${this.apiUrl}/ByCategoryName/${categoryName}`);
  }

  create(medicine: MedicineCreate): Observable<Medicine> {
    return this.http.post<Medicine>(this.apiUrl, medicine);
  }

  update(id: number, medicine: MedicineCreate): Observable<Medicine> {
    return this.http.put<Medicine>(`${this.apiUrl}/${id}`, medicine);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}