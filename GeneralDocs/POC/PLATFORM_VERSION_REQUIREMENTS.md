# Kotlin Multiplatform - Platform Version Requirements
## Minimum Versions for BakersMate Shared Library

---

## Quick Reference

| Platform | Minimum Version | Recommendation | Market Coverage |
|----------|----------------|----------------|-----------------|
| **Android** | API 24 (Android 7.0 Nougat) | API 24+ | ~95% of devices |
| **iOS** | iOS 12.0 | iOS 13.0+ | ~98% of devices |
| **Web** | ES6-capable browsers | ES6 (2015+) | ~98% of browsers |

---

## Android

### Minimum Requirements

```kotlin
// build.gradle.kts (in shared library)
android {
    compileSdk = 34
    
    defaultConfig {
        minSdk = 24      // ← Android 7.0 (Nougat)
        targetSdk = 34   // ← Latest
    }
}
```

### Version Details

| Component | Minimum | Reason |
|-----------|---------|--------|
| **Android API Level** | 24 | Kotlin Multiplatform generally supports API 21+, but modern Ktor and coroutines work best on API 24+ |
| **Android Version** | 7.0 Nougat (2016) | Released August 2016 |
| **Kotlin** | 1.9.0+ | Required for stable KMP support |
| **Gradle** | 8.0+ | For KMP plugin compatibility |
| **Java** | JDK 8 (1.8) | Target bytecode version |

### What This Means

**Market Coverage:**
- API 24+ covers ~95% of active Android devices (as of 2024)
- API 21+ would cover ~98%, but requires more workarounds

**Technical Details:**
- The `.aar` artifact is standard Android library format
- Works with any Android app targeting API 24+
- No special runtime dependencies required
- Apps using the library must also target minSdk 24+

**Developer Requirements:**
```gradle
// Consumer app's build.gradle
android {
    defaultConfig {
        minSdk = 24  // Must match or exceed library's minSdk
    }
}

dependencies {
    implementation("com.bakersmate:shared-android:1.0.0")
    // OR
    implementation(files("libs/BakersMate-Shared-release.aar"))
}
```

### Android Version Distribution (2024)

| Version | API Level | Market Share | Supported? |
|---------|-----------|--------------|------------|
| Android 14 | 34 | ~5% | ✅ Yes |
| Android 13 | 33 | ~18% | ✅ Yes |
| Android 12/12L | 31-32 | ~25% | ✅ Yes |
| Android 11 | 30 | ~15% | ✅ Yes |
| Android 10 | 29 | ~13% | ✅ Yes |
| Android 9 | 28 | ~8% | ✅ Yes |
| Android 8.x | 26-27 | ~7% | ✅ Yes |
| Android 7.x | 24-25 | ~4% | ✅ Yes |
| **Android 6.x** | **23** | **~3%** | ❌ No |
| **Android 5.x** | **21-22** | **~2%** | ❌ No |

**Total Coverage:** ~95% of active devices

---

## iOS

### Minimum Requirements

```kotlin
// build.gradle.kts (in shared library)
kotlin {
    iosX64()
    iosArm64()
    iosSimulatorArm64()
    
    targets.withType<org.jetbrains.kotlin.gradle.plugin.mpp.KotlinNativeTarget> {
        binaries.framework {
            baseName = "BakersMate_Shared"
            
            // Set deployment target
            iosDeploymentTarget = "12.0"  // ← Minimum iOS version
        }
    }
}
```

### Version Details

| Component | Minimum | Reason |
|-----------|---------|--------|
| **iOS Version** | 12.0 | Kotlin/Native reliably supports iOS 12+ |
| **Xcode** | 14.0+ | For compiling Kotlin/Native frameworks |
| **Swift** | 5.7+ | For consuming Kotlin frameworks |
| **CocoaPods** | 1.10+ | If using CocoaPods distribution |

### What This Means

**Market Coverage:**
- iOS 12+ covers ~98% of active iOS devices (as of 2024)
- iOS 13+ would cover ~97% (Apple publishes stats quarterly)

