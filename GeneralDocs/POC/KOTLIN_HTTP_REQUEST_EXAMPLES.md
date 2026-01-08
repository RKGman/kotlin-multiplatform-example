# HTTP Request Implementation Examples
## Kotlin Multiplatform - Platform-Specific Code

This document shows complete, real-world examples of how HTTP requests are implemented across Android, iOS, and Web platforms using Kotlin Multiplatform.

---

## Overview

For HTTP requests, Kotlin Multiplatform uses **Ktor** - a Kotlin HTTP client that works across all platforms. The beauty is that **most of the HTTP code is shared** in `commonMain`, with only the HTTP engine being platform-specific.

---

## Shared Code (commonMain) - 95% of HTTP Logic

### HTTP Client Factory

```kotlin
// commonMain/network/HttpClientFactory.kt
package com.bakersmate.shared.network

import io.ktor.client.*
import io.ktor.client.plugins.contentnegotiation.*
import io.ktor.client.plugins.logging.*
import io.ktor.serialization.kotlinx.json.*
import kotlinx.serialization.json.Json

object HttpClientFactory {
    fun create(debug: Boolean = false): HttpClient {
        return HttpClient(getEngine()) {  // ← Platform-specific engine
            // JSON serialization (shared across all platforms)
            install(ContentNegotiation) {
                json(Json {
                    prettyPrint = true
                    isLenient = true
                    ignoreUnknownKeys = true
                })
            }
            
            // Logging (shared across all platforms)
            if (debug) {
                install(Logging) {
                    logger = Logger.DEFAULT
                    level = LogLevel.ALL
                }
            }
            
            // Timeouts (shared across all platforms)
            engine {
                requestTimeout = 30_000
                connectTimeout = 30_000
            }
        }
    }
    
    // Platform-specific engine selection
    private expect fun getEngine(): HttpClientEngineFactory<*>
}
```

### API Client (Shared Business Logic)

```kotlin
// commonMain/network/ApiClient.kt
package com.bakersmate.shared.network

import io.ktor.client.*
import io.ktor.client.request.*
import io.ktor.client.statement.*
import io.ktor.http.*
import kotlinx.serialization.decodeFromString
import kotlinx.serialization.encodeToString
import kotlinx.serialization.json.Json

class ApiClient(
    private val baseUrl: String,
    private val httpClient: HttpClient,
    private val authStorage: SecureStorage
) {
    // GET request example
    suspend inline fun <reified T> get(
        endpoint: String,
        requiresAuth: Boolean = true
    ): ApiResponse<T> {
        return try {
            val response: HttpResponse = httpClient.get("$baseUrl$endpoint") {
                if (requiresAuth) {
                    val token = authStorage.get(AUTH_TOKEN_KEY)
                    header("Authorization", "Bearer $token")
                }
                contentType(ContentType.Application.Json)
            }
            
            if (response.status.isSuccess()) {
                val body = response.bodyAsText()
                val data = Json.decodeFromString<T>(body)
                ApiResponse(success = true, data = data)
            } else {
                ApiResponse(success = false, error = "HTTP ${response.status.value}")
            }
        } catch (e: Exception) {
            ApiResponse(success = false, error = e.message ?: "Unknown error")
        }
    }
    
    // POST request example
    suspend inline fun <reified TRequest, reified TResponse> post(
        endpoint: String,
        body: TRequest,
        requiresAuth: Boolean = true
    ): ApiResponse<TResponse> {
        return try {
            val response: HttpResponse = httpClient.post("$baseUrl$endpoint") {
                if (requiresAuth) {
                    val token = authStorage.get(AUTH_TOKEN_KEY)
                    header("Authorization", "Bearer $token")
                }
                contentType(ContentType.Application.Json)
                setBody(Json.encodeToString(body))
            }
            
            if (response.status.isSuccess()) {
                val responseBody = response.bodyAsText()
                val data = Json.decodeFromString<TResponse>(responseBody)
                ApiResponse(success = true, data = data)
            } else {
                ApiResponse(success = false, error = "HTTP ${response.status.value}")
            }
        } catch (e: Exception) {
            ApiResponse(success = false, error = e.message ?: "Unknown error")
        }
    }
    
    // PUT, DELETE, PATCH methods follow same pattern...
    
    companion object {
        private const val AUTH_TOKEN_KEY = "auth_token"
    }
}
```

