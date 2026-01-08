import Foundation

@MainActor
class ProductDetailViewModel: ObservableObject {
    @Published var product: ProductDetail?
    @Published var isLoading = false

    private let productId: String

    init(productId: String) {
        self.productId = productId
    }

    func loadProduct() async {
        isLoading = true
        try? await Task.sleep(nanoseconds: 500_000_000)

        // Simulated data
        product = ProductDetail(
            id: productId,
            name: "Classic Sourdough Loaf",
            ingredients: [
                Ingredient(name: "Bread Flour", quantity: "500g", category: "Flour"),
                Ingredient(name: "Water", quantity: "350ml", category: "Liquid"),
                Ingredient(name: "Salt", quantity: "10g", category: "Seasoning"),
                Ingredient(name: "Active Sourdough Starter", quantity: "100g", category: "Leavening")
            ]
        )

        isLoading = false
    }
}
