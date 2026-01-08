import SwiftUI

/**
 * BakersMate iOS App
 *
 * Native iOS sample app demonstrating the Kotlin Multiplatform SDK.
 * Uses SwiftUI for the UI layer and integrates with the BakersMateKotlinShared framework.
 *
 * **Features:**
 * - Authentication (Login/Register)
 * - Order Management (Create, Read, Update, Delete)
 * - Product Browsing with 152 ingredients
 * - Capacity Settings
 * - Telemetry Demo (offline-first with queue and flush)
 *
 * **Architecture:** MVVM with SwiftUI
 * - Views: SwiftUI declarative UI
 * - ViewModels: ObservableObject classes with @Published properties
 * - Services: Kotlin SDK (shared business logic)
 */
@main
struct BakersMateApp: App {
    @StateObject private var appState = AppState()

    var body: some Scene {
        WindowGroup {
            ContentView()
                .environmentObject(appState)
        }
    }
}

/**
 * App-wide state management
 *
 * Manages authentication state and SDK initialization.
 */
class AppState: ObservableObject {
    @Published var isAuthenticated = false
    @Published var currentUser: User?

    // Kotlin SDK instance (will be initialized in Xcode project)
    // let sdk = BakersMateSDK(baseUrl: "http://localhost:7031")

    init() {
        // Check if user is already authenticated
        checkAuthStatus()
    }

    private func checkAuthStatus() {
        // TODO: Check if token exists in storage via Kotlin SDK
        // This will be implemented once the Kotlin Framework is linked
    }

    func login(user: User) {
        self.currentUser = user
        self.isAuthenticated = true
    }

    func logout() {
        self.currentUser = nil
        self.isAuthenticated = false
    }
}

/**
 * User model (temporary, will use Kotlin SDK model)
 */
struct User: Identifiable {
    let id: String
    let email: String
    let name: String?
}

/**
 * Main content view with navigation
 */
struct ContentView: View {
    @EnvironmentObject var appState: AppState

    var body: some View {
        Group {
            if appState.isAuthenticated {
                DashboardView()
            } else {
                LoginView()
            }
        }
    }
}
