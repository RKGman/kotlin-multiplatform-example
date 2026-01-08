# .NET Standard Shared API Library - Milestones

## Project Overview
Create a .NET Standard shared library that can be consumed by:
- **Native Android applications** (via Xamarin.Android / .NET for Android)
- **Native iOS applications** (via Xamarin.iOS / .NET for iOS)
- **.NET MAUI applications** (cross-platform mobile apps)

This library focuses on **mobile-native artifacts** only. The existing Angular web app will continue to use its current TypeScript services (not shared with this library).

This includes all API domains: Authentication, Orders, Products, and User Capacity.

## Current State (as of December 31, 2024)
- Project not yet started
- Planning to prove out .NET approach as alternative to Kotlin Multiplatform
- Will implement same functionality as Kotlin Multiplatform SDK

## .NET Architecture Comparison to Kotlin

| Aspect | Kotlin Multiplatform | .NET Standard + Platforms |
|--------|---------------------|--------------------------|
| **Shared Code** | commonMain (expect/actual) | .NET Standard (interfaces) |
| **Platform Code** | androidMain, iosMain | .Android, .iOS projects |
| **Abstraction** | Compile-time (expect/actual) | Runtime (dependency injection) |
| **Android Artifact** | .aar | .dll (NuGet) |
| **iOS Artifact** | .framework / .xcframework | .framework |
| **MAUI Support** | ❌ No | ✅ Yes (native support) |
| **Distribution** | Maven, CocoaPods | NuGet |
| **Build Tool** | Gradle | MSBuild / dotnet CLI |

**Key Advantage for Mobile**: .NET MAUI allows you to build a single app that runs on Android and iOS using the same shared library, while Kotlin requires separate Android and iOS apps.

---

## Solution Structure

```
BakersMate.Shared/
├── BakersMate.Core/                 # .NET Standard 2.1 - Shared code (80-90%)
│   ├── Models/                      # DTOs (User, Order, Product, etc.)
│   ├── Services/                    # Services (AuthService, OrderService, etc.)
│   ├── Interfaces/                  # Platform abstractions (ISecureStorage, etc.)
│   ├── Network/                     # HTTP client wrapper
│   └── BakersMate.Core.csproj
├── BakersMate.Android/              # Android-specific (5-10%)
│   ├── Storage/                     # SecureStorage (SharedPreferences)
│   └── BakersMate.Android.csproj
├── BakersMate.iOS/                  # iOS-specific (5-10%)
│   ├── Storage/                     # SecureStorage (NSUserDefaults/Keychain)
│   └── BakersMate.iOS.csproj
├── BakersMate.Tests/                # Unit tests
│   └── BakersMate.Tests.csproj
└── BakersMate.Shared.sln            # Solution file
```

**MAUI Integration**: .NET MAUI apps can directly reference **BakersMate.Core** and use built-in platform services. The platform-specific projects (Android/iOS) are for native Xamarin apps only.

---

## Milestone 1: Project Setup and Configuration
**Goal**: Create solution structure with all project files

### Tasks
- [ ] Create solution file `BakersMate.Shared.sln`
- [ ] Create `BakersMate.Core` project (.NET Standard 2.1 or .NET 8)
- [ ] Create `BakersMate.Android` project (net8.0-android) - for native Xamarin.Android
- [ ] Create `BakersMate.iOS` project (net8.0-ios) - for native Xamarin.iOS
- [ ] Create `BakersMate.Tests` project (xUnit)
- [ ] Add project references (platform projects reference Core)
- [ ] Create `Directory.Build.props` for shared properties
- [ ] Configure NuGet package metadata
- [ ] Set up version management (1.0.0)
- [ ] Create .gitignore for .NET projects

**Note on MAUI**: .NET MAUI apps will reference `BakersMate.Core` directly and use MAUI's built-in `SecureStorage` API. The platform-specific projects are only needed for native Xamarin apps.

**Success Criteria**: Solution builds successfully with all projects, NuGet restore works

