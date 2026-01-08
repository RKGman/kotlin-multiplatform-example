import org.jetbrains.kotlin.gradle.dsl.JvmTarget
import org.jetbrains.kotlin.gradle.plugin.mpp.apple.XCFramework

plugins {
    kotlin("multiplatform") version "2.0.0"
    id("com.android.library") version "8.5.2"
    kotlin("plugin.serialization") version "2.0.0"
    `maven-publish`
}

group = "com.bakersmate"
version = "1.0.0-SNAPSHOT"

repositories {
    google()
    mavenCentral()
}

kotlin {
    // Android target configuration
    androidTarget {
        compilerOptions {
            jvmTarget.set(JvmTarget.JVM_1_8)
        }
        publishLibraryVariants("release", "debug")
    }

    // iOS targets with XCFramework
    val xcf = XCFramework("BakersMateShared")

    iosX64 {
        binaries.framework {
            baseName = "BakersMateShared"
            xcf.add(this)
            isStatic = true
        }
    }
    iosArm64 {
        binaries.framework {
            baseName = "BakersMateShared"
            xcf.add(this)
            isStatic = true
        }
    }
    iosSimulatorArm64 {
        binaries.framework {
            baseName = "BakersMateShared"
            xcf.add(this)
            isStatic = true
        }
    }

    // JavaScript/NPM target
    js(IR) {
        browser()
        binaries.executable()

        // Enable TypeScript definition generation for full type safety in Angular
        generateTypeScriptDefinitions()

        compilations.all {
            kotlinOptions {
                moduleKind = "umd"
                sourceMap = true
                sourceMapEmbedSources = "always"
            }
        }
    }

    sourceSets {
        val commonMain by getting {
            dependencies {
                // Serialization
                implementation("org.jetbrains.kotlinx:kotlinx-serialization-json:1.7.3")

                // Coroutines
                implementation("org.jetbrains.kotlinx:kotlinx-coroutines-core:1.9.0")

                // Ktor Client - Core
                implementation("io.ktor:ktor-client-core:2.3.12")
                implementation("io.ktor:ktor-client-content-negotiation:2.3.12")
                implementation("io.ktor:ktor-serialization-kotlinx-json:2.3.12")
                implementation("io.ktor:ktor-client-logging:2.3.12")
            }
        }
        val commonTest by getting {
            dependencies {
                implementation(kotlin("test"))
            }
        }
        val androidMain by getting {
            dependencies {
                // Ktor Client - Android Engine (OkHttp)
                implementation("io.ktor:ktor-client-okhttp:2.3.12")
            }
        }
        val androidUnitTest by getting
        val iosX64Main by getting
        val iosArm64Main by getting
        val iosSimulatorArm64Main by getting
        val iosMain by creating {
            dependsOn(commonMain)
            iosX64Main.dependsOn(this)
            iosArm64Main.dependsOn(this)
            iosSimulatorArm64Main.dependsOn(this)
            dependencies {
                // Ktor Client - iOS Engine (Darwin)
                implementation("io.ktor:ktor-client-darwin:2.3.12")
            }
        }
        val iosX64Test by getting
        val iosArm64Test by getting
        val iosSimulatorArm64Test by getting
        val iosTest by creating {
            dependsOn(commonTest)
            iosX64Test.dependsOn(this)
            iosArm64Test.dependsOn(this)
            iosSimulatorArm64Test.dependsOn(this)
        }
        val jsMain by getting {
            dependencies {
                // Ktor Client - JS Engine
                implementation("io.ktor:ktor-client-js:2.3.12")
            }
        }
        val jsTest by getting
    }
}

android {
    namespace = "com.bakersmate.shared"
    compileSdk = 34
    defaultConfig {
        minSdk = 24
    }
    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_1_8
        targetCompatibility = JavaVersion.VERSION_1_8
    }
}

// Publishing configuration
publishing {
    repositories {
        maven {
            name = "GitHubPackages"
            url = uri("https://maven.pkg.github.com/bakersmate/bakersmate-shared")
            credentials {
                username = project.findProperty("gpr.user") as String? ?: System.getenv("GITHUB_ACTOR")
                password = project.findProperty("gpr.key") as String? ?: System.getenv("GITHUB_TOKEN")
            }
        }
        // Local Maven repository for testing
        maven {
            name = "Local"
            url = uri("${project.buildDir}/repo")
        }
    }
}

// Task to generate package.json for npm publishing
tasks.register("generatePackageJson") {
    doLast {
        val packageJson = """
{
  "name": "@bakersmate/shared",
  "version": "${project.version}",
  "description": "BakersMate Shared Kotlin Multiplatform Library",
  "main": "kotlin/BakersMate-Shared.js",
  "types": "kotlin/BakersMate-Shared.d.ts",
  "author": "BakersMate",
  "license": "MIT",
  "keywords": [
    "bakersmate",
    "kotlin",
    "multiplatform",
    "api-client"
  ],
  "repository": {
    "type": "git",
    "url": "https://github.com/bakersmate/bakersmate-shared"
  },
  "peerDependencies": {
    "kotlinx-coroutines-core": "^1.9.0",
    "kotlinx-serialization-json": "^1.7.3"
  }
}
""".trimIndent()

        val outputDir = file("${buildDir}/js/packages/BakersMate-Shared")
        outputDir.mkdirs()
        file("${outputDir}/package.json").writeText(packageJson)
        println("Generated package.json at: ${outputDir}/package.json")
    }
}

// Note: Run ./gradlew generatePackageJson after building JS artifacts to create package.json

// Configure Node.js to use system installation instead of downloading
rootProject.plugins.withType<org.jetbrains.kotlin.gradle.targets.js.nodejs.NodeJsRootPlugin> {
    rootProject.the<org.jetbrains.kotlin.gradle.targets.js.nodejs.NodeJsRootExtension>().apply {
        download = false // Use system Node.js
        nodeVersion = "20.0.0" // Minimum version
    }
}

// Configure Yarn to use npm instead
rootProject.plugins.withType<org.jetbrains.kotlin.gradle.targets.js.yarn.YarnPlugin> {
    rootProject.the<org.jetbrains.kotlin.gradle.targets.js.yarn.YarnRootExtension>().apply {
        download = false // Use system Yarn or npm
    }
}

// Ensure proper npm registry is used
tasks.withType<org.jetbrains.kotlin.gradle.targets.js.npm.tasks.KotlinNpmInstallTask>().configureEach {
    doFirst {
        val rootJsDir = file("${project.buildDir}/js")
        rootJsDir.mkdirs()
        file("${rootJsDir}/.yarnrc").writeText("registry \"https://registry.npmjs.org\"\n")
    }
}