**Technical Details:**
- The `.framework` or `.xcframework` is a native iOS binary
- Compiled to ARM64 machine code (and x86_64 for simulator)
- No Kotlin runtime required - it's pure native code
- Works with Swift and Objective-C projects

**Architecture Support:**
```kotlin
// Produces frameworks for all architectures:
iosX64()              // Intel simulator (older Macs)
iosArm64()            // Physical devices (iPhone/iPad)
iosSimulatorArm64()   // M1/M2 Mac simulators
```

**Developer Requirements (Swift Package Manager):**
```swift
// Package.swift
let package = Package(
    name: "MyApp",
    platforms: [
        .iOS(.v12)  // Must match or exceed framework's deployment target
    ],
    dependencies: [
        .package(url: "https://github.com/bakersmate/shared-ios", from: "1.0.0")
    ]
)
```

**Developer Requirements (CocoaPods):**
```ruby
# Podfile
platform :ios, '12.0'  # Must match or exceed framework's deployment target

target 'MyApp' do
  use_frameworks!
  pod 'BakersMateShared', '~> 1.0'
end
```

### iOS Version Distribution (2024)

| Version | Release Date | Market Share | Supported? |
|---------|-------------|--------------|------------|
| iOS 17 | Sep 2023 | ~60% | ✅ Yes |
| iOS 16 | Sep 2022 | ~27% | ✅ Yes |
| iOS 15 | Sep 2021 | ~10% | ✅ Yes |
| iOS 14 | Sep 2020 | ~2% | ✅ Yes |
| iOS 13 | Sep 2019 | ~0.5% | ✅ Yes |
| iOS 12 | Sep 2018 | ~0.5% | ✅ Yes |
| **iOS 11** | **Sep 2017** | **<0.1%** | ❌ No |

**Total Coverage:** ~98% of active devices

**Supported Devices (iOS 12+):**
- iPhone 5s and later
- iPad Air and later
- iPad mini 2 and later
- iPod touch (6th generation) and later

---

## Web / JavaScript

### Minimum Requirements

```kotlin
// build.gradle.kts (in shared library)
kotlin {
    js(IR) {  // IR compiler (mandatory for modern KMP)
        browser {
            webpackTask {
                output.libraryTarget = "umd"  // Universal Module Definition
            }
        }
        binaries.executable()
    }
}
```

### Version Details

| Component | Minimum | Reason |
|-----------|---------|--------|
| **JavaScript** | ES6 (ES2015) | Kotlin/JS transpiles to ES6 by default |
| **Browsers** | See table below | Must support ES6, Promises, async/await |
| **Node.js** | 14+ | If using server-side (not typical for BakersMate) |
| **TypeScript** | 4.0+ | For type definitions (.d.ts files) |

### Browser Compatibility

**Minimum Browser Versions (ES6 Support):**

| Browser | Minimum Version | Release Date | Current Market Share |
|---------|----------------|--------------|---------------------|
| **Chrome** | 51+ | May 2016 | ✅ ~65% (all modern) |
| **Firefox** | 54+ | Jun 2017 | ✅ ~3% (all modern) |
| **Safari** | 10+ | Sep 2016 | ✅ ~20% (all modern) |
| **Edge** | 79+ (Chromium) | Jan 2020 | ✅ ~5% (all modern) |
| **Opera** | 38+ | Jun 2016 | ✅ ~2% (all modern) |
| **Safari iOS** | 10+ | Sep 2016 | ✅ Included in iOS stats |
| **Samsung Internet** | 5.0+ | Apr 2017 | ✅ ~3% |

**Internet Explorer:**
- ❌ IE 11 and below: **Not supported** (no ES6 support)
- Workaround: Transpile Kotlin/JS output to ES5 with Babel (adds complexity)

**Total Coverage:** ~98% of modern browsers

### What This Means

**Technical Details:**
- Kotlin compiles to JavaScript (ES6 by default)
- Produces `.js` file + `.d.ts` TypeScript definitions
- Includes Kotlin stdlib (~200KB, minified + gzipped ~50KB)
- Works with any modern bundler (webpack, Vite, Rollup)