### Service Using HTTP Client (Shared)

```kotlin
// commonMain/services/OrderService.kt
package com.bakersmate.shared.services

import com.bakersmate.shared.dto.orders.*
import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.network.ApiResponse

class OrderService internal constructor(
    private val apiClient: ApiClient
) {
    // Get all orders
    suspend fun getAllOrders(searchQuery: String? = null): ApiResponse<List<Order>> {
        val endpoint = if (searchQuery != null) {
            "/api/orders?search=$searchQuery"
        } else {
            "/api/orders"
        }
        return apiClient.get(endpoint, requiresAuth = true)
    }
    
    // Get order by ID
    suspend fun getOrderById(id: String): ApiResponse<Order> {
        return apiClient.get("/api/orders/$id", requiresAuth = true)
    }
    
    // Create order
    suspend fun createOrder(request: CreateOrderRequest): ApiResponse<Order> {
        return apiClient.post("/api/orders", request, requiresAuth = true)
    }
    
    // Update order
    suspend fun updateOrder(id: String, request: UpdateOrderRequest): ApiResponse<Order> {
        return apiClient.put("/api/orders/$id", request, requiresAuth = true)
    }
    
    // Complete order
    suspend fun completeOrder(id: String): ApiResponse<Order> {
        return apiClient.patch<Unit, Order>("/api/orders/$id/complete", Unit, requiresAuth = true)
    }
}
```

---

## Platform-Specific Code - HTTP Engine Selection

The **only** platform-specific part is selecting the appropriate HTTP engine. This is ~5 lines per platform.

### Android Implementation

```kotlin
// androidMain/network/HttpClientFactory.kt
package com.bakersmate.shared.network

import io.ktor.client.engine.*
import io.ktor.client.engine.android.*

actual fun HttpClientFactory.getEngine(): HttpClientEngineFactory<*> {
    return Android  // ← Android-specific Ktor engine
}
```

**What happens:**
- Ktor's `Android` engine uses **OkHttp** under the hood
- OkHttp is the standard HTTP client for Android
- Compiled to JVM bytecode
- Uses Android's native networking stack

**Dependencies (build.gradle.kts):**
```kotlin
// androidMain
dependencies {
    implementation("io.ktor:ktor-client-android:2.3.7")
}
```

### iOS Implementation

```kotlin
// iosMain/network/HttpClientFactory.kt
package com.bakersmate.shared.network

import io.ktor.client.engine.*
import io.ktor.client.engine.darwin.*

actual fun HttpClientFactory.getEngine(): HttpClientEngineFactory<*> {
    return Darwin  // ← iOS-specific Ktor engine
}
```

**What happens:**
- Ktor's `Darwin` engine uses **NSURLSession** under the hood
- NSURLSession is Apple's native networking API
- Compiled to native ARM64 code
- Calls iOS Foundation framework directly

**Dependencies (build.gradle.kts):**
```kotlin
// iosMain
dependencies {
    implementation("io.ktor:ktor-client-darwin:2.3.7")
}
```

### Web/JavaScript Implementation

```kotlin
// jsMain/network/HttpClientFactory.kt
package com.bakersmate.shared.network

import io.ktor.client.engine.*
import io.ktor.client.engine.js.*

actual fun HttpClientFactory.getEngine(): HttpClientEngineFactory<*> {
    return Js  // ← Browser-specific Ktor engine
}
```

