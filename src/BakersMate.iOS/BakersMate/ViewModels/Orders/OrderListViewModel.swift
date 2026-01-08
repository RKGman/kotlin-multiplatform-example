import Foundation

/**
 * OrderListViewModel
 *
 * Manages state and business logic for OrderListView.
 * Integrates with Kotlin SDK OrderService.
 */
@MainActor
class OrderListViewModel: ObservableObject {
    @Published var orders: [OrderItem] = []
    @Published var isLoading = false
    @Published var errorMessage: String?

    // Kotlin SDK instance (will be injected once framework is linked)
    // private let orderService = BakersMateSDK.shared.orders

    func loadOrders() async {
        isLoading = true
        errorMessage = nil

        // TODO: Replace with Kotlin SDK call
        // let response = try await orderService.getOrders()

        // Simulated data
        try? await Task.sleep(nanoseconds: 500_000_000)

        orders = [
            OrderItem(
                id: "1",
                productName: "Classic Sourdough Loaf",
                quantity: 5,
                status: "Pending",
                dueDate: Date().addingTimeInterval(86400)
            ),
            OrderItem(
                id: "2",
                productName: "Chocolate Chip Cookies",
                quantity: 24,
                status: "InProgress",
                dueDate: Date()
            ),
            OrderItem(
                id: "3",
                productName: "Croissants",
                quantity: 12,
                status: "Completed",
                dueDate: Date().addingTimeInterval(-86400)
            )
        ]

        isLoading = false
    }
}
