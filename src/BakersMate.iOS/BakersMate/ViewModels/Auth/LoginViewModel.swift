import Foundation
import SwiftUI

/**
 * LoginViewModel
 *
 * Handles login logic and state for LoginView.
 * Communicates with Kotlin SDK AuthService.
 */
@MainActor
class LoginViewModel: ObservableObject {
    @Published var email = ""
    @Published var password = ""
    @Published var isLoading = false
    @Published var errorMessage: String?

    // Kotlin SDK instance (will be injected once framework is linked)
    // private let authService = BakersMateSDK.shared.auth

    func login(appState: AppState) async {
        guard validate() else { return }

        isLoading = true
        errorMessage = nil

        // TODO: Integrate with Kotlin SDK once framework is linked
        // For now, this is a placeholder implementation
        do {
            // Simulated login - replace with actual SDK call:
            // let response = try await authService.login(email: email, password: password)

            // Simulate network delay
            try await Task.sleep(nanoseconds: 1_000_000_000)

            // Simulated success
            let user = User(
                id: UUID().uuidString,
                email: email,
                name: "Test User"
            )

            appState.login(user: user)
            isLoading = false
        } catch {
            errorMessage = error.localizedDescription
            isLoading = false
        }
    }

    private func validate() -> Bool {
        guard !email.isEmpty else {
            errorMessage = "Email is required"
            return false
        }

        guard email.contains("@") else {
            errorMessage = "Invalid email format"
            return false
        }

        guard !password.isEmpty else {
            errorMessage = "Password is required"
            return false
        }

        guard password.count >= 6 else {
            errorMessage = "Password must be at least 6 characters"
            return false
        }

        return true
    }
}
