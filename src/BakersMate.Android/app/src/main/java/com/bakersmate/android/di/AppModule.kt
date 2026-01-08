package com.bakersmate.android.di

import android.content.Context
import android.content.SharedPreferences
import com.bakersmate.shared.BakersMateSDK
import com.bakersmate.shared.network.HttpClientFactory
import com.bakersmate.shared.storage.SecureStorage
import com.bakersmate.shared.telemetry.TelemetryStorage
import com.bakersmate.shared.telemetry.ConnectivityMonitor
import com.bakersmate.shared.telemetry.DeviceInfo
import org.koin.android.ext.koin.androidContext
import org.koin.androidx.viewmodel.dsl.viewModel
import org.koin.dsl.module
import com.bakersmate.android.ui.auth.LoginViewModel
import com.bakersmate.android.ui.auth.RegisterViewModel
import com.bakersmate.android.ui.orders.OrderListViewModel
import com.bakersmate.android.ui.products.ProductListViewModel
import com.bakersmate.android.ui.products.ProductDetailViewModel
import com.bakersmate.android.ui.capacity.CapacityViewModel
import com.bakersmate.android.ui.telemetry.TelemetryDemoViewModel

/**
 * Koin Dependency Injection Module
 *
 * Defines all injectable dependencies including:
 * - Kotlin Multiplatform SDK (BakersMateSDK)
 * - ViewModels for each screen
 * - Storage implementations
 * - Telemetry components
 */
val appModule = module {

    // SharedPreferences for SecureStorage
    single<SharedPreferences> {
        androidContext().getSharedPreferences("bakersmate_auth_prefs", Context.MODE_PRIVATE)
    }

    // SecureStorage implementation (from Kotlin Multiplatform shared library)
    single {
        SecureStorage(androidContext())
    }

    // Telemetry Storage implementation
    single {
        TelemetryStorage(androidContext())
    }

    // Connectivity Monitor implementation
    single {
        ConnectivityMonitor(androidContext())
    }

    // Device Info implementation
    single {
        DeviceInfo(androidContext())
    }

    // BakersMate SDK (from Kotlin Multiplatform shared library)
    single {
        BakersMateSDK(
            baseUrl = "http://10.0.2.2:7031",
            storage = get(),
            telemetryStorage = get(),
            connectivityMonitor = get(),
            deviceInfo = get(),
            enableLogging = true
        )
    }

    // ViewModels
    viewModel { LoginViewModel(get()) }
    viewModel { RegisterViewModel(get()) }
    viewModel { OrderListViewModel(get()) }
    viewModel { ProductListViewModel(get()) }
    viewModel { ProductDetailViewModel(get()) }
    viewModel { CapacityViewModel(get()) }
    viewModel { TelemetryDemoViewModel(get(), get()) }
}
