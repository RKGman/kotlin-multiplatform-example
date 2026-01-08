# BakersMate .NET Mobile Shared Library - Architecture Document

**Version**: 1.0
**Last Updated**: December 31, 2024
**Status**: Planning / Design Phase

---

## Table of Contents

1. [Executive Summary](#executive-summary)
2. [Goals and Requirements](#goals-and-requirements)
3. [Architecture Overview](#architecture-overview)
4. [Technology Stack](#technology-stack)
5. [Project Structure](#project-structure)
6. [Design Patterns](#design-patterns)
7. [Platform Abstractions](#platform-abstractions)
8. [Service Architecture](#service-architecture)
9. [Data Flow](#data-flow)
10. [Security Considerations](#security-considerations)
11. [Deployment and Distribution](#deployment-and-distribution)
12. [Comparison to Kotlin Multiplatform](#comparison-to-kotlin-multiplatform)
13. [Decision Log](#decision-log)

---

## Executive Summary

This document outlines the architecture for a .NET-based shared library that provides BakersMate API functionality for mobile applications. The library targets:

- **Native Android applications** (Xamarin.Android / .NET for Android)
- **Native iOS applications** (Xamarin.iOS / .NET for iOS)
- **.NET MAUI applications** (cross-platform mobile)

### Key Architectural Decisions

1. **Core Library**: .NET Standard 2.1 for maximum compatibility
2. **Platform Pattern**: Interface-based abstraction with dependency injection
3. **Mobile Focus**: No web artifact generation (Angular remains separate)
4. **Distribution**: NuGet packages for all platforms
5. **MAUI First-Class Support**: Native integration with .NET MAUI

### Why .NET Over Kotlin Multiplatform?

While both approaches produce native mobile artifacts, .NET offers:

- ✅ **MAUI Support**: Build cross-platform mobile apps with single codebase
- ✅ **C# Expertise**: Leverage existing team skills
- ✅ **Mature Ecosystem**: 10+ years of Xamarin/MAUI experience
- ✅ **Excellent Tooling**: Visual Studio and Rider
- ⚠️ **Trade-off**: Cannot produce pure JavaScript for Angular (acceptable since Angular stays separate)

---

## Goals and Requirements

### Primary Goals

1. **Code Reuse**: Share 80-90% of API client logic across mobile platforms
2. **Native Performance**: Produce truly native artifacts (no runtime penalties)
3. **MAUI Support**: Enable .NET MAUI apps to use shared library
4. **Type Safety**: Strong typing across all platforms
5. **Maintainability**: Single source of truth for API contracts and business logic

### Functional Requirements

**Must Have:**
- Authentication (login, register, logout, password reset)
- Order management (CRUD + status operations)
- Product management (CRUD + filtering + local ingredients)
- Capacity management (get/save user capacity)
- Automatic token management
- Secure local storage
- Error handling and retry logic

**Should Have:**
- Offline support (future)
- Token refresh mechanism (future)
- Telemetry and analytics (future)
- Caching layer (future)

**Won't Have (Out of Scope):**
- Pure JavaScript output for Angular
- Blazor WebAssembly artifacts (not needed)
- Desktop Windows/macOS apps (future consideration)

### Non-Functional Requirements

| Requirement | Target | Notes |
|-------------|--------|-------|
| **Code Sharing** | 80-90% | Interfaces + platform implementations |
| **Build Time** | < 2 minutes | Full clean build |
| **Package Size (Android)** | < 1 MB | NuGet package |
| **Package Size (iOS)** | < 3 MB | NuGet package |
| **Test Coverage** | > 80% | Unit + integration tests |
| **API Response Time** | < 5 seconds | Network-dependent |
| **Startup Time** | < 200ms | SDK initialization |

---

## Architecture Overview

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                    BakersMate Mobile Apps                   │
│                                                             │
│  ┌──────────────┐  ┌──────────────┐  ┌──────────────┐     │
│  │   Native     │  │   Native     │  │   .NET       │     │
│  │   Android    │  │     iOS      │  │   MAUI       │     │
│  │   (Xamarin)  │  │  (Xamarin)   │  │    App       │     │
│  └──────┬───────┘  └──────┬───────┘  └──────┬───────┘     │
│         │                  │                  │             │
└─────────┼──────────────────┼──────────────────┼─────────────┘
          │                  │                  │
          │  (NuGet)         │  (NuGet)        │  (NuGet)
          │                  │                  │
     ┌────▼──────┐      ┌────▼──────┐          │
     │BakersMate │      │BakersMate │          │
     │ .Android  │      │   .iOS    │          │
     │  (5-10%)  │      │  (5-10%)  │          │
     └────┬──────┘      └────┬──────┘          │
          │                  │                  │
          └──────────┬───────┴──────────────────┘
                     │
                ┌────▼──────┐
                │BakersMate │
                │   .Core   │
                │ (80-90%)  │
                └───────────┘
                     │
          ┌──────────┼──────────┐
          │          │          │
     ┌────▼────┐ ┌──▼───┐ ┌────▼────┐
     │Services │ │Models│ │Interfaces│
     │ (Auth,  │ │(DTOs)│ │(IStorage)│
     │ Order,  │ │      │ │          │
     │ etc.)   │ │      │ │          │
     └─────────┘ └──────┘ └──────────┘
```

### Layer Responsibilities

#### Layer 1: BakersMate.Core (Shared - 80-90%)

**Responsibilities:**
- Define all DTOs (User, Order, Product, etc.)
- Implement HTTP client wrapper (ApiClient)
- Implement business logic services (AuthService, OrderService, etc.)
- Define platform abstraction interfaces (ISecureStorage, ITokenProvider)
- Manage SDK initialization and configuration

**Technology:**
- .NET Standard 2.1
- System.Net.Http.Json
- System.Text.Json

**Key Classes:**
- `BakersMateSDK` - Main entry point
- `AuthService`, `OrderService`, `ProductService`, `CapacityService`
- `ApiClient` - HTTP wrapper
- `ISecureStorage` - Platform abstraction interface

#### Layer 2: Platform Projects (5-10%)

**BakersMate.Android:**
- Implement `ISecureStorage` using SharedPreferences
- Future: EncryptedSharedPreferences

**BakersMate.iOS:**
- Implement `ISecureStorage` using NSUserDefaults
- Future: iOS Keychain

**Technology:**
- net8.0-android / net8.0-ios
- Platform-specific APIs

#### Layer 3: Consumer Applications

**Native Xamarin Apps:**
- Reference BakersMate.Android or BakersMate.iOS NuGet
- Manually instantiate SDK with platform storage

**.NET MAUI Apps:**
- Reference BakersMate.Core NuGet only
- Create adapter for MAUI's built-in SecureStorage
- Use dependency injection

---

## Technology Stack

### Core Technologies

| Component | Technology | Version | Purpose |
|-----------|-----------|---------|---------|
| **Language** | C# | 11+ | Primary language |
| **Core Framework** | .NET Standard | 2.1 | Maximum compatibility |
| **Platform Framework** | .NET | 8.0 | Latest features |
| **HTTP Client** | HttpClient | Built-in | Network requests |
| **JSON** | System.Text.Json | 8.0 | Serialization |
| **DI** | Microsoft.Extensions.DI | 8.0 | Dependency injection |
| **Testing** | xUnit | 2.6+ | Unit tests |
| **Mocking** | Moq | 4.20+ | Test mocking |

### Platform-Specific

#### Android (net8.0-android)
- Minimum SDK: API 24 (Android 7.0 Nougat)
- Target SDK: API 34 (Android 14)
- Dependencies: AndroidX libraries

#### iOS (net8.0-ios)
- Minimum iOS: 13.0
- Target iOS: 17.0
- Dependencies: iOS SDK

### Build and Distribution

| Tool | Purpose |
|------|---------|
| **MSBuild** | Build system |
| **dotnet CLI** | Command-line build |
| **NuGet** | Package distribution |
| **Visual Studio** | Primary IDE |
| **Rider** | Alternative IDE |

---

## Project Structure

### Solution Layout

```
BakersMate.Shared/
│
├── BakersMate.Core/                    # Shared library (80-90% of code)
│   │
│   ├── Models/                         # DTOs and data models
│   │   ├── Authentication/
│   │   │   ├── User.cs
│   │   │   ├── LoginRequest.cs
│   │   │   ├── LoginResponse.cs
│   │   │   ├── RegisterRequest.cs
│   │   │   └── RegisterResponse.cs
│   │   │
│   │   ├── Orders/
│   │   │   ├── Order.cs
│   │   │   ├── OrderStatus.cs
│   │   │   ├── CreateOrderRequest.cs
│   │   │   └── UpdateOrderRequest.cs
│   │   │
│   │   ├── Products/
│   │   │   ├── Product.cs
│   │   │   ├── ProductDetail.cs
│   │   │   ├── Ingredient.cs
│   │   │   └── CreateProductRequest.cs
│   │   │
│   │   ├── Capacity/
│   │   │   ├── UserCapacityRequest.cs
│   │   │   └── UserCapacityResponse.cs
│   │   │
│   │   └── Common/
│   │       ├── ApiResponse.cs
│   │       └── ErrorResponse.cs
│   │
│   ├── Services/                       # Business logic services
│   │   ├── AuthService.cs
│   │   ├── OrderService.cs
│   │   ├── ProductService.cs
│   │   └── CapacityService.cs
│   │
│   ├── Network/                        # HTTP infrastructure
│   │   ├── ApiClient.cs
│   │   ├── HttpClientFactory.cs
│   │   └── TokenInterceptor.cs
│   │
│   ├── Interfaces/                     # Platform abstractions
│   │   ├── ISecureStorage.cs
│   │   └── ITokenProvider.cs
│   │
│   ├── Data/                           # Static data
│   │   └── SystemIngredients.cs
│   │
│   ├── BakersMateSDK.cs               # Main SDK entry point
│   │
│   └── BakersMate.Core.csproj
│
├── BakersMate.Android/                 # Android-specific (5-10%)
│   ├── Storage/
│   │   └── SecureStorage.cs           # SharedPreferences impl
│   │
│   └── BakersMate.Android.csproj
│
├── BakersMate.iOS/                     # iOS-specific (5-10%)
│   ├── Storage/
│   │   └── SecureStorage.cs           # NSUserDefaults impl
│   │
│   └── BakersMate.iOS.csproj
│
├── BakersMate.Tests/                   # Unit tests
│   ├── Services/
│   │   ├── AuthServiceTests.cs
│   │   ├── OrderServiceTests.cs
│   │   ├── ProductServiceTests.cs
│   │   └── CapacityServiceTests.cs
│   │
│   ├── Network/
│   │   └── ApiClientTests.cs
│   │
│   ├── Mocks/
│   │   └── MockSecureStorage.cs
│   │
│   └── BakersMate.Tests.csproj
│
├── Directory.Build.props               # Shared MSBuild properties
├── BakersMate.Shared.sln              # Solution file
└── README.md                           # Documentation

```

### File Organization Principles

1. **Separation of Concerns**: Each namespace has single responsibility
2. **Platform Isolation**: Platform code only in platform projects
3. **Testability**: All services accept interfaces for DI
4. **Discoverability**: Clear folder names matching namespaces

---

## Design Patterns

### 1. Dependency Injection Pattern

**Pattern**: Constructor injection throughout
**Rationale**: Testability, flexibility, MAUI compatibility

```csharp
// Service depends on abstractions, not implementations
public class AuthService
{
    private readonly ApiClient _apiClient;
    private readonly ISecureStorage _storage;

    public AuthService(ApiClient apiClient, ISecureStorage storage)
    {
        _apiClient = apiClient;
        _storage = storage;
    }
}
```

### 2. Repository Pattern

**Pattern**: Services act as repositories for domain objects
**Rationale**: Encapsulate data access, provide clean API

```csharp
public class OrderService
{
    public Task<ApiResponse<List<Order>>> GetAllOrdersAsync(string? searchQuery = null);
    public Task<ApiResponse<Order>> GetOrderByIdAsync(string orderId);
    public Task<ApiResponse<Order>> CreateOrderAsync(CreateOrderRequest request);
    // ... CRUD operations
}
```

### 3. Interface Segregation

**Pattern**: Small, focused interfaces
**Rationale**: Easier to implement, MAUI can provide its own implementations

```csharp
public interface ISecureStorage
{
    Task SaveTokenAsync(string token);
    Task<string?> GetTokenAsync();
    Task SaveUserAsync(User user);
    Task<User?> GetUserAsync();
    Task ClearAsync();
}

public interface ITokenProvider
{
    Task<string?> GetTokenAsync();
}
```

### 4. Adapter Pattern

**Pattern**: Adapt platform-specific APIs to common interface
**Rationale**: Allow MAUI apps to use built-in SecureStorage

```csharp
// MAUI app provides this adapter
public class MauiSecureStorageAdapter : ISecureStorage
{
    public async Task SaveTokenAsync(string token)
    {
        // Adapt MAUI's SecureStorage to our interface
        await Microsoft.Maui.Storage.SecureStorage.SetAsync("token", token);
    }
}
```

### 5. Facade Pattern

**Pattern**: BakersMateSDK provides simple facade to complex subsystem
**Rationale**: Single initialization point, easy to use

```csharp
public class BakersMateSDK : IDisposable
{
    // Simple properties expose complex services
    public AuthService Auth { get; }
    public OrderService Orders { get; }
    public ProductService Products { get; }
    public CapacityService Capacity { get; }

    // Single initialization
    public BakersMateSDK(string baseUrl, ISecureStorage storage, bool enableLogging = false)
    {
        // Wire up all dependencies
    }
}
```

### 6. Factory Pattern

**Pattern**: Static factory methods for common configurations
**Rationale**: Convenient, reduces boilerplate

```csharp
public static class BakersMateSDK
{
    public static BakersMateSDK CreateProduction(ISecureStorage storage)
    {
        return new BakersMateSDK(
            baseUrl: "https://api.bakersmate.com",
            storage: storage,
            enableLogging: false
        );
    }

    public static BakersMateSDK CreateDevelopment(ISecureStorage storage)
    {
        return new BakersMateSDK(
            baseUrl: "http://localhost:5000",
            storage: storage,
            enableLogging: true
        );
    }
}
```

---

## Platform Abstractions

### Why Abstractions?

.NET Standard runs on multiple platforms but cannot directly access platform-specific APIs (like SharedPreferences on Android or NSUserDefaults on iOS). We use the **interface + implementation** pattern to bridge this gap.

### Primary Abstraction: ISecureStorage

```csharp
namespace BakersMate.Core.Interfaces
{
    /// <summary>
    /// Platform-agnostic secure storage for sensitive data
    /// </summary>
    public interface ISecureStorage
    {
        /// <summary>
        /// Save authentication token
        /// </summary>
        Task SaveTokenAsync(string token);

        /// <summary>
        /// Retrieve authentication token
        /// </summary>
        Task<string?> GetTokenAsync();

        /// <summary>
        /// Save user data
        /// </summary>
        Task SaveUserAsync(User user);

        /// <summary>
        /// Retrieve user data
        /// </summary>
        Task<User?> GetUserAsync();

        /// <summary>
        /// Clear all stored data (logout)
        /// </summary>
        Task ClearAsync();
    }
}
```

### Platform Implementations

#### Android Implementation

```csharp
// BakersMate.Android/Storage/SecureStorage.cs
using Android.Content;
using Android.Preferences;

namespace BakersMate.Android.Storage
{
    public class SecureStorage : ISecureStorage
    {
        private const string PrefsName = "bakersmate_secure_storage";
        private const string KeyToken = "auth_token";
        private const string KeyUser = "user_data";

        private readonly ISharedPreferences _prefs;
        private readonly JsonSerializerOptions _jsonOptions;

        public SecureStorage(Context context)
        {
            _prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private);
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public Task SaveTokenAsync(string token)
        {
            var editor = _prefs.Edit();
            editor.PutString(KeyToken, token);
            editor.Apply();
            return Task.CompletedTask;
        }

        public Task<string?> GetTokenAsync()
        {
            var token = _prefs.GetString(KeyToken, null);
            return Task.FromResult(token);
        }

        public Task SaveUserAsync(User user)
        {
            var json = JsonSerializer.Serialize(user, _jsonOptions);
            var editor = _prefs.Edit();
            editor.PutString(KeyUser, json);
            editor.Apply();
            return Task.CompletedTask;
        }

        public Task<User?> GetUserAsync()
        {
            var json = _prefs.GetString(KeyUser, null);
            if (string.IsNullOrEmpty(json))
                return Task.FromResult<User?>(null);

            var user = JsonSerializer.Deserialize<User>(json, _jsonOptions);
            return Task.FromResult(user);
        }

        public Task ClearAsync()
        {
            var editor = _prefs.Edit();
            editor.Clear();
            editor.Apply();
            return Task.CompletedTask;
        }
    }
}
```

#### iOS Implementation

```csharp
// BakersMate.iOS/Storage/SecureStorage.cs
using Foundation;

namespace BakersMate.iOS.Storage
{
    public class SecureStorage : ISecureStorage
    {
        private const string KeyToken = "auth_token";
        private const string KeyUser = "user_data";

        private readonly NSUserDefaults _defaults;
        private readonly JsonSerializerOptions _jsonOptions;

        public SecureStorage()
        {
            _defaults = NSUserDefaults.StandardUserDefaults;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        public Task SaveTokenAsync(string token)
        {
            _defaults.SetString(token, KeyToken);
            _defaults.Synchronize();
            return Task.CompletedTask;
        }

        public Task<string?> GetTokenAsync()
        {
            var token = _defaults.StringForKey(KeyToken);
            return Task.FromResult(token);
        }

        public Task SaveUserAsync(User user)
        {
            var json = JsonSerializer.Serialize(user, _jsonOptions);
            _defaults.SetString(json, KeyUser);
            _defaults.Synchronize();
            return Task.CompletedTask;
        }

        public Task<User?> GetUserAsync()
        {
            var json = _defaults.StringForKey(KeyUser);
            if (string.IsNullOrEmpty(json))
                return Task.FromResult<User?>(null);

            var user = JsonSerializer.Deserialize<User>(json, _jsonOptions);
            return Task.FromResult(user);
        }

        public Task ClearAsync()
        {
            _defaults.RemoveObject(KeyToken);
            _defaults.RemoveObject(KeyUser);
            _defaults.Synchronize();
            return Task.CompletedTask;
        }
    }
}
```

#### MAUI Adapter (Consumer-Provided)

```csharp
// In the MAUI app (not in shared library)
public class MauiSecureStorageAdapter : ISecureStorage
{
    private const string KeyToken = "auth_token";
    private const string KeyUser = "user_data";

    public async Task SaveTokenAsync(string token)
    {
        await SecureStorage.SetAsync(KeyToken, token);
    }

    public async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.GetAsync(KeyToken);
    }

    public async Task SaveUserAsync(User user)
    {
        var json = JsonSerializer.Serialize(user);
        await SecureStorage.SetAsync(KeyUser, json);
    }

    public async Task<User?> GetUserAsync()
    {
        var json = await SecureStorage.GetAsync(KeyUser);
        if (string.IsNullOrEmpty(json))
            return null;

        return JsonSerializer.Deserialize<User>(json);
    }

    public async Task ClearAsync()
    {
        SecureStorage.Remove(KeyToken);
        SecureStorage.Remove(KeyUser);
    }
}
```

---

## Service Architecture

### Service Design Principles

1. **Single Responsibility**: Each service handles one domain (Auth, Orders, etc.)
2. **Async/Await**: All I/O operations are asynchronous
3. **Error Handling**: Return ApiResponse<T> wrapper with success/error info
4. **No State**: Services are stateless (except AuthService tracking current user)
5. **Dependency Injection**: All dependencies injected via constructor

### Service Structure Example: AuthService

```csharp
namespace BakersMate.Core.Services
{
    public class AuthService
    {
        private readonly ApiClient _apiClient;
        private readonly ISecureStorage _storage;

        // Observable current user (optional - could use events instead)
        private User? _currentUser;
        public User? CurrentUser => _currentUser;

        public event EventHandler<User?>? CurrentUserChanged;

        public bool IsAuthenticated => _currentUser != null;

        public AuthService(ApiClient apiClient, ISecureStorage storage)
        {
            _apiClient = apiClient;
            _storage = storage;

            // Load user on initialization
            _ = RefreshUserAsync();
        }

        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var response = await _apiClient.PostAsync<LoginResponse>(
                "/api/auth/login",
                request
            );

            if (response.Success && response.Data != null)
            {
                // Save token and user
                await _storage.SaveTokenAsync(response.Data.Token);

                var user = new User
                {
                    UserId = response.Data.UserId,
                    Email = response.Data.Email,
                    Token = response.Data.Token
                };

                await _storage.SaveUserAsync(user);

                // Update current user
                _currentUser = user;
                CurrentUserChanged?.Invoke(this, _currentUser);
            }

            return response;
        }

        public async Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)
        {
            var response = await _apiClient.PostAsync<RegisterResponse>(
                "/api/auth/register",
                request
            );

            if (response.Success && response.Data != null)
            {
                await _storage.SaveTokenAsync(response.Data.Token);

                var user = new User
                {
                    UserId = response.Data.UserId,
                    Email = response.Data.Email,
                    Token = response.Data.Token
                };

                await _storage.SaveUserAsync(user);
                _currentUser = user;
                CurrentUserChanged?.Invoke(this, _currentUser);
            }

            return response;
        }

        public async Task<ApiResponse<LogoutResponse>> LogoutAsync()
        {
            var response = await _apiClient.PostAsync<LogoutResponse>(
                "/api/auth/logout",
                null
            );

            // Clear local data regardless of server response
            await _storage.ClearAsync();
            _currentUser = null;
            CurrentUserChanged?.Invoke(this, null);

            return response;
        }

        public async Task<string?> GetCurrentTokenAsync()
        {
            return await _storage.GetTokenAsync();
        }

        private async Task RefreshUserAsync()
        {
            _currentUser = await _storage.GetUserAsync();
            CurrentUserChanged?.Invoke(this, _currentUser);
        }
    }
}
```

### All Services Overview

| Service | Responsibility | Key Methods |
|---------|---------------|-------------|
| **AuthService** | Authentication & user management | Login, Register, Logout, ForgotPassword, ResetPassword |
| **OrderService** | Order CRUD & status management | GetAll, GetById, Create, Update, Delete, Start, Complete, Cancel |
| **ProductService** | Product CRUD & filtering | GetAll, GetById, Create, Update, Delete, Duplicate, UpdateStatus |
| **CapacityService** | User capacity settings | GetUserCapacity, SaveUserCapacity |

---

## Data Flow

### Authentication Flow

```
┌─────────┐
│  User   │
│  Taps   │
│  Login  │
└────┬────┘
     │
     ▼
┌─────────────────────────────────────────┐
│        MAUI / Xamarin App              │
│                                         │
│  var result = await sdk.Auth           │
│      .LoginAsync(new LoginRequest(...)) │
└────┬────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────┐
│         AuthService                     │
│  (BakersMate.Core)                     │
│                                         │
│  1. Call ApiClient.PostAsync()         │
└────┬────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────┐
│           ApiClient                     │
│  (BakersMate.Core)                     │
│                                         │
│  1. Get token from ISecureStorage       │
│  2. Add Authorization header            │
│  3. Send HTTP request                   │
│  4. Deserialize JSON response          │
└────┬────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────┐
│      BakersMate API Server             │
│                                         │
│  Validates credentials                  │
│  Returns token + user data             │
└────┬────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────┐
│           ApiClient                     │
│                                         │
│  Returns ApiResponse<LoginResponse>    │
└────┬────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────┐
│         AuthService                     │
│                                         │
│  1. Save token via ISecureStorage       │
│  2. Save user via ISecureStorage        │
│  3. Update CurrentUser property         │
│  4. Fire CurrentUserChanged event       │
│  5. Return response to caller          │
└────┬────────────────────────────────────┘
     │
     ▼
┌─────────────────────────────────────────┐
│        MAUI / Xamarin App              │
│                                         │
│  Navigate to home screen                │
└─────────────────────────────────────────┘
```

### Subsequent API Request Flow

```
User Action → Service Method → ApiClient
                                   │
                                   ▼
                          Get Token from ISecureStorage
                                   │
                                   ▼
                          Add Authorization: Bearer {token}
                                   │
                                   ▼
                               HTTP Request
                                   │
                                   ▼
                            API Server Response
                                   │
                                   ▼
                          Return ApiResponse<T>
```

---

## Security Considerations

### Token Storage

**Threat**: Tokens stored in plain text could be stolen
**Mitigation**:
- Android: Use EncryptedSharedPreferences (future enhancement)
- iOS: Use iOS Keychain (future enhancement)
- MAUI: Use SecureStorage (encrypted by default)

### HTTPS Enforcement

**Threat**: Man-in-the-middle attacks
**Mitigation**:
- All API calls use HTTPS
- Certificate pinning (future enhancement)

### Token Expiration

**Threat**: Expired tokens cause auth failures
**Mitigation**:
- Automatic token refresh (future enhancement)
- Clear error messages for expired tokens

### Input Validation

**Threat**: Malformed data causes crashes
**Mitigation**:
- DTO validation attributes
- Server-side validation (primary)
- Client-side validation (user experience)

---

## Deployment and Distribution

### NuGet Package Strategy

**Three NuGet Packages:**

1. **BakersMate.Core** (v1.0.0)
   - Target: .NET Standard 2.1
   - Dependencies: System.Net.Http.Json, System.Text.Json
   - Usage: MAUI apps (with custom ISecureStorage adapter)

2. **BakersMate.Android** (v1.0.0)
   - Target: net8.0-android
   - Dependencies: BakersMate.Core, AndroidX libraries
   - Usage: Native Xamarin.Android apps

3. **BakersMate.iOS** (v1.0.0)
   - Target: net8.0-ios
   - Dependencies: BakersMate.Core
   - Usage: Native Xamarin.iOS apps

### Versioning Strategy

**Semantic Versioning**: MAJOR.MINOR.PATCH

- **MAJOR**: Breaking API changes
- **MINOR**: New features, backward compatible
- **PATCH**: Bug fixes

**Example Progression**:
- 1.0.0 - Initial release
- 1.1.0 - Add caching feature
- 1.1.1 - Fix token refresh bug
- 2.0.0 - Change ISecureStorage interface (breaking)

### Distribution Channels

1. **Local NuGet Feed** (development)
   - `dotnet nuget push --source ~/.nuget/local`

2. **Private NuGet Feed** (internal)
   - Azure Artifacts or GitHub Packages

3. **Public NuGet.org** (if open-sourcing)

---

## Comparison to Kotlin Multiplatform

### Side-by-Side Comparison

| Aspect | Kotlin MP | .NET Standard | Winner |
|--------|-----------|--------------|--------|
| **Mobile Native** | ✅ .aar, .framework | ✅ NuGet/.framework | 🤝 Tie |
| **MAUI Support** | ❌ No | ✅ Yes | ✅ .NET |
| **Angular Support** | ✅ Pure JavaScript | ❌ No | ✅ Kotlin |
| **Learning Curve** | Medium (Kotlin) | Low (for C# devs) | ✅ .NET* |
| **Code Sharing** | 80-90% | 80-90% | 🤝 Tie |
| **Build Tool** | Gradle | MSBuild | 🤝 Tie |
| **IDE** | IntelliJ, AS | VS, Rider | 🤝 Tie |
| **Package Size (Android)** | ~500KB | ~800KB | ✅ Kotlin |
| **Package Size (iOS)** | ~1.2MB | ~2.7MB | ✅ Kotlin |
| **Maturity** | Growing | Mature (10+ yrs) | ✅ .NET |
| **Community** | Growing | Massive | ✅ .NET |

*Assuming team knows C#

### Use Case Decision Matrix

**Choose .NET if:**
- ✅ Team knows C#/.NET
- ✅ Planning to build MAUI apps
- ✅ Don't need JavaScript for Angular
- ✅ Want mature, stable ecosystem

**Choose Kotlin if:**
- ✅ Need pure JavaScript for Angular/React/Vue
- ✅ Want smaller bundle sizes
- ✅ Team knows or willing to learn Kotlin
- ✅ Building public JavaScript SDK

**For BakersMate:**
Since Angular will remain separate with its own TypeScript services, and the primary goal is native mobile + MAUI support, **.NET is the better choice**.

---

## Decision Log

### Decision 1: .NET Standard 2.1 vs .NET 8

**Decision**: Use .NET Standard 2.1 for Core project
**Date**: Dec 31, 2024
**Rationale**:
- Maximum compatibility with Xamarin.Android/iOS
- Still allows modern C# 11 features
- Can upgrade to .NET 8 later if needed

**Alternatives Considered**:
- .NET 8: More features but less compatible
- .NET Standard 2.0: More compatible but fewer features

### Decision 2: Interface + DI vs Expect/Actual

**Decision**: Use interface-based abstraction with dependency injection
**Date**: Dec 31, 2024
**Rationale**:
- Idiomatic C#/.NET pattern
- Familiar to .NET developers
- Supports MAUI's DI system natively
- More flexible than compile-time binding

**Trade-offs**:
- Slightly more verbose than Kotlin's expect/actual
- Runtime resolution vs compile-time

### Decision 3: Events vs ReactiveUI for State

**Decision**: Use simple events (CurrentUserChanged), optional ReactiveUI later
**Date**: Dec 31, 2024
**Rationale**:
- Keep Core library lightweight
- Events are built-in, no extra dependencies
- Apps can wrap in ReactiveUI/Rx if desired

**Alternatives Considered**:
- ReactiveUI: Powerful but adds dependency
- INotifyPropertyChanged: Verbose, WPF-centric

### Decision 4: No Web Artifacts

**Decision**: Do not create Blazor WebAssembly package
**Date**: Dec 31, 2024
**Rationale**:
- Angular app already exists with TypeScript services
- Blazor WASM has large bundle size (~2-3MB)
- Focus on mobile-native artifacts
- Keep scope manageable

**Impact**: Angular remains separate, no code sharing with web

### Decision 5: NuGet-Only Distribution

**Decision**: Distribute via NuGet only (no CocoaPods, no Maven)
**Date**: Dec 31, 2024
**Rationale**:
- NuGet is native to .NET ecosystem
- Xamarin/MAUI developers expect NuGet
- Simpler than multi-format distribution

---

## Appendix: Code Examples

### Complete SDK Usage Example (MAUI)

```csharp
// MauiProgram.cs
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Register secure storage adapter
        builder.Services.AddSingleton<ISecureStorage, MauiSecureStorageAdapter>();

        // Register BakersMate SDK
        builder.Services.AddSingleton(sp =>
        {
            var storage = sp.GetRequiredService<ISecureStorage>();
            return new BakersMateSDK(
                baseUrl: "https://api.bakersmate.com",
                storage: storage,
                enableLogging: true
            );
        });

        // Register ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<OrderListViewModel>();

        return builder.Build();
    }
}

// LoginViewModel.cs
public class LoginViewModel : ObservableObject
{
    private readonly BakersMateSDK _sdk;

    public LoginViewModel(BakersMateSDK sdk)
    {
        _sdk = sdk;
    }

    [RelayCommand]
    async Task LoginAsync()
    {
        var result = await _sdk.Auth.LoginAsync(new LoginRequest
        {
            Email = Email,
            Password = Password
        });

        if (result.Success)
        {
            // Navigate to home
            await Shell.Current.GoToAsync("///home");
        }
        else
        {
            // Show error
            await Application.Current.MainPage.DisplayAlert(
                "Error",
                result.Errors?.FirstOrDefault() ?? "Login failed",
                "OK"
            );
        }
    }
}
```

---

**End of Architecture Document**
