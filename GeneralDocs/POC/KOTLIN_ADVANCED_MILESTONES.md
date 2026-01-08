# BakersMate Kotlin Multiplatform - Advanced Integration Milestones

## Overview

This document outlines milestones for advanced Kotlin Multiplatform integration across Angular, Android, and iOS platforms, with a focus on telemetry and offline-first capabilities.

**POC Scope (Proof of Concept):**
This is a demonstration/POC project focused on proving the concept of shared Kotlin SDK across platforms. The emphasis is on LOCAL development and demonstration, NOT production deployment.

**Critical POC Requirements:**
1. ✅ **Shared HTTP Requests**: Kotlin SDK executes shared HTTP requests between Angular, Android, and iOS for authorized business logic
2. ⬜ **Telemetry with Offline Queue**: Kotlin SDK stores and flushes telemetry messages to a local Azure Functions endpoint when internet is available

**Key Goals:**
1. Integrate Kotlin artifacts into Angular web app
2. Create native Android sample app using Kotlin AAR
3. Create native iOS sample app using Kotlin Framework (optional - requires macOS)
4. Implement telemetry system with offline queueing and online flushing
5. Demonstrate cross-platform telemetry in all three platforms
6. **Everything runs locally** - no cloud deployment required for POC

---

## Phase 1: Angular + Kotlin Integration

### Milestone 1: Kotlin/JS Target Configuration
**Goal:** Configure Kotlin Multiplatform to produce JavaScript artifacts for Angular

**Tasks:**
1. Update `build.gradle.kts` to add `js` target alongside `android` and `iOS`
2. Configure Kotlin/JS to produce ES modules compatible with Angular
3. Set up source sets for common/js code sharing
4. Configure webpack for JavaScript bundling

**Files to Create/Modify:**
- `src/BakersMate.Kotlin.Shared/build.gradle.kts` - Add JS target
- `src/BakersMate.Kotlin.Shared/src/jsMain/kotlin/` - JS-specific implementations

**Gradle Configuration:**
```kotlin
kotlin {
    js(IR) {
        browser {
            commonWebpackConfig {
                cssSupport.enabled = true
            }
        }
        binaries.executable()
    }

    sourceSets {
        val jsMain by getting {
            dependencies {
                implementation("org.jetbrains.kotlinx:kotlinx-coroutines-core-js:1.7.3")
            }
        }
    }
}
```

**Acceptance Criteria:**
- ✅ Kotlin project builds successfully with JS target
- ✅ JavaScript artifacts generated in `build/distributions/`
- ✅ TypeScript definition files (.d.ts) generated for Angular

**Estimated Effort:** 4-6 hours

---

### Milestone 2: JavaScript SecureStorage Implementation
**Goal:** Implement ISecureStorage for browser environment

**Tasks:**
1. Create `jsMain` implementation of `SecureStorage`
2. Use browser `localStorage` or `IndexedDB` for storage
3. Implement encryption for sensitive data in browser
4. Add TypeScript declarations

**Files to Create:**
- `src/BakersMate.Kotlin.Shared/src/jsMain/kotlin/com/bakersmate/shared/storage/SecureStorage.kt`

**Implementation:**
```kotlin
actual class SecureStorage {
    actual suspend fun saveToken(token: String) {
        localStorage.setItem("auth_token", token)
    }

    actual suspend fun getToken(): String? {
        return localStorage.getItem("auth_token")
    }

    actual suspend fun saveUser(user: User) {
        val json = Json.encodeToString(user)
        localStorage.setItem("user_data", json)
    }

    actual suspend fun getUser(): User? {
        val json = localStorage.getItem("user_data") ?: return null
        return Json.decodeFromString(json)
    }

    actual suspend fun clear() {
        localStorage.removeItem("auth_token")
        localStorage.removeItem("user_data")
    }
}
```

**Acceptance Criteria:**
- ✅ SecureStorage works in browser environment
- ✅ Data persists across page refreshes
- ✅ TypeScript can call all methods

**Estimated Effort:** 3-4 hours

---

### Milestone 3: Angular Integration & Service Replacement
**Goal:** Replace Angular services with Kotlin SDK

**Tasks:**
1. Generate NPM package from Kotlin/JS build
2. Install Kotlin artifacts in Angular project
3. Create TypeScript wrapper/facade for better Angular integration
4. Replace AuthService with Kotlin SDK
5. Replace OrderService with Kotlin SDK
6. Replace ProductService with Kotlin SDK
7. Replace CapacityService with Kotlin SDK
8. Update all components to use new SDK
9. Update tests