---

## Milestone 2: Complete DTO Layer for All Domains
**Goal**: Define all shared data models in BakersMate.Core

### Tasks
- [ ] Complete Authentication DTOs
  - [ ] LoginRequest, LoginResponse
  - [ ] RegisterRequest, RegisterResponse
  - [ ] ForgotPasswordRequest, ForgotPasswordResponse
  - [ ] ResetPasswordRequest, ResetPasswordResponse
  - [ ] User model
  - [ ] LogoutResponse model
- [ ] Create Order DTOs
  - [ ] Order model
  - [ ] OrderStatus enum
  - [ ] CreateOrderRequest
  - [ ] UpdateOrderRequest
- [ ] Create Product DTOs
  - [ ] Product model (list view)
  - [ ] ProductDetail model (detail view)
  - [ ] CreateProductRequest
  - [ ] Ingredient model
  - [ ] ProductIngredient model
  - [ ] CreateProductIngredient
  - [ ] ProductStep model
  - [ ] CreateProductStepRequest
- [ ] Create Capacity DTOs
  - [ ] UserCapacityRequest
  - [ ] UserCapacityResponse
- [ ] Create Common DTOs
  - [ ] ApiResponse<T> wrapper
  - [ ] Error handling models
- [ ] Add JSON serialization attributes (System.Text.Json)

**Implementation Details**:
- Location: `BakersMate.Core/Models/`
- Use C# 11+ features (record types, init properties, required members)
- Add JsonPropertyName attributes for API compatibility
- Use nullable reference types

**Success Criteria**: All request/response models match the API contract and Kotlin models

---

## Milestone 3: Add HTTP Client Infrastructure
**Goal**: Set up shared HTTP networking capabilities

### Tasks
- [ ] Add required NuGet packages to BakersMate.Core
  - [ ] System.Net.Http.Json (for JSON serialization)
  - [ ] Microsoft.Extensions.Http (for HttpClient factory)
- [ ] Create ApiClient class in BakersMate.Core
- [ ] Implement HTTP methods:
  - [ ] GetAsync<T>(string endpoint)
  - [ ] PostAsync<T>(string endpoint, object body)
  - [ ] PutAsync<T>(string endpoint, object body)
  - [ ] PatchAsync<T>(string endpoint)
  - [ ] DeleteAsync<T>(string endpoint)
- [ ] Add automatic token injection mechanism
- [ ] Add error handling wrapper
- [ ] Configure JSON serialization options
- [ ] Add request/response logging (optional)

**Implementation Details**:
- Use HttpClient (platform-agnostic)
- Token injection via ITokenProvider interface
- Error handling returns ApiResponse<T> wrapper
- Support for query parameters

**Success Criteria**: HTTP client can make all types of requests with automatic authentication

---

## Milestone 4: Implement Platform Abstractions (Interfaces)
**Goal**: Define interfaces for platform-specific functionality

### Tasks
- [ ] Create ISecureStorage interface in BakersMate.Core
  - [ ] Task SaveTokenAsync(string token)
  - [ ] Task<string?> GetTokenAsync()
  - [ ] Task SaveUserAsync(User user)
  - [ ] Task<User?> GetUserAsync()
  - [ ] Task ClearAsync()
- [ ] Create ITokenProvider interface
  - [ ] Task<string?> GetTokenAsync()
- [ ] Implement SecureStorage for Android (SharedPreferences)
- [ ] Implement SecureStorage for iOS (NSUserDefaults)
- [ ] Implement SecureStorage for Web (localStorage via JSInterop)

**Implementation Details**:
- Android: `BakersMate.Android/Storage/SecureStorage.cs`
  - Uses SharedPreferences
  - Preferences file: "bakersmate_secure_storage"
  - Future enhancement: Use EncryptedSharedPreferences
- iOS: `BakersMate.iOS/Storage/SecureStorage.cs`
  - Uses NSUserDefaults
  - Future enhancement: Use iOS Keychain