**What happens:**
- Ktor's `Js` engine uses **Fetch API** under the hood
- Fetch API is the modern browser HTTP standard
- Transpiled to JavaScript
- Runs in browser using native `fetch()` calls

**Dependencies (build.gradle.kts):**
```kotlin
// jsMain
dependencies {
    implementation("io.ktor:ktor-client-js:2.3.7")
}
```

---

## What Actually Runs on Each Platform

Let's trace a single HTTP request across all platforms:

### Example: Login Request

**Shared code (used on all platforms):**
```kotlin
// User calls this
suspend fun login(email: String, password: String): ApiResponse<LoginResponse> {
    val request = LoginRequest(email, password)
    return apiClient.post("/api/auth/login", request, requiresAuth = false)
}
```

### Android Runtime

```
Kotlin Code (in .kt file)
    ↓
Compiled to JVM bytecode
    ↓
HttpClient(Android engine)
    ↓
Ktor's Android engine
    ↓
OkHttp library
    ↓
Android networking stack (java.net)
    ↓
HTTP request over network
```

**Actual Android code that runs:**
```kotlin
// This is what the compiled bytecode effectively does:
val okHttpClient = OkHttpClient.Builder()
    .connectTimeout(30, TimeUnit.SECONDS)
    .build()

val request = Request.Builder()
    .url("https://api.bakersmate.com/api/auth/login")
    .post(jsonBody)
    .addHeader("Content-Type", "application/json")
    .build()

val response = okHttpClient.newCall(request).execute()
```

### iOS Runtime

```
Kotlin Code (in .kt file)
    ↓
Compiled to LLVM IR
    ↓
Compiled to native ARM64
    ↓
HttpClient(Darwin engine)
    ↓
Ktor's Darwin engine
    ↓
NSURLSession (iOS Foundation)
    ↓
HTTP request over network
```

**Actual iOS code that runs (conceptually):**
```swift
// This is what the native code effectively does:
let session = URLSession.shared
let url = URL(string: "https://api.bakersmate.com/api/auth/login")!

var request = URLRequest(url: url)
request.httpMethod = "POST"
request.setValue("application/json", forHTTPHeaderField: "Content-Type")
request.httpBody = jsonData

let task = session.dataTask(with: request) { data, response, error in
    // Handle response
}
task.resume()
```

### Web Runtime

```
Kotlin Code (in .kt file)
    ↓
Transpiled to JavaScript
    ↓
HttpClient(Js engine)
    ↓
Ktor's Js engine
    ↓
Browser Fetch API
    ↓
HTTP request over network
```

**Actual JavaScript that runs:**
```javascript
// This is what the transpiled JavaScript looks like:
fetch("https://api.bakersmate.com/api/auth/login", {
    method: "POST",
    headers: {
        "Content-Type": "application/json"
    },
    body: JSON.stringify(requestData)
})
.then(response => response.json())
.then(data => {
    // Handle response
});
```

---

## Complete Working Example: Auth Service

Here's a complete, working example showing the entire flow:

### 1. Common Code (Shared)

```kotlin
// commonMain/dto/auth/LoginRequest.kt
package com.bakersmate.shared.dto.auth

import kotlinx.serialization.Serializable

@Serializable
data class LoginRequest(
    val email: String,
    val password: String,
    val rememberMe: Boolean = false
)

@Serializable
data class LoginResponse(
    val token: String,
    val user: User
)

@Serializable
data class User(
    val id: String,
    val email: String,
    val name: String
)
```

