package com.bakersmate.android

import android.app.Application
import com.bakersmate.android.di.appModule
import org.koin.android.ext.koin.androidContext
import org.koin.android.ext.koin.androidLogger
import org.koin.core.context.startKoin
import org.koin.core.logger.Level

/**
 * BakersMate Application class
 *
 * Initializes Koin dependency injection and sets up the application-wide state.
 */
class BakersMateApplication : Application() {

    override fun onCreate() {
        super.onCreate()

        // Start Koin for dependency injection
        startKoin {
            // Log Koin operations (use Level.NONE in production)
            androidLogger(Level.DEBUG)

            // Reference Android context
            androidContext(this@BakersMateApplication)

            // Load application modules
            modules(appModule)
        }
    }
}
