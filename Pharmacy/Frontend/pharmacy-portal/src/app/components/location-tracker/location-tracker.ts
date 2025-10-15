import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LocationService, LocationData } from '../../services';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-location-tracker',
  imports: [CommonModule],
  template: `
    <div class="card">
      <div class="card-header">
        <h5><i class="bi bi-geo-alt"></i> Location Tracker</h5>
      </div>
      <div class="card-body">
        <button class="btn btn-primary" (click)="getCurrentLocation()" [disabled]="loading">
          <i class="bi bi-geo-alt-fill"></i> 
          {{ loading ? 'Getting Location...' : 'Get Current Location' }}
        </button>
        
        <div *ngIf="currentLocation" class="mt-3">
          <h6>Current Location:</h6>
          <p><strong>Latitude:</strong> {{ currentLocation.latitude.toFixed(6) }}</p>
          <p><strong>Longitude:</strong> {{ currentLocation.longitude.toFixed(6) }}</p>
          <p><strong>Accuracy:</strong> ±{{ currentLocation.accuracy.toFixed(0) }}m</p>
          
          <a [href]="getGoogleMapsUrl()" target="_blank" class="btn btn-outline-primary btn-sm">
            <i class="bi bi-map"></i> View on Google Maps
          </a>
        </div>
      </div>
    </div>
  `
})
export class LocationTracker {
  currentLocation: LocationData | null = null;
  loading = false;

  constructor(
    private locationService: LocationService,
    private toastr: ToastrService
  ) {}

  getCurrentLocation(): void {
    this.loading = true;
    this.locationService.getCurrentLocation().then(location => {
      this.currentLocation = location;
      this.loading = false;
      this.toastr.success('Location retrieved successfully', 'Success');
    }).catch(error => {
      this.loading = false;
      this.toastr.error(error.message, 'Location Error');
    });
  }

  getGoogleMapsUrl(): string {
    if (!this.currentLocation) return '';
    return `https://www.google.com/maps?q=${this.currentLocation.latitude},${this.currentLocation.longitude}`;
  }
}