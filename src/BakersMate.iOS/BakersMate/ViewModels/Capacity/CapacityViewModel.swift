import Foundation

@MainActor
class CapacityViewModel: ObservableObject {
    @Published var ordersPerDay = 10
    @Published var itemsPerDay = 100
    @Published var startTime = Calendar.current.date(from: DateComponents(hour: 8, minute: 0)) ?? Date()
    @Published var endTime = Calendar.current.date(from: DateComponents(hour: 17, minute: 0)) ?? Date()
    @Published var isSaving = false
    @Published var successMessage: String?

    func loadCapacity() async {
        // TODO: Load from Kotlin SDK
        try? await Task.sleep(nanoseconds: 500_000_000)
    }

    func saveCapacity() async {
        isSaving = true
        successMessage = nil

        // TODO: Save via Kotlin SDK
        try? await Task.sleep(nanoseconds: 1_000_000_000)

        successMessage = "Settings saved successfully"
        isSaving = false

        try? await Task.sleep(nanoseconds: 2_000_000_000)
        successMessage = nil
    }
}
