# BakersMate Shared Library - Build Instructions

Quick reference for building platform-specific artifacts from the Kotlin Multiplatform shared library.

## Current Build Status

| Platform | Artifact | Status | Size | Location |
|----------|----------|--------|------|----------|
| Android | release.aar | ✅ Built | 237 KB | `build/outputs/aar/BakersMate.Shared-release.aar` |
| Android | debug.aar | ✅ Built | 250 KB | `build/outputs/aar/BakersMate.Shared-debug.aar` |
| iOS | XCFramework | ⚠️ Not Built | - | Requires macOS |
| Web/JS | Bundle | ⚠️ Not Built | - | Run build command |

## Quick Build Commands

### Android
```bash
# Build release .aar (production)
./gradlew assembleRelease

# Build debug .aar (development)
./gradlew assembleDebug

# Build both
./gradlew assemble
```

**Output**: `build/outputs/aar/BakersMate.Shared-{release|debug}.aar`

### iOS (macOS only)
```bash
# Build XCFramework for all iOS targets
./gradlew assembleBakersMateSharedXCFramework

# Build individual frameworks
./gradlew linkReleaseFrameworkIosArm64      # iPhone/iPad devices
./gradlew linkReleaseFrameworkIosX64         # Intel Mac simulator
./gradlew linkReleaseFrameworkIosSimulatorArm64  # Apple Silicon simulator
```

**Output**: `build/XCFrameworks/release/BakersMateShared.xcframework`

**Targets**:
- `iosArm64` - Real iOS devices (iPhone, iPad)
- `iosX64` - iOS Simulator on Intel Macs
- `iosSimulatorArm64` - iOS Simulator on Apple Silicon Macs

### JavaScript/Web
```bash
# Production webpack bundle (recommended for web apps)
./gradlew jsBrowserProductionWebpack

# Development webpack bundle
./gradlew jsBrowserDevelopmentWebpack

# JS JAR file
./gradlew jsJar

# Generate package.json for npm
./gradlew generatePackageJson
```

**Outputs**:
- Webpack bundle: `build/dist/js/productionExecutable/`
- JS JAR: `build/libs/BakersMate.Shared-js-1.0.0-SNAPSHOT.jar`
- package.json: `build/js/packages/BakersMate.Shared/package.json`

### All Platforms
```bash
# Build everything (will skip iOS on non-macOS)
./gradlew build

# Clean and rebuild
./gradlew clean build
```

## Publishing

### Local Maven Repository
```bash
# Publish to ~/.m2/repository for local development
./gradlew publishToMavenLocal
```

Then in your Android project:
```kotlin
repositories {
    mavenLocal()
}

dependencies {
    implementation("com.bakersmate:BakersMate.Shared-android:1.0.0-SNAPSHOT")
}
```

### GitHub Packages (requires credentials)
```bash
# Publish to GitHub Packages
./gradlew publish
```

Requires environment variables:
- `GITHUB_ACTOR` - Your GitHub username
- `GITHUB_TOKEN` - Personal access token with packages write permission

## Verification Commands

### Check Built Artifacts
```bash
# Android .aar files
ls -lh build/outputs/aar/

# iOS frameworks (macOS only)
ls -lh build/bin/iosArm64/releaseFramework/
ls -lh build/XCFrameworks/release/

# JavaScript output
ls -lh build/dist/js/productionExecutable/
ls -lh build/libs/*.jar
```

### View Available Tasks
```bash
# All tasks
./gradlew tasks

# Build-specific tasks
./gradlew tasks --group=build

# Publishing tasks
./gradlew tasks --group=publishing
```

## Troubleshooting

### iOS Build Fails on Windows/Linux
**Problem**: `Task 'assembleBakersMateSharedXCFramework' not found` or similar

**Solution**: iOS builds require macOS with Xcode. You can build Android and JS targets on any platform.

### Out of Memory Error
**Problem**: `java.lang.OutOfMemoryError: Java heap space`

**Solution**: Increase Gradle heap size in `gradle.properties`:
```properties
org.gradle.jvmargs=-Xmx4g -XX:MaxMetaspaceSize=512m
```

### npm Registry Errors During Build
**Problem**: npm install failures with registry errors

**Solution**: These warnings don't affect the Kotlin compilation. The Kotlin code is compiled successfully even if npm dependencies fail to download.

### Clean Build Directory
```bash
# Remove all build artifacts
./gradlew clean

# Deep clean (including .gradle cache)
rm -rf build .gradle
./gradlew clean build
```

## Integration

After building the artifacts, refer to the comprehensive integration guide:

📖 **[Platform Integration Guide](../../Documents/PLATFORM_INTEGRATION_GUIDE.md)**

Contains detailed setup instructions for:
- Android (with Jetpack Compose examples)
- iOS (with SwiftUI examples)
- Web/Angular (with TypeScript examples)

## Project Structure

```
BakersMate.Shared/
├── src/
│   ├── commonMain/kotlin/          # Shared Kotlin code
│   ├── androidMain/kotlin/         # Android-specific code
│   ├── iosMain/kotlin/             # iOS-specific code
│   └── jsMain/kotlin/              # Web/JS-specific code
├── build/
│   ├── outputs/aar/                # ✅ Android .aar files (BUILT)
│   ├── XCFrameworks/               # iOS XCFramework (macOS only)
│   ├── dist/js/                    # JavaScript bundles
│   └── libs/                       # JAR files
├── build.gradle.kts                # Build configuration
└── BUILD.md                        # This file
```

## Version Info

- **Library Version**: 1.0.0-SNAPSHOT
- **Kotlin**: 2.0.0
- **Gradle**: 8.5+
- **Minimum SDK**: Android API 24 (Android 7.0)
- **iOS Deployment Target**: iOS 13.0+
