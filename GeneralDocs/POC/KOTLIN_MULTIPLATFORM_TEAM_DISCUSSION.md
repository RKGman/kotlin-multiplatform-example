# Kotlin Multiplatform for BakersMate
## Team Discussion & Decision Document

---

## Executive Summary

This document summarizes our exploration of using **Kotlin Multiplatform (KMP)** to create a shared API library for BakersMate that works across Android, iOS, and Web platforms. The goal is to write business logic once and compile it to native code for each platform, reducing code duplication and maintenance burden.

**Key Benefits:**
- Write core business logic once in Kotlin (80-90% code sharing)
- Compiles to truly native code for each platform (not a runtime bridge)
- Reduces duplication across 4+ client applications
- Maintains platform-specific optimizations where needed

**Proposed Extension:**
- Add offline telemetry capability with local storage and opportunistic flushing
- No background processing required (simplifies implementation)
- Platform-optimized storage (DataStore/Room for Android, CoreData for iOS, IndexedDB for Web)

---

## Current Architecture (v1.0)

The existing architecture supports:
- **Authentication** (register, login, logout, password reset)
- **Order Management** (CRUD operations, status transitions)
- **Product Management** (CRUD, ingredients, categories)
- **Capacity Management** (user capacity settings)

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Client Applications                      │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌──────────┐   │
│  │ Angular  │  │  React   │  │ Android  │  │   iOS    │   │
│  │   App    │  │   App    │  │   App    │  │   App    │   │
│  └────┬─────┘  └────┬─────┘  └────┬─────┘  └────┬─────┘   │
│       │             │              │              │         │
└───────┼─────────────┼──────────────┼──────────────┼─────────┘
        │             │              │              │
        └─────────────┴──────────────┴──────────────┘
                            │
        ┌───────────────────▼───────────────────┐
        │    BakersMate.Shared (Kotlin/MP)      │
        │  ┌─────────────────────────────────┐  │
        │  │        Public API Layer         │  │
        │  │  - AuthService                  │  │
        │  │  - OrderService                 │  │
        │  │  │  - ProductService               │  │
        │  │  - CapacityService              │  │
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │      Business Logic Layer       │  │
        │  │  - Authentication operations    │  │
        │  │  - Order management             │  │
        │  │  - Product management           │  │
        │  │  - Capacity management          │  │
        │  │  - State management             │  │
        │  │  - Error handling               │  │
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │      Infrastructure Layer       │  │
        │  │  - HTTP Client (Ktor)           │  │
        │  │  - JSON Serialization           │  │
        │  │  - Storage Interface            │  │
        │  │  - Request Interceptors         │  │
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │   Platform-Specific Impls       │  │
        │  │  - Android: SharedPreferences   │  │
        │  │  - iOS: NSUserDefaults          │  │
        │  │  - JS: localStorage             │  │
        │  └─────────────────────────────────┘  │
        └───────────────────┬───────────────────┘
                            │
                ┌───────────▼────────────┐
                │  BakersMate.Api        │
                │  (Azure Functions)     │
                └────────────────────────┘
```

---

## How Kotlin Multiplatform Works

### The Core Concept

Kotlin Multiplatform is **not** a runtime bridge or cross-platform framework. It's a **multi-target compiler** that:

1. Reads Kotlin source code
2. Compiles to **different native formats** per platform
3. Produces **platform-standard artifacts** (not a "wrapper")

### Compilation Flow

```
Shared Kotlin Code (commonMain)
        ↓
┌───────┴────────┬──────────┬──────────┐
│                │          │          │
▼                ▼          ▼          ▼
Android          iOS       Web        Desktop
(JVM bytecode)  (ARM64)   (JavaScript) (JVM)
    ↓              ↓          ↓          ↓
  .aar        .framework    .js       .jar
