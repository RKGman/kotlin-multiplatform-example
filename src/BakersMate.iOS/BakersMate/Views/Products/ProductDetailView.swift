import SwiftUI

/**
 * ProductDetailView
 *
 * Shows product details including ingredients grouped by category.
 * Demonstrates the 152-ingredient system.
 */
struct ProductDetailView: View {
    let productId: String
    @StateObject private var viewModel: ProductDetailViewModel

    init(productId: String) {
        self.productId = productId
        _viewModel = StateObject(wrappedValue: ProductDetailViewModel(productId: productId))
    }

    var body: some View {
        Group {
            if viewModel.isLoading {
                ProgressView("Loading product...")
            } else if let product = viewModel.product {
                List {
                    Section(header: Text("Product Info")) {
                        Text(product.name)
                            .font(.headline)
                        Text("Total Ingredients: \(product.ingredients.count)")
                            .foregroundColor(.secondary)
                    }

                    ForEach(groupedIngredients, id: \.key) { category, ingredients in
                        Section(header: Text(category)) {
                            ForEach(ingredients, id: \.name) { ingredient in
                                HStack {
                                    Text(ingredient.name)
                                    Spacer()
                                    Text(ingredient.quantity)
                                        .foregroundColor(.secondary)
                                }
                            }
                        }
                    }
                }
            }
        }
        .navigationTitle("Product Details")
        .navigationBarTitleDisplayMode(.inline)
        .task {
            await viewModel.loadProduct()
        }
    }

    private var groupedIngredients: [(key: String, value: [Ingredient])] {
        Dictionary(grouping: viewModel.product?.ingredients ?? []) { $0.category }
            .sorted { $0.key < $1.key }
    }
}

struct Ingredient {
    let name: String
    let quantity: String
    let category: String
}

struct ProductDetail {
    let id: String
    let name: String
    let ingredients: [Ingredient]
}

#Preview {
    NavigationView {
        ProductDetailView(productId: "test-id")
    }
}
