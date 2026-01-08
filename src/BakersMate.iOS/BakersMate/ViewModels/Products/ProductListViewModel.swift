import Foundation

@MainActor
class ProductListViewModel: ObservableObject {
    @Published var products: [ProductItem] = []
    @Published var isLoading = false

    func loadProducts() async {
        isLoading = true
        try? await Task.sleep(nanoseconds: 500_000_000)

        // Simulated data
        products = [
            ProductItem(id: "1", name: "Classic Sourdough Loaf", ingredientCount: 8),
            ProductItem(id: "2", name: "Chocolate Chip Cookies", ingredientCount: 12),
            ProductItem(id: "3", name: "Croissants", ingredientCount: 6)
        ]

        isLoading = false
    }
}
