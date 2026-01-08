# BakersMate - Cross-Platform Baking Management System

A modern, cross-platform application for managing bakery orders, production schedules, and capacity planning. Built with **Kotlin Multiplatform** for code sharing across Web, Android, and iOS.

This repository serves as a domnstration snapshot with a POC to demonstrate the following in *shared Kotlin Multiplatform library* across different native platforms:

- Http requests and response logic
- Authentication 
- Storing auth tokens and telemetry in local storage to persist even when offline or device restarts.

## 🎯 Project Overview

BakersMate helps small bakeries and home bakers:
- ✅ **Manage orders** with customer details and delivery dates
- ✅ **Track products** with ingredients and recipes
- ✅ **Configure capacity** (ovens, bowls, working hours)
- ✅ **Authenticate users** with secure JWT tokens
- ✅ **Work offline** (planned) with local data sync

## 🏗️ Architecture

```
┌────────────────────────────────────────────────────────────┐
│                     Client Applications                    │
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
                │  (Entity Framework)  │
                └──────────────────────┘
```

### Key Components

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **API Backend** | .NET 8 Azure Functions | RESTful API, authentication, data persistence |
| **Shared SDK** | Kotlin Multiplatform | Business logic, HTTP client, data models |
| **Web App** | Angular 18 + TypeScript | Browser-based UI with Material Design |
| **Android App** | Kotlin + Jetpack Compose | Native Android app |
| **iOS App** | Swift + SwiftUI (Planned) | Native iOS app |
| **Database** | Azure SQL / SQL LocalDB | User data, orders, products, capacity |

## 🚀 Quick Start

**First-time setup?** See [QUICKSTART.md](QUICKSTART.md) for a 10-minute getting started guide.

