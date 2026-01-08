package com.bakersmate.android.ui.products

import android.util.Log
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.dto.products.ProductDetail
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

data class ProductDetailUiState(
    val isLoading: Boolean = true,
    val error: String? = null,
    val product: ProductDetail? = null
)

class ProductDetailViewModel(
    private val sdk: BakersMateSDK
) : ViewModel() {

    private val _uiState = MutableStateFlow(ProductDetailUiState())
    val uiState: StateFlow<ProductDetailUiState> = _uiState.asStateFlow()

    fun loadProduct(productId: String) {
        viewModelScope.launch {
            Log.d(TAG, "loadProduct called with productId: $productId")
            _uiState.value = ProductDetailUiState(isLoading = true)

            try {
                Log.d(TAG, "Calling sdk.products.getProductById($productId)")
                val response = sdk.products.getProductById(productId)
                Log.d(TAG, "Response received - success: ${response.success}, data: ${response.data != null}, message: ${response.message}")

                val productData = response.data
                if (response.success && productData != null) {
                    Log.d(TAG, "Product loaded successfully: ${productData.productName}")
                    _uiState.value = ProductDetailUiState(
                        isLoading = false,
                        product = productData
                    )
                } else {
                    Log.e(TAG, "Failed to load product: ${response.message}")
                    _uiState.value = ProductDetailUiState(
                        isLoading = false,
                        error = response.message ?: "Failed to load product"
                    )
                }
            } catch (e: Exception) {
                Log.e(TAG, "Exception loading product: ${e.message}", e)
                _uiState.value = ProductDetailUiState(
                    isLoading = false,
                    error = e.message ?: "Unknown error occurred"
                )
            }
        }
    }

    companion object {
        private const val TAG = "ProductDetailViewModel"
    }

    fun retry(productId: String) {
        loadProduct(productId)
    }
}