**Files to Modify:**
- `src/BakersMate.Angular/package.json` - Add Kotlin dependency
- `src/BakersMate.Angular/src/app/services/` - Remove old services
- `src/BakersMate.Angular/src/app/core/kotlin-sdk.service.ts` - New wrapper

**Angular Integration:**
```typescript
// kotlin-sdk.service.ts
import { Injectable } from '@angular/core';
import { BakersMateSDK } from '@bakersmate/kotlin-shared';

@Injectable({ providedIn: 'root' })
export class KotlinSdkService {
  private sdk: BakersMateSDK;

  constructor() {
    this.sdk = new BakersMateSDK(
      'https://bakersmate-api.azurewebsites.net'
    );
  }

  get auth() { return this.sdk.auth; }
  get orders() { return this.sdk.orders; }
  get products() { return this.sdk.products; }
  get capacity() { return this.sdk.capacity; }
}
```

**Acceptance Criteria:**
- ✅ Angular app builds with Kotlin SDK
- ✅ All existing functionality works
- ✅ Authentication flow works
- ✅ Order management works
- ✅ Product management works
- ✅ No regression in features
- ✅ Tests pass

**Estimated Effort:** 8-12 hours

---

## Phase 2: Native Android Sample App

### Milestone 4: Android App Project Setup
**Goal:** Create native Android app using Kotlin AAR artifact

**Tasks:**
1. Create new Android Studio project (Kotlin)
2. Configure gradle to use local AAR artifact
3. Set up project structure (MVVM architecture)
4. Configure dependency injection (Hilt/Koin)
5. Set up navigation (Jetpack Navigation)

**Project Structure:**
```
BakersMate.Android.Sample/
├── app/
│   ├── src/main/
│   │   ├── java/com/bakersmate/android/
│   │   │   ├── ui/
│   │   │   │   ├── auth/
│   │   │   │   ├── orders/
│   │   │   │   ├── products/
│   │   │   │   └── capacity/
│   │   │   ├── viewmodel/
│   │   │   ├── repository/
│   │   │   └── MainActivity.kt
│   │   └── res/
│   └── build.gradle.kts
└── build.gradle.kts
```

**Gradle Dependencies:**
```kotlin
dependencies {
    // Kotlin AAR artifact
    implementation(files("../../BakersMate.Kotlin.Shared/build/outputs/aar/BakersMate.Kotlin.Shared-release.aar"))

    // Android
    implementation("androidx.core:core-ktx:1.12.0")
    implementation("androidx.appcompat:appcompat:1.6.1")
    implementation("com.google.android.material:material:1.11.0")
    implementation("androidx.constraintlayout:constraintlayout:2.1.4")

    // Architecture Components
    implementation("androidx.lifecycle:lifecycle-viewmodel-ktx:2.7.0")
    implementation("androidx.lifecycle:lifecycle-livedata-ktx:2.7.0")
    implementation("androidx.navigation:navigation-fragment-ktx:2.7.6")
    implementation("androidx.navigation:navigation-ui-ktx:2.7.6")

    // Dependency Injection
    implementation("io.insert-koin:koin-android:3.5.3")

    // Coroutines
    implementation("org.jetbrains.kotlinx:kotlinx-coroutines-android:1.7.3")
}
```

**Acceptance Criteria:**
- ✅ Android project created
- ✅ AAR artifact integrated
- ✅ Project builds successfully
- ✅ Basic navigation works

**Estimated Effort:** 4-6 hours

---

### Milestone 5: Android App Core Features
**Goal:** Implement all BakersMate features in Android app

**Tasks:**
1. Create login/register screens
2. Create orders list screen
3. Create order detail/edit screen
4. Create products list screen
5. Create product detail screen with ingredients
6. Create capacity settings screen
7. Implement navigation between screens
8. Add loading states and error handling
9. Style UI with Material Design 3

**Key Screens:**
- LoginActivity - Email/password login
- RegisterActivity - User registration
- DashboardActivity - Main screen with tabs
- OrdersFragment - List of orders with status
- OrderDetailFragment - Order details and status management
- ProductsFragment - List of products with search
- ProductDetailFragment - Product with ingredients and steps
- CapacityFragment - Capacity settings