- Web: `BakersMate.Web/Storage/SecureStorage.cs`
  - Uses localStorage via IJSRuntime
  - Requires JSInterop

**Success Criteria**: Token and user data can be securely stored and retrieved on all platforms

---

## Milestone 5: Create AuthService
**Goal**: Implement authentication service with all API operations

### Tasks
- [ ] Create AuthService class in BakersMate.Core
- [ ] Implement register() method
- [ ] Implement login() method
- [ ] Implement logout() method
- [ ] Implement forgotPassword() method
- [ ] Implement resetPassword() method
- [ ] Add INotifyPropertyChanged or Observable pattern for CurrentUser
  - [ ] Consider using ReactiveUI for cross-platform observables
  - [ ] Or use simple event-based pattern
- [ ] Add IsAuthenticated property
- [ ] Implement automatic token storage on successful auth
- [ ] Implement auth data clearing on logout
- [ ] Add proper error handling and mapping

**Implementation Details**:
- File: `BakersMate.Core/Services/AuthService.cs`
- Constructor injection: ApiClient, ISecureStorage
- State management options:
  1. INotifyPropertyChanged for WPF/MAUI
  2. ReactiveUI for advanced scenarios
  3. Simple event-based (CurrentUserChanged event)
- Automatic persistence: Token and user data saved to ISecureStorage
- Helper methods: GetCurrentToken(), GetCurrentUser(), RefreshUser()

**Success Criteria**: All auth operations work and match Kotlin AuthService behavior

---

## Milestone 6: Create OrderService
**Goal**: Implement order management service with CRUD and status operations

### Tasks
- [ ] Create OrderService class in BakersMate.Core
- [ ] Implement GetAllOrdersAsync(string? searchQuery) method
- [ ] Implement GetOrderByIdAsync(string orderId) method
- [ ] Implement CreateOrderAsync(CreateOrderRequest request) method
- [ ] Implement UpdateOrderAsync(string orderId, UpdateOrderRequest request) method
- [ ] Implement StartOrderAsync(string orderId) method - PATCH to /inprogress
- [ ] Implement MarkOrderAsCompleteAsync(string orderId) method - PATCH to /complete
- [ ] Implement CancelOrderAsync(string orderId) method - PATCH to /cancel
- [ ] Implement RevertToPendingAsync(string orderId) method - PATCH to /pending
- [ ] Implement DeleteOrderAsync(string orderId) method
- [ ] Add automatic token injection (via ApiClient)
- [ ] Add proper error handling (ApiResponse wrapper)

**Implementation Details**:
- File: `BakersMate.Core/Services/OrderService.cs`
- Constructor injection: ApiClient
- CRUD operations: GetAll, GetById, Create, Update, Delete
- Status operations: Start, Complete, Cancel, RevertToPending
- Search functionality: Optional search query parameter
- Automatic authentication: Uses ApiClient's token injection

**Success Criteria**: All order operations work and match Kotlin OrderService behavior

---

## Milestone 7: Create ProductService
**Goal**: Implement product management service with CRUD and filtering

### Tasks
- [ ] Create ProductService class in BakersMate.Core
- [ ] Implement GetAllProductsAsync(string? search, string? category, bool? isActive) method
- [ ] Implement GetProductByIdAsync(string productId) method
- [ ] Implement CreateProductAsync(CreateProductRequest request) method
- [ ] Implement UpdateProductAsync(string productId, CreateProductRequest request) method
- [ ] Implement DuplicateProductAsync(string productId) method
- [ ] Implement DeleteProductAsync(string productId) method
- [ ] Implement UpdateProductStatusAsync(string productId, bool isActive) method
- [ ] Create SystemIngredients static class
- [ ] Migrate SYSTEM_INGREDIENTS data from Kotlin to C# (152 ingredients)
- [ ] Implement GetAllIngredients() method (returns local data, no API call)
- [ ] Add automatic token injection (via ApiClient)
- [ ] Add proper error handling (ApiResponse wrapper)

