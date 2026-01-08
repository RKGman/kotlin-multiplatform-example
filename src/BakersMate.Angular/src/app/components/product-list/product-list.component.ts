import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatTooltipModule } from '@angular/material/tooltip';
import { Subject } from 'rxjs';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';

import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { Product } from '../../models/product.model';
import { ConfirmDialogComponent } from '../confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatTableModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatToolbarModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSlideToggleModule,
    MatDialogModule,
    MatTooltipModule
  ],
  templateUrl: './product-list.component.html',
  styleUrl: './product-list.component.scss'
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  loading = false;
  loggingOut = false;
  duplicating: { [key: string]: boolean } = {};
  deleting: { [key: string]: boolean } = {};
  togglingStatus: { [key: string]: boolean } = {};
  error: string | null = null;

  // Filter properties
  searchTerm = '';
  selectedCategory = '';
  hideInactive = false;
  private searchSubject = new Subject<string>();

  categories = ['Bread', 'Cake', 'Pastry', 'Cookie', 'Other'];

  displayedColumns: string[] = ['productName', 'category', 'yieldDescription', 'defaultBatchCapacity', 'activeOrders', 'type', 'status', 'actions'];

  constructor(
    // private productService: ProductService,
    private sdk: KotlinSdkService,
    private router: Router,
    private dialog: MatDialog
  ) { }

  ngOnInit(): void {
    this.loadProducts();

    // Set up debounced search
    this.searchSubject.pipe(
      debounceTime(300),
      distinctUntilChanged()
    ).subscribe(searchTerm => {
      this.loadProducts();
    });
  }

  onSearchChange(searchTerm: string): void {
    this.searchTerm = searchTerm;
    this.searchSubject.next(searchTerm);
  }

  onCategoryChange(): void {
    this.loadProducts();
  }

  onHideInactiveChange(): void {
    this.loadProducts();
  }

  clearFilters(): void {
    this.searchTerm = '';
    this.selectedCategory = '';
    this.hideInactive = false;
    this.loadProducts();
  }

  async loadProducts(): Promise<void> {
    this.loading = true;
    this.error = null;

    try {
      const response = await this.sdk.products.getAllProducts();
      this.loading = false;

      if (response.success && response.data) {
        // Convert Kotlin List to JavaScript Array
        let products = (response.data as any).toArray ? (response.data as any).toArray() : response.data;

        // Client-side filtering since SDK doesn't support server-side filters
        if (this.searchTerm) {
          const search = this.searchTerm.toLowerCase();
          products = products.filter((p: any) =>
            p.productName.toLowerCase().includes(search) ||
            p.description?.toLowerCase().includes(search)
          );
        }

        if (this.selectedCategory) {
          products = products.filter((p: any) => p.category === this.selectedCategory);
        }

        if (this.hideInactive) {
          products = products.filter((p: any) => p.isActive);
        }

        this.products = products;
      } else {
        this.error = response.message || 'Failed to load products';
      }
    } catch (err: any) {
      this.loading = false;
      this.error = 'An error occurred while loading products';
      console.error('Error loading products:', err);
    }
  }

  viewProduct(productId: string): void {
    this.router.navigate(['/products', productId]);
  }

  editProduct(product: Product): void {
    if (product.isSystemTemplate) {
      // System templates cannot be edited, show view-only
      this.router.navigate(['/products', product.productId]);
    } else {
      this.router.navigate(['/products', product.productId, 'edit']);
    }
  }

  async duplicateProduct(product: Product): Promise<void> {
    this.duplicating[product.productId] = true;
    this.error = null;

    try {
      const response = await this.sdk.products.duplicateProduct(product.productId);
      this.duplicating[product.productId] = false;

      if (response.success && response.data) {
        // Redirect to edit page for the new duplicate
        this.router.navigate(['/products', response.data.productId, 'edit']);
      } else {
        this.error = response.message || 'Failed to duplicate product';
        // Convert Kotlin errors ArrayList to JS array if needed
        if (response.errors) {
          const errors = (response.errors as any).toArray?.() || response.errors;
          if (Array.isArray(errors) && errors.length > 0) {
            this.error = errors.join(', ');
          }
        }
      }
    } catch (err: any) {
      this.duplicating[product.productId] = false;
      if (err.error?.errors) {
        const errors = (err.error.errors as any).toArray?.() || err.error.errors;
        if (Array.isArray(errors)) {
          this.error = errors.join(', ');
        }
      } else if (err.error?.message) {
        this.error = err.error.message;
      } else {
        this.error = 'Failed to duplicate product';
      }
      console.error('Error duplicating product:', err);
    }
  }

  isDuplicating(productId: string): boolean {
    return this.duplicating[productId] || false;
  }

  deleteProduct(product: Product): void {
    // Cannot delete system templates
    if (product.isSystemTemplate) {
      this.error = 'System templates cannot be deleted';
      return;
    }

    // Cannot delete templates with active orders
    if (product.activeOrderCount > 0) {
      this.error = `Cannot delete product with ${product.activeOrderCount} active order(s)`;
      return;
    }

    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      width: '400px',
      autoFocus: false,
      restoreFocus: false,
      maxHeight: '90vh',
      data: {
        title: 'Delete Product Template',
        message: `Are you sure you want to delete "${product.productName}"? This action cannot be undone.`,
        confirmText: 'Delete',
        cancelText: 'Cancel'
      }
    });

    dialogRef.afterClosed().subscribe(async (result) => {
      if (result) {
        this.deleting[product.productId] = true;
        this.error = null;

        try {
          const response = await this.sdk.products.deleteProduct(product.productId);
          this.deleting[product.productId] = false;

          if (response.success) {
            // Reload products to remove deleted item
            this.loadProducts();
          } else {
            this.error = response.message || 'Failed to delete product';
            // Convert Kotlin errors ArrayList to JS array if needed
            if (response.errors) {
              const errors = (response.errors as any).toArray?.() || response.errors;
              if (Array.isArray(errors) && errors.length > 0) {
                this.error = errors.join(', ');
              }
            }
          }
        } catch (err: any) {
          this.deleting[product.productId] = false;
          if (err.error?.errors) {
            const errors = (err.error.errors as any).toArray?.() || err.error.errors;
            if (Array.isArray(errors)) {
              this.error = errors.join(', ');
            }
          } else if (err.error?.message) {
            this.error = err.error.message;
          } else {
            this.error = 'Failed to delete product';
          }
          console.error('Error deleting product:', err);
        }
      }
    });
  }

  isDeleting(productId: string): boolean {
    return this.deleting[productId] || false;
  }

  async toggleProductStatus(product: Product): Promise<void> {
    this.togglingStatus[product.productId] = true;
    this.error = null;

    const newStatus = !product.isActive;

    try {
      const response = await this.sdk.products.updateProductStatus(product.productId, newStatus);
      this.togglingStatus[product.productId] = false;

      if (response.success && response.data) {
        // Update the product in the list
        const index = this.products.findIndex(p => p.productId === product.productId);
        if (index !== -1) {
          this.products[index] = response.data;
        }
      } else {
        this.error = response.message || 'Failed to update product status';
        // Convert Kotlin errors ArrayList to JS array if needed
        if (response.errors) {
          const errors = (response.errors as any).toArray?.() || response.errors;
          if (Array.isArray(errors) && errors.length > 0) {
            this.error = errors.join(', ');
          }
        }
      }
    } catch (err: any) {
      this.togglingStatus[product.productId] = false;
      if (err.error?.errors) {
        const errors = (err.error.errors as any).toArray?.() || err.error.errors;
        if (Array.isArray(errors)) {
          this.error = errors.join(', ');
        }
      } else if (err.error?.message) {
        this.error = err.error.message;
      } else {
        this.error = 'Failed to update product status';
      }
      console.error('Error updating product status:', err);
    }
  }

  isTogglingStatus(productId: string): boolean {
    return this.togglingStatus[productId] || false;
  }

  createProduct(): void {
    this.router.navigate(['/products/create']);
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
}
