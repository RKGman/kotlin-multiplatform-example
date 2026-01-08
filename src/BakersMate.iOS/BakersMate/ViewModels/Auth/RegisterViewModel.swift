import Foundation
import SwiftUI

/**
 * RegisterViewModel
 *
 * Handles registration logic and state for RegisterView.
 * Communicates with Kotlin SDK AuthService.
 */
@MainActor
class RegisterViewModel: ObservableObject {
    @Published var email = ""
    @Published var password = ""
    @Published var confirmPassword = ""
    @Published var name = ""
    @Published var isLoading = false
    @Published var errorMessage: String?

    var isValid: Bool {
        !email.isEmpty &&
        !password.isEmpty &&
        !confirmPassword.isEmpty &&
        password == confirmPassword &&
        password.count >= 6
    }

    // Kotlin SDK instance (will be injected once framework is linked)
    // private let authService = BakersMateSDK.shared.auth

    func register(appState: AppState, dismiss: DismissAction) async {
        guard validate() else { return }

        isLoading = true
        errorMessage = nil

        // TODO: Integrate with Kotlin SDK once framework is linked
        do {
            // Simulated registration - replace with actual SDK call:
            // let response = try await authService.register(
            //     email: email,
            //     password: password,
            //     name: name.isEmpty ? nil : name
            // )

            // Simulate network delay
            try await Task.sleep(nanoseconds: 1_000_000_000)

            // Simulated success
            let user = User(
                id: UUID().uuidString,
                email: email,
                name: name.isEmpty ? nil : name
            )

            appState.login(user: user)
            dismiss()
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

        guard password == confirmPassword else {
            errorMessage = "Passwords do not match"
            return false
        }

        return true
    }
}