**Acceptance Criteria:**
- ✅ All screens implemented
- ✅ Full authentication flow works
- ✅ Can create/edit/delete orders
- ✅ Can view products and ingredients
- ✅ Can manage capacity settings
- ✅ UI follows Material Design guidelines
- ✅ Proper error handling

**Estimated Effort:** 16-24 hours

---

## Phase 3: Telemetry Infrastructure

### Milestone 6: Local Telemetry Endpoint (Azure Functions)
**Goal:** Create local telemetry endpoint for POC demonstration

**Focus:** Everything runs locally - no Azure deployment needed for POC

**Tasks:**
1. Create new Azure Function (HTTP trigger) - runs locally
2. Create telemetry data models
3. Implement endpoint to receive telemetry batches
4. Log telemetry to console and local file (logs/telemetry.log)
5. Return appropriate status codes
6. NO Azure deployment - use Azure Functions Core Tools for local runtime

**Files to Create:**
- `src/BakersMate.Functions/Telemetry/ReceiveTelemetryFunction.cs`
- `src/BakersMate.Functions/Models/TelemetryEvent.cs`
- `src/BakersMate.Functions/Models/TelemetryBatch.cs`
- `logs/telemetry.log` (auto-created)

**Function Implementation:**
```csharp
[FunctionName("ReceiveTelemetry")]
public async Task<IActionResult> Run(
    [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "telemetry")]
    HttpRequest req,
    ILogger log)
{
    try
    {
        var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var batch = JsonSerializer.Deserialize<TelemetryBatch>(requestBody);

        // Log to console
        log.LogInformation($"[TELEMETRY] Received {batch.Events.Count} events from {batch.Platform} (Device: {batch.DeviceId})");

        // Log to local file
        var logFilePath = Path.Combine(Directory.GetCurrentDirectory(), "logs", "telemetry.log");
        Directory.CreateDirectory(Path.GetDirectoryName(logFilePath));

        using (var writer = new StreamWriter(logFilePath, append: true))
        {
            await writer.WriteLineAsync($"\n=== Telemetry Batch Received at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC ===");
            await writer.WriteLineAsync($"Platform: {batch.Platform}");
            await writer.WriteLineAsync($"Device ID: {batch.DeviceId}");
            await writer.WriteLineAsync($"App Version: {batch.AppVersion}");
            await writer.WriteLineAsync($"Event Count: {batch.Events.Count}");

            foreach (var evt in batch.Events)
            {
                var eventJson = JsonSerializer.Serialize(evt, new JsonSerializerOptions { WriteIndented = true });
                await writer.WriteLineAsync($"\n{eventJson}");

                // Also log summary to console
                log.LogInformation(
                    $"  - [{evt.EventType}] {evt.EventName} at {evt.Timestamp} (User: {evt.UserId ?? "anonymous"})"
                );
            }
        }

        return new OkObjectResult(new {
            success = true,
            receivedCount = batch.Events.Count,
            message = "Telemetry logged successfully"
        });
    }
    catch (Exception ex)
    {
        log.LogError($"Error processing telemetry: {ex.Message}");
        return new BadRequestObjectResult(new {
            success = false,
            error = ex.Message
        });
    }
}
```

**Telemetry Models:**
```csharp
public class TelemetryEvent
{
    public string EventId { get; set; }
    public string EventType { get; set; } // "page_view", "api_call", "error", "user_action"
    public string EventName { get; set; }
    public DateTime Timestamp { get; set; }
    public Dictionary<string, object> Properties { get; set; }
    public string UserId { get; set; }
    public string SessionId { get; set; }
    public string Platform { get; set; } // "android", "ios", "web"
}

public class TelemetryBatch
{
    public List<TelemetryEvent> Events { get; set; }
    public string DeviceId { get; set; }
    public string AppVersion { get; set; }
    public string Platform { get; set; } // "android", "ios", "web"
}
```

**Running Locally:**
```bash
# In src/BakersMate.Functions directory
func start

# Telemetry endpoint will be available at:
# http://localhost:7071/api/telemetry
```

**Acceptance Criteria:**
- ✅ Function runs locally with Azure Functions Core Tools
- ✅ Accepts POST requests with telemetry batch at http://localhost:7071/api/telemetry
- ✅ Logs events to console (visible in terminal)
- ✅ Logs detailed events to logs/telemetry.log file
- ✅ Returns success/failure status
- ✅ Handles malformed requests gracefully
- ✅ NO Azure deployment required
- ✅ Authorization level set to Anonymous for easy testing

