# BakersMate SDK Technical Strategy
## Developer Deep Dive

---

## Table of Contents

1. [Problem Statement](#problem-statement)
2. [Technologies Evaluated](#technologies-evaluated)
3. [Technical Analysis](#technical-analysis)
4. [Architecture Decision](#architecture-decision)
5. [Implementation Plan](#implementation-plan)
6. [Code Examples](#code-examples)
7. [Translation Guide](#translation-guide)
8. [Maintenance Strategy](#maintenance-strategy)

---

## Problem Statement

### The Requirement

Build a shared SDK for BakersMate API that supports:
- Authentication (login, logout, password reset)
- Order management (CRUD operations)
- Product management (CRUD operations)
- Capacity management (user settings)
- Offline telemetry (local queue, opportunistic flush)

### The Challenge

Multiple teams using different platforms:

| Team | Platform | Language | Build Tools |
|------|----------|----------|-------------|
| Team A | .NET MAUI | C# | MSBuild/dotnet CLI |
| Team B | Native Android | Kotlin/Java | Gradle/Android Studio |
| Team B | Native iOS | Swift/Obj-C | Xcode/CocoaPods |
| Team C | React Native | JavaScript/TypeScript | npm/Metro |
| Team D | Angular | TypeScript | npm/webpack |
| Team E | Blazor | C# | MSBuild/dotnet CLI |

**Question:** How do we serve all teams without maintaining 6 separate implementations?

---

## Technologies Evaluated

### Option 1: Kotlin Multiplatform (KMP)

**How it works:**
- Single Kotlin codebase with shared business logic
- Platform-specific implementations using `expect/actual` pattern
- Compiles to native artifacts per platform

**Compilation targets:**
```
Kotlin Code (commonMain)
    ↓
┌───────┴────────┬─────────────┬──────────────┐
│                │             │              │
▼                ▼             ▼              ▼
Android          iOS          Web           Desktop
(JVM bytecode)  (ARM64)      (JavaScript)   (JVM)
    ↓              ↓             ↓              ↓
  .aar        .framework        .js          .jar
```

**Artifacts produced:**
- **Android:** `.aar` (Android Archive) - Standard Gradle dependency
- **iOS:** `.framework` or `.xcframework` - Standard CocoaPods/SPM dependency
- **Web:** `.js` + `.d.ts` - Standard npm package

**Distribution:**
```gradle
// Android (Gradle)
dependencies {
    implementation("com.bakersmate:shared:1.0.0")
}
```

```ruby
# iOS (CocoaPods)
pod 'BakersMateShared', '~> 1.0'
```

```json
// Web (npm)
{
  "dependencies": {
    "@bakersmate/sdk": "^1.0.0"
  }
}
```

**Code sharing model:**
```kotlin
// commonMain (shared interface)
expect class SecureStorage {
    suspend fun save(key: String, value: String)
    suspend fun get(key: String): String?
}

// androidMain (Android implementation)
actual class SecureStorage(private val context: Context) {
    actual suspend fun save(key: String, value: String) {
        val prefs = context.getSharedPreferences("secure", Context.MODE_PRIVATE)
        prefs.edit().putString(key, value).apply()
    }
}

// iosMain (iOS implementation)
actual class SecureStorage {
    actual suspend fun save(key: String, value: String) {
        NSUserDefaults.standardUserDefaults.setObject(value, forKey = key)
    }
}

// jsMain (Web implementation)
actual class SecureStorage {
    actual suspend fun save(key: String, value: String) {
        window.localStorage.setItem(key, value)
    }
}
```

**Platform coverage:**
- ✅ Native Android (Kotlin/Java) - Perfect fit
- ✅ Native iOS (Swift/Obj-C) - Perfect fit
- ✅ Web (Any framework: Angular, React, Vue) - Transpiles to JavaScript
- ✅ React Native - Works with JavaScript output
- ⚠️ .NET MAUI - Can reference .aar/.framework but requires JNI/P/Invoke setup
- ⚠️ Blazor - Can use via JSInterop but loses C# type safety

**Pros:**
- ✅ Single codebase (80-90% code sharing)
- ✅ Native artifacts for all platforms
- ✅ Works with ANY web framework
- ✅ Smallest bundle sizes (Web: ~50KB gzipped)
- ✅ Native performance (compiled to platform code)

**Cons:**
- ❌ Team must learn Kotlin (~2-3 weeks)
- ❌ Suboptimal for .NET developers (not idiomatic C#)
- ❌ Different from backend (.NET Azure Functions)

### Option 2: .NET Standard + Platform-Specific Projects

**How it works:**
- .NET Standard library for shared business logic
- Platform-specific projects for Android, iOS, Web
- Platform abstractions via interfaces and dependency injection

**Project structure:**
```
BakersMate.Core/              # .NET Standard 2.1
├── Services/                 # Business logic
├── Models/                   # DTOs
└── Storage/                  # Interfaces (ISecureStorage, etc.)

BakersMate.Android/           # .NET for Android
└── Storage/                  # Android implementations

BakersMate.iOS/               # .NET for iOS
└── Storage/                  # iOS implementations

BakersMate.Web/               # Blazor WebAssembly
└── Storage/                  # Web implementations
```

**Artifacts produced:**
- **All platforms:** `.dll` files distributed via NuGet
- **Cannot produce:** `.aar` (Android Archive) or `.framework` (iOS framework)

**Distribution:**
```xml
<!-- All platforms use NuGet -->
<PackageReference Include="BakersMate.Core" Version="1.0.0" />
<PackageReference Include="BakersMate.Android" Version="1.0.0" />
<PackageReference Include="BakersMate.iOS" Version="1.0.0" />
```

**Code sharing model:**
```csharp
// BakersMate.Core (shared interface)
public interface ISecureStorage
{
    Task SaveAsync(string key, string value);
    Task<string?> GetAsync(string key);
}

// BakersMate.Android (Android implementation)
public class SecureStorage : ISecureStorage
{
    private readonly Context _context;
    
    public async Task SaveAsync(string key, string value)
    {
        var prefs = _context.GetSharedPreferences("secure", FileCreationMode.Private);
        var editor = prefs.Edit();
        editor.PutString(key, value);
        editor.Apply();
    }
}

// BakersMate.iOS (iOS implementation)
public class SecureStorage : ISecureStorage
{
    public async Task SaveAsync(string key, string value)
    {
        NSUserDefaults.StandardUserDefaults.SetString(value, key);
        NSUserDefaults.StandardUserDefaults.Synchronize();
    }
}

// BakersMate.Web (Web implementation)
public class SecureStorage : ISecureStorage
{
    private readonly IJSRuntime _jsRuntime;
    
    public async Task SaveAsync(string key, string value)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, value);
    }
}
```

**Platform coverage:**
- ✅ .NET MAUI - Perfect fit
- ✅ .NET Android - Perfect fit
- ✅ .NET iOS - Perfect fit
- ✅ Blazor - Perfect fit
- ❌ Native Android (Kotlin/Java) - Cannot consume NuGet packages
- ❌ Native iOS (Swift/Obj-C) - Cannot consume NuGet packages
- ❌ Angular/React/Vue - Requires separate JavaScript library
- ❌ React Native - Requires separate JavaScript library

**Pros:**
- ✅ Team already knows .NET
- ✅ Share code with backend (Azure Functions)
- ✅ Excellent Visual Studio tooling
- ✅ No learning curve

**Cons:**
- ❌ Only produces NuGet packages (not .aar or .framework)
- ❌ Native mobile developers cannot use it
- ❌ Web limited to Blazor (cannot support Angular/React/Vue natively)
- ❌ Requires separate JavaScript library for non-Blazor web

---

## Technical Analysis

### Artifact Comparison

| Platform | KMP Output | .NET Output | Can .NET Teams Use KMP? | Can Native Teams Use .NET? |
|----------|-----------|-------------|------------------------|---------------------------|
| **Android** | `.aar` | `.dll` (NuGet) | Yes (reference .aar) | No (can't consume NuGet) |
| **iOS** | `.framework` | `.dll` (NuGet) | Yes (reference .framework) | No (can't consume NuGet) |
| **Web (Blazor)** | `.js` (via JSInterop) | `.dll` (NuGet) | Yes (complex) | Yes (native) |
| **Web (Angular/React)** | `.js` | N/A | Yes (native) | No (separate lib needed) |

### Bundle Size Comparison

**Mobile (Android):**
```
Kotlin MP:
├── Core library: ~300KB
├── Kotlin stdlib: ~200KB
└── Total: ~500KB

.NET:
├── Core library: ~400KB
├── .NET runtime: ~400KB
└── Total: ~800KB
```

**Mobile (iOS):**
```
Kotlin MP:
├── Core library: ~800KB
├── Kotlin runtime: ~400KB (compiled in)
└── Total: ~1.2MB

.NET:
├── Core library: ~1.2MB
├── .NET runtime: ~1.5MB
└── Total: ~2.7MB
```

**Web (JavaScript/WASM):**
```
Kotlin MP:
├── Core library: ~100KB
├── Kotlin stdlib: ~100KB
└── Total: ~200KB (~50KB gzipped)

.NET (Blazor):
├── Core library: ~800KB
├── .NET WASM runtime: ~2-3MB
└── Total: ~2.8-3.8MB (~900KB-1.2MB gzipped)
```

### Performance Comparison

**Runtime Performance:**
- Android: Both compile to JVM bytecode → **Equivalent**
- iOS: Both compile to native ARM64 → **Equivalent**
- Web: KMP = JavaScript, .NET = WebAssembly → **KMP lighter, faster initial load**

**Startup Time:**
```
Android:
- KMP: ~50ms
- .NET: ~80ms

iOS:
- KMP: ~30ms
- .NET: ~50ms

Web (first load):
- KMP: ~100ms
- .NET: ~1-2s (must load WASM runtime)

Web (cached):
- KMP: ~50ms
- .NET: ~200ms
```

### Code Sharing Analysis

**Both achieve ~80-90% code sharing:**

**Kotlin Multiplatform:**
```
commonMain: 85%
├── Services
├── Models
├── HTTP client
├── Business logic
└── expect declarations

androidMain: 5%
├── actual implementations

iosMain: 5%
├── actual implementations

jsMain: 5%
├── actual implementations
```

**.NET Standard:**
```
Core: 85%
├── Services
├── Models
├── HTTP client
├── Business logic
└── Interfaces

Android: 5%
├── Interface implementations

iOS: 5%
├── Interface implementations

Web: 5%
├── Interface implementations
```

**Key difference:** `expect/actual` (compile-time) vs `interface` (runtime)

---

## Architecture Decision

### The Discovery

**We attempted to build .NET SDK and discovered:**
- ✅ .NET produces `.dll` files in NuGet packages
- ❌ .NET does NOT produce `.aar` files (Android standard)
- ❌ .NET does NOT produce `.framework` files (iOS standard)

**Implication:**
- Native Android developers (Kotlin/Java) cannot consume NuGet packages
- Native iOS developers (Swift/Obj-C) cannot consume NuGet packages
- Only .NET developers can use .NET SDK

**This means:**
- .NET SDK covers: .NET MAUI, Blazor (~40-50% of teams)
- .NET SDK excludes: Native Android, Native iOS, React Native, Angular (~50-60% of teams)

### The Strategic Choice

**Given:**
- Our organization has diverse platform needs (native + .NET + web)
- Our team has deep .NET expertise
- Our backend is already .NET (Azure Functions)

**We chose: Two-Phase Approach**

**Phase 1: Build .NET SDK**
- Leverage existing team expertise
- Deliver value to .NET teams quickly (2 months)
- Create reference implementation
- Lower risk (familiar technology)

**Phase 2: Translate to Kotlin Multiplatform**
- Use .NET as blueprint for Kotlin implementation
- Expand coverage to all remaining teams
- Achieve 100% platform support
- Single Kotlin codebase serves 95%+ of developers

### Why Two SDKs Instead of One?

**Option A: Only Kotlin MP**
- ✅ Covers 100% of teams (including .NET)
- ❌ .NET teams have suboptimal experience
- ❌ Team must learn Kotlin upfront
- ❌ Cannot leverage existing .NET codebase
- ❌ Higher risk (new technology)

**Option B: Only .NET**
- ✅ Perfect for .NET teams
- ❌ Only covers 40-50% of teams
- ❌ Native teams completely blocked
- ❌ Web limited to Blazor only

**Option C: Two SDKs (Our Choice)**
- ✅ .NET teams get perfect experience
- ✅ Native teams get perfect experience
- ✅ Web teams get perfect experience
- ✅ Lower risk (build .NET first)
- ✅ .NET serves as blueprint for Kotlin
- ⚠️ Maintain two codebases (~6-9 hours per feature)

---

## Implementation Plan

### Phase 1: .NET SDK (8-10 weeks)

#### Week 1-2: Setup & Core Infrastructure

**Project Structure:**
```
BakersMate.sln
├── BakersMate.Core/              (.NET Standard 2.1)
│   ├── Services/
│   ├── Models/
│   ├── Http/
│   └── Storage/
├── BakersMate.Android/           (.NET 8.0 for Android)
├── BakersMate.iOS/               (.NET 8.0 for iOS)
└── BakersMate.Web/               (Blazor WebAssembly)
```

**Dependencies:**
```xml
<!-- BakersMate.Core.csproj -->
<ItemGroup>
  <PackageReference Include="System.Net.Http.Json" Version="8.0.0" />
  <PackageReference Include="System.Text.Json" Version="8.0.0" />
</ItemGroup>
```

**Core Abstractions:**
```csharp
// Storage abstraction
public interface ISecureStorage
{
    Task SetAsync(string key, string value);
    Task<string?> GetAsync(string key);
    Task RemoveAsync(string key);
}

// Queue abstraction
public interface ITelemetryQueue
{
    Task EnqueueAsync(TelemetryMessage message);
    Task<List<TelemetryMessage>> DequeueAsync(int count);
    Task<int> GetSizeAsync();
}

// Network abstraction
public interface INetworkMonitor
{
    bool IsOnline { get; }
    event EventHandler<bool> ConnectivityChanged;
}
```

#### Week 3-5: Core Services Implementation

**HTTP Client:**
```csharp
public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ISecureStorage _storage;
    
    public async Task<ApiResponse<T>> GetAsync<T>(string endpoint)
    {
        try
        {
            var token = await _storage.GetAsync("auth_token");
            
            var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);
            }
            
            var response = await _httpClient.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<T>();
                return new ApiResponse<T> { Success = true, Data = data };
            }
            
            return new ApiResponse<T> 
            { 
                Success = false, 
                Error = $"HTTP {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<T> { Success = false, Error = ex.Message };
        }
    }
    
    // Similar for PostAsync, PutAsync, DeleteAsync...
}
```

**Services:**
```csharp
public class AuthService
{
    private readonly ApiClient _apiClient;
    private readonly ISecureStorage _storage;
    
    public async Task<ApiResponse<LoginResponse>> LoginAsync(
        string email, 
        string password)
    {
        var response = await _apiClient.PostAsync<LoginRequest, LoginResponse>(
            "/api/auth/login",
            new LoginRequest { Email = email, Password = password }
        );
        
        if (response.Success)
        {
            await _storage.SetAsync("auth_token", response.Data.Token);
            await _storage.SetAsync("user_id", response.Data.User.Id);
        }
        
        return response;
    }
}

// Similar for OrderService, ProductService, CapacityService, TelemetryService
```

#### Week 6-7: Platform Implementations

**Android:**
```csharp
// BakersMate.Android/Storage/SecureStorage.cs
public class SecureStorage : ISecureStorage
{
    private readonly Context _context;
    private const string PrefsName = "bakersmate_secure";
    
    public SecureStorage(Context context)
    {
        _context = context;
    }
    
    public Task SetAsync(string key, string value)
    {
        var prefs = _context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        var editor = prefs.Edit();
        editor.PutString(key, value);
        editor.Apply();
        return Task.CompletedTask;
    }
    
    public Task<string?> GetAsync(string key)
    {
        var prefs = _context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        var value = prefs.GetString(key, null);
        return Task.FromResult(value);
    }
    
    public Task RemoveAsync(string key)
    {
        var prefs = _context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
        var editor = prefs.Edit();
        editor.Remove(key);
        editor.Apply();
        return Task.CompletedTask;
    }
}

// Similar implementations for TelemetryQueue, NetworkMonitor
```

**iOS:**
```csharp
// BakersMate.iOS/Storage/SecureStorage.cs
public class SecureStorage : ISecureStorage
{
    private readonly NSUserDefaults _defaults;
    
    public SecureStorage()
    {
        _defaults = NSUserDefaults.StandardUserDefaults;
    }
    
    public Task SetAsync(string key, string value)
    {
        _defaults.SetString(value, key);
        _defaults.Synchronize();
        return Task.CompletedTask;
    }
    
    public Task<string?> GetAsync(string key)
    {
        var value = _defaults.StringForKey(key);
        return Task.FromResult(value);
    }
    
    public Task RemoveAsync(string key)
    {
        _defaults.RemoveObject(key);
        _defaults.Synchronize();
        return Task.CompletedTask;
    }
}
```

**Web (Blazor):**
```csharp
// BakersMate.Web/Storage/SecureStorage.cs
public class SecureStorage : ISecureStorage
{
    private readonly IJSRuntime _jsRuntime;
    
    public SecureStorage(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }
    
    public async Task SetAsync(string key, string value)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, value);
    }
    
    public async Task<string?> GetAsync(string key)
    {
        return await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", key);
    }
    
    public async Task RemoveAsync(string key)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", key);
    }
}
```

#### Week 8-10: Testing, Documentation, Publishing

**Unit Tests:**
```csharp
public class AuthServiceTests
{
    [Fact]
    public async Task Login_Success_StoresToken()
    {
        // Arrange
        var mockStorage = new Mock<ISecureStorage>();
        var mockHttpClient = CreateMockHttpClient(new LoginResponse 
        { 
            Token = "test-token",
            User = new User { Id = "123", Email = "test@test.com" }
        });
        
        var authService = new AuthService(mockHttpClient, mockStorage.Object);
        
        // Act
        var result = await authService.LoginAsync("test@test.com", "password");
        
        // Assert
        Assert.True(result.Success);
        mockStorage.Verify(x => x.SetAsync("auth_token", "test-token"), Times.Once);
    }
}
```

**NuGet Packaging:**
```xml
<!-- BakersMate.Core.csproj -->
<PropertyGroup>
  <PackageId>BakersMate.Core</PackageId>
  <Version>1.0.0</Version>
  <Authors>BakersMate Team</Authors>
  <Description>BakersMate API SDK - Core Library</Description>
</PropertyGroup>
```

```bash
# Build and pack
dotnet pack BakersMate.Core/BakersMate.Core.csproj -c Release
dotnet pack BakersMate.Android/BakersMate.Android.csproj -c Release
dotnet pack BakersMate.iOS/BakersMate.iOS.csproj -c Release
dotnet pack BakersMate.Web/BakersMate.Web.csproj -c Release

# Publish to NuGet
dotnet nuget push BakersMate.Core.1.0.0.nupkg --source https://api.nuget.org/v3/index.json
```

**Deliverable:** .NET SDK available via NuGet for .NET MAUI, Blazor teams

---

### Phase 2: Kotlin Multiplatform SDK (6-8 weeks)

#### Week 1-2: Project Setup & Model Translation

**Project Structure:**
```
BakersMate-Shared/
├── build.gradle.kts
└── src/
    ├── commonMain/kotlin/com/bakersmate/shared/
    │   ├── models/
    │   ├── services/
    │   ├── http/
    │   └── storage/
    ├── androidMain/kotlin/com/bakersmate/shared/
    │   └── storage/
    ├── iosMain/kotlin/com/bakersmate/shared/
    │   └── storage/
    └── jsMain/kotlin/com/bakersmate/shared/
        └── storage/
```

**Gradle Configuration:**
```kotlin
// build.gradle.kts
plugins {
    kotlin("multiplatform") version "1.9.21"
    kotlin("plugin.serialization") version "1.9.21"
}

kotlin {
    android()
    
    iosX64()
    iosArm64()
    iosSimulatorArm64()
    
    js(IR) {
        browser()
        nodejs()
    }
    
    sourceSets {
        val commonMain by getting {
            dependencies {
                implementation("io.ktor:ktor-client-core:2.3.7")
                implementation("io.ktor:ktor-client-content-negotiation:2.3.7")
                implementation("io.ktor:ktor-serialization-kotlinx-json:2.3.7")
                implementation("org.jetbrains.kotlinx:kotlinx-coroutines-core:1.7.3")
                implementation("org.jetbrains.kotlinx:kotlinx-serialization-json:1.6.2")
            }
        }
        
        val androidMain by getting {
            dependencies {
                implementation("io.ktor:ktor-client-android:2.3.7")
            }
        }
        
        val iosMain by creating {
            dependencies {
                implementation("io.ktor:ktor-client-darwin:2.3.7")
            }
        }
        
        val jsMain by getting {
            dependencies {
                implementation("io.ktor:ktor-client-js:2.3.7")
            }
        }
    }
}
```

**Model Translation (C# → Kotlin):**

**C# Model:**
```csharp
public class User
{
    public string Id { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
}

public class LoginResponse
{
    public string Token { get; set; }
    public User User { get; set; }
}
```

**Kotlin Model:**
```kotlin
@Serializable
data class User(
    val id: String,
    val email: String,
    val name: String
)

@Serializable
data class LoginResponse(
    val token: String,
    val user: User
)
```

#### Week 3-4: Service Translation

**Translation Pattern:**

**.NET Service:**
```csharp
public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ISecureStorage _storage;
    
    public AuthService(HttpClient httpClient, ISecureStorage storage)
    {
        _httpClient = httpClient;
        _storage = storage;
    }
    
    public async Task<ApiResponse<LoginResponse>> LoginAsync(
        string email, 
        string password)
    {
        try
        {
            var request = new LoginRequest { Email = email, Password = password };
            var response = await _httpClient.PostAsJsonAsync("/api/auth/login", request);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                await _storage.SetAsync("auth_token", result.Token);
                
                return new ApiResponse<LoginResponse> { Success = true, Data = result };
            }
            
            return new ApiResponse<LoginResponse> 
            { 
                Success = false, 
                Error = $"HTTP {response.StatusCode}" 
            };
        }
        catch (Exception ex)
        {
            return new ApiResponse<LoginResponse> { Success = false, Error = ex.Message };
        }
    }
}
```

**Kotlin Service:**
```kotlin
class AuthService(
    private val httpClient: HttpClient,
    private val storage: SecureStorage
) {
    suspend fun login(email: String, password: String): ApiResponse<LoginResponse> {
        return try {
            val request = LoginRequest(email = email, password = password)
            val response: HttpResponse = httpClient.post("/api/auth/login") {
                contentType(ContentType.Application.Json)
                setBody(request)
            }
            
            if (response.status.isSuccess()) {
                val result = response.body<LoginResponse>()
                storage.set("auth_token", result.token)
                
                ApiResponse(success = true, data = result)
            } else {
                ApiResponse(success = false, error = "HTTP ${response.status.value}")
            }
        } catch (e: Exception) {
            ApiResponse(success = false, error = e.message ?: "Unknown error")
        }
    }
}
```

**Translation Mapping:**

| C# | Kotlin |
|----|--------|
| `public async Task<T>` | `suspend fun`: `T` |
| `HttpClient.PostAsJsonAsync()` | `httpClient.post { setBody() }` |
| `response.Content.ReadFromJsonAsync<T>()` | `response.body<T>()` |
| `ISecureStorage` (interface) | `expect class SecureStorage` |
| `_storage.SetAsync()` | `storage.set()` |
| `try-catch` | `try-catch` (same) |
| `new ApiResponse<T> { }` | `ApiResponse()` |

#### Week 5: Platform Implementations

**Platform Abstraction Translation:**

**.NET Interface:**
```csharp
public interface ISecureStorage
{
    Task SetAsync(string key, string value);
    Task<string?> GetAsync(string key);
}
```

**Kotlin expect/actual:**
```kotlin
// commonMain
expect class SecureStorage {
    suspend fun set(key: String, value: String)
    suspend fun get(key: String): String?
}
```

**Android Implementation:**

**.NET:**
```csharp
public class SecureStorage : ISecureStorage
{
    private readonly Context _context;
    
    public Task SetAsync(string key, string value)
    {
        var prefs = _context.GetSharedPreferences("secure", FileCreationMode.Private);
        prefs.Edit().PutString(key, value).Apply();
        return Task.CompletedTask;
    }
}
```

**Kotlin:**
```kotlin
actual class SecureStorage(private val context: Context) {
    actual suspend fun set(key: String, value: String) {
        val prefs = context.getSharedPreferences("secure", Context.MODE_PRIVATE)
        prefs.edit()
            .putString(key, value)
            .apply()
    }
}
```

**iOS Implementation:**

**.NET:**
```csharp
public class SecureStorage : ISecureStorage
{
    public Task SetAsync(string key, string value)
    {
        NSUserDefaults.StandardUserDefaults.SetString(value, key);
        NSUserDefaults.StandardUserDefaults.Synchronize();
        return Task.CompletedTask;
    }
}
```

**Kotlin:**
```kotlin
actual class SecureStorage {
    actual suspend fun set(key: String, value: String) {
        NSUserDefaults.standardUserDefaults.setObject(value, forKey = key)
        NSUserDefaults.standardUserDefaults.synchronize()
    }
}
```

**Web Implementation:**

**.NET:**
```csharp
public class SecureStorage : ISecureStorage
{
    private readonly IJSRuntime _jsRuntime;
    
    public async Task SetAsync(string key, string value)
    {
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", key, value);
    }
}
```

**Kotlin:**
```kotlin
actual class SecureStorage {
    actual suspend fun set(key: String, value: String) {
        window.localStorage.setItem(key, value)
    }
}
```

#### Week 6-7: Build, Test, Package

**Build all platforms:**
```bash
# Build Android .aar
./gradlew assembleRelease

# Build iOS framework
./gradlew linkReleaseFrameworkIosArm64

# Build JavaScript
./gradlew jsBrowserProductionWebpack
```

**Artifacts produced:**
```
build/
├── outputs/aar/
│   └── BakersMate-Shared-release.aar
├── bin/iosArm64/releaseFramework/
│   └── BakersMate_Shared.framework
└── distributions/
    ├── BakersMate-Shared.js
    └── BakersMate-Shared.d.ts
```

**Publish:**
```bash
# Publish to Maven Central (Android)
./gradlew publish

# Publish to CocoaPods (iOS)
pod trunk push BakersMate-Shared.podspec

# Publish to npm (Web)
npm publish
```

#### Week 8: Documentation & Integration Guides

**Per-platform integration guides:**

**Native Android:**
```gradle
// build.gradle
dependencies {
    implementation("com.bakersmate:shared:1.0.0")
}
```

```kotlin
// Usage
val sdk = BakersMateSDK(
    apiUrl = "https://api.bakersmate.com",
    context = applicationContext
)

lifecycleScope.launch {
    val response = sdk.auth.login(email, password)
    if (response.success) {
        println("Welcome ${response.data.user.name}")
    }
}
```

**Native iOS:**
```ruby
# Podfile
pod 'BakersMateShared', '~> 1.0'
```

```swift
// Usage
let sdk = BakersMateSDK(apiUrl: "https://api.bakersmate.com")

Task {
    let response = await sdk.auth.login(email: email, password: password)
    if response.success {
        print("Welcome \(response.data.user.name)")
    }
}
```

**React Native / Angular:**
```bash
npm install @bakersmate/sdk
```

```typescript
import { BakersMateSDK } from '@bakersmate/sdk';

const sdk = new BakersMateSDK('https://api.bakersmate.com');
const response = await sdk.auth.login(email, password);
```

**.NET MAUI (using .aar/.framework):**
```xml
<!-- Android -->
<ItemGroup Condition="'$(TargetFramework)' == 'net8.0-android'">
  <AndroidLibrary Include="libs\BakersMate-Shared-release.aar" />
</ItemGroup>

<!-- iOS -->
<ItemGroup Condition="'$(TargetFramework)' == 'net8.0-ios'">
  <NativeReference Include="Frameworks\BakersMate_Shared.framework">
    <Kind>Framework</Kind>
  </NativeReference>
</ItemGroup>
```

**Deliverable:** Kotlin SDK available for all platforms

---

## Code Examples

### Complete Service Example

**C# Implementation:**
```csharp
public class TelemetryService
{
    private readonly HttpClient _httpClient;
    private readonly ITelemetryQueue _queue;
    private readonly INetworkMonitor _networkMonitor;
    
    public TelemetryService(
        HttpClient httpClient,
        ITelemetryQueue queue,
        INetworkMonitor networkMonitor)
    {
        _httpClient = httpClient;
        _queue = queue;
        _networkMonitor = networkMonitor;
    }
    
    public async Task TrackAsync(string eventName, Dictionary<string, string> properties)
    {
        var message = new TelemetryMessage
        {
            Id = Guid.NewGuid().ToString(),
            Event = eventName,
            Properties = properties,
            Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            Platform = GetPlatform(),
            AppVersion = GetAppVersion()
        };
        
        await _queue.EnqueueAsync(message);
    }
    
    public async Task<int> FlushAsync()
    {
        if (!_networkMonitor.IsOnline)
            return 0;
        
        var messages = await _queue.DequeueAsync(50);
        if (messages.Count == 0)
            return 0;
        
        try
        {
            var request = new { messages };
            var response = await _httpClient.PostAsJsonAsync("/api/telemetry/batch", request);
            
            if (response.IsSuccessStatusCode)
            {
                return messages.Count;
            }
            
            // Re-queue on failure
            foreach (var message in messages)
            {
                await _queue.EnqueueAsync(message);
            }
            
            return 0;
        }
        catch
        {
            // Re-queue on exception
            foreach (var message in messages)
            {
                await _queue.EnqueueAsync(message);
            }
            
            return 0;
        }
    }
}
```

**Kotlin Translation:**
```kotlin
class TelemetryService(
    private val httpClient: HttpClient,
    private val queue: TelemetryQueue,
    private val networkMonitor: NetworkMonitor
) {
    suspend fun track(eventName: String, properties: Map<String, String> = emptyMap()) {
        val message = TelemetryMessage(
            id = uuid4().toString(),
            event = eventName,
            properties = properties,
            timestamp = Clock.System.now().toEpochMilliseconds(),
            platform = getPlatform(),
            appVersion = getAppVersion()
        )
        
        queue.enqueue(message)
    }
    
    suspend fun flush(): Int {
        if (!networkMonitor.isOnline)
            return 0
        
        val messages = queue.dequeue(50)
        if (messages.isEmpty())
            return 0
        
        return try {
            val request = mapOf("messages" to messages)
            val response: HttpResponse = httpClient.post("/api/telemetry/batch") {
                contentType(ContentType.Application.Json)
                setBody(request)
            }
            
            if (response.status.isSuccess()) {
                messages.size
            } else {
                // Re-queue on failure
                messages.forEach { queue.enqueue(it) }
                0
            }
        } catch (e: Exception) {
            // Re-queue on exception
            messages.forEach { queue.enqueue(it) }
            0
        }
    }
}
```

---

## Translation Guide

### Quick Reference

| Concept | C# | Kotlin |
|---------|----|----|
| **Async** | `async Task<T>` | `suspend fun`: `T` |
| **Null safety** | `string?` | `String?` |
| **Properties** | `public string Name { get; set; }` | `var name: String` |
| **Readonly** | `public string Name { get; }` | `val name: String` |
| **Constructor** | `public User(string name) { Name = name; }` | `class User(val name: String)` |
| **Collections** | `List<T>`, `Dictionary<K,V>` | `List<T>`, `Map<K,V>` |
| **JSON** | `[JsonPropertyName("user_id")]` | `@SerialName("user_id")` |
| **Serialization** | `System.Text.Json` | `kotlinx.serialization` |
| **HTTP** | `HttpClient` | Ktor `HttpClient` |
| **DI** | Interface + implementation | `expect` + `actual` |

### Step-by-Step Translation Process

**For each C# file:**

1. **Identify type:**
   - Service class → `commonMain/services/`
   - Model/DTO → `commonMain/models/` (add `@Serializable`)
   - Interface → `expect class` in `commonMain/`
   - Platform impl → `actual class` in platform source set

2. **Convert class structure:**
   ```csharp
   public class AuthService
   {
       private readonly HttpClient _httpClient;
       
       public AuthService(HttpClient httpClient)
       {
           _httpClient = httpClient;
       }
   }
   ```
   
   ```kotlin
   class AuthService(
       private val httpClient: HttpClient
   )
   ```

3. **Convert methods:**
   ```csharp
   public async Task<ApiResponse<User>> GetUser(string id)
   {
       var response = await _httpClient.GetAsync($"/api/users/{id}");
       return await response.Content.ReadFromJsonAsync<ApiResponse<User>>();
   }
   ```
   
   ```kotlin
   suspend fun getUser(id: String): ApiResponse<User> {
       val response = httpClient.get("/api/users/$id")
       return response.body()
   }
   }
   ```

4. **Convert error handling:**
   ```csharp
   try
   {
       // operation
   }
   catch (Exception ex)
   {
       return new ApiResponse { Success = false, Error = ex.Message };
   }
   ```
   
   ```kotlin
   try {
       // operation
   } catch (e: Exception) {
       return ApiResponse(success = false, error = e.message ?: "Unknown error")
   }
   ```

---

## Maintenance Strategy

### Ongoing Development

**When adding a new feature:**

**Step 1: Implement in .NET (4-6 hours)**
```csharp
// Add to C# codebase
public async Task<ApiResponse<User>> UpdateProfile(string userId, UpdateProfileRequest request)
{
    var response = await _httpClient.PutAsJsonAsync($"/api/users/{userId}", request);
    return await response.Content.ReadFromJsonAsync<ApiResponse<User>>();
}
```

**Step 2: Test with .NET teams**
- Write unit tests
- Integration testing
- Get feedback

**Step 3: Translate to Kotlin (2-3 hours)**
```kotlin
// Port to Kotlin
suspend fun updateProfile(userId: String, request: UpdateProfileRequest): ApiResponse<User> {
    val response = httpClient.put("/api/users/$userId") {
        contentType(ContentType.Application.Json)
        setBody(request)
    }
    return response.body()
}
```

**Step 4: Verify parity**
- Port unit tests
- Integration testing
- Verify identical behavior

**Total time per feature: 6-9 hours**

### Keeping SDKs in Sync

**Shared Artifacts:**

1. **API Contract (OpenAPI):**
   ```yaml
   # api-contract.yaml
   paths:
     /api/users/{id}:
       put:
         summary: Update user profile
         parameters:
           - name: id
             in: path
             required: true
             schema:
               type: string
         requestBody:
           content:
             application/json:
               schema:
                 $ref: '#/components/schemas/UpdateProfileRequest'
   ```

2. **Generate models from contract:**
   ```bash
   # Generate C# models
   dotnet tool run nswag openapi2csclient /input:api-contract.yaml /output:Models.cs
   
   # Manually port to Kotlin (or use custom generator)
   ```

3. **Shared test suite (conceptually):**
   - Same test cases in both C# and Kotlin
   - Verify identical behavior
   - Catch regressions

### Version Management

**Release Strategy:**

```
v1.0.0 Release:
├── BakersMate.Core.1.0.0.nupkg (.NET)
├── BakersMate.Android.1.0.0.nupkg (.NET)
├── BakersMate.iOS.1.0.0.nupkg (.NET)
├── BakersMate.Web.1.0.0.nupkg (.NET)
├── com.bakersmate:shared:1.0.0 (Kotlin - Maven)
├── BakersMateShared 1.0.0 (Kotlin - CocoaPods)
└── @bakersmate/sdk@1.0.0 (Kotlin - npm)

All versions synchronized
```

**Versioning rules:**
- Major version: Breaking API changes
- Minor version: New features (backward compatible)
- Patch version: Bug fixes

**When releasing:**
1. Update version in both projects
2. Build all artifacts
3. Test all platforms
4. Publish .NET packages to NuGet
5. Publish Kotlin artifacts to Maven/CocoaPods/npm
6. Tag git repository
7. Update documentation

---

## Conclusion

**Final Architecture:**

```
BakersMate SDK Ecosystem

.NET SDK:
├── Covers: .NET MAUI, Blazor, .NET Android/iOS
├── Artifacts: NuGet packages
├── Timeline: 8-10 weeks
└── Teams: ~40-50% coverage

Kotlin Multiplatform SDK:
├── Covers: Native Android, iOS, React Native, Angular, all web
├── Artifacts: .aar, .framework, .js
├── Timeline: 6-8 weeks
└── Teams: ~100% coverage (including .NET via .aar/.framework)

Maintenance:
├── Per feature: 6-9 hours (implement + port)
├── Per year: ~100-150 hours
└── Strategy: .NET as reference, port to Kotlin
```

**Why this approach:**
- ✅ Leverages existing .NET expertise
- ✅ Delivers value to .NET teams quickly (2 months)
- ✅ Expands to universal coverage (4 months)
- ✅ .NET serves as blueprint for Kotlin
- ✅ Achieves 100% team coverage
- ✅ Optimal experience for each platform
- ✅ Manageable maintenance overhead

**Trade-offs accepted:**
- ⚠️ Two codebases to maintain
- ⚠️ Extra 6-9 hours per feature
- ⚠️ Need to keep versions synchronized

**Trade-offs worth it because:**
- ✅ .NET teams productive 2 months earlier
- ✅ Lower risk (familiar tech first)
- ✅ Better developer experience across all platforms
- ✅ Total cost still much lower than per-team implementations
