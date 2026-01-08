import SwiftUI

/**
 * OrderListView
 *
 * Displays list of orders with status indicators.
 * Integrates with Kotlin SDK OrderService.
 */
struct OrderListView: View {
    @EnvironmentObject var appState: AppState
    @StateObject private var viewModel = OrderListViewModel()
    @State private var showingCreateOrder = false

    var body: some View {
        NavigationView {
            Group {
                if viewModel.isLoading {
                    ProgressView("Loading orders...")
                } else if viewModel.orders.isEmpty {
                    VStack(spacing: 16) {
                        Image(systemName: "tray")
                            .font(.system(size: 64))
                            .foregroundColor(.secondary)
                        Text("No orders yet")
                            .font(.headline)
                        Button("Create First Order") {
                            showingCreateOrder = true
                        }
                    }
                } else {
                    List {
                        ForEach(viewModel.orders) { order in
                            NavigationLink(destination: OrderDetailView(orderId: order.id)) {
                                OrderRowView(order: order)
                            }
                        }
                    }
                    .refreshable {
                        await viewModel.loadOrders()
                    }
                }
            }
            .navigationTitle("Orders")
            .toolbar {
                ToolbarItem(placement: .primaryAction) {
                    Button(action: {
                        showingCreateOrder = true
                    }) {
                        Image(systemName: "plus")
                    }
                }
                ToolbarItem(placement: .navigationBarLeading) {
                    Button("Logout") {
                        appState.logout()
                    }
                }
            }
            .sheet(isPresented: $showingCreateOrder) {
                // CreateOrderView() - to be implemented
                Text("Create Order")
            }
            .task {
                await viewModel.loadOrders()
            }
        }
    }
}

/**
 * Order Row Component
 */
struct OrderRowView: View {
    let order: OrderItem

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            HStack {
                Text(order.productName)
                    .font(.headline)
                Spacer()
                StatusBadge(status: order.status)
            }

            Text("Quantity: \(order.quantity)")
                .font(.subheadline)
                .foregroundColor(.secondary)

            if let dueDate = order.dueDate {
                Text("Due: \(dueDate, style: .date)")
                    .font(.caption)
                    .foregroundColor(.secondary)
            }
        }
        .padding(.vertical, 4)
    }
}

/**
 * Status Badge Component
 */
struct StatusBadge: View {
    let status: String

    var body: some View {
        Text(status)
            .font(.caption)
            .fontWeight(.semibold)
            .padding(.horizontal, 8)
            .padding(.vertical, 4)
            .background(statusColor.opacity(0.2))
            .foregroundColor(statusColor)
            .cornerRadius(4)
    }

    private var statusColor: Color {
        switch status.lowercased() {
        case "pending":
            return .orange
        case "inprogress", "in progress":
            return .blue
        case "completed":
            return .green
        case "cancelled":
            return .red
        default:
            return .gray
        }
    }
}

/**
 * Temporary Order model (will use Kotlin SDK model)
 */
struct OrderItem: Identifiable {
    let id: String
    let productName: String
    let quantity: Int
    let status: String
    let dueDate: Date?
}

#Preview {
    OrderListView()
        .environmentObject(AppState())
}
