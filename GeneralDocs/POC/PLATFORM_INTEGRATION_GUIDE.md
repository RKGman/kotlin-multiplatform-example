# BakersMate Shared Library - Platform Integration Guide

**Version**: 1.0.0-SNAPSHOT
**Last Updated**: December 31, 2024

This guide provides step-by-step instructions for integrating the BakersMate Shared Kotlin Multiplatform library into native Android apps, iOS apps, and web applications.

---

## Table of Contents

1. [Building the Artifacts](#building-the-artifacts)
2. [Android Integration](#android-integration)
3. [iOS Integration](#ios-integration)
4. [Web/Angular Integration](#webangular-integration)
5. [Common Usage Examples](#common-usage-examples)
6. [Troubleshooting](#troubleshooting)

---

# Building the Artifacts

Before integrating the BakersMate Shared library into your applications, you need to build the platform-specific artifacts. This section explains what artifacts exist, how to generate them, and where to find them.

## Current Artifact Status

| Platform | Artifact Type | Status | Location |
|----------|--------------|--------|----------|
| Android | .aar (release) | ✅ Built | `src/BakersMate.Shared/build/outputs/aar/BakersMate.Shared-release.aar` |
| Android | .aar (debug) | ✅ Built | `src/BakersMate.Shared/build/outputs/aar/BakersMate.Shared-debug.aar` |
| iOS | XCFramework | ⚠️ Not Built | Requires macOS to build |
| Web/JS | JavaScript Bundle | ⚠️ Needs Generation | Run build command below |

## Building All Artifacts

### Prerequisites

- JDK 11 or later
- Gradle 8.0+ (included via wrapper)
- **For iOS builds**: macOS with Xcode installed

### Quick Build Commands

Navigate to the shared library directory:
```bash
cd src/BakersMate.Shared
```

#### Build Android .aar (Already Built)

The Android artifacts are already built and ready to use:

```bash
# Build both debug and release .aar files
./gradlew assembleRelease assembleDebug
```

**Output locations**:
- Release: `build/outputs/aar/BakersMate.Shared-release.aar` (237 KB)
- Debug: `build/outputs/aar/BakersMate.Shared-debug.aar` (250 KB)

#### Build iOS XCFramework (Requires macOS)

```bash
# Build XCFramework for all iOS targets (iosX64, iosArm64, iosSimulatorArm64)
./gradlew assembleBakersMateSharedXCFramework
```

**Output location**:
- `build/XCFrameworks/release/BakersMateShared.xcframework`

**Note**: This command will fail on Windows/Linux. You must run it on a macOS machine with Xcode installed.

#### Build JavaScript/Web Bundle

```bash
# Option 1: Production webpack bundle (recommended for Angular/React)
./gradlew jsBrowserProductionWebpack

# Option 2: Create JS JAR file
./gradlew jsJar

# Option 3: Generate package.json for npm distribution
./gradlew generatePackageJson
```

**Output locations**:
- Production bundle: `build/dist/js/productionExecutable/` (webpack output)
- JS JAR: `build/libs/BakersMate.Shared-js-1.0.0-SNAPSHOT.jar`
- package.json: `build/js/packages/BakersMate.Shared/package.json`

#### Build Everything at Once

```bash
# Build all platforms (will skip iOS on non-macOS systems)
./gradlew build
```

This will compile all targets but may show warnings/errors for iOS on Windows/Linux.

## Publishing to Local Maven Repository

For easier development integration, you can publish the library to your local Maven repository:

```bash
# Publish all platform artifacts to ~/.m2/repository
./gradlew publishToMavenLocal
```

Then reference it in your Android project:
```kotlin
dependencies {
    implementation("com.bakersmate:BakersMate.Shared-android:1.0.0-SNAPSHOT")
}
```

## Verifying Built Artifacts

### Android .aar
```bash
# Check if .aar files exist
ls -lh build/outputs/aar/
```

Expected output:
```
BakersMate.Shared-debug.aar    (250 KB)
BakersMate.Shared-release.aar  (237 KB)
```

### iOS XCFramework (macOS only)
```bash
# Check if XCFramework exists
ls -lh build/XCFrameworks/release/
```

### JavaScript
```bash
# Check if JS files were generated
ls -lh build/dist/js/productionExecutable/
```

## Common Build Issues

### Issue: "Task 'assembleXCFramework' not found" on Windows
**Solution**: iOS builds require macOS. You can still build Android and JS targets on Windows.

### Issue: npm install failures during build
**Solution**: This is a known issue with npm registry connectivity during gradle builds. It doesn't affect the compiled Kotlin output. You can ignore these warnings.

### Issue: Out of memory during build
**Solution**: Increase Gradle heap size in `gradle.properties`:
```properties
org.gradle.jvmargs=-Xmx4g -XX:MaxMetaspaceSize=512m
```

---

# Android Integration

## Prerequisites

- Android Studio Arctic Fox or later
- Minimum SDK: API 24 (Android 7.0)
- Kotlin 1.9.0 or later

## Step 1: Add the Library Dependency

### Option A: Local .aar File

1. **Locate the .aar file**:
   ```
   BakersMate.Shared/build/outputs/aar/BakersMate.Shared-release.aar
   ```

2. **Copy to your Android project**:
   ```
   YourApp/app/libs/bakersmate-shared-1.0.0-SNAPSHOT.aar
   ```

3. **Update `app/build.gradle.kts`**:
   ```kotlin
   dependencies {
       implementation(files("libs/bakersmate-shared-1.0.0-SNAPSHOT.aar"))

       // Required dependencies
       implementation("org.jetbrains.kotlinx:kotlinx-coroutines-android:1.7.3")
       implementation("org.jetbrains.kotlinx:kotlinx-serialization-json:1.6.2")
       implementation("io.ktor:ktor-client-android:2.3.7")
   }
   ```

### Option B: Maven Local (for development)

1. **Publish to Maven Local**:
   ```bash
   cd BakersMate.Shared
   ./gradlew publishToMavenLocal
   ```

2. **Add to your `settings.gradle.kts`**:
   ```kotlin
   dependencyResolutionManagement {
       repositories {
           mavenLocal()
           google()
           mavenCentral()
       }
   }
   ```

3. **Add dependency**:
   ```kotlin
   dependencies {
       implementation("com.bakersmate:BakersMate.Shared-android:1.0.0-SNAPSHOT")
   }
   ```

## Step 2: Initialize the SDK

Create a singleton SDK instance in your Application class:

```kotlin
// app/src/main/java/com/yourapp/MyApplication.kt
package com.yourapp

import android.app.Application
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.storage.SecureStorage

class MyApplication : Application() {

    companion object {
        lateinit var bakersMateSDK: BakersMateSDK
            private set
    }

    override fun onCreate() {
        super.onCreate()

        // Initialize SDK
        bakersMateSDK = BakersMateSDK(
            baseUrl = "https://api.bakersmate.com",  // Your API URL
            storage = SecureStorage(applicationContext),
            enableLogging = BuildConfig.DEBUG  // Enable in debug builds
        )
    }

    override fun onTerminate() {
        bakersMateSDK.dispose()
        super.onTerminate()
    }
}
```

## Step 3: Access SDK in Activities/Fragments

```kotlin
// app/src/main/java/com/yourapp/LoginActivity.kt
package com.yourapp

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.lifecycle.lifecycleScope
import com.bakersmate.shared.dto.auth.LoginRequest
import kotlinx.coroutines.launch

class LoginActivity : ComponentActivity() {

    private val sdk get() = MyApplication.bakersMateSDK

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // Example: Login
        lifecycleScope.launch {
            val response = sdk.auth.login(
                LoginRequest(
                    email = "user@example.com",
                    password = "password123"
                )
            )

            if (response.success) {
                // Login successful, navigate to main screen
                println("User logged in: ${sdk.auth.getCurrentUser()?.email}")
            } else {
                // Show error
                println("Login failed: ${response.message}")
            }
        }
    }
}
```

## Step 4: Using with Jetpack Compose

```kotlin
// app/src/main/java/com/yourapp/ui/OrdersScreen.kt
package com.yourapp.ui

import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.dto.orders.Order
import kotlinx.coroutines.launch

class OrdersViewModel : ViewModel() {

    private val sdk = MyApplication.bakersMateSDK

    var orders by mutableStateOf<List<Order>>(emptyList())
        private set

    var isLoading by mutableStateOf(false)
        private set

    fun loadOrders(searchQuery: String? = null) {
        viewModelScope.launch {
            isLoading = true
            val response = sdk.orders.getAllOrders(searchQuery)
            if (response.success && response.data != null) {
                orders = response.data
            }
            isLoading = false
        }
    }

    fun startOrder(orderId: String) {
        viewModelScope.launch {
            val response = sdk.orders.startOrder(orderId)
            if (response.success) {
                loadOrders() // Refresh list
            }
        }
    }
}

@Composable
fun OrdersScreen(viewModel: OrdersViewModel = viewModel()) {

    LaunchedEffect(Unit) {
        viewModel.loadOrders()
    }

    if (viewModel.isLoading) {
        CircularProgressIndicator()
    } else {
        LazyColumn {
            items(viewModel.orders) { order ->
                OrderItem(
                    order = order,
                    onStartClick = { viewModel.startOrder(order.orderId) }
                )
            }
        }
    }
}
```

## Step 5: Observing Auth State

```kotlin
// app/src/main/java/com/yourapp/MainActivity.kt
package com.yourapp

import androidx.activity.ComponentActivity
import androidx.lifecycle.lifecycleScope
import kotlinx.coroutines.launch

class MainActivity : ComponentActivity() {

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        // Observe authentication state
        lifecycleScope.launch {
            MyApplication.bakersMateSDK.auth.currentUser.collect { user ->
                if (user != null) {
                    // User is logged in
                    println("Logged in as: ${user.email}")
                } else {
                    // User is logged out, show login screen
                    navigateToLogin()
                }
            }
        }
    }
}
```

---

# iOS Integration

## Prerequisites

- Xcode 14.0 or later
- iOS 13.0+ deployment target
- macOS for building the framework

## Step 1: Build the XCFramework

On a macOS machine:

```bash
cd BakersMate.Shared
./gradlew assembleXCFramework
```

This generates:
```
build/XCFrameworks/release/BakersMateShared.xcframework
```

## Step 2: Add Framework to Xcode Project

1. **Drag and drop** `BakersMateShared.xcframework` into your Xcode project
2. In target settings → **General** → **Frameworks, Libraries, and Embedded Content**:
   - Ensure **BakersMateShared.xcframework** is listed
   - Set to **Embed & Sign**

## Step 3: Initialize the SDK

Create a shared SDK instance:

```swift
// App/BakersMateApp.swift
import SwiftUI
import BakersMateShared

@main
struct BakersMateApp: App {

    // Shared SDK instance
    static let sdk = BakersMateSDK(
        baseUrl: "https://api.bakersmate.com",
        storage: SecureStorage(),
        enableLogging: true
    )

    var body: some Scene {
        WindowGroup {
            ContentView()
                .onDisappear {
                    BakersMateApp.sdk.dispose()
                }
        }
    }
}
```

## Step 4: Using with SwiftUI

```swift
// App/Views/LoginView.swift
import SwiftUI
import BakersMateShared

struct LoginView: View {

    @State private var email = ""
    @State private var password = ""
    @State private var isLoading = false
    @State private var errorMessage: String?

    var body: some View {
        VStack {
            TextField("Email", text: $email)
                .textContentType(.emailAddress)
                .autocapitalization(.none)

            SecureField("Password", text: $password)
                .textContentType(.password)

            Button("Login") {
                login()
            }
            .disabled(isLoading)

            if let error = errorMessage {
                Text(error).foregroundColor(.red)
            }
        }
        .padding()
    }

    private func login() {
        isLoading = true
        errorMessage = nil

        Task {
            let request = LoginRequest(
                email: email,
                password: password
            )

            let response = await BakersMateApp.sdk.auth.login(request: request)

            await MainActor.run {
                isLoading = false

                if response.success {
                    // Login successful
                    print("Logged in: \\(BakersMateApp.sdk.auth.getCurrentUser()?.email ?? "")")
                } else {
                    errorMessage = response.message
                }
            }
        }
    }
}
```

## Step 5: Orders List Example

```swift
// App/Views/OrdersView.swift
import SwiftUI
import BakersMateShared

@MainActor
class OrdersViewModel: ObservableObject {

    @Published var orders: [Order] = []
    @Published var isLoading = false
    @Published var searchQuery = ""

    private let sdk = BakersMateApp.sdk

    func loadOrders() {
        isLoading = true

        Task {
            let response = await sdk.orders.getAllOrders(
                searchQuery: searchQuery.isEmpty ? nil : searchQuery
            )

            if response.success, let data = response.data {
                self.orders = data
            }

            self.isLoading = false
        }
    }

    func startOrder(_ orderId: String) {
        Task {
            let response = await sdk.orders.startOrder(orderId: orderId)
            if response.success {
                loadOrders() // Refresh
            }
        }
    }
}

struct OrdersView: View {

    @StateObject private var viewModel = OrdersViewModel()

    var body: some View {
        List {
            ForEach(viewModel.orders, id: \\.orderId) { order in
                OrderRow(
                    order: order,
                    onStart: { viewModel.startOrder(order.orderId) }
                )
            }
        }
        .searchable(text: $viewModel.searchQuery)
        .onChange(of: viewModel.searchQuery) { _ in
            viewModel.loadOrders()
        }
        .onAppear {
            viewModel.loadOrders()
        }
        .refreshable {
            viewModel.loadOrders()
        }
    }
}
```

## Step 6: Observing Auth State (Combine)

```swift
// App/ViewModels/AuthViewModel.swift
import SwiftUI
import BakersMateShared
import Combine

class AuthViewModel: ObservableObject {

    @Published var currentUser: User?
    @Published var isAuthenticated = false

    private var cancellables = Set<AnyCancellable>()

    init() {
        // Convert Kotlin StateFlow to Combine Publisher
        // Note: This requires a bridge function (see below)
        observeAuthState()
    }

    private func observeAuthState() {
        // Poll current user periodically or use KMM-ViewModel bridge
        Timer.publish(every: 1.0, on: .main, in: .common)
            .autoconnect()
            .sink { [weak self] _ in
                let user = BakersMateApp.sdk.auth.getCurrentUser()
                self?.currentUser = user
                self?.isAuthenticated = user != nil
            }
            .store(in: &cancellables)
    }
}
```

---

# Web/Angular Integration

## Prerequisites

- Node.js 16+ and npm 8+
- Angular 15+ (or any TypeScript/JavaScript framework)

## Step 1: Build the JS Module

```bash
cd BakersMate.Shared
./gradlew compileKotlinJs
```

This generates JS files in:
```
build/compileSync/js/main/productionExecutable/kotlin/
```

## Step 2: Copy JS Files to Your Project

Copy the compiled files to your Angular project:

```bash
# Create a local library directory
mkdir -p your-angular-app/libs/bakersmate-shared

# Copy the compiled JavaScript
cp -r build/compileSync/js/main/productionExecutable/kotlin/* \\
   your-angular-app/libs/bakersmate-shared/
```

## Step 3: Create TypeScript Declarations (Optional)

Create `libs/bakersmate-shared/index.d.ts`:

```typescript
// libs/bakersmate-shared/index.d.ts

declare module '@bakersmate/shared' {

  // DTO Types
  export interface LoginRequest {
    email: string;
    password: string;
  }

  export interface LoginResponse {
    userId: string;
    email: string;
    token: string;
    expiresInHours: number;
    message: string;
  }

  export interface User {
    userId: string;
    email: string;
    token: string;
  }

  export interface ApiResponse<T> {
    success: boolean;
    message: string;
    data: T | null;
    errors: string[] | null;
  }

  export interface Order {
    orderId: string;
    customerName: string;
    customerPhone: string;
    customerEmail: string;
    productId: string;
    productType: string;
    quantity: number;
    requestedDeliveryDate: string;
    estimatedStartDate: string;
    status: string;
    notes: string;
    createdDate: string;
    updatedDate: string;
  }

  // Services
  export class AuthService {
    login(request: LoginRequest): Promise<ApiResponse<LoginResponse>>;
    logout(): Promise<ApiResponse<any>>;
    getCurrentUser(): User | null;
    getToken(): string | null;
    readonly isAuthenticated: boolean;
  }

  export class OrderService {
    getAllOrders(searchQuery?: string): Promise<ApiResponse<Order[]>>;
    getOrderById(orderId: string): Promise<ApiResponse<Order>>;
    startOrder(orderId: string): Promise<ApiResponse<Order>>;
    markOrderAsComplete(orderId: string): Promise<ApiResponse<Order>>;
    cancelOrder(orderId: string): Promise<ApiResponse<Order>>;
  }

  // SDK
  export class BakersMateSDK {
    constructor(baseUrl: string, storage: SecureStorage, enableLogging?: boolean);
    readonly auth: AuthService;
    readonly orders: OrderService;
    readonly products: any; // ProductService
    readonly capacity: any; // CapacityService
    dispose(): void;
  }

  export class SecureStorage {
    constructor();
    saveToken(token: string): void;
    getToken(): string | null;
    clear(): void;
  }
}
```

## Step 4: Configure Angular

Update `angular.json` to include the library:

```json
{
  "projects": {
    "your-app": {
      "architect": {
        "build": {
          "options": {
            "scripts": [
              "libs/bakersmate-shared/BakersMate-Shared.js"
            ]
          }
        }
      }
    }
  }
}
```

## Step 5: Create an Angular Service Wrapper

```typescript
// src/app/services/bakersmate-sdk.service.ts
import { Injectable } from '@angular/core';
import { BakersMateSDK, SecureStorage } from '@bakersmate/shared';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class BakersMateService {

  private sdk: BakersMateSDK;

  constructor() {
    // Initialize SDK
    this.sdk = new BakersMateSDK(
      environment.apiUrl,
      new SecureStorage(),
      !environment.production
    );
  }

  get auth() {
    return this.sdk.auth;
  }

  get orders() {
    return this.sdk.orders;
  }

  get products() {
    return this.sdk.products;
  }

  get capacity() {
    return this.sdk.capacity;
  }

  ngOnDestroy() {
    this.sdk.dispose();
  }
}
```

## Step 6: Use in Components

```typescript
// src/app/components/login/login.component.ts
import { Component } from '@angular/core';
import { BakersMateService } from '../../services/bakersmate-sdk.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {

  email = '';
  password = '';
  errorMessage = '';
  isLoading = false;

  constructor(
    private bakersmate: BakersMateService,
    private router: Router
  ) {}

  async login() {
    this.isLoading = true;
    this.errorMessage = '';

    try {
      const response = await this.bakersmate.auth.login({
        email: this.email,
        password: this.password
      });

      if (response.success) {
        // Navigate to dashboard
        this.router.navigate(['/dashboard']);
      } else {
        this.errorMessage = response.message;
      }
    } catch (error) {
      this.errorMessage = 'An unexpected error occurred';
    } finally {
      this.isLoading = false;
    }
  }
}
```

## Step 7: Orders Component Example

```typescript
// src/app/components/orders/orders.component.ts
import { Component, OnInit } from '@angular/core';
import { BakersMateService } from '../../services/bakersmate-sdk.service';
import { Order } from '@bakersmate/shared';

@Component({
  selector: 'app-orders',
  templateUrl: './orders.component.html'
})
export class OrdersComponent implements OnInit {

  orders: Order[] = [];
  searchQuery = '';
  isLoading = false;

  constructor(private bakersmate: BakersMateService) {}

  ngOnInit() {
    this.loadOrders();
  }

  async loadOrders() {
    this.isLoading = true;

    const response = await this.bakersmate.orders.getAllOrders(
      this.searchQuery || undefined
    );

    if (response.success && response.data) {
      this.orders = response.data;
    }

    this.isLoading = false;
  }

  async startOrder(orderId: string) {
    const response = await this.bakersmate.orders.startOrder(orderId);

    if (response.success) {
      // Refresh list
      this.loadOrders();
    }
  }

  onSearchChange() {
    this.loadOrders();
  }
}
```

---

# Common Usage Examples

## Example 1: Complete Login Flow

### Android
```kotlin
lifecycleScope.launch {
    val response = sdk.auth.login(LoginRequest(email, password))
    if (response.success) {
        // Auto-saved to SecureStorage
        val user = sdk.auth.getCurrentUser()
        println("Welcome ${user?.email}")
    }
}
```

### iOS
```swift
Task {
    let response = await sdk.auth.login(request: LoginRequest(...))
    if response.success {
        let user = sdk.auth.getCurrentUser()
        print("Welcome \\(user?.email ?? "")")
    }
}
```

### Web/Angular
```typescript
const response = await this.sdk.auth.login({ email, password });
if (response.success) {
    const user = this.sdk.auth.getCurrentUser();
    console.log(`Welcome ${user.email}`);
}
```

## Example 2: Get All Orders with Search

### Android
```kotlin
val response = sdk.orders.getAllOrders(searchQuery = "John")
if (response.success && response.data != null) {
    orders.value = response.data
}
```

### iOS
```swift
let response = await sdk.orders.getAllOrders(searchQuery: "John")
if response.success, let data = response.data {
    self.orders = data
}
```

### Web/Angular
```typescript
const response = await this.sdk.orders.getAllOrders("John");
if (response.success && response.data) {
    this.orders = response.data;
}
```

## Example 3: Get Ingredients (Local Data)

### Android
```kotlin
val ingredients = sdk.products.getAllIngredients()
// Returns 152 ingredients instantly (no API call)
```

### iOS
```swift
let ingredients = sdk.products.getAllIngredients()
// Returns 152 ingredients instantly
```

### Web/Angular
```typescript
const ingredients = this.sdk.products.getAllIngredients();
// Returns 152 ingredients instantly
```

---

# Troubleshooting

## Android Issues

### Issue: "Unresolved reference: BakersMateSDK"
**Solution**: Ensure the .aar is in `app/libs/` and dependencies are added to `build.gradle.kts`

### Issue: "CLEARTEXT communication not permitted"
**Solution**: Add network security config to allow HTTP (development only):
```xml
<!-- app/src/main/res/xml/network_security_config.xml -->
<network-security-config>
    <domain-config cleartextTrafficPermitted="true">
        <domain includeSubdomains="true">localhost</domain>
    </domain-config>
</network-security-config>
```

## iOS Issues

### Issue: Framework not found
**Solution**: Ensure XCFramework is added and set to "Embed & Sign"

### Issue: Async/await not working
**Solution**: Ensure deployment target is iOS 13+

## Web Issues

### Issue: "Cannot find module '@bakersmate/shared'"
**Solution**: Ensure JS files are copied to libs folder and included in angular.json scripts

### Issue: TypeScript errors
**Solution**: Create proper `.d.ts` declarations file or use `// @ts-ignore`

---

# Next Steps

1. ✅ Integration complete
2. Test all authentication flows
3. Test all service operations
4. Add error handling UI
5. Configure production API URLs
6. Set up CI/CD for automated builds

---

# Support

For issues or questions:
- GitHub: https://github.com/bakersmate/bakersmate-shared
- Documentation: See individual milestone docs

---

**Congratulations!** You've successfully integrated the BakersMate Shared Library into your application. All services (Auth, Orders, Products, Capacity) are now available with shared authentication across platforms.
