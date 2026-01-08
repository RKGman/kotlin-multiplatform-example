import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatChipsModule } from '@angular/material/chips';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';

import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    ReactiveFormsModule,
    MatCardModule,
    MatTableModule,
    MatProgressSpinnerModule,
    MatIconModule,
    MatButtonModule,
    MatChipsModule,
    MatToolbarModule,
    MatFormFieldModule,
    MatInputModule
  ],
  templateUrl: './order-list.component.html',
  styleUrl: './order-list.component.scss'
})
export class OrderListComponent implements OnInit, OnDestroy {
  orders: Order[] = [];
  loading = false;
  error: string | null = null;
  loggingOut = false;
  displayedColumns: string[] = ['customerName', 'productType', 'quantity', 'deliveryDate', 'status'];
  searchControl = new FormControl('');
  private destroy$ = new Subject<void>();

  constructor(
    // private orderService: OrderService,
    private sdk: KotlinSdkService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadOrders();
    this.setupSearchListener();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  setupSearchListener(): void {
    this.searchControl.valueChanges
      .pipe(
        debounceTime(300), // Wait 300ms after user stops typing
        distinctUntilChanged(), // Only emit when value actually changes
        takeUntil(this.destroy$)
      )
      .subscribe((searchQuery) => {
        this.loadOrders(searchQuery || '');
      });
  }

  async loadOrders(searchQuery: string = ''): Promise<void> {
    this.loading = true;
    this.error = null;

    try {
      console.log('[OrderList] Calling getOrders with query:', searchQuery);
      const response = await this.sdk.orders.getAllOrders(searchQuery);
      console.log('[OrderList] Response received:', response);
      
      this.loading = false;

      if (response && response.success) {
        console.log('[OrderList] Success! Data:', response.data);
        // Convert Kotlin List to JavaScript Array
        const data = response.data;
        if (data && typeof (data as any).toArray === 'function') {
          this.orders = (data as any).toArray();
        } else if (Array.isArray(data)) {
          this.orders = data;
        } else {
          this.orders = [];
        }
        console.log('[OrderList] Orders set:', this.orders);
      } else {
        console.warn('[OrderList] Response failure:', response);
        this.error = response?.message || 'Failed to load orders';
      }
    } catch (error: any) {
      this.loading = false;
      this.error = error.error?.message || 'Failed to load orders. Please try again.';
      console.error('[OrderList] Error loading orders:', error);
    }
  }

  clearSearch(): void {
    this.searchControl.setValue('');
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

  onOrderClick(order: Order): void {
    this.router.navigate(['/orders', order.orderId]);
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric'
    });
  }
}
