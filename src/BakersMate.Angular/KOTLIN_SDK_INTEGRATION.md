# Kotlin Multiplatform SDK Integration Guide - Angular

## Overview

This document explains how the BakersMate Angular app leverages the **Kotlin Multiplatform Shared Library** packaged as a JavaScript/NPM package. This integration allows the Angular app to share business logic, data models, and networking code with Android and iOS platforms while maintaining a modern Angular UI.

## Table of Contents

- [What is the Kotlin/JS Package?](#what-is-the-kotlinjs-package)
- [NPM/Package.json Integration](#npmpackagejson-integration)
- [Service Integration Setup](#service-integration-setup)
- [SDK Architecture](#sdk-architecture)
- [Code Examples: SDK Usage](#code-examples-sdk-usage)
- [Authentication Flow](#authentication-flow)
- [HTTP Networking](#http-networking)
- [Key Classes to Review](#key-classes-to-review)

---

## What is the Kotlin/JS Package?

### NPM Package Details

- **Package Name**: `@bakersmate/shared`
- **Location**: `../BakersMate.Kotlin.Shared/build/js/packages/BakersMate.Shared/`
- **Type**: Local NPM package (file-based dependency)
- **Main File**: `kotlin/BakersMate.Shared.js` (~526 KB)
- **TypeScript Definitions**: `kotlin/BakersMate.Shared.d.ts` (~31 KB)

### What's Inside the Package?

The NPM package contains the **entire Kotlin Multiplatform SDK compiled to JavaScript**:

1. **Data Models (DTOs)**
   - `Order`, `Product`, `User`, `UserCapacityResponse`
   - Request/Response models for all API endpoints
   - Kotlinx Serialization for JSON handling

2. **Service Layer**
   - `AuthServiceJS` - Authentication (Promise-based wrapper)
   - `OrderServiceJS` - Order operations
   - `ProductServiceJS` - Product catalog
   - `CapacityServiceJS` - Capacity settings

3. **Network Layer**
   - `ApiClient` - HTTP client wrapper
   - Ktor Client (compiled to use browser Fetch API)
   - Automatic token management
   - Request/response interceptors

4. **Storage Layer**
   - `SecureStorage` - Browser localStorage wrapper
   - Token persistence
   - User data caching

5. **SDK Entry Point**
   - `BakersMateSDKJS` - Main SDK class with Promise-based APIs

### Why Use Kotlin/JS for Angular?

✅ **Code Reuse** - Write business logic once, use on Web, Android, and iOS
✅ **Type Safety** - TypeScript definitions generated from Kotlin code
✅ **Consistency** - Same authentication, networking, and error handling across platforms
✅ **Maintainability** - Bug fixes in SDK automatically benefit all platforms
✅ **No Duplication** - Angular doesn't need to re-implement API logic

---

## NPM/Package.json Integration

### Package.json Configuration

**File**: [`package.json`](package.json)

```json
{
  "name": "bakers-mate.angular",
  "version": "0.0.0",
  "dependencies": {
    "@angular/animations": "^18.2.14",
    "@angular/common": "^18.2.0",
    "@angular/core": "^18.2.0",
    // ... other Angular dependencies

    // ← Kotlin Multiplatform SDK (local file reference)
    "@bakersmate/shared": "file:../BakersMate.Kotlin.Shared/build/js/packages/BakersMate.Shared",

    "rxjs": "~7.8.0",
    "tslib": "^2.3.0",
    "zone.js": "~0.14.10"
  }
}
```

### Installation Process

When you run `npm install`, npm:

1. **Finds** the local package at `../BakersMate.Kotlin.Shared/build/js/packages/BakersMate.Shared`
2. **Copies** it to `node_modules/@bakersmate/shared/`
3. **Makes available** for TypeScript imports

### Verifying Installation

```bash
# Check if package is installed
ls node_modules/@bakersmate/shared/

# You should see:
kotlin/
  BakersMate.Shared.js          # Compiled Kotlin code
  BakersMate.Shared.d.ts         # TypeScript definitions
  BakersMate.Shared.js.map       # Source maps
  (+ Kotlin stdlib and dependencies)
package.json                     # Package metadata
```

---

## Service Integration Setup

The SDK is initialized and provided via Angular's dependency injection system.

### KotlinSdkService Configuration

**File**: [`src/app/core/services/kotlin-sdk.service.ts`](src/app/core/services/kotlin-sdk.service.ts)

```typescript
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

// Import Kotlin SDK (generated JavaScript from Kotlin Multiplatform)
// @ts-ignore - TypeScript definitions are available via BakersMate.Shared.d.ts
import * as BakersMateShared from '@bakersmate/shared';

/**
 * Kotlin SDK Service
 *
 * Provides direct access to the fully-typed Kotlin Multiplatform SDK services.
 * The Kotlin SDK is shared across web (Angular), Android, and iOS platforms.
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
      environment.apiUrl,                    // http://localhost:7031
      storage,                               // Browser localStorage wrapper
      !environment.production                // Enable logging in dev
    );

    // Expose services as direct properties for easier access
    this.auth = this.sdkInstance.auth;
    this.orders = this.sdkInstance.orders;
    this.products = this.sdkInstance.products;
    this.capacity = this.sdkInstance.capacity;

    console.log('[KotlinSDK] Initialized with fully-typed BakersMateSDKJS');
    console.log('[KotlinSDK] Base URL:', environment.apiUrl);
  }

  ngOnDestroy(): void {
    if (this.sdkInstance && this.sdkInstance.dispose) {
      this.sdkInstance.dispose();
    }
  }
}
```

### Key Points

- **Singleton Service** - `providedIn: 'root'` makes it app-wide
- **Namespace Access** - Kotlin/JS exports under `com.bakersmate.shared`
- **Promise-based** - SDK uses JavaScript Promises (not Kotlin coroutines)
- **Browser Storage** - `SecureStorage` uses localStorage
- **Environment-aware** - Uses `environment.apiUrl` for API endpoint

---

## SDK Architecture

### SDK Class Hierarchy

```
BakersMateSDKJS (from NPM package)
├── auth: AuthServiceJS
│   ├── login(request): Promise<ApiResponse<LoginResponse>>
│   ├── register(request): Promise<ApiResponse<RegisterResponse>>
│   ├── logout(): Promise<ApiResponse<LogoutResponse>>
│   ├── isAuthenticated(): boolean
│   └── getCurrentUser(): User | null
├── orders: OrderServiceJS
│   ├── getAllOrders(searchQuery?): Promise<ApiResponse<List<Order>>>
│   ├── getOrderById(id): Promise<ApiResponse<Order>>
│   ├── createOrder(request): Promise<ApiResponse<Order>>
│   ├── updateOrder(id, request): Promise<ApiResponse<Order>>
│   └── deleteOrder(id): Promise<ApiResponse<void>>
├── products: ProductServiceJS
│   ├── getAllProducts(): Promise<ApiResponse<List<Product>>>
│   ├── getProductById(id): Promise<ApiResponse<ProductDetail>>
│   ├── createProduct(request): Promise<ApiResponse<Product>>
│   └── updateProduct(id, request): Promise<ApiResponse<Product>>
└── capacity: CapacityServiceJS
    ├── getUserCapacity(): Promise<ApiResponse<UserCapacityResponse>>
    └── updateUserCapacity(request): Promise<ApiResponse<UserCapacityResponse>>
```

### Data Flow

```
Angular Components
    ↓
Angular Services (auth.service.ts)
    ↓ uses
KotlinSdkService
    ↓ calls
BakersMateSDKJS (from @bakersmate/shared NPM package)
    ↓
ServiceJS (AuthServiceJS, OrderServiceJS, etc.)
    ↓
ApiClient (HTTP wrapper)
    ↓
Ktor HttpClient (Browser Fetch API)
    ↓
Azure Functions API
```

---

## Code Examples: SDK Usage

### Example 1: Authentication (Login)

**File**: [`src/app/services/auth.service.ts`](src/app/services/auth.service.ts)

```typescript
import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable, from } from 'rxjs';
import { KotlinSdkService } from '../core/services/kotlin-sdk.service';
import { ApiResponse } from '../models/api-response.model';
import { LoginRequest, LoginResponse, User } from '../models/auth.model';

/**
 * Angular AuthService - Adapter for Kotlin SDK AuthService
 *
 * This service wraps the Kotlin SDK's Promise-based API with RxJS Observables
 * and maintains reactive user state for Angular components.
 *
 * All actual authentication logic is handled by the Kotlin SDK's AuthServiceJS.
 */
@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private currentUserSubject: BehaviorSubject<User | null>;
  public currentUser$: Observable<User | null>;

  constructor(private kotlinSdk: KotlinSdkService) {
    // Initialize with current user from Kotlin SDK
    const currentUser = this.kotlinSdk.auth.getCurrentUser();
    this.currentUserSubject = new BehaviorSubject<User | null>(currentUser);
    this.currentUser$ = this.currentUserSubject.asObservable();

    // Poll the Kotlin SDK for user state changes (bridges StateFlow to Observable)
    this.startUserPolling();
  }

  /**
   * Login user
   * Delegates to Kotlin SDK AuthService
   */
  login(request: LoginRequest): Observable<ApiResponse<LoginResponse>> {
    // Convert Kotlin SDK Promise to RxJS Observable
    return from(this.kotlinSdk.auth.login(request) as Promise<any>);
  }

  /**
   * Check if user is authenticated
   */
  public get isAuthenticated(): boolean {
    return this.kotlinSdk.auth.isAuthenticated();
  }

  /**
   * Get stored token
   */
  getToken(): string | null {
    return this.kotlinSdk.auth.getToken();
  }
}
```

**What's Happening:**

1. Angular service **wraps** Kotlin SDK
2. Converts **Promises → RxJS Observables** for Angular
3. Calls `kotlinSdk.auth.login(request)` - **SDK handles HTTP POST to /api/auth/login**
4. SDK automatically stores token in localStorage
5. SDK returns `ApiResponse<LoginResponse>`

**You Don't Need to Write:**
- HTTP request code
- JSON serialization
- Token storage logic
- Network error handling

---

### Example 2: Fetching Orders

**File**: [`src/app/components/order-list/order-list.component.ts`](src/app/components/order-list/order-list.component.ts)

```typescript
import { Component, OnInit } from '@angular/core';
import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-list',
  templateUrl: './order-list.component.html'
})
export class OrderListComponent implements OnInit {
  orders: Order[] = [];
  loading = false;
  error: string | null = null;

  constructor(private sdk: KotlinSdkService) {}

  async ngOnInit(): void {
    await this.loadOrders();
  }

  async loadOrders(searchQuery: string = ''): Promise<void> {
    this.loading = true;
    this.error = null;

    try {
      console.log('[OrderList] Calling getAllOrders with query:', searchQuery);

      // Call Kotlin SDK's OrderService
      // HTTP GET to /api/orders with auth token automatically included
      const response = await this.sdk.orders.getAllOrders(searchQuery);

      console.log('[OrderList] Response received:', response);
      this.loading = false;

      if (response && response.success) {
        // Convert Kotlin List to JavaScript Array
        const data = response.data;
        if (data && typeof (data as any).toArray === 'function') {
          this.orders = (data as any).toArray();
        } else if (Array.isArray(data)) {
          this.orders = data;
        } else {
          this.orders = [];
        }
      } else {
        this.error = response?.message || 'Failed to load orders';
      }
    } catch (e: any) {
      this.loading = false;
      this.error = e.message || 'Unknown error';
    }
  }
}
```

**What's Happening:**

1. Component injects `KotlinSdkService`
2. Calls `sdk.orders.getAllOrders()` - **SDK makes HTTP GET to /api/orders**
3. SDK automatically adds `Authorization: Bearer <token>` header
4. SDK deserializes JSON to `List<Order>`
5. Returns Promise with `ApiResponse<List<Order>>`

**SDK Handles:**
- Adding auth header
- Making HTTP request
- Deserializing JSON
- Network error handling
- Converting Kotlin List to JavaScript array

---

### Example 3: Product Management

**File**: [`src/app/components/product-list/product-list.component.ts`](src/app/components/product-list/product-list.component.ts)

```typescript
import { Component, OnInit } from '@angular/core';
import { KotlinSdkService } from '../../core/services/kotlin-sdk.service';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html'
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  loading = false;

  constructor(private sdk: KotlinSdkService) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;

    // Call Kotlin SDK - HTTP GET to /api/products
    this.sdk.products.getAllProducts()
      .then((response: any) => {
        if (response.success && response.data) {
          this.products = Array.isArray(response.data)
            ? response.data
            : response.data.toArray();
        }
        this.loading = false;
      })
      .catch((error: any) => {
        console.error('Failed to load products:', error);
        this.loading = false;
      });
  }
}
```

---

## Authentication Flow

### How Authentication Works with the SDK

```
┌─────────────────┐
│  User enters    │
│  credentials    │
└────────┬────────┘
         │
         ▼
┌─────────────────────────────────────┐
│  AuthService.login()                │
│  - Wraps SDK call in Observable     │
│  - Calls kotlinSdk.auth.login()     │
└────────┬────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────┐
│  AuthServiceJS (in NPM package)     │
│  - POST /api/auth/login             │
│  - Sends { email, password }        │
└────────┬────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────┐
│  Azure Functions API                │
│  - Validates credentials            │
│  - Returns { token, user }          │
└────────┬────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────┐
│  AuthServiceJS (in NPM package)     │
│  - Saves token to localStorage      │
│  - Updates user state               │
│  - Returns ApiResponse<LoginResponse>│
└────────┬────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────┐
│  AuthService (Angular)              │
│  - Updates BehaviorSubject          │
│  - Triggers navigation              │
└─────────────────────────────────────┘
```

### Token Management

**All token management is handled by the SDK** - the Angular app never directly touches tokens.

**File**: [`BakersMate.Kotlin.Shared/src/jsMain/kotlin/com/bakersmate/shared/storage/SecureStorage.kt`](../BakersMate.Kotlin.Shared/src/jsMain/kotlin/com/bakersmate/shared/storage/SecureStorage.kt)

```kotlin
@JsExport
actual class SecureStorage {
    actual fun saveToken(token: String) {
        localStorage.setItem("bakersmate_auth_token", token)
    }

    actual fun getToken(): String? {
        return localStorage.getItem("bakersmate_auth_token")
    }

    actual fun clear() {
        localStorage.removeItem("bakersmate_auth_token")
        localStorage.removeItem("bakersmate_user_data")
    }
}
```

**What the SDK Does:**
1. **Saves token** after successful login/register
2. **Retrieves token** for every authenticated API call
3. **Adds token** to `Authorization: Bearer <token>` header automatically
4. **Clears token** on logout

**Angular App Responsibilities:**
- ❌ **Does NOT** manage tokens directly
- ❌ **Does NOT** add auth headers manually
- ✅ **Only** calls SDK methods like `login()`, `logout()`

---

## HTTP Networking

### How HTTP Calls Work

**All HTTP networking is handled by the SDK via Ktor Client (compiled to use browser Fetch API).**

### ApiClient (Inside NPM Package)

**File**: [`BakersMate.Kotlin.Shared/src/commonMain/kotlin/com/bakersmate/shared/network/ApiClient.kt`](../BakersMate.Kotlin.Shared/src/commonMain/kotlin/com/bakersmate/shared/network/ApiClient.kt)

```kotlin
class ApiClient(
    private val baseUrl: String,
    private val httpClient: HttpClient,
    private val tokenProvider: () -> String?
) {
    suspend fun <T> get(path: String): ApiResponse<T> {
        return try {
            val response = httpClient.get("$baseUrl$path") {
                // Automatically add auth token if available
                val token = tokenProvider()
                if (token != null) {
                    header("Authorization", "Bearer $token")
                    println("[ApiClient] Added auth token to request")
                }
            }

            ApiResponse(
                success = response.status.isSuccess(),
                data = response.body<T>(),
                message = null
            )
        } catch (e: Exception) {
            println("[ApiClient] Request failed: ${e.message}")
            ApiResponse(
                success = false,
                data = null,
                message = e.message
            )
        }
    }
}
```

### What the SDK Provides

✅ **Automatic Token Injection** - Auth header added to every request
✅ **Type-Safe Responses** - Generic `ApiResponse<T>` wrapper
✅ **Error Handling** - Network errors caught and returned as `ApiResponse`
✅ **JSON Serialization** - Automatic with Kotlinx Serialization
✅ **Logging** - Console logs for debugging
✅ **Browser Fetch** - Ktor compiles to use native browser Fetch API

### Angular App's Role

The Angular app only needs to:
1. **Install the NPM package** (`@bakersmate/shared`)
2. **Call SDK service methods** (e.g., `sdk.orders.getAllOrders()`)
3. **Handle UI state** based on `ApiResponse<T>` results

---

## Key Classes to Review

### Essential Files in Angular App

| File | Purpose | What to Look For |
|------|---------|------------------|
| **[kotlin-sdk.service.ts](src/app/core/services/kotlin-sdk.service.ts)** | SDK initialization | How SDK is instantiated and provided |
| **[auth.service.ts](src/app/services/auth.service.ts)** | Auth adapter | `kotlinSdk.auth.login()` call |
| **[order-list.component.ts](src/app/components/order-list/order-list.component.ts)** | Fetching data | `sdk.orders.getAllOrders()` call |
| **[product-list.component.ts](src/app/components/product-list/product-list.component.ts)** | Product catalog | `sdk.products.getAllProducts()` call |
| **[settings.component.ts](src/app/components/settings/settings.component.ts)** | Capacity settings | `sdk.capacity.getUserCapacity()` call |
| **[package.json](package.json)** | Dependencies | `@bakersmate/shared` file reference |
| **[environment.development.ts](src/environments/environment.development.ts)** | API config | `apiUrl` setting |

### Essential Files in NPM Package (Kotlin Source)

| File | Purpose | Location in Kotlin Source |
|------|---------|---------------------------|
| **BakersMateSDKJS.kt** | Main SDK entry point | `BakersMate.Kotlin.Shared/src/jsMain/.../BakersMateSDKJS.kt` |
| **AuthServiceJS.kt** | Auth wrapper | `BakersMate.Kotlin.Shared/src/jsMain/.../wrappers/AuthServiceJS.kt` |
| **OrderServiceJS.kt** | Order wrapper | `BakersMate.Kotlin.Shared/src/jsMain/.../wrappers/OrderServiceJS.kt` |
| **ApiClient.kt** | HTTP wrapper | `BakersMate.Kotlin.Shared/src/commonMain/.../network/ApiClient.kt` |
| **SecureStorage.kt** (JS) | localStorage wrapper | `BakersMate.Kotlin.Shared/src/jsMain/.../storage/SecureStorage.kt` |
| **Order.kt** | Order data model | `BakersMate.Kotlin.Shared/src/commonMain/.../dto/orders/Order.kt` |
| **ApiResponse.kt** | Response wrapper | `BakersMate.Kotlin.Shared/src/commonMain/.../dto/common/ApiResponse.kt` |

---

## Benefits of This Architecture

### 1. Type Safety (TypeScript + Kotlin)

```typescript
// ✅ Strongly typed via .d.ts file
const response: Promise<ApiResponse<List<Order>>> = sdk.orders.getAllOrders();

// ❌ Would show TypeScript error
const orders: Product[] = response.data;  // Type error!
```

### 2. Consistent Error Handling

```typescript
// Same pattern across all services
const response = await sdk.orders.getAllOrders();
if (response.success && response.data) {
    // Success
} else {
    // Error - response.message has details
}
```

### 3. Zero Boilerplate Networking

```typescript
// Angular app:
const orders = await sdk.orders.getAllOrders();

// No need to write:
// - HttpClient service
// - Interceptors for auth
// - Error mapping
// - Token management
```

### 4. Cross-Platform Consistency

The **exact same** business logic runs on:
- ✅ Angular Web App (this app)
- ✅ Android
- ✅ iOS (future)

---

## Debugging SDK Calls

### Browser Console Logging

The SDK logs to browser console. Open DevTools (F12) and check:

```
[KotlinSDK] Initialized with fully-typed BakersMateSDKJS
[KotlinSDK] Base URL: http://localhost:7031
[ApiClient] Making POST request to http://localhost:7031/api/auth/login
[ApiClient] Response: 200 OK
```

### Network Tab

1. Open DevTools (F12)
2. Go to **Network** tab
3. Filter by **Fetch/XHR**
4. You'll see HTTP requests to Azure Functions API

### LocalStorage Inspection

1. Open DevTools (F12)
2. Go to **Application** tab
3. Select **Local Storage** → `http://localhost:4200`
4. Look for:
   - `bakersmate_auth_token`
   - `bakersmate_user_data`

### Custom Logging

Add logging in Angular services:

```typescript
async loadOrders() {
  console.log('[OrderList] Calling SDK...');
  const response = await this.sdk.orders.getAllOrders();
  console.log('[OrderList] SDK response:', response);
}
```

---

## Summary

### What the NPM Package Provides

✅ **Complete SDK** - All services, models, and networking
✅ **Ktor HTTP Client** - Compiled to use browser Fetch API
✅ **Type Definitions** - `.d.ts` files for TypeScript
✅ **Token Management** - Automatic storage and injection
✅ **Error Handling** - Consistent `ApiResponse<T>` wrapper
✅ **Cross-Platform** - Same code on Web, Android, iOS

### What the Angular App Does

✅ **UI Layer** - Angular Material components
✅ **State Management** - RxJS Observables and BehaviorSubjects
✅ **Routing** - Angular Router with guards
✅ **SDK Adapter** - Converts Promises to Observables
✅ **User Interaction** - Forms, validation, error display

### Division of Responsibilities

| Responsibility | Handled By |
|----------------|------------|
| HTTP requests | ✅ SDK (NPM package) |
| Authentication | ✅ SDK (NPM package) |
| Token storage | ✅ SDK (NPM package) |
| JSON parsing | ✅ SDK (NPM package) |
| Data models | ✅ SDK (NPM package) |
| Business logic | ✅ SDK (NPM package) |
| UI rendering | ❌ Angular App |
| Routing | ❌ Angular App |
| User input | ❌ Angular App |
| RxJS Observables | ❌ Angular App |

---

## Next Steps

To learn more about the SDK:

1. **Review the Shared Library**: `../BakersMate.Kotlin.Shared/`
2. **Check TypeScript definitions**: `node_modules/@bakersmate/shared/kotlin/BakersMate.Shared.d.ts`
3. **Experiment**: Add console.log() to see SDK calls
4. **Extend**: Contribute new features to the shared SDK

## Related Documentation

- [Angular App README](README.md)
- [Kotlin Multiplatform Shared Library](../BakersMate.Kotlin.Shared/README.md)
- [Android Kotlin SDK Integration](../BakersMate.Android/KOTLIN_SDK_INTEGRATION.md)
- [KOTLIN_ADVANCED_MILESTONES.md](../../Documents/POC/KOTLIN_ADVANCED_MILESTONES.md)
