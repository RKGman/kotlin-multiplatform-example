# Kotlin/JS Export Requirements for Angular Integration

## Date: January 1, 2026

## Current Status

### ✅ What's Working
1. **Kotlin SDK Implementation** - Complete and functional
   - `BakersMateSDK.kt` - Main SDK class
   - `AuthService.kt`, `OrderService.kt`, `ProductService.kt`, `CapacityService.kt`
   - `ApiClient.kt` - HTTP client with Ktor
   - `SecureStorage.kt` - Platform-specific storage (including JS/Browser localStorage)
   - All DTOs/models for requests and responses

2. **Kotlin/JS Compilation** - Builds successfully
   - `./gradlew jsBrowserProductionWebpack` - ✅ Completes
   - JavaScript files generated in `build/compileSync/js/main/productionExecutable/kotlin/`
   - Webpack bundle created (but empty)

3. **Angular Facade Architecture** - Phase 1 Complete
   - TypeScript interfaces matching Kotlin API
   - HTTP adapters providing temporary implementation
   - Facade service ready to swap implementations
   - Angular app builds and runs

### ⚠️ Current Blocker

**JavaScript Export Annotations Missing**

The Kotlin code compiles to JavaScript, but the generated JS modules are empty UMD wrappers:

```javascript
// build/js/packages/BakersMate.Shared/kotlin/BakersMate.Shared.js
(function (root, factory) {
  // ... UMD wrapper ...
}(globalThis, function (_) {
  'use strict';
  //region block: pre-declaration
  //endregion  ← EMPTY! No actual code exported
  return _;
}));
```

**Root Cause**: Kotlin/JS requires explicit `@JsExport` annotations to expose classes and functions to JavaScript consumers.

## Solution: Add @JsExport Annotations

### Required Changes

#### 1. Enable JS Export in build.gradle.kts

Add to the `js(IR)` configuration:

```kotlin
js(IR) {
    browser()
    binaries.executable()
    compilations.all {
        kotlinOptions {
            moduleKind = "umd"
            sourceMap = true
            sourceMapEmbedSources = "always"
            // Add this:
            freeCompilerArgs += listOf(
                "-Xir-property-lazy-initialization"
            )
        }
    }
}
```

#### 2. Annotate BakersMateSDK for Export

Update `src/commonMain/kotlin/com/bakersmate/shared/BakersMateSDK.kt`:

```kotlin
package com.bakersmate.shared

import kotlin.js.JsExport

@JsExport
class BakersMateSDK(
    private val baseUrl: String,
    private val storage: SecureStorage,
    enableLogging: Boolean = false
) {
    val auth: AuthService
    val orders: OrderService
    val products: ProductService
    val capacity: CapacityService

    // ... rest of implementation
}
```

#### 3. Annotate Service Classes

Each service needs `@JsExport`:

```kotlin
// AuthService.kt
@JsExport
class AuthService(
    private val apiClient: ApiClient,
    private val storage: SecureStorage
) {
    // ... implementation
}

// Similar for OrderService, ProductService, CapacityService
```

#### 4. Annotate DTOs/Models

All data classes that cross the Kotlin/JS boundary need annotations:

```kotlin
// LoginRequest.kt
@JsExport
@Serializable
data class LoginRequest(
    val email: String,
    val password: String
)

// Similar for all DTOs
```

#### 5. Handle SecureStorage Platform Differences

For JavaScript/Browser usage, ensure the JS implementation is exported:

```kotlin
// src/jsMain/kotlin/com/bakersmate/shared/storage/SecureStorage.kt
@JsExport
actual class SecureStorage {
    actual fun saveToken(token: String) {
        localStorage.setItem(KEY_TOKEN, token)
    }
    // ... rest of implementation
}
```

### Alternative: Use @JsName Instead

If `@JsExport` causes issues, use `@JsName` for finer control:

```kotlin
@JsName("BakersMateSDK")
class BakersMateSDK(/*...*/) {
    @JsName("auth")
    val auth: AuthService

    @JsName("login")
    suspend fun login(request: LoginRequest): ApiResponse<LoginResponse> {
        return auth.login(request)
    }
}
```

## After Adding Exports

### Rebuild and Verify

