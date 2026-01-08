package com.bakersmate.android.ui.capacity

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.dto.capacity.UserCapacityResponse
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

data class CapacityUiState(
    val capacity: UserCapacityResponse? = null,
    val isLoading: Boolean = false,
    val error: String? = null
)

class CapacityViewModel(
    private val sdk: BakersMateSDK
) : ViewModel() {

    private val _uiState = MutableStateFlow(CapacityUiState())
    val uiState: StateFlow<CapacityUiState> = _uiState.asStateFlow()

    init {
        loadCapacity()
    }

    fun loadCapacity() {
        viewModelScope.launch {
            _uiState.value = CapacityUiState(isLoading = true)

            try {
                val response = sdk.capacity.getUserCapacity()

                if (response.success && response.data != null) {
                    _uiState.value = CapacityUiState(capacity = response.data)
                } else {
                    _uiState.value = CapacityUiState(
                        error = response.message ?: "Failed to load capacity"
                    )
                }
            } catch (e: Exception) {
                _uiState.value = CapacityUiState(error = e.message ?: "Unknown error")
            }
        }
    }
}
