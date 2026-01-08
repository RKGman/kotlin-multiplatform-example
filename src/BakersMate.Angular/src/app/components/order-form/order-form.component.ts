import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormControl } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSelectModule } from '@angular/material/select';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatToolbarModule } from '@angular/material/toolbar';

import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';

import { CreateOrderRequest } from '../../models/order.model';
import { Product } from '../../models/product.model';
import { Observable } from 'rxjs';
import { map, startWith } from 'rxjs/operators';

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatSelectModule,
    MatAutocompleteModule,
    MatProgressSpinnerModule,
    MatToolbarModule
  ],
  templateUrl: './order-form.component.html',
  styleUrl: './order-form.component.scss'
})
export class OrderFormComponent implements OnInit {
  orderForm!: FormGroup;
  submitting = false;
  loggingOut = false;
  loadingProducts = false;
  error: string | null = null;
  minDate: Date;
  products: Product[] = [];
  productSearchControl = new FormControl('');
  filteredProducts!: Observable<Product[]>;

  constructor(
    private fb: FormBuilder,
    // private orderService: OrderService,
    // private productService: ProductService,
    private sdk: KotlinSdkService,
    private router: Router
  ) {
    // Set minimum date to tomorrow
    this.minDate = new Date();
    this.minDate.setDate(this.minDate.getDate() + 1);
  }

  ngOnInit(): void {
    this.initializeForm();
    this.loadProducts();
  }

  async loadProducts(): Promise<void> {
    this.loadingProducts = true;

    try {
      // Only load active products for order creation
      const response = await this.sdk.products.getAllProducts();
      this.loadingProducts = false;

      if (response.success && response.data) {
        // Convert Kotlin List to JavaScript Array and filter to only active products
        const products = (response.data as any).toArray ? (response.data as any).toArray() : response.data;
        this.products = products.filter((p: any) => p.isActive);

        // Set up filtered products observable for autocomplete
        this.filteredProducts = this.productSearchControl.valueChanges.pipe(
          startWith(''),
          map(value => this._filterProducts(value || ''))
        );

        // Set the first product as default if available
        if (this.products.length > 0 && !this.orderForm.get('productId')?.value) {
          this.orderForm.patchValue({ productId: this.products[0].productId });
          this.productSearchControl.setValue(this.getProductDisplayName(this.products[0]));
        }
      } else {
        this.error = 'Failed to load product templates';
      }
    } catch (error) {
      this.loadingProducts = false;
      this.error = 'Failed to load product templates. Please try again.';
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

  async onSubmit(): Promise<void> {
    if (this.orderForm.invalid) {
      this.markFormGroupTouched(this.orderForm);
      return;
    }

    this.submitting = true;
    this.error = null;

    const formValue = this.orderForm.value;

    // Use SDK helper to create proper Kotlin CreateOrderRequest
    const request = this.sdk.orders.createOrderRequest(
      formValue.customerName,
      formValue.customerPhone,
      formValue.customerEmail,
      formValue.productId,
      formValue.quantity,
      new Date(formValue.requestedDeliveryDate).toISOString(),
      formValue.notes || null
    );

    try {
      const response = await this.sdk.orders.createOrder(request);
      this.submitting = false;

      if (response.success) {
        // Navigate to order list on success
        this.router.navigate(['/orders']);
      } else {
        this.error = response.message || 'Failed to create order';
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
        this.error = 'Failed to create order. Please try again.';
      }
      console.error('Error creating order:', error);
    }
  }

  onCancel(): void {
    this.router.navigate(['/orders']);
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

  getProductDisplayName(product: Product): string {
    let displayName = product.productName;
    if (product.yieldDescription) {
      displayName += ` - ${product.yieldDescription}`;
    }
    if (product.isSystemTemplate) {
      displayName += ' (System Template)';
    }
    return displayName;
  }

  private _filterProducts(value: string | Product): Product[] {
    // Handle both string input and Product object from autocomplete
    const filterValue = typeof value === 'string' ? value.toLowerCase() : this.getProductDisplayName(value).toLowerCase();
    return this.products.filter(product =>
      this.getProductDisplayName(product).toLowerCase().includes(filterValue)
    );
  }

  onProductSelected(product: Product): void {
    this.orderForm.patchValue({ productId: product.productId });
    this.productSearchControl.setValue(this.getProductDisplayName(product));
  }

  displayProduct(product: Product): string {
    return product ? this.getProductDisplayName(product) : '';
  }
}
