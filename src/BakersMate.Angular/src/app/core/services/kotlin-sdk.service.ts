import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

// Import Kotlin SDK (generated JavaScript from Kotlin Multiplatform)
// @ts-ignore - TypeScript definitions are now available via BakersMate.Shared.d.ts
import * as BakersMateShared from '@bakersmate/shared';

/**
 * Kotlin SDK Service
 *
 * Provides direct access to the fully-typed Kotlin Multiplatform SDK services.
 * The Kotlin SDK is shared across web (Angular), Android, and iOS platforms.
 *
 * Usage in components:
 * constructor(private sdk: KotlinSdkService) {}
 *
 * await this.sdk.auth.login(request);
 * await this.sdk.orders.getAllOrders();
 * await this.sdk.products.getAllProducts();
 * await this.sdk.capacity.getUserCapacity();
 */
@Injectable({
  providedIn: 'root'
})
export class KotlinSdkService {
  private readonly sdkInstance: any;

  /**
   * Authentication service from Kotlin SDK
   */
  public readonly auth: any;

  /**
   * Order management service from Kotlin SDK
   */
  public readonly orders: any;

  /**
   * Product management service from Kotlin SDK
   */
  public readonly products: any;

  /**
   * Capacity management service from Kotlin SDK
   */
  public readonly capacity: any;

  constructor() {
    // Access Kotlin SDK classes from the module namespace
    // Kotlin JS exports everything under: com.bakersmate.shared.*
    const sdk = (BakersMateShared as any).com.bakersmate.shared;
    const SecureStorageClass = sdk.storage.SecureStorage;
    const BakersMateSDKJSClass = sdk.BakersMateSDKJS;

    // Initialize Kotlin SDK with browser localStorage
    const storage = new SecureStorageClass();
    this.sdkInstance = new BakersMateSDKJSClass(
      environment.apiUrl,
      storage,
      !environment.production // Enable logging in development
    );

    // Expose services as direct properties for easier access
    this.auth = this.sdkInstance.auth;
    this.orders = this.sdkInstance.orders;
    this.products = this.sdkInstance.products;
    this.capacity = this.sdkInstance.capacity;

    console.log('[KotlinSDK] Initialized with fully-typed BakersMateSDKJS');
    console.log('[KotlinSDK] Base URL:', environment.apiUrl);
    console.log('[KotlinSDK] Logging enabled:', !environment.production);
    console.log('[KotlinSDK] Services available:', {
      auth: !!this.auth,
      orders: !!this.orders,
      products: !!this.products,
      capacity: !!this.capacity
    });
  }

  /**
   * Clean up resources when the service is destroyed
   */
  ngOnDestroy(): void {
    if (this.sdkInstance && this.sdkInstance.dispose) {
      this.sdkInstance.dispose();
      console.log('[KotlinSDK] Resources cleaned up');
    }
  }
}