**Implementation Details**:
- File: `BakersMate.Core/Services/ProductService.cs`
- File: `BakersMate.Core/Data/SystemIngredients.cs`
- Constructor injection: ApiClient
- CRUD operations: GetAll, GetById, Create, Update, Delete
- Special operations: Duplicate, UpdateStatus
- Advanced filtering: search, category, isActive
- Local ingredient data: 152 ingredients across 9 categories
- Helper methods: GetByCategory(), GetAllCategories()

**Success Criteria**: All product operations work and match Kotlin ProductService behavior

---

## Milestone 8: Create CapacityService
**Goal**: Implement user capacity management service

### Tasks
- [ ] Create CapacityService class in BakersMate.Core
- [ ] Implement GetUserCapacityAsync() method
- [ ] Implement SaveUserCapacityAsync(UserCapacityRequest request) method
- [ ] Add automatic token injection (via ApiClient)
- [ ] Add proper error handling (ApiResponse wrapper)

**Implementation Details**:
- File: `BakersMate.Core/Services/CapacityService.cs`
- Constructor injection: ApiClient
- Operations: GetUserCapacity, SaveUserCapacity
- Simple GET and POST operations

**Success Criteria**: All capacity operations work and match Kotlin CapacityService behavior

---

## Milestone 9: Create Unified SDK
**Goal**: Provide single entry point for all services

### Tasks
- [ ] Create BakersMateSDK class in BakersMate.Core
- [ ] Accept configuration (baseUrl, ISecureStorage, logging)
- [ ] Initialize shared ApiClient
- [ ] Expose AuthService instance
- [ ] Expose OrderService instance
- [ ] Expose ProductService instance
- [ ] Expose CapacityService instance
- [ ] Ensure AuthService provides token to ApiClient
- [ ] Add cleanup/Dispose methods (IDisposable)
- [ ] Create factory methods for common configurations
- [ ] Add dependency injection extension methods (optional)

**Implementation Details**:
- File: `BakersMate.Core/BakersMateSDK.cs`
- Configuration: baseUrl, ISecureStorage, enableLogging flag
- Shared ApiClient instance with automatic token injection
- All services exposed as public properties
- Token provider: Reads from ISecureStorage on each request
- Implements IDisposable for cleanup
- Version: 1.0.0-SNAPSHOT

**Example Usage (Android)**:
```csharp
var sdk = new BakersMateSDK(
    baseUrl: "https://api.bakersmate.com",
    storage: new SecureStorage(context),
    enableLogging: true
);

var loginResponse = await sdk.Auth.LoginAsync(new LoginRequest {
    Email = email,
    Password = password
});
```

**Example Usage (iOS)**:
```csharp
var sdk = new BakersMateSDK(
    baseUrl: "https://api.bakersmate.com",
    storage: new SecureStorage(),
    enableLogging: true
);

var orders = await sdk.Orders.GetAllOrdersAsync();
```

**Success Criteria**: Single SDK initialization provides access to all services with shared authentication

---

## Milestone 10: Build and Package Android Artifacts
**Goal**: Generate .aar or NuGet package for Android

### Tasks
- [ ] Configure BakersMate.Android project for packaging
  - [ ] Set TargetFramework to net8.0-android
  - [ ] Set SupportedOSPlatformVersion to 24.0 (Android 7.0)
  - [ ] Configure NuGet package properties
- [ ] Add Android-specific dependencies (if needed)
- [ ] Build release configuration
- [ ] Generate NuGet package (.nupkg)
- [ ] Test importing into Android test app
- [ ] Document integration steps

**Build Commands**:
```bash
# Build Android library
dotnet build BakersMate.Android/BakersMate.Android.csproj -c Release

# Create NuGet package
dotnet pack BakersMate.Android/BakersMate.Android.csproj -c Release

# Publish to local NuGet
dotnet nuget push bin/Release/BakersMate.Android.1.0.0.nupkg --source ~/.nuget/local
```

