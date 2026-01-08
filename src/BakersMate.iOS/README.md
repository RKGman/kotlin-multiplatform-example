# BakersMate iOS Sample App

Native iOS sample app demonstrating the Kotlin Multiplatform SDK using SwiftUI.

## Overview

This is a **native iOS implementation** of BakersMate that uses the shared Kotlin Multiplatform framework for all business logic. The app demonstrates:

- ✅ Authentication (Login/Register)
- ✅ Order Management (CRUD operations)
- ✅ Product Browsing (with 152-ingredient system)
- ✅ Capacity Settings
- ✅ Telemetry Demo (offline-first with queue and flush)

## Architecture

**Pattern:** MVVM with SwiftUI

- **Views**: SwiftUI declarative UI
- **ViewModels**: `ObservableObject` classes with `@Published` properties
- **Business Logic**: Kotlin Multiplatform SDK (shared with Android and Angular)

## Project Structure

```
BakersMate.iOS/
├── BakersMate/
│   ├── App/
│   │   └── BakersMateApp.swift          # Main app entry point
│   ├── Views/
│   │   ├── Auth/
│   │   │   ├── LoginView.swift
│   │   │   └── RegisterView.swift
│   │   ├── Dashboard/
│   │   │   └── DashboardView.swift       # TabView navigation
│   │   ├── Orders/
│   │   │   ├── OrderListView.swift
│   │   │   └── OrderDetailView.swift
│   │   ├── Products/
│   │   │   ├── ProductListView.swift
│   │   │   └── ProductDetailView.swift
│   │   ├── Capacity/
│   │   │   └── CapacityView.swift
│   │   └── Telemetry/
│   │       └── TelemetryDemoView.swift   # POC telemetry demo
│   ├── ViewModels/
│   │   ├── Auth/
│   │   ├── Orders/
│   │   ├── Products/
│   │   ├── Capacity/
│   │   └── Telemetry/
│   └── Resources/
│       ├── Assets.xcassets/
│       └── Info.plist
└── README.md
```

## Prerequisites

**Required:**
- macOS (Ventura 13.0 or later)
- Xcode 15.0 or later
- iOS 16.0+ deployment target
- Kotlin Multiplatform Framework (from `BakersMate.Kotlin.Shared`)

**Optional:**
- iOS device (for device testing)
- Apple Developer account (for device deployment)

## Setup Instructions

### Step 1: Build the Kotlin Framework

First, build the Kotlin Multiplatform framework for iOS:

```bash
cd src/BakersMate.Kotlin.Shared
./gradlew linkDebugFrameworkIosArm64      # For device
./gradlew linkDebugFrameworkIosX64         # For simulator
```

The framework will be generated at:
- Device: `build/bin/iosArm64/debugFramework/BakersMateKotlinShared.framework`
- Simulator: `build/bin/iosX64/debugFramework/BakersMateKotlinShared.framework`

### Step 2: Create Xcode Project

**Since this project was created on Windows, you'll need to create a new Xcode project on macOS:**

1. Open Xcode
2. Create new project:
   - **Template**: iOS → App
   - **Product Name**: BakersMate
   - **Interface**: SwiftUI
   - **Language**: Swift
   - **Bundle Identifier**: `com.bakersmate.ios`
3. Save to `src/BakersMate.iOS/`

### Step 3: Add Source Files to Xcode

1. In Xcode, **delete** the default `ContentView.swift` and `BakersMateApp.swift`
2. **Drag and drop** all the source files from the directory structure into the Xcode project:
   - Right-click on the BakersMate folder in Xcode
   - Select "Add Files to 'BakersMate'..."
   - Navigate to each folder (App, Views, ViewModels, Resources)
   - Select all `.swift` files
   - Check "Copy items if needed"
   - Click Add

### Step 4: Link Kotlin Framework

1. In Xcode, select the project in the navigator
2. Select the BakersMate target
3. Go to **Build Phases** tab
4. Expand **Link Binary With Libraries**
5. Click the **+** button
6. Click **Add Other...** → **Add Files...**
7. Navigate to the Kotlin framework location and select `BakersMateKotlinShared.framework`
8. Click **Open**

### Step 5: Configure Framework Search Paths

1. Still in target settings, go to **Build Settings** tab
2. Search for "Framework Search Paths"
3. Double-click to edit and add:
   ```
   $(PROJECT_DIR)/../../BakersMate.Kotlin.Shared/build/bin/iosX64/debugFramework
   ```

### Step 6: Configure Info.plist

1. Select `Info.plist` in Xcode
2. Verify the following keys exist (should already be there from our file):
   - `NSAppTransportSecurity` → `NSAllowsLocalNetworking` → `true`
   - This allows connection to `localhost` for the API

### Step 7: Update Simulator Base URL

The Android app uses `10.0.2.2:7031` for the Android emulator. For iOS simulator, update to use `localhost:7031`:

1. In `BakersMateApp.swift`, when initializing the SDK:
   ```swift
   let sdk = BakersMateSDK(baseUrl: "http://localhost:7031")
   ```

## Running the App

### Prerequisites:
1. Start the BakersMate API locally:
   ```bash
   cd src/BakersMate.Api
   func start
   ```

2. The API should be running at `http://localhost:7031`

### Run in Simulator:

1. In Xcode, select an iOS simulator from the device menu (iPhone 15 Pro recommended)
2. Click the **Run** button (▶️) or press `⌘R`
3. The app will build and launch in the simulator

### Run on Device:

1. Connect your iOS device via USB
2. In Xcode, select your device from the device menu
3. You may need to:
   - Trust the device
   - Enable Developer Mode on the device
   - Sign the app with your Apple Developer account
4. Click Run

## Current Limitations

⚠️ **This project was created on Windows** - the `.xcodeproj` file doesn't exist yet. You'll need to create it following the setup instructions above.

🔧 **Kotlin SDK Integration**: The ViewModels contain placeholder code with `// TODO` comments. Once the Kotlin Framework is linked, uncomment the SDK integration code and remove the simulated data.

## Integration with Kotlin SDK

Once the framework is linked, you'll need to update the code to use the actual Kotlin SDK:

### Example: LoginViewModel

```swift
// Current (simulated):
let user = User(id: UUID().uuidString, email: email, name: "Test User")

// After framework integration:
let response = try await sdk.auth.login(email: email, password: password)
if response.success, let userData = response.data {
    let user = User(
        id: userData.userId,
        email: userData.email,
        name: userData.name
    )
}
```

### Key Files to Update:

1. **BakersMateApp.swift** - Initialize SDK
2. **LoginViewModel.swift** - Use `authService.login()`
3. **RegisterViewModel.swift** - Use `authService.register()`
4. **OrderListViewModel.swift** - Use `orderService.getOrders()`
5. **ProductListViewModel.swift** - Use `productService.getProducts()`
6. **TelemetryDemoViewModel.swift** - Use `telemetryService.trackEvent()`

## Features Implemented

### ✅ Authentication
- Login with email/password
- User registration
- Logout functionality

### ✅ Orders
- List all orders with status badges
- View order details
- Status indicators (Pending, InProgress, Completed, Cancelled)
- Pull to refresh

### ✅ Products
- Browse product templates
- View product details with ingredients
- Ingredients grouped by category
- Search functionality

### ✅ Capacity Settings
- Set daily order capacity
- Set daily item capacity
- Configure working hours
- Save to backend

### ✅ Telemetry Demo
- Track test events
- Real-time queue size display
- Network connectivity indicator
- Manual flush capability
- Event log viewer
- Offline-first with automatic flush when online

## Testing Telemetry

The Telemetry Demo screen demonstrates Milestone 13 from `KOTLIN_ADVANCED_MILESTONES.md`:

1. Navigate to the **Telemetry** tab
2. Tap "Track Test Event" multiple times
3. Watch the queue size increase
4. Tap "Manual Flush" to send events to the API
5. Check the API logs to verify events were received

## API Endpoints

All endpoints are served by the Azure Functions API running locally:

- **Auth**: `POST /api/auth/login`, `/api/auth/register`
- **Orders**: `GET/POST/PUT/DELETE /api/orders`
- **Products**: `GET /api/products`, `GET /api/products/{id}`
- **Capacity**: `GET/PUT /api/usercapacity`
- **Telemetry**: `POST /api/telemetry` (anonymous, no auth required)

## Troubleshooting

### Framework Not Found
- Verify the framework was built for the correct architecture (arm64 for device, x64 for simulator)
- Check Framework Search Paths in Build Settings
- Clean build folder (Product → Clean Build Folder)

### Cannot Connect to localhost
- Ensure `NSAppTransportSecurity` → `NSAllowsLocalNetworking` is `true` in Info.plist
- Verify the API is running at `http://localhost:7031`
- Try `http://127.0.0.1:7031` instead

### Build Errors
- Ensure all Swift files are added to the target
- Check that you're using Swift 5.9+
- Verify iOS deployment target is 16.0+

## Next Steps

1. **Create the Xcode project** following Step 2 above
2. **Add all source files** to the project
3. **Link the Kotlin Framework**
4. **Test the simulated version** (runs without SDK)
5. **Integrate real SDK** by uncommenting TODO sections
6. **Test with real API** endpoints

## Contributing

This is a POC/demo project. The focus is on demonstrating Kotlin Multiplatform integration, not production deployment.

## Related Documentation

- [Kotlin Advanced Milestones](../../GeneralDocs/POC/KOTLIN_ADVANCED_MILESTONES.md) - See Milestones 11-13
- [Android Sample App](../BakersMate.Android/README.md) - Android equivalent
- [Kotlin Shared Library](../BakersMate.Kotlin.Shared/README.md) - Shared business logic