**Estimated Effort:** 2-3 hours

---

### Milestone 7: Kotlin Telemetry SDK - Core Implementation
**Goal:** Implement telemetry collection and queueing in Kotlin common code

**Tasks:**
1. Create telemetry data models in common code
2. Implement TelemetryService with queue
3. Add offline detection interface
4. Implement storage interface for telemetry queue
5. Add automatic flush logic
6. Configure retry with exponential backoff

**Files to Create:**
- `src/BakersMate.Kotlin.Shared/src/commonMain/kotlin/com/bakersmate/shared/telemetry/`
  - `TelemetryService.kt`
  - `TelemetryEvent.kt`
  - `TelemetryBatch.kt`
  - `ITelemetryStorage.kt`
  - `IConnectivityMonitor.kt`

**TelemetryService Implementation:**
```kotlin
class TelemetryService(
    private val apiClient: ApiClient,
    private val storage: ITelemetryStorage,
    private val connectivityMonitor: IConnectivityMonitor
) {
    private val queue = mutableListOf<TelemetryEvent>()
    private var isFlushingQueue = false

    init {
        // Load persisted events from storage
        CoroutineScope(Dispatchers.Default).launch {
            queue.addAll(storage.loadEvents())
        }

        // Monitor connectivity changes
        connectivityMonitor.onConnectivityChanged { isOnline ->
            if (isOnline) {
                flushQueue()
            }
        }
    }

    suspend fun trackEvent(
        eventType: String,
        eventName: String,
        properties: Map<String, Any> = emptyMap()
    ) {
        val event = TelemetryEvent(
            eventId = UUID.randomUUID().toString(),
            eventType = eventType,
            eventName = eventName,
            timestamp = Clock.System.now().toString(),
            properties = properties,
            platform = getPlatformName()
        )

        queue.add(event)
        storage.saveEvents(queue)

        // Try to flush if online and queue is large enough
        if (connectivityMonitor.isOnline() && queue.size >= 10) {
            flushQueue()
        }
    }

    suspend fun flushQueue() {
        if (isFlushingQueue || queue.isEmpty()) return
        if (!connectivityMonitor.isOnline()) return

        isFlushingQueue = true

        try {
            val batch = TelemetryBatch(
                events = queue.toList(),
                deviceId = getDeviceId(),
                appVersion = getAppVersion()
            )

            val response = apiClient.post<TelemetryResponse>(
                "/api/telemetry",
                batch
            )

            if (response.success) {
                queue.clear()
                storage.clearEvents()
                println("Flushed ${batch.events.size} events")
            }
        } catch (e: Exception) {
            println("Failed to flush telemetry: ${e.message}")
            // Events remain in queue for next flush attempt
        } finally {
            isFlushingQueue = false
        }
    }

    // Platform-specific implementations
    private expect fun getPlatformName(): String
    private expect fun getDeviceId(): String
    private expect fun getAppVersion(): String
}
```

**Storage Interface:**
```kotlin
interface ITelemetryStorage {
    suspend fun saveEvents(events: List<TelemetryEvent>)
    suspend fun loadEvents(): List<TelemetryEvent>
    suspend fun clearEvents()
}
```

**Connectivity Interface:**
```kotlin
interface IConnectivityMonitor {
    fun isOnline(): Boolean
    fun onConnectivityChanged(callback: (Boolean) -> Unit)
}
```

**Acceptance Criteria:**
- ✅ Can track events
- ✅ Events queued in memory and storage
- ✅ Automatic flush when online
- ✅ Manual flush capability
- ✅ Persists queue across app restarts
- ✅ Handles network failures gracefully

**Estimated Effort:** 8-12 hours

---

### Milestone 8: Platform-Specific Telemetry Implementations

#### Android Implementation
**Tasks:**
1. Implement ConnectivityMonitor using ConnectivityManager
2. Implement TelemetryStorage using Room or SharedPreferences
3. Add platform-specific device info

**Files to Create:**
- `src/BakersMate.Kotlin.Shared/src/androidMain/kotlin/com/bakersmate/shared/telemetry/`
  - `AndroidConnectivityMonitor.kt`
  - `AndroidTelemetryStorage.kt`

