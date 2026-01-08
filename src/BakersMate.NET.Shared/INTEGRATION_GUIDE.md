# BakersMate .NET Shared Library - Integration Guide

## Overview

The BakersMate .NET shared library provides a cross-platform SDK for authentication, order management, product management, and capacity management. Unlike Kotlin Multiplatform which produces platform-specific binaries (AAR for Android, Framework for iOS), the .NET approach uses a single .NET Standard 2.1 library that can be consumed by any .NET platform.

## Architecture

```
BakersMate.Core (netstandard2.1)
├── Models (DTOs)
├── Services (Business Logic)
├── Network (HTTP Client)
├── Interfaces (Platform Abstractions)
└── Data (System Ingredients)

Platform Apps Reference Core + Implement ISecureStorage
├── Android App → Uses Core + Android.Storage.SecureStorage
├── iOS App → Uses Core + iOS.Storage.SecureStorage
└── MAUI App → Uses Core + MAUI SecureStorage
```

## Distribution Model

### Core Library
- **Package**: BakersMate.Core (NuGet)
- **Target**: .NET Standard 2.1
- **Consumers**: Android, iOS, MAUI, Desktop, Web
- **Location**: `BakersMate.Core/bin/Debug/BakersMate.Core.1.0.0.nupkg`

### Platform Implementations
Platform-specific code (like `ISecureStorage` implementations) should be added directly to your consuming application, not distributed as separate binaries.

## Integration Instructions

### 1. .NET MAUI Application

```xml
<!-- In your .csproj -->
<ItemGroup>
  <ProjectReference Include="..\..\BakersMate.NET.Shared\BakersMate.Core\BakersMate.Core.csproj" />
</ItemGroup>
```

```csharp
// Implement ISecureStorage using MAUI's SecureStorage
using BakersMate.Core.Interfaces;
using BakersMate.Core.Models.Authentication;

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

    public async Task SaveUserAsync(User user)
    {
        var json = JsonSerializer.Serialize(user);
        await SecureStorage.SetAsync("user_data", json);
    }

    public async Task<User?> GetUserAsync()
    {
        var json = await SecureStorage.GetAsync("user_data");
        if (string.IsNullOrEmpty(json)) return null;
        return JsonSerializer.Deserialize<User>(json);
    }

    public async Task ClearAsync()
    {
        SecureStorage.Remove("auth_token");
        SecureStorage.Remove("user_data");
        await Task.CompletedTask;
    }
}

// Initialize SDK in MauiProgram.cs
builder.Services.AddSingleton<ISecureStorage, MauiSecureStorage>();
builder.Services.AddSingleton(sp => new BakersMateSDK(
    "https://api.bakersmate.com",
    sp.GetRequiredService<ISecureStorage>()
));
```

### 2. Native Android Application

**Reference the Core library:**
```xml
<ItemGroup>
  <ProjectReference Include="..\..\BakersMate.NET.Shared\BakersMate.Core\BakersMate.Core.csproj" />
</ItemGroup>
```

**Copy the SecureStorage implementation into your Android project:**
```csharp
// Storage/SecureStorage.cs in your Android app
using Android.Content;
using BakersMate.Core.Interfaces;
using BakersMate.Core.Models.Authentication;
using System.Text.Json;

namespace YourApp.Android.Storage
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
                PropertyNameCaseInsensitive = true,
                WriteIndented = false
            };
        }

        public Task SaveTokenAsync(string token)
        {
            var editor = _prefs.Edit();
            editor?.PutString(KeyToken, token);
            editor?.Apply();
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
            editor?.PutString(KeyUser, json);
            editor?.Apply();
            return Task.CompletedTask;
        }

        public Task<User?> GetUserAsync()
        {
            var json = _prefs.GetString(KeyUser, null);
            if (string.IsNullOrEmpty(json)) return Task.FromResult<User?>(null);

            try
            {
                var user = JsonSerializer.Deserialize<User>(json, _jsonOptions);
                return Task.FromResult(user);
            }
            catch (JsonException)
            {
                return Task.FromResult<User?>(null);
            }
        }

        public Task ClearAsync()
        {
            var editor = _prefs.Edit();
            editor?.Clear();
            editor?.Apply();
            return Task.CompletedTask;
        }
    }
}
```

**Initialize in your MainActivity:**
```csharp
public class MainActivity : Activity
{
    private BakersMateSDK _sdk;

    protected override void OnCreate(Bundle savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var storage = new YourApp.Android.Storage.SecureStorage(this);
        _sdk = new BakersMateSDK("https://api.bakersmate.com", storage);

        // Use the SDK
        _ = LoginAsync();
    }

    private async Task LoginAsync()
    {
        var response = await _sdk.Auth.LoginAsync(new LoginRequest
        {
            Email = "user@example.com",
            Password = "password"
        });

        if (response.Success)
        {
            var orders = await _sdk.Orders.GetOrdersAsync();
            // Handle orders...
        }
    }
}
```

### 3. Native iOS Application

**Reference the Core library:**
```xml
<ItemGroup>
  <ProjectReference Include="..\..\BakersMate.NET.Shared\BakersMate.Core\BakersMate.Core.csproj" />
</ItemGroup>
```

