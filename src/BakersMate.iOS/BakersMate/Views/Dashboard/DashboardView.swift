import SwiftUI

/**
 * DashboardView
 *
 * Main navigation hub using TabView.
 * Provides access to all app features:
 * - Orders
 * - Products
 * - Capacity Settings
 * - Telemetry Demo
 */
struct DashboardView: View {
    @EnvironmentObject var appState: AppState
    @State private var selectedTab = 0

    var body: some View {
        TabView(selection: $selectedTab) {
            OrderListView()
                .tabItem {
                    Label("Orders", systemImage: "list.clipboard")
                }
                .tag(0)

            ProductListView()
                .tabItem {
                    Label("Products", systemImage: "birthday.cake")
                }
                .tag(1)

            CapacityView()
                .tabItem {
                    Label("Capacity", systemImage: "gauge")
                }
                .tag(2)

            TelemetryDemoView()
                .tabItem {
                    Label("Telemetry", systemImage: "chart.bar")
                }
                .tag(3)
        }
    }
}

#Preview {
    DashboardView()
        .environmentObject(AppState())
}
