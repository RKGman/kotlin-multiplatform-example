import SwiftUI

/**
 * CapacityView
 *
 * User capacity settings for scheduling.
 * Integrates with Kotlin SDK CapacityService.
 */
struct CapacityView: View {
    @StateObject private var viewModel = CapacityViewModel()

    var body: some View {
        NavigationView {
            Form {
                Section(header: Text("Daily Capacity")) {
                    Stepper(
                        "Orders per day: \(viewModel.ordersPerDay)",
                        value: $viewModel.ordersPerDay,
                        in: 1...100
                    )

                    Stepper(
                        "Items per day: \(viewModel.itemsPerDay)",
                        value: $viewModel.itemsPerDay,
                        in: 1...1000
                    )
                }

                Section(header: Text("Working Hours")) {
                    DatePicker(
                        "Start Time",
                        selection: $viewModel.startTime,
                        displayedComponents: .hourAndMinute
                    )

                    DatePicker(
                        "End Time",
                        selection: $viewModel.endTime,
                        displayedComponents: .hourAndMinute
                    )
                }

                Section {
                    Button("Save Settings") {
                        Task {
                            await viewModel.saveCapacity()
                        }
                    }
                    .frame(maxWidth: .infinity)
                    .disabled(viewModel.isSaving)

                    if viewModel.isSaving {
                        ProgressView()
                            .frame(maxWidth: .infinity)
                    }

                    if let message = viewModel.successMessage {
                        Text(message)
                            .foregroundColor(.green)
                            .font(.caption)
                    }
                }
            }
            .navigationTitle("Capacity Settings")
            .task {
                await viewModel.loadCapacity()
            }
        }
    }
}

#Preview {
    CapacityView()
}
