import SwiftUI

/**
 * ProductListView
 *
 * Browse product templates with search functionality.
 * Shows products with their 152 ingredients.
 */
struct ProductListView: View {
    @StateObject private var viewModel = ProductListViewModel()
    @State private var searchText = ""

    var body: some View {
        NavigationView {
            Group {
                if viewModel.isLoading {
                    ProgressView("Loading products...")
                } else {
                    List(filteredProducts) { product in
                        NavigationLink(destination: ProductDetailView(productId: product.id)) {
                            ProductRowView(product: product)
                        }
                    }
                    .searchable(text: $searchText, prompt: "Search products")
                }
            }
            .navigationTitle("Products")
            .task {
                await viewModel.loadProducts()
            }
        }
    }

    private var filteredProducts: [ProductItem] {
        if searchText.isEmpty {
            return viewModel.products
        } else {
            return viewModel.products.filter {
                $0.name.localizedCaseInsensitiveContains(searchText)
            }
        }
    }
}

struct ProductRowView: View {
    let product: ProductItem

    var body: some View {
        VStack(alignment: .leading, spacing: 4) {
            Text(product.name)
                .font(.headline)
            Text("\(product.ingredientCount) ingredients")
                .font(.caption)
                .foregroundColor(.secondary)
        }
        .padding(.vertical, 4)
    }
}

struct ProductItem: Identifiable {
    let id: String
    let name: String
    let ingredientCount: Int
}

#Preview {
    ProductListView()
}