**Output Locations**:
- NuGet package: `BakersMate.Android/bin/Release/BakersMate.Android.1.0.0.nupkg`
- DLL: `BakersMate.Android/bin/Release/net8.0-android/BakersMate.Android.dll`

**Success Criteria**: Android apps can reference and use the library

---

## Milestone 11: Build and Package iOS Artifacts
**Goal**: Generate .framework or NuGet package for iOS

### Tasks
- [ ] Configure BakersMate.iOS project for packaging
  - [ ] Set TargetFramework to net8.0-ios
  - [ ] Set SupportedOSPlatformVersion to 13.0
  - [ ] Configure NuGet package properties
- [ ] Build release configuration (requires macOS)
- [ ] Generate .framework (requires macOS)
- [ ] Generate NuGet package (.nupkg)
- [ ] Test importing into iOS test app (requires macOS)
- [ ] Document integration steps

**Build Commands (macOS only)**:
```bash
# Build iOS library
dotnet build BakersMate.iOS/BakersMate.iOS.csproj -c Release -f net8.0-ios

# Create NuGet package
dotnet pack BakersMate.iOS/BakersMate.iOS.csproj -c Release

# Publish to local NuGet
dotnet nuget push bin/Release/BakersMate.iOS.1.0.0.nupkg --source ~/.nuget/local
```

**Output Locations**:
- NuGet package: `BakersMate.iOS/bin/Release/BakersMate.iOS.1.0.0.nupkg`
- DLL: `BakersMate.iOS/bin/Release/net8.0-ios/BakersMate.iOS.dll`
- Framework: `BakersMate.iOS/bin/Release/net8.0-ios/BakersMate.iOS.framework`

**Success Criteria**: iOS apps can reference and use the library

---

## Milestone 12: Build and Test MAUI Integration
**Goal**: Verify library works in .NET MAUI applications

### Tasks
- [ ] Create sample .NET MAUI app
- [ ] Reference BakersMate.Core NuGet package
- [ ] Implement ISecureStorage using MAUI's SecureStorage
- [ ] Initialize BakersMateSDK in MAUI app
- [ ] Test all services (Auth, Orders, Products, Capacity)
- [ ] Test on Android emulator
- [ ] Test on iOS simulator (requires macOS)
- [ ] Document MAUI integration steps
- [ ] Create dependency injection setup for MAUI

**MAUI Integration Example**:
```csharp
// MauiProgram.cs
builder.Services.AddSingleton<ISecureStorage, MauiSecureStorage>();
builder.Services.AddSingleton(sp => new BakersMateSDK(
    baseUrl: "https://api.bakersmate.com",
    storage: sp.GetRequiredService<ISecureStorage>(),
    enableLogging: true
));

// MauiSecureStorage.cs - Adapter for MAUI's SecureStorage
public class MauiSecureStorage : ISecureStorage
{
    public async Task SaveTokenAsync(string token)
    {
        await SecureStorage.SetAsync("auth_token", token);
    }

    public async Task<string?> GetTokenAsync()
    {
        return await SecureStorage.GetAsync("auth_token");
    }
    // ... other methods
}
```

**Success Criteria**: MAUI app successfully uses the shared library on both Android and iOS

---

## Milestone 13: Documentation and Integration Guides
**Goal**: Create comprehensive documentation for developers

### Tasks
- [ ] Write README.md for BakersMate.Shared solution
- [ ] Document solution structure and architecture
- [ ] Document how to build for each platform
- [ ] Create Android integration guide
  - [ ] NuGet package installation
  - [ ] SDK initialization
  - [ ] Dependency injection setup
  - [ ] Example usage with Xamarin.Android
  - [ ] Example usage with .NET for Android
- [ ] Create iOS integration guide
  - [ ] NuGet package installation
  - [ ] SDK initialization
  - [ ] Example usage with Xamarin.iOS
  - [ ] Example usage with .NET for iOS