**Developer Requirements (npm):**
```json
// package.json
{
  "dependencies": {
    "@bakersmate/shared": "^1.0.0"
  },
  "browserslist": [
    "> 1%",
    "last 2 versions",
    "not ie 11"  // Explicitly exclude IE11
  ]
}
```

**Developer Requirements (TypeScript):**
```typescript
// tsconfig.json
{
  "compilerOptions": {
    "target": "ES6",        // Minimum ES6
    "module": "ES2015",
    "lib": ["ES6", "DOM"],  // ES6 + DOM APIs
    "moduleResolution": "node"
  }
}
```

### Feature Requirements

The library requires these browser features:

| Feature | Browsers | Required For |
|---------|----------|--------------|
| **ES6 Classes** | All modern | Core Kotlin transpilation |
| **Promises** | All modern | Async operations |
| **async/await** | Chrome 55+, Safari 10.1+ | Coroutines |
| **Fetch API** | Chrome 42+, Safari 10.1+ | HTTP requests (Ktor) |
| **IndexedDB** | Chrome 24+, Safari 10+ | Telemetry storage |
| **localStorage** | All modern | Auth token storage |

---

## Dependency Version Requirements

### Kotlin Multiplatform Itself

```kotlin
// build.gradle.kts (root)
plugins {
    kotlin("multiplatform") version "1.9.21"  // Minimum 1.9.0
    kotlin("plugin.serialization") version "1.9.21"
}
```

### Core Dependencies

```kotlin
// commonMain dependencies
dependencies {
    // Coroutines
    implementation("org.jetbrains.kotlinx:kotlinx-coroutines-core:1.7.3")
    // Minimum: 1.6.0
    
    // Serialization
    implementation("org.jetbrains.kotlinx:kotlinx-serialization-json:1.6.2")
    // Minimum: 1.4.0
    
    // Ktor HTTP Client
    implementation("io.ktor:ktor-client-core:2.3.7")
    // Minimum: 2.0.0
}
```

### Platform-Specific Dependencies

**Android:**
```kotlin
androidMain.dependencies {
    implementation("io.ktor:ktor-client-android:2.3.7")
    implementation("androidx.datastore:datastore-preferences:1.0.0")
    // Requires AndroidX
}
```

**iOS:**
```kotlin
iosMain.dependencies {
    implementation("io.ktor:ktor-client-darwin:2.3.7")
    // No additional deps - uses iOS Foundation
}
```

**Web:**
```kotlin
jsMain.dependencies {
    implementation("io.ktor:ktor-client-js:2.3.7")
    // No additional deps - uses browser APIs
}
```

---

## Build Tool Requirements

### For Building the Shared Library

| Tool | Minimum Version | Recommended |
|------|----------------|-------------|
| **JDK** | 17 | 17+ (LTS) |
| **Gradle** | 8.0 | 8.5+ |
| **Xcode** | 14.0 | 15.0+ |
| **Android Studio** | 2022.3.1 (Giraffe) | Latest |

### For Consuming the Library

**Android Developers:**
- Android Studio 2022.3.1+ (Giraffe)
- Gradle 8.0+
- JDK 17+

**iOS Developers:**
- Xcode 14.0+
- CocoaPods 1.10+ OR Swift Package Manager
- macOS 12.0+ (for Xcode)

**Web Developers:**
- Node.js 14+ (for npm/yarn)
- Any modern bundler (webpack 5+, Vite 3+)
- TypeScript 4.0+ (optional but recommended)

---

## Breaking Down Version Requirements

### Why These Minimums?

#### Android API 24
- **Kotlin/Native compatibility:** While KMP supports API 21+, modern libraries (Ktor, Coroutines) work best on API 24+
- **TLS 1.2:** Native support for modern HTTPS
- **Java 8 features:** Lambda support, better performance
- **Market reality:** 95% coverage is excellent

#### iOS 12.0
- **Kotlin/Native stability:** iOS 12 is the minimum for reliable Kotlin/Native compilation
- **Modern Swift:** iOS 12+ has stable Swift ABI
- **Device support:** Covers devices from iPhone 5s onward
- **Market reality:** 98% coverage includes nearly all active devices

