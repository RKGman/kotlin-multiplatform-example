# BakersMate - Quick Start Guide

Get BakersMate running in **10 minutes**. This guide helps first-time developers set up the development environment and run the application.

## What is BakersMate?

BakersMate is a **cross-platform** baking management system with:
- **Azure Functions API** (.NET 8) - Backend with SQL database
- **Kotlin Multiplatform SDK** - Shared business logic across all platforms
- **Angular Web App** - Browser-based application
- **Android App** - Native mobile application
- **iOS App** - Planned

All client applications share the **same business logic** via Kotlin Multiplatform, ensuring consistency across platforms.

## Prerequisites

Before starting, install these tools:

| Tool | Version | Download |
|------|---------|----------|
| **.NET SDK** | 8.0+ | [Download](https://dotnet.microsoft.com/download/dotnet/8.0) |
| **Azure Functions Core Tools** | 4.x | [Download](https://docs.microsoft.com/azure/azure-functions/functions-run-local) |
| **Node.js** | 18+ | [Download](https://nodejs.org/) |
| **Java JDK** | 11+ | [Download](https://adoptium.net/) |

**Optional:**
- **Android Studio** - For Android development ([Download](https://developer.android.com/studio))
- **Git** - Version control ([Download](https://git-scm.com/))

### Verify Installation

```bash
# Check versions
dotnet --version        # Should be 8.0+
func --version          # Should be 4.x
node --version          # Should be v18+
java -version           # Should be 11+
```

## Quick Start: 3-Step Setup

### Step 1: Start the API Backend

The Azure Functions API is the backend for all client applications.

```bash
cd src/BakersMate.Functions
func start --port 7031
```

**Verify it's running:**
```bash
# Visit in browser or use curl:
curl http://localhost:7031/api/health
```

You should see a health check response. **Keep this terminal running.**

### Step 2: Build the Kotlin Multiplatform SDK

**Why build the SDK?**

The Kotlin SDK contains all business logic, API calls, and data models shared across platforms. Client apps (Angular, Android) depend on compiled artifacts from this SDK:

- **Angular** uses a JavaScript/NPM package (`.js` + `.d.ts` files)
- **Android** uses an Android Archive (`.aar` file)
- **iOS** will use a Framework (planned)

Building the SDK ensures all platforms use the **same logic** for authentication, HTTP requests, and data handling.

**Build the SDK for all platforms:**

```bash
cd ../BakersMate.Kotlin.Shared

# For Angular (JavaScript/NPM package)
./gradlew jsNodeProductionLibraryDistribution

# For Android (AAR artifact)
./gradlew assembleRelease
```

**Build output locations:**
- **JavaScript package:** `build/js/packages/BakersMate.Shared/`
- **Android AAR:** `build/outputs/aar/BakersMate.Shared-release.aar`

### Step 3: Choose Your Platform

Now that the API and SDK are ready, choose a client application to run:

#### Option A: Angular Web App

**Follow the detailed quickstart:** [Angular README → Quickstart](src/BakersMate.Angular/README.md#quickstart-debug-against-local-api)

**Quick summary:**
```bash
cd ../BakersMate.Angular
npm install
npm start
```

Open browser: `http://localhost:4200`

#### Option B: Android App

**Follow the detailed quickstart:** [Android README → Quickstart](src/BakersMate.Android/README.md#quickstart-debug-against-local-api)

**Quick summary:**
1. Open `src/BakersMate.Android` in Android Studio
2. Update `baseUrl` in `AppModule.kt` to `http://10.0.2.2:7031`
3. Sync Gradle files
4. Run on emulator or device

**Note:** Android emulators use `10.0.2.2` to access the host machine's `localhost`.

## Development Workflow

Once set up, here's the typical workflow:

```
┌─────────────────────────────────────────────────────────────┐
│                    Development Workflow                      │
└─────────────────────────────────────────────────────────────┘

1. Start API Backend
   cd src/BakersMate.Functions
   func start --port 7031

2. Make changes to Kotlin SDK? Rebuild it:
   cd src/BakersMate.Kotlin.Shared
   ./gradlew jsNodeProductionLibraryDistribution  # For Angular
   ./gradlew assembleRelease                      # For Android

3. Run client app(s):
   Angular:  cd src/BakersMate.Angular && npm start
   Android:  Open in Android Studio and run
```

**Important:**
- If you change the Kotlin SDK, you **must rebuild** and reinstall it in client apps
- Angular: `npm install` after rebuilding SDK
- Android: Sync Gradle after rebuilding SDK

## Architecture Overview

```
┌─────────────────────────────────────────────────────────────┐
│                     Client Applications                      │
├──────────────────┬──────────────────┬──────────────────────┤
│  Angular Web App │   Android App    │   iOS App (Planned)  │
│   (TypeScript)   │     (Kotlin)     │       (Swift)        │
└────────┬─────────┴────────┬─────────┴────────┬─────────────┘
         │                  │                  │
         └──────────────────┼──────────────────┘
                            │
                ┌───────────▼──────────┐
                │  Kotlin Multiplatform│
                │   Shared Library     │
                │  (Business Logic)    │
                │  • API Calls         │
                │  • Authentication    │
                │  • Data Models       │
                └───────────┬──────────┘
                            │
                ┌───────────▼──────────┐
                │   Azure Functions    │
                │        API           │
                │   (.NET 8 / C#)      │
                └───────────┬──────────┘
                            │
                ┌───────────▼──────────┐
                │    Azure SQL DB      │
                └──────────────────────┘
```

**Key Point:** All HTTP requests, authentication, and business logic are handled by the **Kotlin SDK**, not by individual client apps. This ensures consistency and reduces code duplication.

## Test the Application

Once your app is running, you can test via the UI or use the included Postman collection.

### Option 1: Test via Postman (Recommended for API Testing)

**Import the Postman collection:**

The repository includes a complete Postman collection for testing all API endpoints:

📁 **Location:** `src/BakersMate.Api/Postman/`

**Files:**
- `BakersMate-API.postman_collection.json` - Full API test suite
- `BakersMate-Local.postman_environment.json` - Local development environment
- `BakersMate-Azure.postman_environment.json` - Azure production environment

**How to use:**
1. Open Postman
2. Import the collection: **File → Import** → Select `BakersMate-API.postman_collection.json`
3. Import the environment: **File → Import** → Select `BakersMate-Local.postman_environment.json`
4. Select "BakersMate-Local" environment from the dropdown (top right)
5. Run requests in order: Register → Login → Create Order → etc.

**The collection includes:**
- Authentication (Register, Login, Password Reset)
- Order Management (CRUD operations)
- Product Catalog (Browse, Search, Filter)
- Capacity Settings (Get, Update)

### Option 2: Test via UI

**Angular:** Navigate to Register page
**Android:** Tap "Create Account"

**Example credentials:**
- Email: `test@example.com`
- Password: `Test123!@#`

**After login, explore:**
- **Orders:** View, create, edit, and delete bakery orders
- **Products:** Browse 152+ pre-loaded products with ingredients
- **Settings:** Configure working hours and equipment capacity

## Common Issues

### Port Already in Use

**Error:** `EADDRINUSE: address already in use :::7031`

**Solution:** Use a different port:
```bash
func start --port 7032
```

Then update the API URL in your client app's configuration.

### Cannot Find Module '@bakersmate/shared'

**Error:** `Cannot find module '@bakersmate/shared'` (Angular)

**Solution:** Build the Kotlin SDK first:
```bash
cd src/BakersMate.Kotlin.Shared
./gradlew jsNodeProductionLibraryDistribution
cd ../BakersMate.Angular
npm install
```

### Unresolved Reference: BakersMateSDK

**Error:** `Unresolved reference: BakersMateSDK` (Android)

**Solution:** Build the Kotlin SDK AAR:
```bash
cd src/BakersMate.Kotlin.Shared
./gradlew assembleRelease
```

Then sync Gradle in Android Studio: **File → Sync Project with Gradle Files**

### Connection Refused (Android Emulator)

**Error:** `Connection refused` when Android app tries to connect to API

**Solution:** Use `10.0.2.2` instead of `localhost`:
```kotlin
// In AppModule.kt
baseUrl = "http://10.0.2.2:7031"  // NOT localhost:7031
```

`10.0.2.2` is a special alias for the host machine's `localhost` in Android emulators.

### CORS Errors (Angular)

**Error:** CORS policy errors in browser console

**Solution:** Ensure Azure Functions has CORS enabled for `http://localhost:4200`. Check `src/BakersMate.Functions/host.json` or local.settings.json.

## What's Included

### Implemented Features

- **Authentication** - Registration, login, JWT tokens
- **Order Management** - Create, view, edit, delete orders
- **Product Catalog** - 152 pre-loaded products with ingredients
- **Capacity Settings** - Configure working hours and equipment

### Technology Stack

- **Backend:** .NET 8, Azure Functions, Entity Framework Core, SQL Database
- **Shared SDK:** Kotlin Multiplatform, Ktor HTTP client
- **Web:** Angular 18, TypeScript, Angular Material
- **Android:** Kotlin, Jetpack Compose, Koin DI, MVVM

## Next Steps

### Detailed Documentation

- **Main README:** [README.md](README.md) - Full project documentation
- **Angular App:** [src/BakersMate.Angular/README.md](src/BakersMate.Angular/README.md)
- **Android App:** [src/BakersMate.Android/README.md](src/BakersMate.Android/README.md)
- **Kotlin SDK:** [src/BakersMate.Kotlin.Shared/README.md](src/BakersMate.Kotlin.Shared/README.md)
- **API Reference:** [src/BakersMate.Functions/README.md](src/BakersMate.Functions/README.md)

### Integration Guides

Learn how the Kotlin SDK is integrated:
- [Angular SDK Integration](src/BakersMate.Angular/KOTLIN_SDK_INTEGRATION.md)
- [Android SDK Integration](src/BakersMate.Android/KOTLIN_SDK_INTEGRATION.md)

### Testing

**API Testing:**
- Postman collection: `src/BakersMate.Api/Postman/BakersMate-API.postman_collection.json`
- Postman environments: `BakersMate-Local.postman_environment.json` (local) and `BakersMate-Azure.postman_environment.json` (Azure)

**Client Testing:**
```bash
# Angular
cd src/BakersMate.Angular
npm test

# Android
cd src/BakersMate.Android
./gradlew test
```

## Need Help?

- Review [troubleshooting sections](README.md#-support) in the main README
- Check app-specific troubleshooting in individual READMEs
- Review Kotlin SDK build logs for compilation errors

---

**You're all set!** Start coding and building amazing bakery management features. 🍞