- [ ] Create .NET MAUI integration guide
  - [ ] NuGet package installation
  - [ ] SDK initialization
  - [ ] Dependency injection in MAUI
  - [ ] MVVM usage examples
  - [ ] Platform-specific SecureStorage adapter
- [ ] Add XML documentation comments to all public APIs
- [ ] Create API reference documentation
- [ ] Document differences from Kotlin Multiplatform version

**Success Criteria**: Developers can integrate the library following docs alone

---

## Milestone 14: Testing and Validation
**Goal**: Ensure library works reliably across all platforms

### Tasks
- [ ] Write unit tests for all DTOs
- [ ] Write unit tests for all services (Auth, Order, Product, Capacity)
- [ ] Write tests for ApiClient
- [ ] Mock ISecureStorage for testing
- [ ] Create integration tests for API calls (using mock server)
- [ ] Test error scenarios:
  - [ ] Network failures
  - [ ] Invalid credentials
  - [ ] Unauthorized access (expired tokens)
  - [ ] Invalid data
  - [ ] Server errors
- [ ] Test on Android device/emulator
- [ ] Test on iOS device/simulator (requires macOS)
- [ ] Test in Blazor WebAssembly app
- [ ] Performance testing
- [ ] Memory leak testing

**Success Criteria**: 80%+ test coverage, all platforms pass integration tests

---

## Milestone 15: Comparison and Benchmarking
**Goal**: Compare .NET implementation to Kotlin Multiplatform

### Tasks
- [ ] Measure build artifact sizes
  - [ ] Android: Compare .nupkg vs .aar
  - [ ] iOS: Compare .framework sizes
  - [ ] Web: Compare Blazor WASM vs Kotlin/JS
- [ ] Measure build times
- [ ] Compare lines of code
  - [ ] Shared code percentage
  - [ ] Platform-specific code
- [ ] Document API differences
- [ ] Document developer experience differences
- [ ] Create side-by-side code comparison examples
- [ ] Measure runtime performance
  - [ ] Startup time
  - [ ] API call latency
  - [ ] Memory usage
- [ ] Document pros/cons based on actual implementation

**Success Criteria**: Comprehensive comparison document with real metrics

---

## Technical Decisions & Trade-offs

### 1. .NET Standard vs .NET 8
**Decision**: Use .NET Standard 2.1 for Core, .NET 8 for platform projects
**Rationale**:
- .NET Standard 2.1 is widely compatible
- Platform projects can use latest .NET 8 features
- Balances compatibility and modern features

### 2. Dependency Injection vs Static Factory
**Decision**: Support both patterns
**Rationale**:
- DI is preferred for modern .NET apps
- Static factory for simple scenarios
- Flexibility for different app architectures

### 3. State Management: Events vs ReactiveUI
**Decision**: Use simple event-based pattern, optional ReactiveUI
**Rationale**:
- Events are built-in, no extra dependencies
- ReactiveUI can be added later for advanced scenarios
- Keep Core library lightweight

### 4. Blazor vs Pure JavaScript
**Decision**: Accept Blazor limitation for now
**Rationale**:
- .NET can't produce pure JavaScript like Kotlin
- Blazor is the official .NET web story
- For Angular/React, would need separate TypeScript library

### 5. NuGet vs Local Packages
**Decision**: Start with local NuGet feed, migrate to public later
**Rationale**:
- Simpler initial setup
- Can add NuGet.org publishing later
- Private feed for internal use

---

## Dependencies Required

### BakersMate.Core (.NET Standard 2.1)
- System.Net.Http.Json (for JSON serialization)
- Microsoft.Extensions.Http (for HttpClient)
- Newtonsoft.Json or System.Text.Json

### BakersMate.Android (net8.0-android)
- Xamarin.AndroidX.AppCompat (for Context)
- BakersMate.Core (project reference)

### BakersMate.iOS (net8.0-ios)
- BakersMate.Core (project reference)