**Android ConnectivityMonitor:**
```kotlin
actual class ConnectivityMonitor(private val context: Context) : IConnectivityMonitor {
    private val connectivityManager = context.getSystemService(Context.CONNECTIVITY_SERVICE)
        as ConnectivityManager

    private var callback: ((Boolean) -> Unit)? = null

    init {
        val networkCallback = object : ConnectivityManager.NetworkCallback() {
            override fun onAvailable(network: Network) {
                callback?.invoke(true)
            }

            override fun onLost(network: Network) {
                callback?.invoke(false)
            }
        }

        connectivityManager.registerDefaultNetworkCallback(networkCallback)
    }

    actual override fun isOnline(): Boolean {
        val network = connectivityManager.activeNetwork ?: return false
        val capabilities = connectivityManager.getNetworkCapabilities(network)
        return capabilities?.hasCapability(NetworkCapabilities.NET_CAPABILITY_INTERNET) == true
    }

    actual override fun onConnectivityChanged(callback: (Boolean) -> Unit) {
        this.callback = callback
    }
}
```

#### iOS Implementation
**Tasks:**
1. Implement ConnectivityMonitor using NWPathMonitor
2. Implement TelemetryStorage using UserDefaults or SQLite
3. Add platform-specific device info

**Files to Create:**
- `src/BakersMate.Kotlin.Shared/src/iosMain/kotlin/com/bakersmate/shared/telemetry/`
  - `IosConnectivityMonitor.kt`
  - `IosTelemetryStorage.kt`

#### JavaScript Implementation
**Tasks:**
1. Implement ConnectivityMonitor using navigator.onLine
2. Implement TelemetryStorage using IndexedDB
3. Add browser-specific info

**Files to Create:**
- `src/BakersMate.Kotlin.Shared/src/jsMain/kotlin/com/bakersmate/shared/telemetry/`
  - `JsConnectivityMonitor.kt`
  - `JsTelemetryStorage.kt`

**Acceptance Criteria:**
- ✅ Connectivity monitoring works on all platforms
- ✅ Storage persists telemetry on all platforms
- ✅ Platform-specific device info collected

**Estimated Effort:** 12-16 hours

---

## Phase 4: Telemetry Demonstrations

### Milestone 9: Android Telemetry Sample
**Goal:** Demonstrate offline/online telemetry in Android app

**Tasks:**
1. Add telemetry tracking to all user actions
2. Create UI to show telemetry queue status
3. Add toggle to simulate offline/online mode
4. Add button to manually flush queue
5. Show visual feedback when events are queued vs sent

**UI Components:**
- Telemetry status bar (queued events count)
- Network status indicator
- Toggle for airplane mode simulation
- Manual flush button
- Event log viewer

**Events to Track:**
- App launch
- Screen views
- Login/logout
- Order created/updated/deleted
- Product viewed
- API calls (success/failure)
- Errors

**Sample Activity:**
```kotlin
class TelemetryDemoActivity : AppCompatActivity() {
    private lateinit var telemetryService: TelemetryService
    private var isSimulatingOffline = false

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_telemetry_demo)

        telemetryService = (application as BakersMateApp).sdk.telemetry

        // Track screen view
        lifecycleScope.launch {
            telemetryService.trackEvent(
                eventType = "screen_view",
                eventName = "telemetry_demo",
                properties = mapOf("timestamp" to System.currentTimeMillis())
            )
        }

        setupUI()
    }

    private fun setupUI() {
        // Toggle offline mode
        binding.offlineToggle.setOnCheckedChangeListener { _, isChecked ->
            isSimulatingOffline = isChecked
            simulateConnectivity(!isChecked)
        }

        // Manual flush
        binding.flushButton.setOnClickListener {
            lifecycleScope.launch {
                telemetryService.flushQueue()
            }
        }

        // Track test events
        binding.trackEventButton.setOnClickListener {
            lifecycleScope.launch {
                telemetryService.trackEvent(
                    eventType = "user_action",
                    eventName = "button_click",
                    properties = mapOf(
                        "button" to "test_event",
                        "screen" to "telemetry_demo"
                    )
                )
            }
        }
    }
}
```

**Acceptance Criteria:**
- ✅ All events tracked properly
- ✅ Queue grows when offline
- ✅ Queue flushes when online
- ✅ UI shows accurate queue status
- ✅ Can simulate offline/online
- ✅ Manual flush works
- ✅ Visual feedback for user

**Estimated Effort:** 6-8 hours

---

### Milestone 10: Angular Telemetry Demo (Expand Existing App)
**Goal:** Add telemetry demo functionality to existing BakersMate Angular app

