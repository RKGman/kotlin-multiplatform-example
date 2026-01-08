import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';

import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';

import { Order, UpdateOrderRequest } from '../../models/order.model';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatToolbarModule,
    MatChipsModule,
    MatDividerModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  templateUrl: './order-detail.component.html',
  styleUrl: './order-detail.component.scss'
})
export class OrderDetailComponent implements OnInit {
  order: Order | null = null;
  orderForm!: FormGroup;
  loading = false;
  loggingOut = false;
  error: string | null = null;
  orderId: string | null = null;
  editMode = false;
  submitting = false;
  starting = false;
  completing = false;
  cancelling = false;
  reverting = false;
  minDate: Date;
  products: Product[] = [];
  loadingProducts = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private fb: FormBuilder,
    // private orderService: OrderService,
    // private productService: ProductService,
    private sdk: KotlinSdkService
  ) {
    // Set minimum date to tomorrow
    this.minDate = new Date();
    this.minDate.setDate(this.minDate.getDate() + 1);
  }

  ngOnInit(): void {
    this.orderId = this.route.snapshot.paramMap.get('id');
    this.initializeForm();
    this.loadProducts();
    if (this.orderId) {
      this.loadOrderDetails();
    } else {
      this.error = 'Invalid order ID';
    }
  }

  async loadProducts(): Promise<void> {
    this.loadingProducts = true;

    try {
      // Load only active products for order editing
      const response = await this.sdk.products.getAllProducts();
      this.loadingProducts = false;

      if (response.success && response.data) {
        // Convert Kotlin List to JavaScript Array and filter to only active products
        const products = (response.data as any).toArray ? (response.data as any).toArray() : response.data;
        this.products = products.filter((p: any) => p.isActive);
      } else {
        console.error('Failed to load products:', response.message);
      }
    } catch (error) {
      this.loadingProducts = false;
      console.error('Error loading products:', error);
    }
  }

  initializeForm(): void {
    this.orderForm = this.fb.group({
      customerName: ['', [Validators.required, Validators.maxLength(200)]],
      customerPhone: ['', [Validators.required, Validators.maxLength(50)]],
      customerEmail: ['', [Validators.required, Validators.email, Validators.maxLength(255)]],
      productId: ['', Validators.required],
      quantity: [1, [Validators.required, Validators.min(1), Validators.max(1000)]],
      requestedDeliveryDate: ['', Validators.required],
      notes: ['', Validators.maxLength(1000)]
    });
  }

  async loadOrderDetails(): Promise<void> {
    if (!this.orderId) return;

    this.loading = true;
    this.error = null;

    try {
      const response = await this.sdk.orders.getOrderById(this.orderId);
      this.loading = false;

      if (response.success && response.data) {
        this.order = response.data;
        this.populateForm();
      } else {
        this.error = response.message || 'Failed to load order details';
      }
    } catch (error: any) {
      this.loading = false;
      if (error.status === 404) {
        this.error = 'Order not found';
      } else if (error.status === 403) {
        this.error = 'You do not have permission to view this order';
      } else {
        this.error = error.error?.message || 'Failed to load order details. Please try again.';
      }
      console.error('Error loading order details:', error);
    }
  }

  populateForm(): void {
    if (!this.order) return;

    this.orderForm.patchValue({
      customerName: this.order.customerName,
      customerPhone: this.order.customerPhone,
      customerEmail: this.order.customerEmail,
      productId: this.order.productId,
      quantity: this.order.quantity,
      requestedDeliveryDate: new Date(this.order.requestedDeliveryDate),
      notes: this.order.notes
    });
  }

  onEdit(): void {
    this.editMode = true;
    this.error = null;
  }

  onCancel(): void {
    this.editMode = false;
    this.error = null;
    this.populateForm(); // Reset form to original values
  }

  async onSave(): Promise<void> {
    if (this.orderForm.invalid) {
      this.markFormGroupTouched(this.orderForm);
      return;
    }

    if (!this.orderId) {
      this.error = 'Invalid order ID';
      return;
    }

    this.submitting = true;
    this.error = null;

    const formValue = this.orderForm.value;

    // Use SDK helper to create proper Kotlin UpdateOrderRequest
    const updateRequest = this.sdk.orders.updateOrderRequest(
      formValue.customerName,
      formValue.customerPhone,
      formValue.customerEmail,
      formValue.productId,
      formValue.quantity,
      new Date(formValue.requestedDeliveryDate).toISOString(),
      formValue.notes || ''
    );

    try {
      const response = await this.sdk.orders.updateOrder(this.orderId, updateRequest);
      this.submitting = false;

      if (response.success && response.data) {
        this.order = response.data;
        this.populateForm();
        this.editMode = false;
      } else {
        this.error = response.message || 'Failed to update order';
        if (response.errors && response.errors.length > 0) {
          this.error = response.errors.join(', ');
        }
      }
    } catch (error: any) {
      this.submitting = false;
      if (error.error?.errors && Array.isArray(error.error.errors)) {
        this.error = error.error.errors.join(', ');
      } else if (error.error?.message) {
        this.error = error.error.message;
      } else {
        this.error = 'Failed to update order. Please try again.';
      }
      console.error('Error updating order:', error);
    }
  }

  async onStartOrder(): Promise<void> {
    if (!this.orderId) {
      this.error = 'Invalid order ID';
      return;
    }

    if (!this.order) {
      this.error = 'No order data available';
      return;
    }

    // Check if order is already in progress, completed, or cancelled
    if (this.order.status.toLowerCase() === 'inprogress') {
      this.error = 'This order is already in progress';
      return;
    }

    if (this.order.status.toLowerCase() === 'completed') {
      this.error = 'Cannot start a completed order';
      return;
    }

    if (this.order.status.toLowerCase() === 'cancelled') {
      this.error = 'Cannot start a cancelled order';
      return;
    }

    this.starting = true;
    this.error = null;

    try {
      const response = await this.sdk.orders.startOrder(this.orderId);
      this.starting = false;

      if (response.success && response.data) {
        this.order = response.data;
        this.populateForm();
      } else {
        this.error = response.message || 'Failed to start order';
        if (response.errors && response.errors.length > 0) {
          this.error = response.errors.join(', ');
        }
      }
    } catch (error: any) {
      this.starting = false;
      if (error.error?.errors && Array.isArray(error.error.errors)) {
        this.error = error.error.errors.join(', ');
      } else if (error.error?.message) {
        this.error = error.error.message;
      } else {
        this.error = 'Failed to start order. Please try again.';
      }
      console.error('Error starting order:', error);
    }
  }

  async onMarkAsComplete(): Promise<void> {
    if (!this.orderId) {
      this.error = 'Invalid order ID';
      return;
    }

    if (!this.order) {
      this.error = 'No order data available';
      return;
    }

    // Check if order is already completed or cancelled
    if (this.order.status.toLowerCase() === 'completed') {
      this.error = 'This order is already completed';
      return;
    }

    if (this.order.status.toLowerCase() === 'cancelled') {
      this.error = 'Cannot complete a cancelled order';
      return;
    }

    this.completing = true;
    this.error = null;

    try {
      const response = await this.sdk.orders.completeOrder(this.orderId);
      this.completing = false;

      if (response.success && response.data) {
        this.order = response.data;
        this.populateForm();
      } else {
        this.error = response.message || 'Failed to mark order as complete';
        if (response.errors && response.errors.length > 0) {
          this.error = response.errors.join(', ');
        }
      }
    } catch (error: any) {
      this.completing = false;
      if (error.error?.errors && Array.isArray(error.error.errors)) {
        this.error = error.error.errors.join(', ');
      } else if (error.error?.message) {
        this.error = error.error.message;
      } else {
        this.error = 'Failed to mark order as complete. Please try again.';
      }
      console.error('Error marking order as complete:', error);
    }
  }

  async onCancelOrder(): Promise<void> {
    if (!this.orderId) {
      this.error = 'Invalid order ID';
      return;
    }

    if (!this.order) {
      this.error = 'No order data available';
      return;
    }

    // Check if order is already cancelled or completed
    if (this.order.status.toLowerCase() === 'cancelled') {
      this.error = 'This order is already cancelled';
      return;
    }

    if (this.order.status.toLowerCase() === 'completed') {
      this.error = 'Cannot cancel a completed order';
      return;
    }

    this.cancelling = true;
    this.error = null;

    try {
      const response = await this.sdk.orders.cancelOrder(this.orderId);
      this.cancelling = false;

      if (response.success && response.data) {
        this.order = response.data;
        this.populateForm();
      } else {
        this.error = response.message || 'Failed to cancel order';
        if (response.errors && response.errors.length > 0) {
          this.error = response.errors.join(', ');
        }
      }
    } catch (error: any) {
      this.cancelling = false;
      if (error.error?.errors && Array.isArray(error.error.errors)) {
        this.error = error.error.errors.join(', ');
      } else if (error.error?.message) {
        this.error = error.error.message;
      } else {
        this.error = 'Failed to cancel order. Please try again.';
      }
      console.error('Error cancelling order:', error);
    }
  }

  async onRevertToPending(): Promise<void> {
    if (!this.orderId) {
      this.error = 'Invalid order ID';
      return;
    }

    if (!this.order) {
      this.error = 'No order data available';
      return;
    }

    // Check if order is already pending
    if (this.order.status.toLowerCase() === 'pending') {
      this.error = 'This order is already pending';
      return;
    }

    this.reverting = true;
    this.error = null;

    try {
      const response = await this.sdk.orders.revertOrder(this.orderId);
      this.reverting = false;

      if (response.success && response.data) {
        this.order = response.data;
        this.populateForm();
      } else {
        this.error = response.message || 'Failed to revert order to pending';
        if (response.errors && response.errors.length > 0) {
          this.error = response.errors.join(', ');
        }
      }
    } catch (error: any) {
      this.reverting = false;
      if (error.error?.errors && Array.isArray(error.error.errors)) {
        this.error = error.error.errors.join(', ');
      } else if (error.error?.message) {
        this.error = error.error.message;
      } else {
        this.error = 'Failed to revert order to pending. Please try again.';
      }
      console.error('Error reverting order to pending:', error);
    }
  }

  async onLogout(): Promise<void> {
    this.loggingOut = true;

    try {
      await this.sdk.auth.logout();
      this.loggingOut = false;
      this.router.navigate(['/login']);
    } catch (error) {
      this.loggingOut = false;
      console.error('Logout error:', error);
      this.router.navigate(['/login']);
    }
  }

  private markFormGroupTouched(formGroup: FormGroup): void {
    Object.keys(formGroup.controls).forEach(key => {
      const control = formGroup.get(key);
      control?.markAsTouched();
    });
  }

  getErrorMessage(fieldName: string): string {
    const control = this.orderForm.get(fieldName);
    if (!control || !control.touched || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return `${this.getFieldLabel(fieldName)} is required`;
    }
    if (control.errors['email']) {
      return 'Please enter a valid email address';
    }
    if (control.errors['maxLength']) {
      return `${this.getFieldLabel(fieldName)} is too long`;
    }
    if (control.errors['min']) {
      return 'Quantity must be at least 1';
    }
    if (control.errors['max']) {
      return 'Quantity cannot exceed 1000';
    }
    return '';
  }

  private getFieldLabel(fieldName: string): string {
    const labels: { [key: string]: string } = {
      customerName: 'Customer name',
      customerPhone: 'Phone number',
      customerEmail: 'Email address',
      productId: 'Product',
      quantity: 'Quantity',
      requestedDeliveryDate: 'Delivery date',
      notes: 'Notes'
    };
    return labels[fieldName] || fieldName;
  }

  canStartOrder(): boolean {
    if (!this.order) return false;
    const status = this.order.status.toLowerCase();
    return status === 'pending';
  }

  canMarkAsComplete(): boolean {
    if (!this.order) return false;
    const status = this.order.status.toLowerCase();
    return status !== 'completed' && status !== 'cancelled';
  }

  canCancelOrder(): boolean {
    if (!this.order) return false;
    const status = this.order.status.toLowerCase();
    return status !== 'cancelled' && status !== 'completed';
  }

  canRevertToPending(): boolean {
    if (!this.order) return false;
    const status = this.order.status.toLowerCase();
    return status === 'completed' || status === 'inprogress' || status === 'cancelled';
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  formatDateTime(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: 'numeric',
      minute: '2-digit',
      hour12: true
    });
  }
}