**Ready to develop?** Jump to your platform:
- [Angular Web App →](src/BakersMate.Angular/README.md#quickstart-debug-against-local-api)
- [Android App →](src/BakersMate.Android/README.md#quickstart-debug-against-local-api)
- [Azure Functions API →](src/BakersMate.Functions/README.md)
- [Kotlin Shared Library →](src/BakersMate.Kotlin.Shared/README.md)

## 📋 Prerequisites

### Required Tools

| Tool | Version | Purpose | Download |
|------|---------|---------|----------|
| **.NET SDK** | 8.0+ | API backend | [Download](https://dotnet.microsoft.com/download/dotnet/8.0) |
| **Azure Functions Core Tools** | 4.x | Local API testing | [Download](https://docs.microsoft.com/azure/azure-functions/functions-run-local) |
| **Node.js** | 18+ | Angular development | [Download](https://nodejs.org/) |
| **Java JDK** | 11+ | Kotlin compilation | [Download](https://adoptium.net/) |
| **Android Studio** | Latest | Android development | [Download](https://developer.android.com/studio) |
| **Git** | Any | Version control | [Download](https://git-scm.com/) |

### Optional Tools

| Tool | Purpose |
|------|---------|
| **Visual Studio 2022** | .NET development with debugger |
| **VS Code** | Lightweight editor for TypeScript/Kotlin |
| **Postman** | API testing and exploration |
| **SQL Server Management Studio** | Database management |

### Platform-Specific Requirements

**For Web Development:**
- npm 9+
- Angular CLI 18+

**For Android Development:**
- Android SDK API 24+ (Android 7.0)
- Android Studio Hedgehog or newer

**For iOS Development (Planned):**
- macOS with Xcode 14+
- iOS 13+ SDK

## 📁 Project Structure

```
bakers-mate/
├── src/
│   ├── BakersMate.Functions/              # Azure Functions API (.NET 8)
│   │   ├── Auth/                           # Authentication endpoints
│   │   ├── Orders/                         # Order management endpoints
│   │   ├── Products/                       # Product catalog endpoints
│   │   └── Capacity/                       # Capacity settings endpoints
│   │
│   ├── BakersMate.Kotlin.Shared/          # Kotlin Multiplatform SDK
│   │   ├── src/commonMain/                # Shared business logic
│   │   ├── src/androidMain/               # Android-specific code
│   │   ├── src/iosMain/                   # iOS-specific code
│   │   ├── src/jsMain/                    # JavaScript/Web code
│   │   └── build.gradle.kts               # Kotlin build config
│   │
│   ├── BakersMate.Angular/                # Angular 18 web app
│   │   ├── src/app/components/            # UI components
│   │   ├── src/app/services/              # Angular services
│   │   ├── src/app/core/                  # Kotlin SDK integration
│   │   └── package.json                   # NPM dependencies
│   │
│   └── BakersMate.Android/                # Android native app
│       ├── app/src/main/                  # Kotlin source code
│       │   ├── java/com/bakersmate/       # App code
│       │   │   ├── ui/                    # Jetpack Compose screens
│       │   │   ├── viewmodel/             # ViewModels (MVVM)
│       │   │   └── di/                    # Koin dependency injection
│       │   └── res/                       # Android resources
│       └── build.gradle.kts               # Android build config
│
├── Documents/                             # Requirements & documentation
│   └── POC/
│       └── KOTLIN_ADVANCED_MILESTONES.md  # Kotlin integration roadmap
│
├── README.md                              # This file
└── QUICKSTART.md                          # 10-minute setup guide
```

## 🔧 Development Workflow

### 1. Start the API (Backend)

```bash
cd src/BakersMate.Functions
func start --port 7031
```

API runs at: `http://localhost:7031`

### 2. Build the Kotlin Shared Library

The Kotlin SDK must be built before running client apps:

```bash
cd src/BakersMate.Kotlin.Shared

# For Angular (JavaScript/NPM package)
./gradlew jsNodeProductionLibraryDistribution

# For Android (AAR artifact)
./gradlew assembleRelease
```

**Why build the SDK?**
- Angular and Android apps depend on compiled artifacts
- Shared code ensures consistency across platforms
- Changes to SDK require rebuild and reinstall in client apps

### 3. Run Client Apps

**Angular Web App:**
```bash
cd src/BakersMate.Angular
npm install
npm start
```
Runs at: `http://localhost:4200`

**Android App:**
1. Open `src/BakersMate.Android` in Android Studio
2. Sync Gradle files
3. Run on emulator or device

See app-specific READMEs for detailed setup:
- [Angular README](src/BakersMate.Angular/README.md)
- [Android README](src/BakersMate.Android/README.md)

## ✨ Features

### Implemented

#### 🔐 Authentication
- User registration with email/password
- Secure login with JWT tokens
- Password reset flow
- Token-based API authentication
- **Handled by**: Kotlin SDK across all platforms

#### 📦 Order Management
- Create orders with customer details
- View order list with search/filtering
- Order status tracking (Pending, InProgress, Completed, Cancelled)
- Delivery date management
- **Handled by**: Kotlin SDK across all platforms

#### 🍞 Product Catalog
- Browse products with 152 pre-loaded ingredients
- Product categories (Bread, Cake, Pastry, Cookie)
- Product ingredients and preparation steps
- Create/edit/duplicate products
- **Handled by**: Kotlin SDK across all platforms

#### ⚙️ Capacity Settings
- Configure working days and hours
- Set equipment capacity (ovens, mixing bowls, proofing baskets)
- User-specific capacity profiles
- **Handled by**: Kotlin SDK across all platforms

### Planned Features

- 📊 **Production Scheduling** - Automatic schedule generation
- 📱 **Offline Support** - Work without internet, sync later
- 🔔 **Notifications** - Order reminders and status updates
- 📈 **Analytics** - Production metrics and insights
- 🌍 **Multi-language** - Internationalization support

## 🛠️ Technology Deep Dive

### Why Kotlin Multiplatform?

**Traditional Approach:**
```
Write API logic in C# → Rewrite in TypeScript for Angular
                       → Rewrite in Kotlin for Android
                       → Rewrite in Swift for iOS
= 4x the code, 4x the bugs, 4x the maintenance
```

**Our Approach:**
```
Write business logic ONCE in Kotlin → Compile to JavaScript for Angular
                                    → Compile to JVM bytecode for Android
                                    → Compile to native for iOS
= Write once, run everywhere
```

**Benefits:**
- ✅ **Code Reuse** - 70%+ shared code across platforms
- ✅ **Type Safety** - Compile-time errors, not runtime bugs
- ✅ **Consistency** - Same auth, networking, and data models everywhere
- ✅ **Productivity** - Fix bugs once, benefits all platforms

### SDK Architecture

The Kotlin Multiplatform SDK provides:

1. **Data Models** - Order, Product, User, etc. (shared across platforms)
2. **API Services** - AuthService, OrderService, ProductService (shared)
3. **HTTP Client** - Ktor-based networking with automatic auth (shared)
4. **Storage** - Platform-specific secure storage:
   - Android: SharedPreferences
   - iOS: Keychain
   - Web: localStorage
5. **Platform Wrappers** - JavaScript Promises for Angular, Coroutines for Android

See detailed integration guides:
- [Angular SDK Integration](src/BakersMate.Angular/KOTLIN_SDK_INTEGRATION.md)
- [Android SDK Integration](src/BakersMate.Android/KOTLIN_SDK_INTEGRATION.md)

## 🧪 Testing

### API Testing

**Postman Collection:**

The repository includes a complete Postman collection with environment configurations:

```bash
# Located in: src/BakersMate.Api/Postman/
# Files:
# - BakersMate-API.postman_collection.json (Full test suite)
# - BakersMate-Local.postman_environment.json (Local development)
# - BakersMate-Azure.postman_environment.json (Azure production)
```

**Import into Postman:**
1. Import the collection and environment files
2. Select "BakersMate-Local" environment
3. Run requests to test all API endpoints

**The collection includes:**
- Authentication (Register, Login, Password Reset)
- Order Management (Create, Read, Update, Delete)
- Product Catalog (Browse, Search, Filter)
- Capacity Settings (Get, Update)

**Manual Testing:**
```bash
# Register user
curl -X POST http://localhost:7031/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!@#"}'

# Login
curl -X POST http://localhost:7031/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"test@example.com","password":"Test123!@#","rememberMe":false}'
```

### Client Testing

**Angular:**
```bash
cd src/BakersMate.Angular
npm test
```

**Android:**
```bash
cd src/BakersMate.Android
./gradlew test
```

## 📚 Documentation

### Getting Started
- [Quickstart Guide](QUICKSTART.md) - 10-minute setup
- [Angular App Setup](src/BakersMate.Angular/README.md)
- [Android App Setup](src/BakersMate.Android/README.md)

### Integration Guides
- [Angular + Kotlin SDK Integration](src/BakersMate.Angular/KOTLIN_SDK_INTEGRATION.md)
- [Android + Kotlin SDK Integration](src/BakersMate.Android/KOTLIN_SDK_INTEGRATION.md)
- [Kotlin Multiplatform Milestones](Documents/POC/KOTLIN_ADVANCED_MILESTONES.md)

### API Reference
- [Azure Functions API](src/BakersMate.Functions/README.md)
- [Authentication Endpoints](src/BakersMate.Functions/README.md#authentication-endpoints)
- [Order Management](src/BakersMate.Functions/README.md#order-management)

### Architecture
- [Kotlin Shared Library](src/BakersMate.Kotlin.Shared/README.md)
- [Database Schema](src/BakersMate.Functions/README.md#database-schema)

## 🔒 Security

### Authentication
- **BCrypt** password hashing with salt
- **JWT tokens** with HS256 signing
- **Token expiration** - 24h or 30 days (Remember Me)
- **Account lockout** after failed login attempts

### API Security
- **HTTPS** required in production
- **CORS** configured for allowed origins
- **Authorization** required for all protected endpoints
- **Input validation** with FluentValidation

### Data Protection
- **Passwords** never stored in plain text
- **Tokens** stored securely per platform:
  - Android: Encrypted SharedPreferences
  - iOS: Keychain (planned)
  - Web: HttpOnly cookies (planned) / localStorage (dev)

## 🚀 Deployment

### Azure Functions API

```bash
# Publish to Azure
cd src/BakersMate.Functions
func azure functionapp publish <your-function-app-name>
```

### Angular Web App

```bash
# Build for production
cd src/BakersMate.Angular
npm run build

# Deploy to Azure Static Web Apps, Netlify, or Vercel
```

### Android App

```bash
# Build release APK
cd src/BakersMate.Android
./gradlew assembleRelease

# APK location: app/build/outputs/apk/release/app-release.apk
```

## 🤝 Contributing

This project demonstrates Kotlin Multiplatform integration and follows these principles:

1. **Shared Business Logic** - All API calls, auth, and data models in Kotlin SDK
2. **Platform-Specific UI** - Each platform uses native UI frameworks
3. **Type Safety** - TypeScript for Angular, Kotlin for Android/SDK
4. **Clean Architecture** - MVVM on mobile, Services on web

### Development Guidelines

- **API Changes**: Update Azure Functions and regenerate SDK types
- **SDK Changes**: Rebuild and reinstall in all client apps
- **UI Changes**: Platform-specific, no cross-platform impact
- **Testing**: API tests via Postman, unit tests per platform

## 📄 License

Copyright © 2026 BakersMate. All rights reserved.

## 🆘 Support

**Issues?**
- Check [QUICKSTART.md](QUICKSTART.md) for common setup problems
- Review app-specific troubleshooting:
  - [Angular Troubleshooting](src/BakersMate.Angular/README.md#troubleshooting)
  - [Android Troubleshooting](src/BakersMate.Android/README.md#troubleshooting)
- Check Kotlin SDK build logs for compilation errors

**Questions?**
- See `Documents/` folder for detailed requirements
- Check API README for endpoint documentation
- Review Kotlin Multiplatform milestones for roadmap

---

**Built with:** .NET 8 • Kotlin Multiplatform • Angular 18 • Jetpack Compose • Azure