**Tasks:**
1. Add telemetry tracking to all existing routes/components
2. Create new telemetry demo page/route in existing app
3. Add network status indicator to header/navbar
4. Add button to simulate offline mode in demo page
5. Add manual flush capability in demo page
6. Show queue status in UI
7. Track existing user actions (login, create order, etc.)

**Components to Create in Existing App:**
- `src/BakersMate.Angular/src/app/pages/telemetry-demo/` (new page)
  - `telemetry-demo.component.ts`
  - `telemetry-demo.component.html`
  - `telemetry-demo.component.scss`
- `src/BakersMate.Angular/src/app/components/network-status/` (header component)
- Update existing `app-routing.module.ts` to add telemetry demo route

**Angular Service:**
```typescript
@Injectable({ providedIn: 'root' })
export class TelemetryDemoService {
  private isSimulatingOffline = false;
  queueSize$ = new BehaviorSubject<number>(0);
  isOnline$ = new BehaviorSubject<boolean>(true);

  constructor(private sdk: KotlinSdkService) {
    // Track queue size changes
    this.updateQueueSize();
    setInterval(() => this.updateQueueSize(), 1000);
  }

  async trackEvent(eventType: string, eventName: string, properties: any = {}) {
    await this.sdk.telemetry.trackEvent(eventType, eventName, properties);
    this.updateQueueSize();
  }

  toggleOfflineMode() {
    this.isSimulatingOffline = !this.isSimulatingOffline;
    this.isOnline$.next(!this.isSimulatingOffline);
    // Update connectivity monitor simulation
  }

  async flushQueue() {
    await this.sdk.telemetry.flushQueue();
    this.updateQueueSize();
  }

  private async updateQueueSize() {
    const size = await this.sdk.telemetry.getQueueSize();
    this.queueSize$.next(size);
  }
}
```

**Telemetry Dashboard Component (New Page in Existing App):**
```typescript
@Component({
  selector: 'app-telemetry-demo',
  template: `
    <div class="telemetry-dashboard">
      <h2>Telemetry Demo</h2>

      <div class="status">
        <div class="network-status" [class.offline]="!(isOnline$ | async)">
          Network: {{ (isOnline$ | async) ? 'Online' : 'Offline' }}
        </div>
        <div class="queue-status">
          Queued Events: {{ queueSize$ | async }}
        </div>
      </div>

      <div class="actions">
        <button (click)="toggleOffline()">
          Toggle Offline Mode
        </button>
        <button (click)="flushQueue()">
          Flush Queue
        </button>
        <button (click)="trackTestEvent()">
          Track Test Event
        </button>
      </div>

      <div class="event-log">
        <h3>Recent Events</h3>
        <div *ngFor="let event of recentEvents">
          {{ event.timestamp }} - {{ event.eventType }}: {{ event.eventName }}
        </div>
      </div>
    </div>
  `
})
export class TelemetryDemoComponent {
  queueSize$ = this.telemetryService.queueSize$;
  isOnline$ = this.telemetryService.isOnline$;
  recentEvents: any[] = [];

  constructor(private telemetryService: TelemetryDemoService) {}

  toggleOffline() {
    this.telemetryService.toggleOfflineMode();
  }

  async flushQueue() {
    await this.telemetryService.flushQueue();
  }

  async trackTestEvent() {
    await this.telemetryService.trackEvent('test', 'button_click', {
      location: 'telemetry_dashboard'
    });
  }
}
```

**Route Configuration (add to app-routing.module.ts):**
```typescript
const routes: Routes = [
  // ... existing routes (home, login, dashboard, etc.)
  {
    path: 'telemetry-demo',
    component: TelemetryDemoComponent,
    canActivate: [AuthGuard]
  }
];
```

**Integration with Existing Features:**
- Track login/logout events in existing auth components
- Track order CRUD events in existing order components
- Track product views in existing product components
- Track capacity changes in existing capacity components
- Add telemetry demo link to existing navigation menu

**Acceptance Criteria:**
- ✅ All existing route changes tracked
- ✅ All existing user actions tracked (login, create order, etc.)
- ✅ New telemetry demo page accessible from nav menu
- ✅ Queue status visible in demo page
- ✅ Network status indicator in header/navbar
- ✅ Can simulate offline mode
- ✅ Manual flush works
- ✅ Visual queue indicator
- ✅ No breaking changes to existing functionality

**Estimated Effort:** 6-8 hours

---