### BakersMate.Web (net8.0)
- Microsoft.AspNetCore.Components.WebAssembly (for JSInterop)
- BakersMate.Core (project reference)

### BakersMate.Tests (net8.0)
- xUnit
- Moq (for mocking)
- FluentAssertions
- BakersMate.Core (project reference)

---

## Comparison to Kotlin Multiplatform

### Advantages of .NET Approach
- ✅ Leverage existing C# expertise
- ✅ Excellent Visual Studio tooling
- ✅ Mature ecosystem and community
- ✅ Better desktop support (.NET MAUI)
- ✅ Strong dependency injection support
- ✅ Excellent debugging on all platforms

### Disadvantages of .NET Approach
- ❌ Cannot produce pure JavaScript for Angular/React/Vue
- ❌ Larger web bundle size (~2-3MB vs ~200KB)
- ❌ Blazor-only for web (vs universal JS)
- ❌ Slightly larger mobile binaries

### When to Choose .NET
1. Team already knows C#/.NET
2. Web apps are Blazor-only
3. Need desktop support
4. Prefer Microsoft ecosystem

### When to Choose Kotlin
1. Need universal web framework support (Angular/React/Vue)
2. Web bundle size is critical
3. Building public JavaScript SDK
4. Team knows or willing to learn Kotlin

---

## Success Metrics

- [ ] All four services implemented (Auth, Order, Product, Capacity)
- [ ] All platforms build successfully (Android, iOS, Blazor)
- [ ] Code sharing >80% (similar to Kotlin)
- [ ] NuGet packages generated for all platforms
- [ ] Comprehensive documentation complete
- [ ] Unit test coverage >80%
- [ ] At least one test app per platform working end-to-end
- [ ] Performance comparable to Kotlin implementation
- [ ] Complete comparison with Kotlin approach documented

---

## Timeline & Phases

### Phase 1: Foundation (Milestones 1-4)
**Goal**: Set up infrastructure and platform-specific code
- Project setup
- DTOs
- HTTP client
- Platform abstractions (ISecureStorage)

**Estimated Effort**: 2-3 weeks

### Phase 2: Service Implementation (Milestones 5-9)
**Goal**: Build all service layers
- AuthService
- OrderService
- ProductService
- CapacityService
- Unified SDK

**Estimated Effort**: 3-4 weeks

### Phase 3: Build & Package (Milestones 10-12)
**Goal**: Generate artifacts for all platforms
- Android NuGet
- iOS NuGet
- Blazor NuGet

**Estimated Effort**: 1-2 weeks

### Phase 4: Documentation & Testing (Milestones 13-14)
**Goal**: Ensure quality and usability
- Integration guides
- Unit tests
- Platform testing

**Estimated Effort**: 2-3 weeks

### Phase 5: Comparison (Milestone 15)
**Goal**: Compare to Kotlin implementation
- Metrics collection
- Side-by-side comparison
- Final recommendation

**Estimated Effort**: 1 week

**Total Estimated Effort**: 9-13 weeks

Note: Similar to Kotlin timeline, but potentially faster if team already knows C#

---

## Next Immediate Steps

1. Create solution structure with all projects
2. Configure project references and NuGet dependencies
3. Start Milestone 2: Implement DTOs
4. Implement HTTP client infrastructure
5. Create platform-specific storage implementations

**Goal**: Prove out the .NET approach and compare to Kotlin implementation

---

## Open Questions

1. **Android .aar vs NuGet**: Should we also generate .aar files for Android, or is NuGet sufficient?
2. **CocoaPods for iOS**: Should we publish to CocoaPods in addition to NuGet?
3. **Dependency Injection**: Should we require DI, or support both DI and manual instantiation?
4. **ReactiveUI**: Should we include ReactiveUI for state management, or keep it simple?
5. **Target Framework**: Should Core be .NET Standard 2.1 or .NET 8?
6. **Web Support**: Should we also create a separate TypeScript library for Angular/React, or accept Blazor-only limitation?

These will be answered during implementation.
