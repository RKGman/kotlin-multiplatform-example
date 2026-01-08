# BakersMate.Shared

This is a Kotlin Multiplatform project that contains the shared business logic for the BakersMate application.

## Current State

The project is configured with the following targets:
- Android
- iOS (iosX64, iosArm64, iosSimulatorArm64)
- JS

The following DTOs have been created in `src/commonMain/kotlin/com/bakersmate/shared/dto`:
- `LoginRequest`
- `LoginResponse`
- `RegisterRequest`
- `RegisterResponse`
- `ForgotPasswordRequest`
- `ForgotPasswordResponse`
- `ResetPasswordRequest`
- `ResetPasswordResponse`

## Build Issues

The initial build was failing due to an issue with the `native.cocoapods` plugin on a Windows machine. This plugin is used to create a CocoaPod for the iOS target, but it is only fully supported on macOS.

To resolve this issue, the `native.cocoapods` plugin has been removed from the `build.gradle.kts` file, and the `cocoapods` block has been commented out.

## Next Steps

- Continue adding DTOs and business logic to the `commonMain` source set.
- To enable iOS development, the `native.cocoapods` plugin and the `cocoapods` block can be re-enabled on a macOS machine.