**Copy the SecureStorage implementation into your iOS project:**
```csharp
// Storage/SecureStorage.cs in your iOS app
using Foundation;
using BakersMate.Core.Interfaces;
using BakersMate.Core.Models.Authentication;
using System.Text.Json;

namespace YourApp.iOS.Storage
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
                PropertyNameCaseInsensitive = true,
                WriteIndented = false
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
            return Task.FromResult(string.IsNullOrEmpty(token) ? null : token);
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
            if (string.IsNullOrEmpty(json)) return Task.FromResult<User?>(null);

            try
            {
                var user = JsonSerializer.Deserialize<User>(json, _jsonOptions);
                return Task.FromResult(user);
            }
            catch (JsonException)
            {
                return Task.FromResult<User?>(null);
            }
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

**Initialize in your AppDelegate:**
```csharp
[Register("AppDelegate")]
public class AppDelegate : UIApplicationDelegate
{
    private BakersMateSDK _sdk;

    public override bool FinishedLaunching(UIApplication application, NSDictionary launchOptions)
    {
        var storage = new YourApp.iOS.Storage.SecureStorage();
        _sdk = new BakersMateSDK("https://api.bakersmate.com", storage);

        return true;
    }
}
```

## Usage Examples

### Authentication
```csharp
// Register
var registerResponse = await sdk.Auth.RegisterAsync(new RegisterRequest
{
    Email = "baker@example.com",
    Password = "SecurePassword123!"
});

// Login
var loginResponse = await sdk.Auth.LoginAsync(new LoginRequest
{
    Email = "baker@example.com",
    Password = "SecurePassword123!"
});

// Check authentication status
if (sdk.Auth.IsAuthenticated)
{
    var currentUser = sdk.Auth.CurrentUser;
    Console.WriteLine($"Logged in as: {currentUser?.Email}");
}

// Listen for auth changes
sdk.Auth.CurrentUserChanged += (sender, user) =>
{
    if (user != null)
        Console.WriteLine($"User logged in: {user.Email}");
    else
        Console.WriteLine("User logged out");
};

// Logout
await sdk.Auth.LogoutAsync();
```

### Orders
```csharp
// Get all orders
var ordersResponse = await sdk.Orders.GetOrdersAsync();
if (ordersResponse.Success)
{
    foreach (var order in ordersResponse.Data)
    {
        Console.WriteLine($"Order: {order.ProductName} - {order.Status}");
    }
}

// Create order
var createResponse = await sdk.Orders.CreateOrderAsync(new CreateOrderRequest
{
    ProductId = productId,
    Quantity = 2,
    DueDate = DateTime.Now.AddDays(3)
});

// Update order status
await sdk.Orders.StartOrderAsync(orderId);
await sdk.Orders.CompleteOrderAsync(orderId);
await sdk.Orders.CancelOrderAsync(orderId);
```

### Products
```csharp
// Get all products
var productsResponse = await sdk.Products.GetProductsAsync();

// Search products
var searchResponse = await sdk.Products.SearchProductsAsync("sourdough");

// Get product details
var productResponse = await sdk.Products.GetProductByIdAsync(productId);
if (productResponse.Success)
{
    var product = productResponse.Data;
    Console.WriteLine($"Product: {product.Name}");
    foreach (var ingredient in product.Ingredients)
    {
        Console.WriteLine($"  - {ingredient.IngredientName}: {ingredient.QuantityInGrams}g");
    }
}

// Create product
var createResponse = await sdk.Products.CreateProductAsync(new CreateProductRequest
{
    Name = "Artisan Sourdough",
    Description = "Classic sourdough bread",
    Ingredients = new List<CreateProductIngredientRequest>
    {
        new CreateProductIngredientRequest
        {
            IngredientId = "flour-bread",
            QuantityInGrams = 500
        },
        new CreateProductIngredientRequest
        {
            IngredientId = "liquid-water",
            QuantityInGrams = 350
        }
    },
    Steps = new List<CreateProductStepRequest>
    {
        new CreateProductStepRequest
        {
            Instruction = "Mix flour and water",
            OrderNumber = 1
        }
    }
});

// Access system ingredients
var ingredientsResponse = await sdk.Products.GetSystemIngredientsAsync();
// Or use the static data
var allIngredients = SystemIngredients.AllIngredients;
var flourIngredients = SystemIngredients.GetByCategory("Flour");
```

### Capacity
```csharp
// Get capacity settings
var capacityResponse = await sdk.Capacity.GetCapacityAsync();

// Update capacity
var updateResponse = await sdk.Capacity.UpdateCapacityAsync(new UserCapacityRequest
{
    MaxOrders = 10,
    MaxProductionPerDay = 50,
    Notes = "Weekend capacity reduced"
});

// Update specific fields
await sdk.Capacity.UpdateCapacityFieldsAsync(maxOrders: 15);

// Check remaining capacity
var remainingResponse = await sdk.Capacity.GetRemainingCapacityAsync();
```

## Building the Core Library

To build and package the Core library:

```bash
cd src/BakersMate.NET.Shared/BakersMate.Core
dotnet build -c Release
dotnet pack -c Release
```

The NuGet package will be created at:
```
bin/Release/BakersMate.Core.1.0.0.nupkg
```

## Security Notes

The reference implementations use:
- **Android**: `SharedPreferences` (consider upgrading to `EncryptedSharedPreferences` for production)
- **iOS**: `NSUserDefaults` (consider upgrading to iOS Keychain for production)
- **MAUI**: Built-in `SecureStorage` (recommended)

For production apps, enhance the `ISecureStorage` implementations with proper encryption and secure storage mechanisms.

## Summary

The .NET approach differs from Kotlin Multiplatform:
- ✅ Single .NET Standard 2.1 Core library works everywhere
- ✅ Platform-specific code is minimal and added to consuming apps
- ✅ No need to build separate AAR/Framework files
- ✅ Standard NuGet package distribution
- ✅ Easier to maintain and update