## Phase 5: iOS Native Sample App

### Milestone 11: iOS App Project Setup
**Goal:** Create native iOS app using Kotlin Framework

**Tasks:**
1. Create new Xcode project (Swift)
2. Import Kotlin Framework
3. Configure build settings
4. Set up project structure (MVVM)
5. Configure SwiftUI navigation

**Project Structure:**
```
BakersMate.iOS.Sample/
├── BakersMate/
│   ├── Views/
│   │   ├── Auth/
│   │   ├── Orders/
│   │   ├── Products/
│   │   └── Capacity/
│   ├── ViewModels/
│   ├── Services/
│   └── Models/
└── BakersMate.xcodeproj
```

**Framework Integration:**
```swift
// In Build Phases -> Link Binary With Libraries
// Add: BakersMateKotlinShared.framework

// In Bridging Header or Import
import BakersMateKotlinShared
```

**Acceptance Criteria:**
- ✅ Xcode project created
- ✅ Framework imported successfully
- ✅ Project builds
- ✅ Can instantiate SDK classes

**Estimated Effort:** 4-6 hours

---

### Milestone 12: iOS App Core Features
**Goal:** Implement all BakersMate features in iOS app

**Tasks:**
1. Create login/register views
2. Create orders list view
3. Create order detail view
4. Create products list view
5. Create product detail view
6. Create capacity settings view
7. Implement SwiftUI navigation
8. Add error handling
9. Style with iOS design patterns

**Key Views:**
- LoginView - Email/password login
- RegisterView - User registration
- DashboardView - TabView with main features
- OrdersView - List of orders
- OrderDetailView - Order details
- ProductsView - List with search
- ProductDetailView - Ingredients and steps
- CapacityView - Settings

**Sample SwiftUI View:**
```swift
struct OrdersView: View {
    @StateObject private var viewModel = OrdersViewModel()

    var body: some View {
        NavigationView {
            List(viewModel.orders) { order in
                NavigationLink(destination: OrderDetailView(order: order)) {
                    OrderRow(order: order)
                }
            }
            .navigationTitle("Orders")
            .toolbar {
                Button("Add") {
                    viewModel.showCreateOrder = true
                }
            }
        }
        .onAppear {
            viewModel.loadOrders()
        }
    }
}

class OrdersViewModel: ObservableObject {
    @Published var orders: [Order] = []
    private let sdk = BakersMateSDK.shared

    func loadOrders() {
        Task {
            let response = try await sdk.orders.getOrders()
            if response.success, let data = response.data {
                await MainActor.run {
                    self.orders = data
                }
            }
        }
    }
}
```

**Acceptance Criteria:**
- ✅ All views implemented
- ✅ Authentication works
- ✅ Order management works
- ✅ Product browsing works
- ✅ Capacity settings work
- ✅ Follows iOS design patterns

**Estimated Effort:** 16-24 hours

---

### Milestone 13: iOS Telemetry Sample
**Goal:** Demonstrate offline/online telemetry in iOS app

**Tasks:**
1. Add telemetry tracking throughout app
2. Create telemetry demo view
3. Add network status monitor
4. Add offline mode simulation
5. Add manual flush button
6. Show queue status

**Telemetry Demo View:**
```swift
struct TelemetryDemoView: View {
    @StateObject private var viewModel = TelemetryDemoViewModel()

    var body: some View {
        VStack(spacing: 20) {
            Text("Telemetry Demo")
                .font(.title)

            HStack {
                Text("Network:")
                Text(viewModel.isOnline ? "Online" : "Offline")
                    .foregroundColor(viewModel.isOnline ? .green : .red)
            }

            HStack {
                Text("Queued Events:")
                Text("\(viewModel.queueSize)")
            }

            Toggle("Simulate Offline", isOn: $viewModel.isSimulatingOffline)
                .padding()

            Button("Flush Queue") {
                viewModel.flushQueue()
            }
            .disabled(viewModel.queueSize == 0)

            Button("Track Test Event") {
                viewModel.trackTestEvent()
            }

            List(viewModel.recentEvents) { event in
                VStack(alignment: .leading) {
                    Text(event.eventName)
                        .font(.headline)
                    Text(event.timestamp)
                        .font(.caption)
                }
            }
        }
        .padding()
    }
}

class TelemetryDemoViewModel: ObservableObject {
    @Published var isOnline = true
    @Published var queueSize = 0
    @Published var isSimulatingOffline = false
    @Published var recentEvents: [TelemetryEvent] = []

    private let telemetryService = BakersMateSDK.shared.telemetry

    func trackTestEvent() {
        Task {
            await telemetryService.trackEvent(
                eventType: "test",
                eventName: "button_click",
                properties: ["location": "telemetry_demo"]
            )
            await updateQueueSize()
        }
    }

    func flushQueue() {
        Task {
            await telemetryService.flushQueue()
            await updateQueueSize()
        }
    }

    private func updateQueueSize() async {
        let size = await telemetryService.getQueueSize()
        await MainActor.run {
            self.queueSize = size
        }
    }
}
```