#### ES6 / Modern Browsers
- **Kotlin/JS output:** Transpiles to ES6 by default
- **Modern features:** Promises, async/await are essential
- **Performance:** ES6+ is significantly faster
- **Market reality:** IE11 is essentially dead (<1% globally)

---

## Lowering Minimum Versions (If Needed)

### Android: Support API 21

**Changes required:**
```kotlin
android {
    defaultConfig {
        minSdk = 21  // Lower to API 21
    }
}
```

**Implications:**
- Requires desugaring for Java 8 features
- Some Ktor features may need workarounds
- Testing on API 21-23 devices required
- Gains ~3% market coverage (worth it?)

**Additional config:**
```kotlin
android {
    compileOptions {
        isCoreLibraryDesugaringEnabled = true
    }
}

dependencies {
    coreLibraryDesugaring("com.android.tools:desugar_jdk_libs:2.0.4")
}
```

### iOS: Support iOS 11

**Changes required:**
```kotlin
iosDeploymentTarget = "11.0"
```

**Implications:**
- May have Kotlin/Native stability issues
- Limited testing by JetBrains on iOS 11
- Gains <0.5% market coverage (not worth it)

### Web: Support IE11 (Not Recommended)

**Changes required:**
```kotlin
js(IR) {
    browser {
        webpackTask {
            output.libraryTarget = "umd"
        }
    }
    // Add ES5 transpilation
}
```

**Implications:**
- Requires Babel transpilation pipeline
- Significantly larger bundle size
- Performance degradation
- No Promises/async support (need polyfills)
- Gains <1% market coverage (not worth it)

**Don't support IE11.** Microsoft ended support in June 2022.

---

## Recommendations for BakersMate

### Recommended Minimum Versions

```kotlin
// build.gradle.kts
android {
    defaultConfig {
        minSdk = 24        // Android 7.0+ (95% coverage)
        targetSdk = 34     // Latest
    }
}

kotlin {
    targets.withType<KotlinNativeTarget> {
        binaries.framework {
            iosDeploymentTarget = "13.0"  // iOS 13+ (97% coverage, more stable)
        }
    }
    
    js(IR) {
        // Default ES6 output (98% browser coverage)
    }
}
```

### Why These Recommendations?

| Platform | Minimum | Coverage | Stability | Recommendation |
|----------|---------|----------|-----------|----------------|
| **Android** | API 24 | 95% | ✅ Excellent | Use API 24 |
| **iOS** | iOS 13 | 97% | ✅ Very stable | Use iOS 13 (not 12) |
| **Web** | ES6 browsers | 98% | ✅ Excellent | Use ES6, no IE11 |

**Rationale:**
- iOS 13+ is more stable with Kotlin/Native than iOS 12
- The 1% difference in coverage is negligible
- Better developer experience and fewer edge cases

---

## Version Compatibility Matrix

### Full Compatibility Table

| Library Version | Kotlin | Min Android | Min iOS | Min Browsers | Gradle |
|----------------|--------|-------------|---------|--------------|--------|
| **1.0.0** | 1.9.21 | API 24 | iOS 12.0 | ES6 (2015+) | 8.0+ |
| Future 1.1.x | 1.9.x | API 24 | iOS 13.0 | ES6 (2015+) | 8.0+ |
| Future 2.0.x | 2.0.x | API 26 | iOS 14.0 | ES2020+ | 8.5+ |

---

## Summary

### ✅ Recommended Targets

```
Android:  API 24+ (Android 7.0+)    → 95% coverage
iOS:      iOS 13.0+                 → 97% coverage  
Web:      ES6 browsers (2015+)     → 98% coverage
```

### 📦 Artifacts Produced

- **Android:** `.aar` file (works with Gradle/Android Studio)
- **iOS:** `.xcframework` (works with Xcode/CocoaPods/SPM)
- **Web:** `.js` + `.d.ts` files (works with npm/webpack/Vite)

### 🎯 Market Coverage

**Total addressable market:** ~96% of all devices across all platforms

This is an excellent balance of:
- Maximum market coverage
- Minimum development complexity
- Best stability and performance
- Modern API support
