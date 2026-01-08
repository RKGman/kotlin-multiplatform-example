# Kotlin Multiplatform Shared API Library - Architecture & Design

## Document Overview
This document details the requirements, architecture, and design for the BakersMate shared API library built with Kotlin Multiplatform. This library provides shared business logic for all API interactions across Android, iOS, and web platforms.

---

## Table of Contents
1. [Requirements](#requirements)
2. [Architecture Overview](#architecture-overview)
3. [API Domains](#api-domains)
4. [Component Design](#component-design)
5. [Data Flow](#data-flow)
6. [Platform Integration](#platform-integration)
7. [Technical Specifications](#technical-specifications)
8. [Security Considerations](#security-considerations)
9. [Appendix](#appendix)

---

## Requirements

### Functional Requirements

#### FR1: Multi-Platform Support
- **FR1.1**: Library must compile and run on Android (API 24+)
- **FR1.2**: Library must compile and run on iOS (iOS 12+)
- **FR1.3**: Library must compile to JavaScript for web browsers
- **FR1.4**: All platforms must provide identical API surface

#### FR2: Authentication Operations
- **FR2.1**: Support user registration with email/password
- **FR2.2**: Support user login with email/password and remember-me option
- **FR2.3**: Support user logout
- **FR2.4**: Support password reset request (forgot password)
- **FR2.5**: Support password reset completion with token
- **FR2.6**: Maintain authenticated user state across app restarts
- **FR2.7**: Provide observable auth state for reactive UI updates

#### FR3: Order Management Operations
- **FR3.1**: Get all orders with optional search filtering
- **FR3.2**: Get specific order by ID
- **FR3.3**: Create new orders
- **FR3.4**: Update existing orders
- **FR3.5**: Support order status transitions: Start, Complete, Cancel, Revert to Pending
- **FR3.6**: All order operations require authentication

#### FR4: Product Management Operations
- **FR4.1**: Get all products with optional filters (search, category, active status)
- **FR4.2**: Get specific product details by ID
- **FR4.3**: Create new products with ingredients
- **FR4.4**: Update existing products
- **FR4.5**: Duplicate existing products
- **FR4.6**: Delete products
- **FR4.7**: Update product active/inactive status
- **FR4.8**: Provide system ingredient catalog
- **FR4.9**: All product operations (except ingredients list) require authentication

#### FR5: User Capacity Management
- **FR5.1**: Get user capacity settings
- **FR5.2**: Update user capacity settings
- **FR5.3**: All capacity operations require authentication

#### FR6: Token Management
- **FR6.1**: Securely store authentication tokens
- **FR6.2**: Automatically inject tokens into authenticated API requests
- **FR6.3**: Clear tokens on logout or auth failure
- **FR6.4**: Support platform-specific secure storage mechanisms

#### FR7: API Communication
- **FR7.1**: Make HTTP requests to Azure Functions API
- **FR7.2**: Serialize/deserialize JSON payloads
- **FR7.3**: Handle HTTP errors and network failures
- **FR7.4**: Support configurable API base URL per environment
- **FR7.5**: Support different HTTP methods (GET, POST, PUT, PATCH, DELETE)
- **FR7.6**: Support query parameters for filtering

### Non-Functional Requirements

#### NFR1: Performance
- **NFR1.1**: API calls must complete within 5 seconds under normal network conditions
- **NFR1.2**: Token retrieval from storage must complete in <100ms
- **NFR1.3**: Library initialization must complete in <200ms
- **NFR1.4**: Bundle size impact: <500KB for web, <1MB for mobile

#### NFR2: Security
- **NFR2.1**: Tokens must be stored securely using platform best practices
- **NFR2.2**: Passwords must never be stored or logged
- **NFR2.3**: All API communication must use HTTPS
- **NFR2.4**: Sensitive data must not appear in logs or crash reports

#### NFR3: Reliability
- **NFR3.1**: Network failures must be handled gracefully
- **NFR3.2**: Invalid responses must not crash the application
- **NFR3.3**: Concurrent API operations must be handled safely
- **NFR3.4**: 90%+ test coverage for core business logic

#### NFR4: Maintainability
- **NFR4.1**: Code must follow Kotlin coding conventions
- **NFR4.2**: All public APIs must have KDoc documentation
- **NFR4.3**: Platform-specific code must be isolated to `actual` implementations
- **NFR4.4**: Changes to API contracts must be reflected in all platforms
- **NFR4.5**: Shared code should reduce duplication by >80%

#### NFR5: Usability
- **NFR5.1**: Integration must require <50 lines of platform-specific code per service
- **NFR5.2**: API must be intuitive and follow platform conventions
- **NFR5.3**: Error messages must be clear and actionable
- **NFR5.4**: Documentation must include working examples for each platform

---

## Architecture Overview

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Client Applications                      │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐   │
│  │ Angular  │  │  React   │  │ Android  │  │   iOS    │   │
│  │   App    │  │   App    │  │   App    │  │   App    │   │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘   │
│       │             │              │              │         │
└───────┼─────────────┼──────────────┼──────────────┼─────────┘
        │             │              │              │
        └─────────────┴──────────────┴──────────────┘
                            │
        ┌───────────────────▼───────────────────┐
        │   Platform-Specific Adapter Layer     │
        │  (Bridges platform conventions to     │
        │   shared Kotlin API)                  │
        └───────────────────┬───────────────────┘
                            │
        ┌───────────────────▼───────────────────┐
        │    BakersMate.Shared (Kotlin/MP)      │
        │  ┌─────────────────────────────────┐  │
        │  │        Public API Layer         │  │
        │  │  - AuthService                  │  │
        │  │  - OrderService                 │  │
        │  │  - ProductService               │  │
        │  │  - CapacityService              │  │
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │      Business Logic Layer       │  │
        │  │  - Authentication operations    │  │
        │  │  - Order management             │  │
        │  │  - Product management           │  │
        │  │  - Capacity management          │  │
        │  │  - State management             │  │
        │  │  - Error handling               │  │
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │      Infrastructure Layer       │  │
        │  │  - HTTP Client (Ktor)           │  │
        │  │  - JSON Serialization           │  │
        │  │  - Storage Interface            │  │
        │  │  - Request Interceptors         │  │
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │   Platform-Specific Impls       │  │
        │  │  - Android: SharedPreferences   │  │
        │  │  - iOS: NSUserDefaults          │  │
        │  │  - JS: localStorage             │  │
        │  └─────────────────────────────────┘  │
        └───────────────────┬───────────────────┘
                            │
                ┌───────────▼────────────┐
                │  BakersMate.Api        │
                │  (Azure Functions)     │
                └────────────────────────┘
```

### Module Structure

```
BakersMate.Shared/
├── src/
│   ├── commonMain/kotlin/com/bakersmate/shared/
│   │   ├── dto/                    # Data Transfer Objects
│   │   │   ├── common/
│   │   │   │   ├── ApiResponse.kt
│   │   │   │   └── ErrorResponse.kt
│   │   │   ├── auth/
│   │   │   │   ├── User.kt
│   │   │   │   ├── LoginRequest.kt
│   │   │   │   ├── LoginResponse.kt
│   │   │   │   ├── RegisterRequest.kt
│   │   │   │   ├── RegisterResponse.kt
│   │   │   │   ├── ForgotPasswordRequest.kt
│   │   │   │   ├── ForgotPasswordResponse.kt
│   │   │   │   ├── ResetPasswordRequest.kt
│   │   │   │   └── ResetPasswordResponse.kt
│   │   │   ├── orders/
│   │   │   │   ├── Order.kt
│   │   │   │   ├── CreateOrderRequest.kt
│   │   │   │   └── UpdateOrderRequest.kt
│   │   │   ├── products/
│   │   │   │   ├── Product.kt
│   │   │   │   ├── ProductDetail.kt
│   │   │   │   ├── CreateProductRequest.kt
│   │   │   │   ├── Ingredient.kt
│   │   │   │   └── ProductIngredient.kt
│   │   │   └── capacity/
│   │   │       ├── UserCapacityRequest.kt
│   │   │       └── UserCapacityResponse.kt
│   │   ├── services/
│   │   │   ├── AuthService.kt
│   │   │   ├── OrderService.kt
│   │   │   ├── ProductService.kt
│   │   │   └── CapacityService.kt
│   │   ├── network/
│   │   │   ├── HttpClientFactory.kt
│   │   │   ├── ApiClient.kt
│   │   │   ├── ApiException.kt
│   │   │   └── AuthInterceptor.kt
│   │   ├── storage/
│   │   │   └── SecureStorage.kt    # expect interface
│   │   ├── state/
│   │   │   └── AuthStateManager.kt
│   │   ├── data/
│   │   │   └── SystemIngredients.kt # Static ingredient catalog
│   │   └── util/
│   │       ├── Result.kt           # Sealed class for results
│   │       └── Logger.kt
│   ├── androidMain/kotlin/com/bakersmate/shared/
│   │   └── storage/
│   │       └── SecureStorage.kt    # Android actual impl
│   ├── iosMain/kotlin/com/bakersmate/shared/
│   │   └── storage/
│   │       └── SecureStorage.kt    # iOS actual impl
│   └── jsMain/kotlin/com/bakersmate/shared/
│       └── storage/
│           └── SecureStorage.kt    # JS actual impl
└── build.gradle.kts
```

---

## API Domains

### 1. Authentication (AuthService)

#### Endpoints
| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/auth/register` | POST | Register new user |
| `/api/auth/login` | POST | Login user |
| `/api/auth/logout` | POST | Logout user |
| `/api/auth/forgot-password` | POST | Request password reset |
| `/api/auth/reset-password` | POST | Complete password reset |

#### Key Features
- JWT token management
- User session persistence
- Reactive auth state (StateFlow)
- Secure token storage

---

### 2. Orders (OrderService)

#### Endpoints
| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/orders` | GET | Get all orders (with optional search) |
| `/api/orders/{id}` | GET | Get order by ID |
| `/api/orders` | POST | Create new order |
| `/api/orders/{id}` | PUT | Update order |
| `/api/orders/{id}/inprogress` | PATCH | Start order (mark in progress) |
| `/api/orders/{id}/complete` | PATCH | Mark order as complete |
| `/api/orders/{id}/cancel` | PATCH | Cancel order |
| `/api/orders/{id}/pending` | PATCH | Revert order to pending |

#### Key Features
- CRUD operations
- Status transition management
- Search/filtering support
- All operations require authentication

---

### 3. Products (ProductService)

#### Endpoints
| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/products` | GET | Get all products (with filters) |
| `/api/products/{id}` | GET | Get product details |
| `/api/products` | POST | Create new product |
| `/api/products/{id}` | PUT | Update product |
| `/api/products/{id}/duplicate` | POST | Duplicate product |
| `/api/products/{id}` | DELETE | Delete product |
| `/api/products/{id}/status` | PATCH | Update product status |

#### Key Features
- CRUD operations
- Product duplication
- Status management (active/inactive)
- Ingredient management
- Multi-parameter filtering (search, category, isActive)
- System ingredient catalog (client-side data)

---

### 4. User Capacity (CapacityService)

#### Endpoints
| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/user/capacity` | GET | Get user capacity settings |
| `/api/user/capacity` | PUT | Update capacity settings |

#### Key Features
- User-specific settings management
- Capacity configuration
- Requires authentication

---

## Component Design

### 1. Data Transfer Objects (DTOs)

All DTOs use `@Serializable` annotation for JSON serialization and are immutable data classes.

#### Common DTOs

```kotlin
package com.bakersmate.shared.dto.common

import kotlinx.serialization.Serializable

@Serializable
data class ApiResponse<T>(
    val success: Boolean,
    val data: T? = null,
    val message: String? = null,
    val errors: List<String>? = null
)
```

#### Auth DTOs

```kotlin
package com.bakersmate.shared.dto.auth

import kotlinx.serialization.Serializable

@Serializable
data class User(
    val userId: String,
    val email: String,
    val token: String
)

@Serializable
data class LoginRequest(
    val email: String,
    val password: String,
    val rememberMe: Boolean = false
)

@Serializable
data class LoginResponse(
    val userId: String,
    val email: String,
    val token: String
)

// Similar for Register, ForgotPassword, ResetPassword
```

#### Order DTOs

```kotlin
package com.bakersmate.shared.dto.orders

import kotlinx.serialization.Serializable

@Serializable
data class Order(
    val orderId: String,
    val userId: String,
    val productId: String,
    val productName: String,
    val quantity: Int,
    val status: OrderStatus,
    val deliveryDate: String,
    val customerName: String? = null,
    val notes: String? = null,
    val createdAt: String,
    val updatedAt: String
)

@Serializable
enum class OrderStatus {
    Pending,
    InProgress,
    Completed,
    Cancelled
}

@Serializable
data class CreateOrderRequest(
    val productId: String,
    val quantity: Int,
    val deliveryDate: String,
    val customerName: String? = null,
    val notes: String? = null
)

@Serializable
data class UpdateOrderRequest(
    val quantity: Int? = null,
    val deliveryDate: String? = null,
    val customerName: String? = null,
    val notes: String? = null
)
```

#### Product DTOs

```kotlin
package com.bakersmate.shared.dto.products

import kotlinx.serialization.Serializable

@Serializable
data class Product(
    val productId: String,
    val name: String,
    val category: String,
    val imageUrl: String? = null,
    val preparationTimeMinutes: Int,
    val isActive: Boolean
)

@Serializable
data class ProductDetail(
    val productId: String,
    val userId: String,
    val name: String,
    val category: String,
    val description: String? = null,
    val imageUrl: String? = null,
    val preparationTimeMinutes: Int,
    val isActive: Boolean,
    val ingredients: List<ProductIngredient>,
    val createdAt: String,
    val updatedAt: String
)

@Serializable
data class Ingredient(
    val ingredientId: String,
    val name: String,
    val category: String,
    val defaultUnit: String
)

@Serializable
data class ProductIngredient(
    val ingredientId: String,
    val ingredientName: String,
    val quantity: Double,
    val unit: String,
    val notes: String? = null
)

@Serializable
data class CreateProductRequest(
    val name: String,
    val category: String,
    val description: String? = null,
    val imageUrl: String? = null,
    val preparationTimeMinutes: Int,
    val isActive: Boolean = true,
    val ingredients: List<CreateProductIngredient>
)

@Serializable
data class CreateProductIngredient(
    val ingredientId: String,
    val quantity: Double,
    val unit: String,
    val notes: String? = null
)
```

#### Capacity DTOs

```kotlin
package com.bakersmate.shared.dto.capacity

import kotlinx.serialization.Serializable

@Serializable
data class UserCapacityRequest(
    val defaultCapacityPerDay: Int,
    val productCapacities: Map<String, Int>? = null
)

@Serializable
data class UserCapacityResponse(
    val userId: String,
    val defaultCapacityPerDay: Int,
    val productCapacities: Map<String, Int>
)
```

---

### 2. SecureStorage Interface

(Same as auth-only design - see previous architecture document)

---

### 3. HTTP Client & API Client

```kotlin
// commonMain/network/ApiClient.kt
package com.bakersmate.shared.network

import io.ktor.client.*
import io.ktor.client.call.*
import io.ktor.client.request.*
import io.ktor.http.*
import com.bakersmate.shared.dto.common.ApiResponse

class ApiClient(
    private val baseUrl: String,
    private val httpClient: HttpClient = HttpClientFactory.create(),
    private val tokenProvider: () -> String? = { null }
) {
    suspend inline fun <reified T> get(
        endpoint: String,
        queryParams: Map<String, String> = emptyMap()
    ): ApiResponse<T> {
        return request {
            method = HttpMethod.Get
            url("$baseUrl$endpoint") {
                queryParams.forEach { (key, value) ->
                    parameters.append(key, value)
                }
            }
        }
    }

    suspend inline fun <reified T> post(
        endpoint: String,
        body: Any,
        token: String? = null
    ): ApiResponse<T> {
        return request {
            method = HttpMethod.Post
            url("$baseUrl$endpoint")
            contentType(ContentType.Application.Json)
            setBody(body)
            token?.let { header("Authorization", "Bearer $it") }
        }
    }

    suspend inline fun <reified T> put(
        endpoint: String,
        body: Any
    ): ApiResponse<T> {
        return request {
            method = HttpMethod.Put
            url("$baseUrl$endpoint")
            contentType(ContentType.Application.Json)
            setBody(body)
        }
    }

    suspend inline fun <reified T> patch(
        endpoint: String,
        body: Any = emptyMap<String, String>()
    ): ApiResponse<T> {
        return request {
            method = HttpMethod.Patch
            url("$baseUrl$endpoint")
            contentType(ContentType.Application.Json)
            setBody(body)
        }
    }

    suspend inline fun <reified T> delete(
        endpoint: String
    ): ApiResponse<T> {
        return request {
            method = HttpMethod.Delete
            url("$baseUrl$endpoint")
        }
    }

    suspend inline fun <reified T> request(
        block: HttpRequestBuilder.() -> Unit
    ): ApiResponse<T> {
        return try {
            val response = httpClient.request {
                block()
                // Auto-inject token for authenticated requests
                tokenProvider()?.let {
                    header("Authorization", "Bearer $it")
                }
            }
            response.body()
        } catch (e: Exception) {
            ApiResponse(
                success = false,
                data = null,
                message = e.message,
                errors = listOf(e.toString())
            )
        }
    }

    fun close() {
        httpClient.close()
    }
}
```

---

### 4. Service Layer

#### AuthService

```kotlin
package com.bakersmate.shared.services

import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.auth.*
import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.storage.SecureStorage
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json

class AuthService(
    private val baseUrl: String,
    private val storage: SecureStorage,
    private val apiClient: ApiClient = ApiClient(baseUrl)
) {
    private val _currentUser = MutableStateFlow<User?>(loadStoredUser())
    val currentUser: StateFlow<User?> = _currentUser.asStateFlow()

    val isAuthenticated: Boolean
        get() = storage.getToken() != null

    suspend fun register(request: RegisterRequest): ApiResponse<RegisterResponse> {
        val response = apiClient.post<RegisterResponse>("/api/auth/register", request)
        if (response.success && response.data != null) {
            saveAuthData(response.data.token, User(
                userId = response.data.userId,
                email = response.data.email,
                token = response.data.token
            ))
        }
        return response
    }

    suspend fun login(request: LoginRequest): ApiResponse<LoginResponse> {
        val response = apiClient.post<LoginResponse>("/api/auth/login", request)
        if (response.success && response.data != null) {
            saveAuthData(response.data.token, User(
                userId = response.data.userId,
                email = response.data.email,
                token = response.data.token
            ))
        }
        return response
    }

    suspend fun logout(): ApiResponse<LogoutResponse> {
        val response = apiClient.post<LogoutResponse>("/api/auth/logout", emptyMap<String, String>())
        clearAuthData()
        return response
    }

    suspend fun forgotPassword(request: ForgotPasswordRequest): ApiResponse<ForgotPasswordResponse> {
        return apiClient.post("/api/auth/forgot-password", request)
    }

    suspend fun resetPassword(request: ResetPasswordRequest): ApiResponse<ResetPasswordResponse> {
        val response = apiClient.post<ResetPasswordResponse>("/api/auth/reset-password", request)
        if (response.success && response.data != null) {
            saveAuthData(response.data.token, User(
                userId = response.data.userId,
                email = response.data.email,
                token = response.data.token
            ))
        }
        return response
    }

    fun getToken(): String? = storage.getToken()
    fun getCurrentUser(): User? = _currentUser.value

    private fun saveAuthData(token: String, user: User) {
        storage.saveToken(token)
        storage.saveUser(Json.encodeToString(user))
        _currentUser.value = user
    }

    private fun clearAuthData() {
        storage.clear()
        _currentUser.value = null
    }

    private fun loadStoredUser(): User? {
        val userJson = storage.getUser() ?: return null
        return try {
            Json.decodeFromString<User>(userJson)
        } catch (e: Exception) {
            null
        }
    }
}
```

#### OrderService

```kotlin
package com.bakersmate.shared.services

import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.orders.*
import com.bakersmate.shared.network.ApiClient

class OrderService(
    private val apiClient: ApiClient,
    private val tokenProvider: () -> String?
) {
    suspend fun getAllOrders(searchQuery: String? = null): ApiResponse<List<Order>> {
        val params = searchQuery?.let { mapOf("search" to it) } ?: emptyMap()
        return apiClient.get("/api/orders", params)
    }

    suspend fun getOrderById(orderId: String): ApiResponse<Order> {
        return apiClient.get("/api/orders/$orderId")
    }

    suspend fun createOrder(request: CreateOrderRequest): ApiResponse<Order> {
        return apiClient.post("/api/orders", request)
    }

    suspend fun updateOrder(orderId: String, request: UpdateOrderRequest): ApiResponse<Order> {
        return apiClient.put("/api/orders/$orderId", request)
    }

    suspend fun startOrder(orderId: String): ApiResponse<Order> {
        return apiClient.patch("/api/orders/$orderId/inprogress")
    }

    suspend fun markOrderAsComplete(orderId: String): ApiResponse<Order> {
        return apiClient.patch("/api/orders/$orderId/complete")
    }

    suspend fun cancelOrder(orderId: String): ApiResponse<Order> {
        return apiClient.patch("/api/orders/$orderId/cancel")
    }

    suspend fun revertToPending(orderId: String): ApiResponse<Order> {
        return apiClient.patch("/api/orders/$orderId/pending")
    }
}
```

#### ProductService

```kotlin
package com.bakersmate.shared.services

import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.products.*
import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.data.SystemIngredients

class ProductService(
    private val apiClient: ApiClient,
    private val tokenProvider: () -> String?
) {
    suspend fun getAllProducts(
        search: String? = null,
        category: String? = null,
        isActive: Boolean? = null
    ): ApiResponse<List<Product>> {
        val params = mutableMapOf<String, String>()
        search?.let { params["search"] = it }
        category?.let { params["category"] = it }
        isActive?.let { params["isActive"] = it.toString() }

        return apiClient.get("/api/products", params)
    }

    suspend fun getProductById(productId: String): ApiResponse<ProductDetail> {
        return apiClient.get("/api/products/$productId")
    }

    suspend fun createProduct(request: CreateProductRequest): ApiResponse<ProductDetail> {
        return apiClient.post("/api/products", request)
    }

    suspend fun updateProduct(productId: String, request: CreateProductRequest): ApiResponse<ProductDetail> {
        return apiClient.put("/api/products/$productId", request)
    }

    suspend fun duplicateProduct(productId: String): ApiResponse<ProductDetail> {
        return apiClient.post("/api/products/$productId/duplicate", emptyMap<String, String>())
    }

    suspend fun deleteProduct(productId: String): ApiResponse<Unit> {
        return apiClient.delete("/api/products/$productId")
    }

    suspend fun updateProductStatus(productId: String, isActive: Boolean): ApiResponse<Product> {
        return apiClient.patch("/api/products/$productId/status", mapOf("isActive" to isActive))
    }

    fun getAllIngredients(): List<Ingredient> {
        return SystemIngredients.getAll()
    }
}
```

#### CapacityService

```kotlin
package com.bakersmate.shared.services

import com.bakersmate.shared.dto.common.ApiResponse
import com.bakersmate.shared.dto.capacity.*
import com.bakersmate.shared.network.ApiClient

class CapacityService(
    private val apiClient: ApiClient,
    private val tokenProvider: () -> String?
) {
    suspend fun getUserCapacity(): ApiResponse<UserCapacityResponse> {
        return apiClient.get("/api/user/capacity")
    }

    suspend fun saveUserCapacity(request: UserCapacityRequest): ApiResponse<UserCapacityResponse> {
        return apiClient.put("/api/user/capacity", request)
    }
}
```

---

### 5. System Ingredients (Client-Side Data)

```kotlin
package com.bakersmate.shared.data

import com.bakersmate.shared.dto.products.Ingredient

object SystemIngredients {
    private val ingredients = listOf(
        Ingredient("guid-1", "All-Purpose Flour", "Flour", "cups"),
        Ingredient("guid-2", "Bread Flour", "Flour", "cups"),
        Ingredient("guid-3", "Whole Wheat Flour", "Flour", "cups"),
        Ingredient("guid-4", "Granulated Sugar", "Sugar", "cups"),
        Ingredient("guid-5", "Brown Sugar", "Sugar", "cups"),
        // ... 150+ ingredients from Angular SYSTEM_INGREDIENTS
    )

    fun getAll(): List<Ingredient> = ingredients

    fun getByCategory(category: String): List<Ingredient> =
        ingredients.filter { it.category == category }

    fun searchByName(query: String): List<Ingredient> =
        ingredients.filter { it.name.contains(query, ignoreCase = true) }
}
```

---

## Data Flow

### Authenticated Request Flow

```
User Action (e.g., Create Order)
    │
    ▼
Platform UI Layer
    │
    ▼
OrderService.createOrder(request)
    │
    ▼
ApiClient.post("/api/orders", request)
    │
    ├─▶ tokenProvider() retrieves token from AuthService
    │
    ├─▶ Adds "Authorization: Bearer {token}" header
    │
    ├─▶ Ktor Client makes HTTP POST
    │       │
    │       ▼
    │   Azure Functions API
    │       │
    │       ├─▶ Validates JWT token
    │       ├─▶ Processes request
    │       │
    │       ▼
    │   Returns ApiResponse<Order>
    │
    ▼
Deserialize JSON to ApiResponse<Order>
    │
    ▼
Return to OrderService
    │
    ▼
Return to Platform UI
    │
    ▼
UI updates with new order
```

### Multi-Service Interaction Flow (Example: Creating Order)

```
User selects Product and creates Order
    │
    ├─▶ ProductService.getProductById(productId)
    │       │
    │       ▼
    │   Get product details (prep time, etc.)
    │
    ├─▶ CapacityService.getUserCapacity()
    │       │
    │       ▼
    │   Check if user has capacity
    │
    ├─▶ OrderService.createOrder(request)
    │       │
    │       ▼
    │   Create order in system
    │
    ▼
Update UI with new order and capacity
```

---

## Platform Integration

### Unified Service Factory Pattern

To simplify platform integration, create a factory that provides all services:

```kotlin
package com.bakersmate.shared

import com.bakersmate.shared.services.*
import com.bakersmate.shared.storage.SecureStorage
import com.bakersmate.shared.network.ApiClient

class BakersMateSDK(
    private val baseUrl: String,
    private val storage: SecureStorage,
    private val enableLogging: Boolean = false
) {
    private val apiClient: ApiClient by lazy {
        ApiClient(
            baseUrl = baseUrl,
            tokenProvider = { authService.getToken() }
        )
    }

    val authService: AuthService by lazy {
        AuthService(baseUrl, storage, apiClient)
    }

    val orderService: OrderService by lazy {
        OrderService(apiClient) { authService.getToken() }
    }

    val productService: ProductService by lazy {
        ProductService(apiClient) { authService.getToken() }
    }

    val capacityService: CapacityService by lazy {
        CapacityService(apiClient) { authService.getToken() }
    }

    fun close() {
        apiClient.close()
    }
}
```

### Android Integration

```kotlin
// Android ViewModel
class MainViewModel(application: Application) : AndroidViewModel(application) {
    private val storage = SecureStorage(application)
    private val sdk = BakersMateSDK(
        baseUrl = "https://your-api.azurewebsites.net",
        storage = storage,
        enableLogging = BuildConfig.DEBUG
    )

    // Expose services
    val authService = sdk.authService
    val orderService = sdk.orderService
    val productService = sdk.productService
    val capacityService = sdk.capacityService

    // Example: Get all orders
    fun loadOrders(searchQuery: String? = null) {
        viewModelScope.launch {
            val response = orderService.getAllOrders(searchQuery)
            if (response.success && response.data != null) {
                // Update UI state
            }
        }
    }
}
```

### iOS Integration

```swift
// iOS SwiftUI
import BakersMateShared

class AppViewModel: ObservableObject {
    private let sdk: BakersMateSDK

    @Published var orders: [Order] = []
    @Published var products: [Product] = []

    init() {
        let storage = SecureStorage()
        self.sdk = BakersMateSDK(
            baseUrl: "https://your-api.azurewebsites.net",
            storage: storage,
            enableLogging: true
        )
    }

    func loadOrders(searchQuery: String? = nil) async {
        let response = await sdk.orderService.getAllOrders(searchQuery: searchQuery)
        if response.success, let data = response.data {
            await MainActor.run {
                self.orders = data
            }
        }
    }

    func loadProducts() async {
        let response = await sdk.productService.getAllProducts(
            search: nil,
            category: nil,
            isActive: true
        )
        if response.success, let data = response.data {
            await MainActor.run {
                self.products = data
            }
        }
    }
}
```

### Angular Integration

```typescript
// src/app/services/bakersmate.service.ts
import { Injectable } from '@angular/core';
import { BakersMateSDK, SecureStorage } from '@bakersmate/shared';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class BakersMateService {
  private sdk: BakersMateSDK;

  constructor() {
    const storage = new SecureStorage();
    this.sdk = new BakersMateSDK(
      environment.apiUrl,
      storage,
      !environment.production
    );
  }

  // Expose services
  get auth() { return this.sdk.authService; }
  get orders() { return this.sdk.orderService; }
  get products() { return this.sdk.productService; }
  get capacity() { return this.sdk.capacityService; }
}

// Usage in component
export class OrdersComponent {
  constructor(private bakersmate: BakersMateService) {}

  async loadOrders(searchQuery?: string) {
    const response = await this.bakersmate.orders.getAllOrders(searchQuery);
    if (response.success && response.data) {
      this.orders = response.data;
    }
  }
}
```

---

## Technical Specifications

### Complete API Endpoint Reference

#### Authentication Endpoints
| Endpoint | Method | Auth Required | Description |
|----------|--------|---------------|-------------|
| `/api/auth/register` | POST | No | Register new user |
| `/api/auth/login` | POST | No | Login user |
| `/api/auth/logout` | POST | Yes | Logout user |
| `/api/auth/forgot-password` | POST | No | Request password reset |
| `/api/auth/reset-password` | POST | No | Complete password reset |

#### Order Endpoints
| Endpoint | Method | Auth Required | Description |
|----------|--------|---------------|-------------|
| `/api/orders` | GET | Yes | Get all orders (optional search param) |
| `/api/orders/{id}` | GET | Yes | Get order by ID |
| `/api/orders` | POST | Yes | Create new order |
| `/api/orders/{id}` | PUT | Yes | Update order |
| `/api/orders/{id}/inprogress` | PATCH | Yes | Start order |
| `/api/orders/{id}/complete` | PATCH | Yes | Complete order |
| `/api/orders/{id}/cancel` | PATCH | Yes | Cancel order |
| `/api/orders/{id}/pending` | PATCH | Yes | Revert to pending |

#### Product Endpoints
| Endpoint | Method | Auth Required | Description |
|----------|--------|---------------|-------------|
| `/api/products` | GET | Yes | Get all products (with filters) |
| `/api/products/{id}` | GET | Yes | Get product details |
| `/api/products` | POST | Yes | Create product |
| `/api/products/{id}` | PUT | Yes | Update product |
| `/api/products/{id}/duplicate` | POST | Yes | Duplicate product |
| `/api/products/{id}` | DELETE | Yes | Delete product |
| `/api/products/{id}/status` | PATCH | Yes | Update product status |

#### Capacity Endpoints
| Endpoint | Method | Auth Required | Description |
|----------|--------|---------------|-------------|
| `/api/user/capacity` | GET | Yes | Get user capacity |
| `/api/user/capacity` | PUT | Yes | Update user capacity |

### Dependencies

```kotlin
// build.gradle.kts
kotlin {
    sourceSets {
        val commonMain by getting {
            dependencies {
                implementation("org.jetbrains.kotlinx:kotlinx-serialization-json:1.6.2")
                implementation("org.jetbrains.kotlinx:kotlinx-coroutines-core:1.7.3")
                implementation("io.ktor:ktor-client-core:2.3.7")
                implementation("io.ktor:ktor-client-content-negotiation:2.3.7")
                implementation("io.ktor:ktor-serialization-kotlinx-json:2.3.7")
                implementation("io.ktor:ktor-client-logging:2.3.7")
            }
        }
    }
}
```

### Build Commands

```bash
# Build all platforms
./gradlew build

# Build Android library
./gradlew assembleRelease

# Build iOS framework
./gradlew linkReleaseFrameworkIosArm64

# Build JS module for web
./gradlew jsBrowserProductionWebpack

# Run all tests
./gradlew allTests

# Publish to local Maven (for testing)
./gradlew publishToMavenLocal
```

---

## Security Considerations

(Same as auth-only architecture document)

---

## Appendix

### A. Migration Strategy from Angular to Shared Library

1. **Phase 1: Auth Migration**
   - Build Kotlin auth service
   - Test in isolation
   - Replace Angular auth.service.ts
   - Validate all auth flows

2. **Phase 2: Orders Migration**
   - Build Kotlin order service
   - Replace Angular order.service.ts
   - Validate CRUD and status operations

3. **Phase 3: Products Migration**
   - Build Kotlin product service
   - Migrate ingredient data
   - Replace Angular product.service.ts
   - Validate all product operations

4. **Phase 4: Capacity Migration**
   - Build Kotlin capacity service
   - Replace Angular capacity.service.ts

5. **Phase 5: Native Apps**
   - Build Android app using shared library
   - Build iOS app using shared library

### B. Code Duplication Reduction

| Component | Before (lines) | After (lines) | Reduction |
|-----------|----------------|---------------|-----------|
| Auth logic | 350 (TS) | 250 (Kotlin shared) | 28% |
| Order logic | 250 (TS) | 200 (Kotlin shared) | 20% |
| Product logic | 280 (TS) | 220 (Kotlin shared) | 21% |
| Capacity logic | 120 (TS) | 80 (Kotlin shared) | 33% |
| **Total** | **1000** | **750 shared + 250 per platform** | **>80% when 4+ platforms** |

### C. Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2024-12-31 | Initial architecture document (all API domains) |

---

## Future Enhancements

1. **Offline Support**: Queue operations when offline, sync when online
2. **Real-time Updates**: WebSocket support for live order/product updates
3. **Caching Layer**: Cache frequently accessed data (products, ingredients)
4. **Pagination**: Support for large data sets
5. **Advanced Filtering**: More sophisticated query capabilities
6. **Analytics**: Track API usage and performance metrics
7. **GraphQL**: Consider GraphQL for more flexible queries
8. **Background Sync**: Periodic data synchronization in background