```kotlin
// commonMain/services/AuthService.kt
package com.bakersmate.shared.services

import com.bakersmate.shared.dto.auth.*
import com.bakersmate.shared.network.ApiClient
import com.bakersmate.shared.network.ApiResponse
import com.bakersmate.shared.storage.SecureStorage

class AuthService internal constructor(
    private val apiClient: ApiClient,
    private val storage: SecureStorage
) {
    suspend fun login(
        email: String, 
        password: String, 
        rememberMe: Boolean = false
    ): ApiResponse<LoginResponse> {
        val request = LoginRequest(email, password, rememberMe)
        
        // Make HTTP request (works on all platforms!)
        val response = apiClient.post<LoginRequest, LoginResponse>(
            endpoint = "/api/auth/login",
            body = request,
            requiresAuth = false
        )
        
        // Save token if successful
        if (response.success && response.data != null) {
            storage.save("auth_token", response.data.token)
            storage.save("user_id", response.data.user.id)
        }
        
        return response
    }
    
    suspend fun logout(): ApiResponse<Unit> {
        val response = apiClient.post<Unit, Unit>(
            endpoint = "/api/auth/logout",
            body = Unit,
            requiresAuth = true
        )
        
        // Clear stored token
        storage.remove("auth_token")
        storage.remove("user_id")
        
        return response
    }
}
```

### 2. Platform Code (Android)

```kotlin
// androidMain/network/HttpClientFactory.kt
package com.bakersmate.shared.network

import io.ktor.client.engine.*
import io.ktor.client.engine.android.*

actual fun HttpClientFactory.getEngine(): HttpClientEngineFactory<*> {
    return Android  // Uses OkHttp internally
}
```

**Android app usage:**
```kotlin
// In Android Activity/Fragment
class LoginActivity : AppCompatActivity() {
    private val sdk = BakersMateSDK(
        apiUrl = "https://api.bakersmate.com",
        platformContext = applicationContext,
        authStorage = SecureStorage(this),
        debug = true
    )
    
    fun onLoginClick() {
        lifecycleScope.launch {
            val response = sdk.auth.login(
                email = "user@example.com",
                password = "password123",
                rememberMe = true
            )
            
            when {
                response.success -> {
                    // Login successful
                    Toast.makeText(this@LoginActivity, 
                        "Welcome ${response.data?.user?.name}", 
                        Toast.LENGTH_SHORT).show()
                }
                else -> {
                    // Login failed
                    Toast.makeText(this@LoginActivity, 
                        response.error ?: "Login failed", 
                        Toast.LENGTH_SHORT).show()
                }
            }
        }
    }
}
```

### 3. Platform Code (iOS)

```kotlin
// iosMain/network/HttpClientFactory.kt
package com.bakersmate.shared.network

import io.ktor.client.engine.*
import io.ktor.client.engine.darwin.*

actual fun HttpClientFactory.getEngine(): HttpClientEngineFactory<*> {
    return Darwin  // Uses NSURLSession internally
}
```

**iOS app usage:**
```swift
// In SwiftUI View
struct LoginView: View {
    let sdk = BakersMateSDK(
        apiUrl: "https://api.bakersmate.com",
        platformContext: PlatformContext(),
        authStorage: SecureStorage(),
        debug: true
    )
    
    @State private var email = ""
    @State private var password = ""
    
    var body: some View {
        VStack {
            TextField("Email", text: $email)
            SecureField("Password", text: $password)
            
            Button("Login") {
                Task {
                    let response = await sdk.auth.login(
                        email: email,
                        password: password,
                        rememberMe: true
                    )
                    
                    if response.success, let user = response.data?.user {
                        print("Welcome \(user.name)")
                    } else {
                        print("Login failed: \(response.error ?? "Unknown")")
                    }
                }
            }
        }
    }
}
```

### 4. Platform Code (Web)

```kotlin
// jsMain/network/HttpClientFactory.kt
package com.bakersmate.shared.network

import io.ktor.client.engine.*
import io.ktor.client.engine.js.*

actual fun HttpClientFactory.getEngine(): HttpClientEngineFactory<*> {
    return Js  // Uses Fetch API internally
}
```

