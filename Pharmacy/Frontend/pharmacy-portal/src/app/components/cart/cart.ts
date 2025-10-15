import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { Cart as CartModel, OrderCreate, Prescription, Address } from '../../models';
import { CartService, OrderService, PrescriptionService, AddressService, AuthService, LocationService, LocationData } from '../../services';

@Component({
  selector: 'app-cart',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css'
})
export class Cart implements OnInit {
  cart: CartModel = { items: [], totalItems: 0, totalAmount: 0 };
  checkingOut = false;
  approvedPrescriptions: Prescription[] = [];
  showPrescriptionModal = false;
  selectedPrescriptionId: number | null = null;
  userAddresses: Address[] = [];
  currentLocation: LocationData | null = null;

  constructor(
    private cartService: CartService,
    private orderService: OrderService,
    private prescriptionService: PrescriptionService,
    private addressService: AddressService,
    private authService: AuthService,
    private locationService: LocationService,
    private router: Router,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.cartService.cart$.subscribe(cart => this.cart = cart);
    this.loadApprovedPrescriptions();
    this.loadUserAddresses();
  }

  loadApprovedPrescriptions(): void {
    this.prescriptionService.getAll().subscribe({
      next: (prescriptions) => {
        this.approvedPrescriptions = prescriptions;
        console.log('Prescriptions loaded successfully:', prescriptions);
      },
      error: (err) => {
        console.error('Failed to load prescriptions:', err);
        console.error('Error status:', err.status);
        console.error('Error message:', err.message);
        this.toastr.error('Failed to load prescriptions. Please try again.', 'Error');
      }
    });
  }

  loadUserAddresses(): void {
    const userId = this.authService.getCurrentUserId();
    if (userId && !isNaN(parseInt(userId))) {
      this.addressService.getByUserId(parseInt(userId)).subscribe({
        next: (addresses) => {
          this.userAddresses = addresses;
        },
        error: (err) => console.error('Failed to load addresses:', err)
      });
    }
  }

  updateQuantity(medicineId: number, event: any): void {
    const quantity = parseInt(event.target.value);
    if (quantity > 0) {
      this.cartService.updateQuantity(medicineId, quantity);
      this.toastr.info('Cart updated', 'Info');
    }
  }

  removeItem(medicineId: number): void {
    this.cartService.removeFromCart(medicineId);
    this.toastr.warning('Item removed from cart', 'Cart Updated');
  }

  private validateOrderRequirements(itemName?: string): boolean {
    if (this.userAddresses.length === 0) {
      this.toastr.warning('Please add a delivery address before placing an order.', 'Address Required');
      this.router.navigate(['/addresses']);
      return false;
    }
    if (this.approvedPrescriptions.length === 0) {
      const message = itemName 
        ? `You need to upload a prescription to order ${itemName}. Please upload a prescription first.`
        : 'You need to upload a prescription to place orders. Please upload a prescription first.';
      this.toastr.warning(message, 'No Prescription');
      this.router.navigate(['/prescriptions']);
      return false;
    }
    return true;
  }

  placeOrder(): void {
    if (this.validateOrderRequirements()) {
      this.showPrescriptionModal = true;
    }
  }

  placeOrderForItem(item: any): void {
    if (this.validateOrderRequirements(item.medicine.name)) {
      this.showPrescriptionModal = true;
    }
  }

  private createOrderData(): OrderCreate {
    return {
      items: this.cart.items.map(item => ({
        medicineId: item.medicine.id,
        quantity: item.quantity
      })),
      prescriptionId: this.selectedPrescriptionId!
    };
  }

  private submitOrder(orderData: OrderCreate): void {
    this.orderService.create(orderData).subscribe({
      next: (response) => {
        this.toastr.success('Order placed successfully!', 'Success');
        this.showPrescriptionModal = false;
        this.router.navigate(['/orders']);
      },
      error: (err) => {
        this.toastr.error(err.error?.message || 'Failed to place order', 'Error');
        this.checkingOut = false;
      }
    });
  }

  confirmOrder(): void {
    if (!this.selectedPrescriptionId) {
      this.toastr.warning('Please select a prescription', 'Selection Required');
      return;
    }

    this.checkingOut = true;
    const orderData = this.createOrderData();
    
    // Get location before placing order
    this.locationService.getCurrentLocation().then(location => {
      this.currentLocation = location;
      this.toastr.info(`Location: ${location.latitude.toFixed(4)}, ${location.longitude.toFixed(4)}`, 'Location Captured');
      this.submitOrder(orderData);
    }).catch(error => {
      this.toastr.warning('Location access denied. Order will be placed without location.', 'Location Warning');
      this.submitOrder(orderData);
    });
  }

  cancelOrder(): void {
    this.showPrescriptionModal = false;
    this.selectedPrescriptionId = null;
  }

  addPrescription(): void {
    this.showPrescriptionModal = false;
    this.router.navigate(['/prescriptions']);
  }

  testLocation(): void {
    this.locationService.getCurrentLocation().then(location => {
      this.currentLocation = location;
      this.toastr.success(`Location: ${location.latitude.toFixed(6)}, ${location.longitude.toFixed(6)} (±${location.accuracy.toFixed(0)}m)`, 'Location Retrieved');
    }).catch(error => {
      this.toastr.error(error.message, 'Location Error');
    });
  }


}
