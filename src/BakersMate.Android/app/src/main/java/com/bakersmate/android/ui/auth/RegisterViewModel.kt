package com.bakersmate.android.ui.auth

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.dto.auth.RegisterRequest
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.launch

data class RegisterUiState(
    val isLoading: Boolean = false,
    val error: String? = null,
    val isSuccess: Boolean = false
)

class RegisterViewModel(
    private val sdk: BakersMateSDK
) : ViewModel() {

    private val _uiState = MutableStateFlow(RegisterUiState())
    val uiState: StateFlow<RegisterUiState> = _uiState.asStateFlow()

    fun register(
        email: String,
        password: String,
        firstName: String,
        lastName: String,
        bakeryName: String
    ) {
        viewModelScope.launch {
            _uiState.value = RegisterUiState(isLoading = true)

            try {
                val request = RegisterRequest(
                    email = email,
                    password = password
                )
                val response = sdk.auth.register(request)

                if (response.success) {
                    _uiState.value = RegisterUiState(isSuccess = true)
                } else {
                    _uiState.value = RegisterUiState(error = response.message ?: "Registration failed")
                }
            } catch (e: Exception) {
                _uiState.value = RegisterUiState(error = e.message ?: "Unknown error")
            }
        }
    }

    fun clearError() {
        _uiState.value = _uiState.value.copy(error = null)
    }
}
