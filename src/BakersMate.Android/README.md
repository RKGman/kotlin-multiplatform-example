# BakersMate Android App

Native Android application for BakersMate bakery management system, built with Jetpack Compose and Kotlin Multiplatform.

## Overview

This is a native Android app that demonstrates Milestone 4 of the Kotlin Multiplatform integration strategy. It uses the shared `BakersMate.Kotlin.Shared` library (AAR) to provide cross-platform business logic while maintaining a native Android UI experience.

### Key Features

- **Jetpack Compose UI** - Modern declarative UI with Material Design 3
- **Kotlin Multiplatform SDK** - Shared business logic via AAR artifact
- **MVVM Architecture** - Clean separation of concerns
- **Koin Dependency Injection** - Lightweight DI framework
- **Jetpack Navigation** - Type-safe navigation with Compose
- **Reactive State Management** - StateFlow and Compose state

### Technology Stack

- **Kotlin 2.0** with Compose Compiler Plugin
- **Jetpack Compose BOM 2024.06.00** - UI framework
- **Koin 3.5.3** - Dependency injection
- **Kotlin Coroutines** - Async operations
- **Ktor Client** - HTTP networking (from shared library)
- **Material 3** - Design system

## Prerequisites

- **Android Studio** Hedgehog (2023.1.1) or newer
- **Android SDK** API 24+ (minimum), API 34 (target)
- **JDK 8** or higher
- **Gradle 8.0+** (included via wrapper)

## Project Setup

### 1. Clone and Open Project

```bash
cd bakers-mate/src/BakersMate.Android
```

Open this directory in Android Studio (not the root `bakers-mate` directory).

### 2. Build the Shared Kotlin AAR

Before running the Android app, you must build the Kotlin Multiplatform shared library:

```bash
cd ../BakersMate.Kotlin.Shared
./gradlew assembleRelease
```

This generates: `build/outputs/aar/BakersMate.Shared-release.aar`

### 3. Sync Gradle

In Android Studio:
- File → Sync Project with Gradle Files
- Wait for dependencies to download

### 4. Configure API Endpoint

The app is configured to connect to the BakersMate API. You can run against:
- **Production**: `https://bakersmate-api.azurewebsites.net`
- **Local Development**: See quickstart below

## Quickstart: Debug Against Local API

### Understanding Android Emulator Networking

**IMPORTANT**: The Android emulator runs in a virtual environment with its own network stack. When your app tries to connect to `localhost` or `127.0.0.1`, it refers to the *emulator itself*, not your host machine.

To access services running on your host machine (like Azure Functions running locally), use:

```
http://10.0.2.2:<port>
```

This special IP address (`10.0.2.2`) is an alias that the Android emulator uses to route to your host machine's `localhost`.

### Step-by-Step Local Development Setup

#### 1. Start Your Local Azure Functions API

```bash
cd bakers-mate/src/BakersMate.Functions
func start --port 7031
```

Verify it's running by visiting: `http://localhost:7031/api/health` (from your browser)

#### 2. Configure Android App to Use Local API

Edit `app/src/main/java/com/bakersmate/android/di/AppModule.kt`:

```kotlin
// BakersMate SDK (from Kotlin Multiplatform shared library)
single {
    BakersMateSDK(
        baseUrl = "http://10.0.2.2:7031",  // Points to localhost:7031 on host machine
        storage = get()
    )
}
```

**Common Port Mappings**:
- `http://10.0.2.2:7031` → `localhost:7031` (Azure Functions)
- `http://10.0.2.2:5000` → `localhost:5000` (ASP.NET API)
- `http://10.0.2.2:3000` → `localhost:3000` (Node.js dev server)

#### 3. Rebuild and Run

1. **Sync Gradle**: File → Sync Project with Gradle Files
2. **Clean Build**: Build → Clean Project
3. **Run**: Click the Run button (▶️) or press `Shift + F10`

#### 4. Verify Connection

In Logcat (Alt + 6), you should see:
```
[ApiClient] Making POST request to http://10.0.2.2:7031/api/auth/login
```

If you see connection errors, verify:
- Azure Functions is running on port 7031
- Windows Firewall isn't blocking port 7031
- The API is configured to accept requests from `127.0.0.1`

### Switching Back to Production

To use the production API, update `AppModule.kt`:

```kotlin
single {
    BakersMateSDK(
        baseUrl = "https://bakersmate-api.azurewebsites.net",
        storage = get()
    )
}
```

## Building the App

### Debug Build (Development)

```bash
./gradlew assembleDebug
```

Output: `app/build/outputs/apk/debug/app-debug.apk`

### Release Build (Production)

```bash
./gradlew assembleRelease
```

Output: `app/build/outputs/apk/release/app-release-unsigned.apk`

## Running the App

### From Android Studio

1. **Select Device**: Choose an emulator or connected device from the dropdown
2. **Run**: Click ▶️ or press `Shift + F10`

### Recommended Emulator Setup

- **Device**: Pixel 5 or Pixel 6
- **API Level**: 34 (Android 14)
- **ABI**: x86_64 (for Intel/AMD) or arm64-v8a (for Apple Silicon Macs)

### From Command Line

```bash
# Install to connected device/emulator
./gradlew installDebug

# Run the app
adb shell am start -n com.bakersmate.android/.ui.MainActivity
```

## Project Structure

