package com.bakersmate.android.ui

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.ui.Modifier
import androidx.navigation.compose.rememberNavController
import com.bakersmate.android.navigation.NavGraph
import com.bakersmate.android.navigation.Screen
import com.bakersmate.android.ui.theme.BakersMateTheme
import com.bakersmate.shared.BakersMateSDK
import org.koin.android.ext.android.inject

/**
 * Main Activity for BakersMate Android App
 *
 * Uses Jetpack Compose for UI and Navigation Component for screen management.
 * Integrates with Kotlin Multiplatform SDK (BakersMateSDK).
 */
class MainActivity : ComponentActivity() {

    private val sdk: BakersMateSDK by inject()

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        setContent {
            BakersMateTheme {
                Surface(
                    modifier = Modifier.fillMaxSize(),
                    color = MaterialTheme.colorScheme.background
                ) {
                    val navController = rememberNavController()

                    // Determine start destination based on auth state
                    val startDestination = if (sdk.auth.isAuthenticated) {
                        Screen.Dashboard.route
                    } else {
                        Screen.Login.route
                    }

                    NavGraph(
                        navController = navController,
                        startDestination = startDestination
                    )
                }
            }
        }
    }
}