```bash
cd src/BakersMate.Kotlin.Shared
./gradlew clean
./gradlew jsBrowserProductionWebpack
```

Verify the output includes actual code:

```bash
# Should show actual SDK code, not just empty wrapper
cat build/kotlin-webpack/js/productionExecutable/BakersMate.Shared.js
```

### Generate TypeScript Definitions

Kotlin/JS can generate `.d.ts` files automatically. Add to build.gradle.kts:

```kotlin
js(IR) {
    browser()
    binaries.executable()
    generateTypeScriptDefinitions() // Add this
}
```

This creates `BakersMate.Shared.d.ts` with TypeScript type definitions matching the Kotlin API.

### Update package.json

Manually update or regenerate to include types:

```json
{
  "name": "@bakersmate/shared",
  "version": "1.0.0-SNAPSHOT",
  "main": "kotlin/BakersMate.Shared.js",
  "types": "kotlin/BakersMate.Shared.d.ts",
  "module": "kotlin/BakersMate.Shared.js"
}
```

## Angular Integration Steps (After Exports Working)

### 1. Install the Kotlin SDK Package

```bash
cd src/BakersMate.Angular
npm install ../BakersMate.Kotlin.Shared/build/js/packages/BakersMate.Shared
```

Or add to package.json:

```json
{
  "dependencies": {
    "@bakersmate/shared": "file:../BakersMate.Kotlin.Shared/build/js/packages/BakersMate.Shared"
  }
}
```

### 2. Import in TypeScript

```typescript
import { BakersMateSDK, SecureStorage } from '@bakersmate/shared';

// Or if named exports don't work:
import BakersMate from '@bakersmate/shared';
const { BakersMateSDK, SecureStorage } = BakersMate;
```

### 3. Initialize and Swap in Facade

```typescript
// app.module.ts or main.ts
import { environment } from './environments/environment';

// Initialize Kotlin SDK
const storage = new SecureStorage(); // JS/Browser implementation
const kotlinSdk = new BakersMateSDK(
  environment.apiUrl,
  storage,
  !environment.production
);

// In app.component.ts or appropriate initialization point
constructor(private sdk: KotlinSdkService) {
  // Swap HTTP adapters for Kotlin SDK
  this.sdk.useKotlinSdk(kotlinSdk);
}
```

### 4. Verify Integration

All components using the facade should now use the Kotlin SDK with zero code changes:

```typescript
// This component doesn't change at all!
@Component({...})
export class OrdersComponent {
  constructor(private sdk: KotlinSdkService) {}

  async loadOrders() {
    // Still works, now using Kotlin SDK under the hood
    const response = await this.sdk.orders.getOrders();
  }
}
```

## Timeline

### Immediate (Can Do Now)
1. Add `@JsExport` annotations to Kotlin classes
2. Rebuild Kotlin/JS bundle
3. Verify JavaScript exports work

### Phase 2 (After Exports Working)
1. Install Kotlin SDK in Angular
2. Swap facade implementation
3. Remove HTTP adapters
4. Test full integration

## Benefits of Completing This

### Single Source of Truth
- API logic in one place (Kotlin)
- No duplication between web and mobile
- Easier to maintain and update

### Type Safety Across Platforms
- Shared DTOs ensure consistency
- Compile-time checks prevent API mismatches
- Same models on web, Android, iOS

### Performance
- Native Ktor HTTP client (vs Angular HttpClient)
- Coroutines for async operations
- Smaller bundle (shared with mobile)

### Future-Proof
- Easy to add new platforms (Desktop, etc.)
- Kotlin Multiplatform ecosystem
- Modern development approach

## Questions

1. **Should we add @JsExport annotations now?** - This enables full Kotlin SDK integration
2. **Alternative approach?** - Keep HTTP adapters and use Kotlin SDK only for mobile (Android/iOS)
3. **Gradual migration?** - Export one service at a time to test integration

## Recommendation

**Proceed with adding @JsExport annotations** to complete the multiplatform vision:
- Relatively small change (annotation per class)
- Unlocks single codebase benefits
- Angular facade architecture makes swap seamless
- Can be done incrementally (one service at a time)

The architectural foundation is solid - we just need to expose the Kotlin code to JavaScript!