**Web app usage (TypeScript/Angular):**
```typescript
// In Angular Component
import { Component } from '@angular/core';
import { BakersMateSDK, SecureStorage, PlatformContext } from '@bakersmate/shared';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html'
})
export class LoginComponent {
  private sdk = new BakersMateSDK(
    'https://api.bakersmate.com',
    new PlatformContext(),
    new SecureStorage(),
    true
  );
  
  email = '';
  password = '';
  
  async onLogin() {
    const response = await this.sdk.auth.login(
      this.email,
      this.password,
      true
    );
    
    if (response.success && response.data) {
      console.log(`Welcome ${response.data.user.name}`);
    } else {
      console.error(`Login failed: ${response.error}`);
    }
  }
}
```

---

## Build Configuration

### Complete build.gradle.kts

```kotlin
plugins {
    kotlin("multiplatform") version "1.9.21"
    kotlin("plugin.serialization") version "1.9.21"
    id("com.android.library")
}

kotlin {
    // Android target
    android {
        compilations.all {
            kotlinOptions {
                jvmTarget = "1.8"
            }
        }
    }
    
    // iOS targets
    iosX64()
    iosArm64()
    iosSimulatorArm64()
    
    // JS/Web target
    js(IR) {
        browser()
        binaries.executable()
    }
    
    sourceSets {
        // Common code (shared across all platforms)
        val commonMain by getting {
            dependencies {
                // Ktor core (works on all platforms)
                implementation("io.ktor:ktor-client-core:2.3.7")
                implementation("io.ktor:ktor-client-content-negotiation:2.3.7")
                implementation("io.ktor:ktor-serialization-kotlinx-json:2.3.7")
                implementation("io.ktor:ktor-client-logging:2.3.7")
                
                // Coroutines (works on all platforms)
                implementation("org.jetbrains.kotlinx:kotlinx-coroutines-core:1.7.3")
                
                // Serialization (works on all platforms)
                implementation("org.jetbrains.kotlinx:kotlinx-serialization-json:1.6.2")
            }
        }
        
        // Android-specific
        val androidMain by getting {
            dependencies {
                implementation("io.ktor:ktor-client-android:2.3.7")  // ← Android engine
            }
        }
        
        // iOS-specific
        val iosMain by creating {
            dependsOn(commonMain)
            dependencies {
                implementation("io.ktor:ktor-client-darwin:2.3.7")  // ← iOS engine
            }
        }
        
        // Web-specific
        val jsMain by getting {
            dependencies {
                implementation("io.ktor:ktor-client-js:2.3.7")  // ← Browser engine
            }
        }
    }
}
```

---

## Key Takeaways

### What's Shared (95%+)
✅ All business logic (AuthService, OrderService, etc.)  
✅ All data models (User, Order, Product, etc.)  
✅ HTTP request/response handling  
✅ JSON serialization/deserialization  
✅ Error handling  
✅ API endpoint definitions  

### What's Platform-Specific (5%)
❌ Only the HTTP engine selection (1 line per platform)  
❌ Engine-specific dependencies  

### The Magic
The same Kotlin code:
```kotlin
apiClient.post("/api/auth/login", request)
```

Becomes:
- **Android:** OkHttp POST request
- **iOS:** NSURLSession POST request  
- **Web:** fetch() POST request

All from **one shared codebase**, compiled to **native code** for each platform.

---

## Network Request Comparison

| Aspect | Android | iOS | Web |
|--------|---------|-----|-----|
| **Kotlin Code** | Same | Same | Same |
| **HTTP Engine** | `Android` (OkHttp) | `Darwin` (NSURLSession) | `Js` (Fetch API) |
| **Compilation** | JVM bytecode | Native ARM64 | JavaScript |
| **Runtime** | Android/JVM | iOS native | Browser |
| **Lines of Platform Code** | ~5 | ~5 | ~5 |
| **Lines of Shared Code** | ~500+ | ~500+ | ~500+ |

The difference is **literally 5 lines** per platform to select the HTTP engine. Everything else is shared!
