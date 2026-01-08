package com.bakersmate.android.ui.orders

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.dto.orders.Order
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

data class OrderListUiState(
    val orders: List<Order> = emptyList(),
    val isLoading: Boolean = false,
    val error: String? = null
)

class OrderListViewModel(
    private val sdk: BakersMateSDK
) : ViewModel() {

    private val _uiState = MutableStateFlow(OrderListUiState())
    val uiState: StateFlow<OrderListUiState> = _uiState.asStateFlow()

    init {
        loadOrders()
    }

    fun loadOrders() {
        viewModelScope.launch {
            _uiState.value = OrderListUiState(isLoading = true)

            try {
                val response = sdk.orders.getAllOrders()

                if (response.success && response.data != null) {
                    _uiState.value = OrderListUiState(orders = response.data!!)
                } else {
                    _uiState.value = OrderListUiState(
                        error = response.message ?: "Failed to load orders"
                    )
                }
            } catch (e: Exception) {
                _uiState.value = OrderListUiState(error = e.message ?: "Unknown error")
            }
        }
    }
}
