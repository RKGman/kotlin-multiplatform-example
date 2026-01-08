import SwiftUI

/**
 * Login View
 *
 * User authentication screen with email/password fields.
 * Integrates with Kotlin SDK AuthService for authentication.
 */
struct LoginView: View {
    @EnvironmentObject var appState: AppState
    @StateObject private var viewModel = LoginViewModel()
    @State private var showingRegister = false

    var body: some View {
        NavigationView {
            VStack(spacing: 24) {
                // App Logo/Title
                VStack(spacing: 8) {
                    Image(systemName: "birthday.cake.fill")
                        .font(.system(size: 64))
                        .foregroundColor(.blue)

                    Text("BakersMate")
                        .font(.largeTitle)
                        .fontWeight(.bold)

                    Text("iOS Sample App")
                        .font(.subheadline)
                        .foregroundColor(.secondary)
                }
                .padding(.bottom, 32)

                // Login Form
                VStack(spacing: 16) {
                    TextField("Email", text: $viewModel.email)
                        .textFieldStyle(.roundedBorder)
                        .textInputAutocapitalization(.never)
                        .keyboardType(.emailAddress)
                        .autocorrectionDisabled()

                    SecureField("Password", text: $viewModel.password)
                        .textFieldStyle(.roundedBorder)

                    if let error = viewModel.errorMessage {
                        Text(error)
                            .font(.caption)
                            .foregroundColor(.red)
                            .frame(maxWidth: .infinity, alignment: .leading)
                    }

                    Button(action: {
                        Task {
                            await viewModel.login(appState: appState)
                        }
                    }) {
                        if viewModel.isLoading {
                            ProgressView()
                                .tint(.white)
                        } else {
                            Text("Login")
                        }
                    }
                    .frame(maxWidth: .infinity)
                    .padding()
                    .background(Color.blue)
                    .foregroundColor(.white)
                    .cornerRadius(8)
                    .disabled(viewModel.isLoading)
                }
                .padding(.horizontal)

                // Register Link
                Button(action: {
                    showingRegister = true
                }) {
                    Text("Don't have an account? Register")
                        .font(.subheadline)
                }
                .padding(.top, 16)

                Spacer()
            }
            .padding()
            .navigationTitle("Login")
            .navigationBarTitleDisplayMode(.inline)
            .sheet(isPresented: $showingRegister) {
                RegisterView()
            }
        }
    }
}

#Preview {
    LoginView()
        .environmentObject(AppState())
}