```
BakersMate.Android/
├── app/
│   ├── src/main/
│   │   ├── java/com/bakersmate/android/
│   │   │   ├── BakersMateApplication.kt      # App entry point
│   │   │   ├── di/
│   │   │   │   └── AppModule.kt               # Koin DI configuration
│   │   │   ├── navigation/
│   │   │   │   └── NavGraph.kt                # Navigation routes
│   │   │   ├── ui/
│   │   │   │   ├── MainActivity.kt            # Main activity
│   │   │   │   ├── theme/                     # Compose theme
│   │   │   │   ├── auth/                      # Login/Register screens
│   │   │   │   ├── dashboard/                 # Dashboard screen
│   │   │   │   ├── orders/                    # Order management
│   │   │   │   ├── products/                  # Product browsing
│   │   │   │   └── capacity/                  # Capacity settings
│   │   │   └── viewmodel/                     # ViewModels (by feature)
│   │   ├── res/                               # Android resources
│   │   └── AndroidManifest.xml
│   └── build.gradle.kts                       # App-level Gradle config
├── build.gradle.kts                           # Project-level Gradle config
├── settings.gradle.kts                        # Gradle settings
└── README.md                                  # This file
```

## Debugging

### Viewing Logs

1. **Open Logcat**: View → Tool Windows → Logcat (or `Alt + 6`)
2. **Filter by Package**: Select `com.bakersmate.android`
3. **Filter by Level**: Choose "Error" to see only errors

### Common Log Filters

```
# All errors in the app
level:error package:com.bakersmate

# Koin dependency injection logs
tag:Koin

# Network/API logs
tag:ApiClient OR ktor

# View model logs
tag:LoginViewModel OR tag:OrderListViewModel
```

### Adding Custom Logs

```kotlin
import android.util.Log

Log.d("BakersMate", "Debug message")
Log.e("BakersMate", "Error: ${exception.message}")
Log.i("BakersMate", "Info message")
```

## Implemented Features

### Authentication
- ✅ User login with email/password
- ✅ User registration
- ✅ Token-based authentication via Kotlin SDK
- ✅ Secure storage using Android SharedPreferences

### Orders
- ✅ View all orders
- ✅ Display order details (customer, product, quantity, status)
- ✅ Pull-to-refresh functionality
- ✅ Error handling and retry logic

### Products
- ✅ Browse product catalog
- ✅ View product details
- ✅ Product categories and yield information

### Capacity
- ✅ View bakery capacity settings
- ✅ Display working hours and equipment info

### Dashboard
- ✅ Central navigation hub
- ✅ Quick access to all features
- ✅ Logout functionality

## Architecture

This app follows **MVVM (Model-View-ViewModel)** architecture:

### Layers

1. **UI Layer** (Composables)
   - Jetpack Compose screens
   - Reactive UI based on ViewModel state
   - Navigation handling

2. **ViewModel Layer**
   - Business logic coordination
   - State management with StateFlow
   - Coroutine-based async operations

3. **Data Layer** (Kotlin Multiplatform SDK)
   - API communication via Ktor
   - Data models and DTOs
   - Secure storage abstraction

### Dependency Flow

```
UI (Composables)
    ↓ observes StateFlow
ViewModels
    ↓ uses
BakersMateSDK (from AAR)
    ↓ calls
API Services (AuthService, OrderService, etc.)
    ↓ uses
Ktor HTTP Client
    ↓ calls
BakersMate Azure Functions API
```

## Troubleshooting

### Build Errors

**Error**: `BakersMate.Shared-release.aar not found`

**Solution**: Build the shared library first:
```bash
cd ../BakersMate.Kotlin.Shared
./gradlew assembleRelease
```

**Error**: `SDK location not found`

**Solution**: Android Studio should auto-generate `local.properties`. If not, create it:
```properties
sdk.dir=C:\\Users\\YourUsername\\AppData\\Local\\Android\\Sdk
```

### Runtime Errors

**Error**: `Unable to connect to localhost:7031`

**Solution**: Use `10.0.2.2` instead of `localhost` in `AppModule.kt`

**Error**: `No definition found for class X` (Koin error)

**Solution**: Check that all dependencies are defined in `AppModule.kt`

### Emulator Issues

**Error**: Emulator won't start

**Solution**:
- Ensure virtualization is enabled in BIOS
- Try a different API level (e.g., API 30 instead of 34)
- Increase emulator RAM in AVD settings

## Testing

### Running Tests

```bash
# Unit tests
./gradlew test

# Instrumented tests (requires emulator/device)
./gradlew connectedAndroidTest
```

### Manual Testing Checklist

- [ ] Login with valid credentials
- [ ] Login with invalid credentials (verify error handling)
- [ ] Register new user
- [ ] View orders list
- [ ] Navigate between screens
- [ ] Logout and verify redirect to login

## Next Steps (Milestone 5)

The following features are planned for Milestone 5:

- [ ] Order creation/editing
- [ ] Order status management
- [ ] Product detail views with ingredients
- [ ] Capacity settings editing
- [ ] Enhanced error handling and offline support
- [ ] Pull-to-refresh on all lists
- [ ] Search and filtering

## Related Documentation

- [Kotlin Multiplatform Shared Library](../BakersMate.Kotlin.Shared/README.md)
- [KOTLIN_ADVANCED_MILESTONES.md](../../Documents/POC/KOTLIN_ADVANCED_MILESTONES.md)
- [Azure Functions API](../BakersMate.Functions/README.md)

## Contributing

When making changes:

1. Follow Kotlin coding conventions
2. Use Material 3 components
3. Maintain MVVM architecture
4. Add logging for debugging
5. Test on multiple API levels (24, 30, 34)

## License

Copyright © 2026 BakersMate. All rights reserved.
