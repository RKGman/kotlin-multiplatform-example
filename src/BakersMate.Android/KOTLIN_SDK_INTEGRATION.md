# Kotlin Multiplatform SDK Integration Guide

## Overview

This document explains how the BakersMate Android app leverages the **Kotlin Multiplatform Shared Library** packaged as an AAR (Android Archive) artifact. This integration allows the Android app to share business logic, data models, and networking code with other platforms (Angular web, iOS) while maintaining a native Android UI.

## Table of Contents

- [What is the AAR?](#what-is-the-aar)
- [Gradle Integration](#gradle-integration)
- [Dependency Injection Setup](#dependency-injection-setup)
- [SDK Architecture](#sdk-architecture)
- [Code Examples: SDK Usage](#code-examples-sdk-usage)
- [Authentication Flow](#authentication-flow)
- [HTTP Networking](#http-networking)
- [Key Classes to Review](#key-classes-to-review)

---

## What is the AAR?

### AAR Artifact Details

- **File**: `BakersMate.Shared-release.aar`
- **Location**: `../BakersMate.Kotlin.Shared/build/outputs/aar/`
- **Size**: ~248 KB
- **Type**: Android Archive (AAR) - contains compiled Kotlin code, resources, and dependencies

### What's Inside the AAR?

The AAR contains the **entire Kotlin Multiplatform SDK**:

1. **Data Models (DTOs)**
   - `Order`, `Product`, `User`, `UserCapacityResponse`
   - Request/Response models for all API endpoints
   - Kotlinx Serialization annotations for JSON parsing

2. **Service Layer**
   - `AuthService` - Authentication and user management
   - `OrderService` - Order CRUD operations
   - `ProductService` - Product catalog management
   - `CapacityService` - Bakery capacity settings

3. **Network Layer**
   - `ApiClient` - HTTP client wrapper
   - `HttpClientFactory` - Ktor client configuration
   - Automatic token management
   - Request/response interceptors

4. **Storage Layer**
   - `SecureStorage` - Platform-specific secure storage (Android: SharedPreferences)
   - Token persistence
   - User data caching

5. **SDK Entry Point**
   - `BakersMateSDK` - Main SDK class that provides access to all services

### Why Use an AAR?

✅ **Code Reuse** - Write business logic once, use on Android, iOS, and Web
✅ **Type Safety** - Shared data models prevent API contract mismatches
✅ **Consistency** - Same authentication, networking, and error handling across platforms
✅ **Maintainability** - Bug fixes in SDK automatically benefit all platforms
✅ **Separation of Concerns** - Android app focuses on UI, SDK handles data/networking

---

## Gradle Integration

### Build Configuration

The AAR is integrated via Gradle dependency in `app/build.gradle.kts`:

**File**: [`app/build.gradle.kts`](app/build.gradle.kts)

```kotlin
dependencies {
    // Kotlin Multiplatform Shared Library (AAR)
    // Build the shared library first: cd ../BakersMate.Kotlin.Shared && ./gradlew assembleRelease
    implementation(files("../../BakersMate.Kotlin.Shared/build/outputs/aar/BakersMate.Shared-release.aar"))

    // Ktor Client (Android engine) - Required by the AAR
    implementation("io.ktor:ktor-client-okhttp:2.3.12")
    implementation("io.ktor:ktor-client-core:2.3.12")
    implementation("io.ktor:ktor-client-content-negotiation:2.3.12")
    implementation("io.ktor:ktor-serialization-kotlinx-json:2.3.12")
    implementation("io.ktor:ktor-client-logging:2.3.12")

    // Kotlinx Serialization - Required by the AAR
    implementation("org.jetbrains.kotlinx:kotlinx-serialization-json:1.7.3")

    // ... other dependencies
}
```

### Important Notes

1. **AAR is a file-based dependency** - Not from Maven Central
2. **Must build AAR first** - Run `./gradlew assembleRelease` in `BakersMate.Kotlin.Shared`
3. **Platform-specific dependencies** - Android app must provide Ktor OkHttp engine
4. **Transitive dependencies** - Kotlinx Serialization must be explicitly added

---

## Dependency Injection Setup

The SDK is initialized and provided via **Koin** dependency injection.

### Koin Module Configuration

**File**: [`app/src/main/java/com/bakersmate/android/di/AppModule.kt`](app/src/main/java/com/bakersmate/android/di/AppModule.kt)

```kotlin
package com.bakersmate.android.di

import android.content.Context
import android.content.SharedPreferences
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.storage.SecureStorage
import org.koin.android.ext.koin.androidContext
import org.koin.androidx.viewmodel.dsl.viewModel
import org.koin.dsl.module
import com.bakersmate.android.ui.auth.LoginViewModel
import com.bakersmate.android.ui.auth.RegisterViewModel
import com.bakersmate.android.ui.orders.OrderListViewModel
import com.bakersmate.android.ui.products.ProductListViewModel
import com.bakersmate.android.ui.capacity.CapacityViewModel

val appModule = module {

    // 1. SharedPreferences - Required by SecureStorage
    single<SharedPreferences> {
        androidContext().getSharedPreferences("bakersmate_auth_prefs", Context.MODE_PRIVATE)
    }

    // 2. SecureStorage - Platform-specific storage implementation from AAR
    single {
        SecureStorage(androidContext())
    }

    // 3. BakersMateSDK - Main SDK instance (from AAR)
    single {
        BakersMateSDK(
            baseUrl = "http://localhost:7031",  // or "https://bakersmate-api.azurewebsites.net"
            storage = get()  // Injects SecureStorage
        )
    }

    // 4. ViewModels - Inject SDK into each ViewModel
    viewModel { LoginViewModel(get()) }
    viewModel { RegisterViewModel(get()) }
    viewModel { OrderListViewModel(get()) }
    viewModel { ProductListViewModel(get()) }
    viewModel { CapacityViewModel(get()) }
}
```

### Key Points

- **Singleton SDK** - One `BakersMateSDK` instance shared across the app
- **Constructor Injection** - SDK is injected into ViewModels via Koin
- **Platform Context** - `SecureStorage` needs Android `Context` for SharedPreferences
- **Configuration** - API base URL is set during SDK initialization

---

## SDK Architecture

### SDK Class Hierarchy

```
BakersMateSDK (from AAR)
├── auth: AuthService
│   ├── login(request)
│   ├── register(request)
│   ├── logout()
│   ├── isAuthenticated: Boolean
│   └── currentUser: StateFlow<User?>
├── orders: OrderService
│   ├── getAllOrders()
│   ├── getOrderById(id)
│   ├── createOrder(request)
│   ├── updateOrder(id, request)
│   └── deleteOrder(id)
├── products: ProductService
│   ├── getAllProducts()
│   ├── getProductById(id)
│   ├── createProduct(request)
│   └── updateProduct(id, request)
└── capacity: CapacityService
    ├── getUserCapacity()
    └── updateUserCapacity(request)
```

### Data Flow

```
Android UI (Composables)
    ↓
ViewModel (calls SDK)
    ↓
BakersMateSDK (from AAR)
    ↓
Service (AuthService, OrderService, etc.)
    ↓
ApiClient (HTTP wrapper)
    ↓
Ktor HttpClient (OkHttp engine)
    ↓
Azure Functions API
```

---

## Code Examples: SDK Usage

### Example 1: Authentication (Login)

**File**: [`app/src/main/java/com/bakersmate/android/ui/auth/LoginViewModel.kt`](app/src/main/java/com/bakersmate/android/ui/auth/LoginViewModel.kt)

```kotlin
package com.bakersmate.android.ui.auth

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK  // ← From AAR
import com.bakersmate.shared.dto.auth.LoginRequest  // ← From AAR
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

class LoginViewModel(
    private val sdk: BakersMateSDK  // ← Injected SDK from AAR
) : ViewModel() {

    private val _uiState = MutableStateFlow(LoginUiState())
    val uiState: StateFlow<LoginUiState> = _uiState.asStateFlow()

    fun login(email: String, password: String) {
        viewModelScope.launch {
            _uiState.value = LoginUiState(isLoading = true)

            try {
                // Create request object (from AAR)
                val request = LoginRequest(email, password, rememberMe = false)

                // Call SDK's AuthService (from AAR)
                // HTTP call, token storage, and error handling are ALL done by the SDK
                val response = sdk.auth.login(request)

                if (response.success) {
                    _uiState.value = LoginUiState(isSuccess = true)
                } else {
                    _uiState.value = LoginUiState(error = response.message ?: "Login failed")
                }
            } catch (e: Exception) {
                _uiState.value = LoginUiState(error = e.message ?: "Unknown error")
            }
        }
    }
}
```

**What's Happening:**
1. ViewModel receives `BakersMateSDK` via constructor injection
2. Creates `LoginRequest` data class (from AAR)
3. Calls `sdk.auth.login(request)` - **SDK handles the HTTP POST to /api/auth/login**
4. SDK automatically stores the auth token in `SecureStorage`
5. Returns `ApiResponse<LoginResponse>` with success/error

**You Don't Need to Write:**
- HTTP request code
- JSON serialization
- Token storage
- Error handling (network, timeout, etc.)

---

### Example 2: Fetching Orders

**File**: [`app/src/main/java/com/bakersmate/android/ui/orders/OrderListViewModel.kt`](app/src/main/java/com/bakersmate/android/ui/orders/OrderListViewModel.kt)

```kotlin
package com.bakersmate.android.ui.orders

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK  // ← From AAR
import com.bakersmate.shared.dto.orders.Order  // ← From AAR
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

class OrderListViewModel(
    private val sdk: BakersMateSDK  // ← Injected SDK from AAR
) : ViewModel() {

    private val _uiState = MutableStateFlow(OrderListUiState())
    val uiState: StateFlow<OrderListUiState> = _uiState.asStateFlow()

    init {
        loadOrders()
    }

    fun loadOrders() {
        viewModelScope.launch {
            _uiState.value = OrderListUiState(isLoading = true)

            try {
                // Call SDK's OrderService (from AAR)
                // HTTP GET to /api/orders with auth token automatically included
                val response = sdk.orders.getAllOrders()

                if (response.success && response.data != null) {
                    // response.data is List<Order> - all typed!
                    _uiState.value = OrderListUiState(orders = response.data!!)
                } else {
                    _uiState.value = OrderListUiState(
                        error = response.message ?: "Failed to load orders"
                    )
                }
            } catch (e: Exception) {
                _uiState.value = OrderListUiState(error = e.message ?: "Unknown error")
            }
        }
    }
}
```

**What's Happening:**
1. Calls `sdk.orders.getAllOrders()` - **SDK makes HTTP GET to /api/orders**
2. SDK automatically includes the auth token in the `Authorization` header
3. SDK deserializes JSON response to `List<Order>`
4. Returns strongly-typed `ApiResponse<List<Order>>`

**SDK Handles:**
- Adding `Authorization: Bearer <token>` header
- Making HTTP request
- Deserializing JSON to Kotlin objects
- Network error handling

---

### Example 3: Using SDK in MainActivity

**File**: [`app/src/main/java/com/bakersmate/android/ui/MainActivity.kt`](app/src/main/java/com/bakersmate/android/ui/MainActivity.kt)

```kotlin
package com.bakersmate.android.ui

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.navigation.compose.rememberNavController
import com.bakersmate.android.navigation.NavGraph
import com.bakersmate.android.navigation.Screen
import com.bakersmate.shared.BakersMateSDK  // ← From AAR
import org.koin.android.ext.android.inject

class MainActivity : ComponentActivity() {

    // Inject SDK from Koin (from AAR)
    private val sdk: BakersMateSDK by inject()

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        setContent {
            BakersMateTheme {
                Surface {
                    val navController = rememberNavController()

                    // Check authentication status from SDK
                    // sdk.auth.isAuthenticated reads from SecureStorage
                    val startDestination = if (sdk.auth.isAuthenticated) {
                        Screen.Dashboard.route
                    } else {
                        Screen.Login.route
                    }

                    NavGraph(
                        navController = navController,
                        startDestination = startDestination
                    )
                }
            }
        }
    }
}
```

**What's Happening:**
1. SDK is injected into `MainActivity` via Koin
2. Checks `sdk.auth.isAuthenticated` - **SDK reads token from SecureStorage**
3. Determines whether to show Login or Dashboard screen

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
│  LoginViewModel.login()             │
│  - Creates LoginRequest             │
│  - Calls sdk.auth.login(request)    │
└────────┬────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────┐
│  AuthService (in AAR)               │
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
│  AuthService (in AAR)               │
│  - Saves token to SecureStorage     │
│  - Updates currentUser StateFlow    │
│  - Returns ApiResponse<LoginResponse>│
└────────┬────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────┐
│  LoginViewModel                     │
│  - Updates UI state                 │
│  - Triggers navigation to Dashboard │
└─────────────────────────────────────┘
```

### Token Management

**All token management is handled by the SDK** - the Android app never directly touches tokens.

**File**: [`BakersMate.Kotlin.Shared/src/androidMain/kotlin/com/bakersmate/shared/storage/SecureStorage.kt`](../BakersMate.Kotlin.Shared/src/androidMain/kotlin/com/bakersmate/shared/storage/SecureStorage.kt)

```kotlin
actual class SecureStorage(private val context: Context) {
    private val prefs: SharedPreferences = context.getSharedPreferences(
        "bakersmate_auth_prefs",
        Context.MODE_PRIVATE
    )

    actual fun saveToken(token: String) {
        prefs.edit().putString(KEY_TOKEN, token).apply()
    }

    actual fun getToken(): String? {
        return prefs.getString(KEY_TOKEN, null)
    }

    actual fun clear() {
        prefs.edit().clear().apply()
    }

    companion object {
        private const val KEY_TOKEN = "auth_token"
        private const val KEY_USER = "user_data"
    }
}
```

**What the SDK Does:**
1. **Saves token** after successful login/register
2. **Retrieves token** for every authenticated API call
3. **Adds token** to `Authorization: Bearer <token>` header automatically
4. **Clears token** on logout

**Android App Responsibilities:**
- ❌ **Does NOT** manage tokens directly
- ❌ **Does NOT** add auth headers manually
- ✅ **Only** calls SDK methods like `login()`, `logout()`

---

## HTTP Networking

### How HTTP Calls Work

**All HTTP networking is handled by the SDK via Ktor Client.**

### ApiClient (Inside AAR)

**File**: [`BakersMate.Kotlin.Shared/src/commonMain/kotlin/com/bakersmate/shared/network/ApiClient.kt`](../BakersMate.Kotlin.Shared/src/commonMain/kotlin/com/bakersmate/shared/network/ApiClient.kt)

```kotlin
class ApiClient(
    private val baseUrl: String,
    private val httpClient: HttpClient,
    private val tokenProvider: () -> String?
) {
    suspend inline fun <reified T> get(path: String): ApiResponse<T> {
        return try {
            val response = httpClient.get("$baseUrl$path") {
                // Automatically add auth token if available
                val token = tokenProvider()
                if (token != null) {
                    header("Authorization", "Bearer $token")
                }
            }

            ApiResponse(
                success = response.status.isSuccess(),
                data = response.body<T>(),
                message = null
            )
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                data = null,
                message = e.message
            )
        }
    }

    suspend inline fun <reified T, reified R> post(
        path: String,
        body: T
    ): ApiResponse<R> {
        // Similar implementation with automatic auth header
    }
}
```

### What the SDK Provides

✅ **Automatic Token Injection** - Auth header added to every request
✅ **Type-Safe Responses** - Generic `ApiResponse<T>` wrapper
✅ **Error Handling** - Network errors caught and returned as `ApiResponse`
✅ **JSON Serialization** - Automatic with Kotlinx Serialization
✅ **Logging** - Ktor logging plugin for debugging
✅ **Platform-Specific HTTP** - OkHttp on Android, Fetch on JS, NSUrlSession on iOS

### Android App's Role

The Android app only needs to:
1. **Provide Ktor OkHttp dependency** (Android-specific HTTP engine)
2. **Call SDK service methods** (e.g., `sdk.orders.getAllOrders()`)
3. **Handle UI state** based on `ApiResponse<T>` results

---

## Key Classes to Review

### Essential Files in the Android App

| File | Purpose | What to Look For |
|------|---------|------------------|
| **[AppModule.kt](app/src/main/java/com/bakersmate/android/di/AppModule.kt)** | Koin DI setup | How SDK is instantiated and injected |
| **[LoginViewModel.kt](app/src/main/java/com/bakersmate/android/ui/auth/LoginViewModel.kt)** | Authentication example | `sdk.auth.login()` call |
| **[RegisterViewModel.kt](app/src/main/java/com/bakersmate/android/ui/auth/RegisterViewModel.kt)** | Registration example | `sdk.auth.register()` call |
| **[OrderListViewModel.kt](app/src/main/java/com/bakersmate/android/ui/orders/OrderListViewModel.kt)** | Fetching data example | `sdk.orders.getAllOrders()` call |
| **[ProductListViewModel.kt](app/src/main/java/com/bakersmate/android/ui/products/ProductListViewModel.kt)** | Product catalog example | `sdk.products.getAllProducts()` call |
| **[CapacityViewModel.kt](app/src/main/java/com/bakersmate/android/ui/capacity/CapacityViewModel.kt)** | Settings example | `sdk.capacity.getUserCapacity()` call |
| **[MainActivity.kt](app/src/main/java/com/bakersmate/android/ui/MainActivity.kt)** | Auth state check | `sdk.auth.isAuthenticated` property |

### Essential Files in the AAR (Shared Library)

| File | Purpose | Location in AAR Source |
|------|---------|------------------------|
| **BakersMateSDK.kt** | Main SDK entry point | `BakersMate.Kotlin.Shared/src/commonMain/.../BakersMateSDK.kt` |
| **AuthService.kt** | Authentication logic | `BakersMate.Kotlin.Shared/src/commonMain/.../services/AuthService.kt` |
| **OrderService.kt** | Order operations | `BakersMate.Kotlin.Shared/src/commonMain/.../services/OrderService.kt` |
| **ApiClient.kt** | HTTP wrapper | `BakersMate.Kotlin.Shared/src/commonMain/.../network/ApiClient.kt` |
| **SecureStorage.kt** (Android) | Token storage | `BakersMate.Kotlin.Shared/src/androidMain/.../storage/SecureStorage.kt` |
| **Order.kt** | Order data model | `BakersMate.Kotlin.Shared/src/commonMain/.../dto/orders/Order.kt` |
| **ApiResponse.kt** | Response wrapper | `BakersMate.Kotlin.Shared/src/commonMain/.../dto/common/ApiResponse.kt` |

---

## Benefits of This Architecture

### 1. Type Safety
```kotlin
// ✅ Strongly typed - compiler catches errors
val response: ApiResponse<List<Order>> = sdk.orders.getAllOrders()

// ❌ Would NOT compile - wrong type
val orders: List<Product> = response.data  // Compile error!
```

### 2. Consistent Error Handling
```kotlin
// Same pattern across all services
val response = sdk.orders.getAllOrders()
if (response.success && response.data != null) {
    // Success
} else {
    // Error - response.message has details
}
```

### 3. Zero Boilerplate Networking
```kotlin
// Android app:
val orders = sdk.orders.getAllOrders()

// No need to write:
// - Retrofit interface
// - JSON converters
// - Auth interceptors
// - Error mapping
// - Token management
```

### 4. Cross-Platform Consistency

The **exact same** business logic runs on:
- ✅ Android (this app)
- ✅ Angular Web App
- ✅ iOS (future)

---

## Debugging SDK Calls

### Enable Ktor Logging

The SDK is already configured with Ktor logging. To see HTTP requests in Logcat:

```
Filter: tag:ktor

Example output:
REQUEST: http://localhost:7031/api/auth/login
METHOD: POST
HEADERS:
  - Content-Type: application/json
BODY: {"email":"user@example.com","password":"***"}

RESPONSE: 200 OK
BODY: {"success":true,"data":{"token":"eyJ...","user":{...}}}
```

### Add Custom Logging

In ViewModels:
```kotlin
import android.util.Log

fun login(email: String, password: String) {
    viewModelScope.launch {
        Log.d("LoginViewModel", "Attempting login for: $email")

        val response = sdk.auth.login(LoginRequest(email, password, false))

        Log.d("LoginViewModel", "Login response: success=${response.success}")
    }
}
```

---

## Summary

### What the AAR Provides

✅ **Complete SDK** - All services, models, and networking
✅ **HTTP Client** - Ktor-based with automatic auth
✅ **Data Models** - Type-safe DTOs with JSON serialization
✅ **Token Management** - Automatic storage and injection
✅ **Error Handling** - Consistent `ApiResponse<T>` wrapper
✅ **Cross-Platform** - Same code on Android, iOS, Web

### What the Android App Does

✅ **UI Layer** - Jetpack Compose screens
✅ **State Management** - ViewModels with StateFlow
✅ **Dependency Injection** - Koin setup
✅ **Platform Integration** - Android-specific storage, permissions
✅ **User Interaction** - Forms, navigation, error display

### Division of Responsibilities

| Responsibility | Handled By |
|----------------|------------|
| HTTP requests | ✅ SDK (AAR) |
| Authentication | ✅ SDK (AAR) |
| Token storage | ✅ SDK (AAR) |
| JSON parsing | ✅ SDK (AAR) |
| Data models | ✅ SDK (AAR) |
| Business logic | ✅ SDK (AAR) |
| UI rendering | ❌ Android App |
| Navigation | ❌ Android App |
| User input | ❌ Android App |
| UI state management | ❌ Android App |

---

## Next Steps

To learn more about the SDK:

1. **Review the Shared Library**: `../BakersMate.Kotlin.Shared/`
2. **Check the API docs**: See how services are implemented
3. **Experiment**: Add logging to see SDK calls in action
4. **Extend**: Create new services in the SDK for new features

## Related Documentation

- [Android App README](README.md)
- [Kotlin Multiplatform Shared Library](../BakersMate.Kotlin.Shared/README.md)
- [KOTLIN_ADVANCED_MILESTONES.md](../../Documents/POC/KOTLIN_ADVANCED_MILESTONES.md)
