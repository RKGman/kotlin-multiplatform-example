import SwiftUI

/**
 * OrderDetailView
 *
 * Shows detailed information about a specific order.
 * Allows updating order status and details.
 */
struct OrderDetailView: View {
    let orderId: String
    @StateObject private var viewModel: OrderDetailViewModel

    init(orderId: String) {
        self.orderId = orderId
        _viewModel = StateObject(wrappedValue: OrderDetailViewModel(orderId: orderId))
    }

    var body: some View {
        Group {
            if viewModel.isLoading {
                ProgressView("Loading order...")
            } else if let order = viewModel.order {
                Form {
                    Section(header: Text("Product")) {
                        Text(order.productName)
                            .font(.headline)
                    }

                    Section(header: Text("Details")) {
                        LabeledContent("Quantity", value: "\(order.quantity)")
                        LabeledContent("Status", value: order.status)
                        if let dueDate = order.dueDate {
                            LabeledContent("Due Date", value: dueDate, format: .dateTime)
                        }
                    }

                    Section(header: Text("Actions")) {
                        Button("Start Order") {
                            // TODO: Implement with Kotlin SDK
                        }
                        .disabled(order.status != "Pending")

                        Button("Mark Complete") {
                            // TODO: Implement with Kotlin SDK
                        }
                        .disabled(order.status != "InProgress")

                        Button("Cancel Order") {
                            // TODO: Implement with Kotlin SDK
                        }
                        .foregroundColor(.red)
                        .disabled(order.status == "Cancelled" || order.status == "Completed")
                    }
                }
            } else {
                ContentUnavailableView(
                    "Order Not Found",
                    systemImage: "exclamationmark.triangle",
                    description: Text("Unable to load order details")
                )
            }
        }
        .navigationTitle("Order Details")
        .navigationBarTitleDisplayMode(.inline)
        .task {
            await viewModel.loadOrder()
        }
    }
}

#Preview {
    NavigationView {
        OrderDetailView(orderId: "test-order-id")
    }
}
