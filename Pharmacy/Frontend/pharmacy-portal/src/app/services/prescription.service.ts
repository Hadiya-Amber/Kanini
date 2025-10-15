import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Prescription, PrescriptionCreate } from '../models';

@Injectable({
  providedIn: 'root'
})
export class PrescriptionService {
  private apiUrl = 'https://localhost:7164/api/Prescription';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Prescription[]> {
    return this.http.get<Prescription[]>(this.apiUrl);
  }

  getById(id: number): Observable<Prescription> {
    return this.http.get<Prescription>(`${this.apiUrl}/${id}`);
  }

  upload(formData: FormData): Observable<Prescription> {
    return this.http.post<Prescription>(`${this.apiUrl}/upload`, formData);
  }

  verify(id: number, isVerified: boolean, remarks?: string): Observable<any> {
    const body = remarks ? { remarks } : {};
    return this.http.patch(`${this.apiUrl}/verify/${id}?isVerified=${isVerified}`, body);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  downloadFile(prescriptionId: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/download/${prescriptionId}`, {
      responseType: 'blob'
    });
  }
}