```

### What Developers Get

Different **native artifacts** for each platform:

| Platform | Artifact | Developer Experience |
|----------|----------|---------------------|
| **Android** | `.aar` file | Standard Android library (Gradle dependency) |
| **iOS** | `.framework` or `.xcframework` | Standard iOS framework (CocoaPods/SPM) |
| **Web** | `.js` + `.d.ts` | Standard npm package (JavaScript module) |

**Key Point:** Developers consume your library like any other native library for their platform. They don't need to know it's built with Kotlin Multiplatform.

---

## Code Sharing Model: expect/actual

### The Pattern

Write shared interface in `commonMain`, implement platform-specific logic in `androidMain`, `iosMain`, `jsMain`:

```kotlin
// commonMain/storage/TelemetryQueue.kt (shared interface)
expect class TelemetryQueue {
    suspend fun enqueue(message: TelemetryMessage)
    suspend fun dequeue(count: Int): List<TelemetryMessage>
    suspend fun size(): Int
}
```

```kotlin
// androidMain/storage/TelemetryQueue.kt (Android implementation)
actual class TelemetryQueue(private val context: Context) {
    private val dataStore: DataStore<Preferences> = ...
    
    actual suspend fun enqueue(message: TelemetryMessage) {
        dataStore.edit { prefs ->
            // Android DataStore API calls
        }
    }
}
```

```kotlin
// iosMain/storage/TelemetryQueue.kt (iOS implementation)
actual class TelemetryQueue {
    private val userDefaults = NSUserDefaults.standardUserDefaults
    
    actual suspend fun enqueue(message: TelemetryMessage) {
        userDefaults.setObject(...)  // iOS Foundation API calls
    }
}
```

```kotlin
// jsMain/storage/TelemetryQueue.kt (Web implementation)
actual class TelemetryQueue {
    private val db: IDBDatabase = ...
    
    actual suspend fun enqueue(message: TelemetryMessage) {
        db.transaction(...)  // Browser IndexedDB API calls
    }
}
```

### Project Structure

```
BakersMate.Shared/
├── src/
│   ├── commonMain/          # Shared code (80-90%)
│   │   └── kotlin/
│   │       ├── services/
│   │       │   ├── AuthService.kt
│   │       │   ├── OrderService.kt
│   │       │   ├── ProductService.kt
│   │       │   └── TelemetryService.kt
│   │       ├── dto/         # Data models
│   │       └── network/     # HTTP client
│   │
│   ├── androidMain/         # Android-specific (5-10%)
│   │   └── kotlin/
│   │       └── storage/
│   │           └── TelemetryQueue.kt  # DataStore/Room
│   │
│   ├── iosMain/             # iOS-specific (5-10%)
│   │   └── kotlin/
│   │       └── storage/
│   │           └── TelemetryQueue.kt  # CoreData/UserDefaults
│   │
│   └── jsMain/              # Web-specific (5-10%)
│       └── kotlin/
│           └── storage/
│               └── TelemetryQueue.kt  # IndexedDB
```

---

## Important Clarification: Native Code Compilation

### Question: How does `.kt` become native code?

The Kotlin files in platform directories (`androidMain/*.kt`, `iosMain/*.kt`) are **Kotlin source code** that:

1. **Call platform-native APIs** (Android SDK, iOS Foundation, Browser APIs)
2. **Get compiled to native formats** (JVM bytecode, ARM64 machine code, JavaScript)
3. **Run as native code** on each platform (no Kotlin interpreter needed)

### Example: Same Function, Different Platforms

**Kotlin Source (Platform-Specific):**

```kotlin
// androidMain - Kotlin calling Android APIs
actual class TelemetryQueue(ctx: Context) {
    private val prefs = ctx.getSharedPreferences("telemetry", 0)
    
    actual fun save(key: String, value: String) {
        prefs.edit().putString(key, value).apply()  // ← Android API
    }
}

// iosMain - Kotlin calling iOS APIs
actual class TelemetryQueue {
    private val defaults = NSUserDefaults.standardUserDefaults
    
    actual fun save(key: String, value: String) {
        defaults.setObject(value, forKey = key)  // ← iOS API
    }
}

// jsMain - Kotlin calling Browser APIs
actual class TelemetryQueue {
    actual fun save(key: String, value: String) {
        window.localStorage.setItem(key, value)  // ← Browser API
    }
}
```

**After Compilation:**

- **Android**: JVM bytecode calling `SharedPreferences.edit().putString()`
- **iOS**: Native ARM64 code calling `NSUserDefaults.setObject:forKey:`
- **Web**: JavaScript calling `window.localStorage.setItem()`

**The difference is the APIs you call:** `SharedPreferences` vs `NSUserDefaults` vs `localStorage`

All written in Kotlin, all compiled to native code.

---

## Proposed Extension: Offline Telemetry (v2.0)

### Requirements Summary

Add telemetry/analytics tracking that:
- ✅ Queues events locally when offline
- ✅ Automatically flushes when network becomes available
- ✅ Works without background processing (simplifies implementation)
- ✅ Handles storage quota limits gracefully
- ✅ Supports manual flush for guaranteed transmission

### Architecture Addition

```
        ┌───────────────────▼───────────────────┐
        │    BakersMate.Shared (Kotlin/MP)      │
        │  ┌─────────────────────────────────┐  │
        │  │        Public API Layer         │  │
        │  │  - AuthService                  │  │
        │  │  - OrderService                 │  │
        │  │  - ProductService               │  │
        │  │  - CapacityService              │  │
        │  │  - TelemetryService (NEW) ◄─────┼──┼─ Track events
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │      Business Logic Layer       │  │
        │  │  - Existing services logic      │  │
        │  │  - TelemetryQueueManager (NEW) │  │
        │  │  - FlushOrchestrator (NEW)     │  │
        │  │  - NetworkMonitor (NEW)        │  │
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │      Infrastructure Layer       │  │
        │  │  - HTTP Client (Ktor)           │  │
        │  │  - TelemetryQueue (NEW)         │  │ ◄─ Platform storage
        │  │  - FlushInterceptor (NEW)       │  │ ◄─ Auto-flush trigger
        │  └──────────────┬──────────────────┘  │
        │  ┌──────────────▼──────────────────┐  │
        │  │   Platform-Specific Storage     │  │
        │  │  Android: DataStore/Room        │  │
        │  │  iOS: UserDefaults/CoreData     │  │
        │  │  Web: IndexedDB                 │  │
        │  └─────────────────────────────────┘  │
        └───────────────────┬───────────────────┘
                            │
                ┌───────────▼────────────┐
                │  BakersMate.Api        │
                │  - /api/telemetry ◄────┼──── Batch upload
                └────────────────────────┘
```

### How Opportunistic Flushing Works

**No background processing required!**

1. **Track Event (Offline)**
   ```kotlin
   sdk.telemetry.track("button_click", mapOf("button_id" to "submit"))
   ```
   → Message saved to local queue (non-blocking, <50ms)

2. **Any API Request Succeeds** (e.g., user logs in, fetches orders)
   → `FlushInterceptor` triggers automatically
   → Checks network connectivity
   → Checks rate limit (30 seconds minimum between flushes)
   → If allowed, batches up to 50 messages
   → Sends to `/api/telemetry/batch` endpoint
   → Removes successfully sent messages from queue

3. **Manual Flush** (optional, for guaranteed delivery)
   ```kotlin
   val result = sdk.telemetry.flush()
   result.onSuccess { count -> 
       println("Flushed $count messages")
   }
   ```

### Platform Storage Implementation

| Platform | Storage Technology | Queue Limit | Notes |
|----------|-------------------|-------------|-------|
| **Android** | DataStore (simple) or Room (complex) | 1000 messages | Device storage limit |
| **iOS** | UserDefaults (simple) or CoreData (complex) | 1000 messages | Device storage limit |
| **Web** | IndexedDB | 1000 messages | ~50MB browser quota |

All storage implementations are **self-contained in the shared library**. Developers don't configure storage - we handle it.

### Developer Experience

**Initialization:**
```kotlin
// Android
val sdk = BakersMateSDK(
    apiUrl = "https://api.bakersmate.com",
    platformContext = applicationContext,  // Only needed for Android storage
    authStorage = SecureStorage(context),
    debug = BuildConfig.DEBUG
)

// Track events anywhere
sdk.telemetry.track("screen_view", mapOf("screen" to "OrderList"))

// That's it! Flushing happens automatically when app makes API calls
// Optional manual flush for guaranteed delivery:
sdk.telemetry.flush()
```

**iOS:**
```swift
let sdk = BakersMateSDK(
    apiUrl: "https://api.bakersmate.com",
    platformContext: PlatformContext(),
    authStorage: SecureStorage(),
    debug: true
)

await sdk.telemetry.track(event: "button_tap", properties: ["id": "submit"])
```

**Web:**
```typescript
const sdk = new BakersMateSDK(
    "https://api.bakersmate.com",
    new PlatformContext(),
    new SecureStorage(),
    true
);

await sdk.telemetry.track("page_view", { page: "dashboard" });
```

---

## Benefits Analysis

### Code Reduction

| Component | Current (per platform) | With KMP | Reduction |
|-----------|----------------------|----------|-----------|
| Auth logic | 350 lines × 4 platforms = 1400 lines | 250 lines shared + 100 platform-specific | **82%** |
| Order logic | 250 lines × 4 platforms = 1000 lines | 200 lines shared + 80 platform-specific | **86%** |
| Product logic | 280 lines × 4 platforms = 1120 lines | 220 lines shared + 90 platform-specific | **86%** |
| Telemetry | 300 lines × 4 platforms = 1200 lines | 250 lines shared + 120 platform-specific | **85%** |
| **Total** | **4720 lines** | **1040 lines** | **78%** |

### Maintenance Benefits

✅ **Single source of truth** for business logic  
✅ **Bug fixes once** affect all platforms  
✅ **New features** deploy simultaneously across platforms  
✅ **Type safety** across platform boundaries  
✅ **Consistent behavior** across all clients  
✅ **Easier testing** - test shared logic once  

### Platform-Specific Optimization

❌ **Not compromised** - Each platform can still optimize:
- Android uses DataStore/Room (efficient for Android)
- iOS uses UserDefaults/CoreData (optimized for iOS)
- Web uses IndexedDB (browser-standard)

---

## Risks & Considerations

### Learning Curve

**Risk:** Team needs to learn Kotlin Multiplatform concepts  
**Mitigation:**
- Well-documented architecture
- Clear expect/actual patterns
- Platform teams only touch platform-specific code (~10%)
- Comprehensive code examples provided

### Platform Updates

**Risk:** Platform API changes might break platform-specific code  
**Mitigation:**
- Platform-specific code is isolated (10% of codebase)
- Breaking changes limited to `actual` implementations
- Shared logic (90%) unaffected by platform updates

### Debugging

**Risk:** Debugging across platforms might be complex  
**Mitigation:**
- Each platform compiles to native debugging format
- Android: Standard Android Studio debugging
- iOS: Standard Xcode debugging
- Web: Standard browser DevTools
- Extensive logging in debug mode

### Build Complexity

**Risk:** Multi-platform builds add complexity  
**Mitigation:**
- Gradle handles all builds
- CI/CD can build all platforms in parallel
- Clear build documentation provided

---

## Implementation Plan

### Phase 1: Core Infrastructure (2-3 weeks)
- Set up Kotlin Multiplatform project structure
- Implement shared HTTP client and serialization
- Create expect/actual interfaces for storage
- Implement authentication service (v1.0)

### Phase 2: API Services (2-3 weeks)
- Migrate Order service to shared library
- Migrate Product service to shared library
- Migrate Capacity service to shared library
- Platform storage implementations

### Phase 3: Telemetry Extension (2-3 weeks)
- Implement TelemetryService and queue management
- Platform-specific storage (DataStore, CoreData, IndexedDB)
- Network monitoring and flush orchestration
- Backend telemetry endpoint

### Phase 4: Integration & Testing (2 weeks)
- Integrate with existing Angular app
- Create Android app using shared library
- Create iOS app using shared library
- End-to-end testing all platforms
- Performance testing and optimization

### Phase 5: Documentation & Rollout (1 week)
- Developer documentation
- Integration guides per platform
- Migration guide from existing services
- Team training

**Total Estimated Timeline:** 9-12 weeks

---

## Decision Points

### Must Decide:

1. **Proceed with Kotlin Multiplatform?**
   - Alternative: Continue maintaining separate codebases per platform
   
2. **Include offline telemetry in initial release?**
   - Alternative: Implement telemetry in Phase 2 after core services proven

3. **Migration strategy**
   - Big bang: Replace all services at once
   - Incremental: Migrate service-by-service (recommended)

4. **Resource allocation**
   - Dedicated team or spread across existing platform teams?
   - Who owns the shared library maintenance?

### Questions to Answer:

- Do we have Kotlin expertise in-house or need training?
- What's our comfort level with expect/actual pattern?
- How do we handle versioning across platforms?
- What's our rollback strategy if KMP doesn't work out?
- Do we publish to public registries (Maven, CocoaPods, npm) or private?

---

## Recommendation

**Proceed with Kotlin Multiplatform implementation** because:

1. **78%+ code reduction** across platforms reduces maintenance burden significantly
2. **Native compilation** ensures no performance compromise
3. **Self-contained library** with platform-optimized storage simplifies developer experience
4. **Offline telemetry** addresses real user need without background processing complexity
5. **Incremental migration** allows us to validate approach before full commitment

**Suggested Start:**
- Phase 1: Build Auth + Order services only
- Validate with one platform (Android is easiest)
- If successful, continue with remaining services
- Add telemetry as Phase 2 once core proven

---

## References

- Full Architecture Document: `KOTLIN_MULTIPLATFORM_TELEMETRY_ARCHITECTURE_v2.md`
- Kotlin Multiplatform Official Docs: https://kotlinlang.org/docs/multiplatform.html
- Ktor HTTP Client: https://ktor.io/docs/client.html
- kotlinx.serialization: https://github.com/Kotlin/kotlinx.serialization
