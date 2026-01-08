import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatListModule } from '@angular/material/list';

import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { ProductDetail, ProductStep } from '../../models/product.model';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatToolbarModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatListModule
  ],
  templateUrl: './product-detail.component.html',
  styleUrl: './product-detail.component.scss'
})
export class ProductDetailComponent implements OnInit {
  product: ProductDetail | null = null;
  loading = false;
  loggingOut = false;
  error: string | null = null;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    // private productService: ProductService,
    private sdk: KotlinSdkService
  ) { }

  ngOnInit(): void {
    const productId = this.route.snapshot.paramMap.get('id');
    if (productId) {
      this.loadProduct(productId);
    } else {
      this.error = 'Product ID not provided';
    }
  }

  async loadProduct(productId: string): Promise<void> {
    this.loading = true;
    this.error = null;

    try {
      const response = await this.sdk.products.getProductById(productId);
      this.loading = false;

      if (response.success && response.data) {
        const product = response.data;

        // Convert Kotlin Lists to JavaScript Arrays
        const steps = (product.steps as any).toArray ? (product.steps as any).toArray() : product.steps;
        const ingredients = (product.ingredients as any).toArray ? (product.ingredients as any).toArray() : product.ingredients;

        this.product = {
          ...product,
          steps,
          ingredients
        };
      } else {
        this.error = response.message || 'Failed to load product';
        // Convert Kotlin errors ArrayList to JS array if needed
        if (response.errors) {
          const errors = (response.errors as any).toArray?.() || response.errors;
          if (Array.isArray(errors) && errors.length > 0) {
            this.error = errors.join(', ');
          }
        }
      }
    } catch (err: any) {
      this.loading = false;
      if (err.error?.errors) {
        const errors = (err.error.errors as any).toArray?.() || err.error.errors;
        if (Array.isArray(errors)) {
          this.error = errors.join(', ');
        }
      } else if (err.error?.message) {
        this.error = err.error.message;
      } else {
        this.error = 'An error occurred while loading product details';
      }
      console.error('Error loading product:', err);
    }
  }

  getStepDuration(step: ProductStep): string {
    const hours = step.durationHours || 0;
    const minutes = step.durationMinutes || 0;

    if (hours === 0 && minutes === 0) {
      return 'N/A';
    }

    const parts: string[] = [];
    if (hours > 0) {
      parts.push(`${hours}h`);
    }
    if (minutes > 0) {
      parts.push(`${minutes}m`);
    }

    return parts.join(' ');
  }

  getTemperatureRange(step: ProductStep): string {
    if (!step.temperatureMin && !step.temperatureMax) {
      return 'N/A';
    }

    if (step.temperatureMin && step.temperatureMax) {
      return `${step.temperatureMin}°F - ${step.temperatureMax}°F`;
    }

    if (step.temperatureMin) {
      return `${step.temperatureMin}°F min`;
    }

    return `${step.temperatureMax}°F max`;
  }

  editProduct(): void {
    if (this.product) {
      if (this.product.isSystemTemplate) {
        // System templates open in view-only mode (same as current view)
        return;
      }
      this.router.navigate(['/products', this.product.productId, 'edit']);
    }
  }

  goBack(): void {
    this.router.navigate(['/products']);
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
