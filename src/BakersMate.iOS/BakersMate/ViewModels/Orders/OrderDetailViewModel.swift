import Foundation

/**
 * OrderDetailViewModel
 *
 * Manages state for a specific order detail view.
 */
@MainActor
class OrderDetailViewModel: ObservableObject {
    @Published var order: OrderItem?
    @Published var isLoading = false
    @Published var errorMessage: String?

    private let orderId: String

    init(orderId: String) {
        self.orderId = orderId
    }

    func loadOrder() async {
        isLoading = true
        errorMessage = nil

        // TODO: Replace with Kotlin SDK call
        // let response = try await orderService.getOrder(id: orderId)

        // Simulated data
        try? await Task.sleep(nanoseconds: 500_000_000)

        order = OrderItem(
            id: orderId,
            productName: "Classic Sourdough Loaf",
            quantity: 5,
            status: "Pending",
            dueDate: Date().addingTimeInterval(86400)
        )

        isLoading = false
    }
}