**Acceptance Criteria:**
- ✅ Events tracked throughout app
- ✅ Queue status displayed
- ✅ Can simulate offline
- ✅ Manual flush works
- ✅ Visual feedback present

**Estimated Effort:** 6-8 hours

---

## Summary of Deliverables (POC Focus)

### Code Artifacts
1. **Kotlin/JS build** - JavaScript artifacts for Angular
2. **Android Sample App** - Native Android app demonstrating SDK usage
3. **iOS Sample App** - Native iOS app (Swift) - OPTIONAL, requires macOS
4. **Local Azure Function** - Telemetry endpoint running locally (no deployment)
5. **Telemetry SDK** - Cross-platform telemetry with offline support

### Integration Points
- ✅ Angular using Kotlin/JS (web browser)
- ✅ Android using Kotlin AAR (native mobile)
- ⬜ iOS using Kotlin Framework (optional - requires macOS)
- ✅ All platforms share same local telemetry endpoint (http://localhost:7071/api/telemetry)

### Features Demonstrated
- ✅ Authentication across platforms using shared SDK
- ✅ Order management across platforms using shared SDK
- ✅ Product browsing with 152 ingredients
- ✅ Capacity settings
- ⬜ Offline-first telemetry with queue and flush
- ⬜ Network status monitoring
- ⬜ Telemetry logged to console and local file (no cloud)
- ✅ Cross-platform code sharing (critical POC goal)

### Local Development Setup
- **Backend API**: `func start` in src/BakersMate.Functions (runs on http://localhost:7071)
- **Angular App**: `npm start` in src/BakersMate.Angular (runs on http://localhost:4200)
- **Android App**: Open in Android Studio, run on emulator or device
- **iOS App** (optional): Open in Xcode, run on simulator or device (requires macOS)
- **Telemetry Logs**: Written to `src/BakersMate.Functions/logs/telemetry.log`

## Total Estimated Effort

| Phase | Hours |
|-------|-------|
| Phase 1: Angular + Kotlin | 15-22 hours |
| Phase 2: Android Sample | 20-30 hours |
| Phase 3: Telemetry Infrastructure | 23-32 hours |
| Phase 4: Telemetry Demos | 12-16 hours |
| Phase 5: iOS Sample | 26-38 hours |
| **Total** | **96-138 hours** |

**Estimated Timeline:** 12-17 weeks (8 hours/week)

## Dependencies & Prerequisites

**Required Tools:**
- Android Studio (for Android development)
- Xcode (for iOS development, macOS only)
- Visual Studio Code (for Angular)
- IntelliJ IDEA (for Kotlin development)
- Azure subscription (for Functions)

**Required SDKs:**
- Kotlin 1.9+
- Android SDK 24+
- iOS 13+
- Node.js 18+
- .NET 8+ (for Azure Functions)

**Required Knowledge:**
- Kotlin Multiplatform
- Android development (Kotlin)
- iOS development (Swift)
- Angular/TypeScript
- Azure Functions

## Success Metrics (POC)

**Critical POC Success Criteria:**
1. ✅ **Shared HTTP Requests Work**: Single Kotlin SDK successfully executes authenticated API calls from Angular, Android, and (optionally) iOS
2. ⬜ **Telemetry with Offline Queue**: Kotlin SDK can queue telemetry events offline and flush them to local endpoint when online

**Additional Success Indicators:**
- ✅ Single Kotlin codebase used across web and Android (iOS optional)
- ✅ Web and Android apps have feature parity
- ⬜ Telemetry works offline and syncs when online
- ⬜ < 100ms overhead for telemetry tracking
- ⬜ No data loss in offline mode
- ⬜ Telemetry visible in console and local log file
- ✅ Clean architecture on all platforms
- ✅ All components run locally - no cloud deployment required
