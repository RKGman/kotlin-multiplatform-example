package com.bakersmate.android.ui.products

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.dto.products.Product
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

data class ProductListUiState(
    val products: List<Product> = emptyList(),
    val isLoading: Boolean = false,
    val error: String? = null
)

class ProductListViewModel(
    private val sdk: BakersMateSDK
) : ViewModel() {

    private val _uiState = MutableStateFlow(ProductListUiState())
    val uiState: StateFlow<ProductListUiState> = _uiState.asStateFlow()

    init {
        loadProducts()
    }

    fun loadProducts() {
        viewModelScope.launch {
            _uiState.value = ProductListUiState(isLoading = true)

            try {
                val response = sdk.products.getAllProducts()

                if (response.success && response.data != null) {
                    _uiState.value = ProductListUiState(products = response.data!!)
                } else {
                    _uiState.value = ProductListUiState(
                        error = response.message ?: "Failed to load products"
                    )
                }
            } catch (e: Exception) {
                _uiState.value = ProductListUiState(error = e.message ?: "Unknown error")
            }
        }
    }
}
