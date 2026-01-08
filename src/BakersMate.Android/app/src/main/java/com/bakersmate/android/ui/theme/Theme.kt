package com.bakersmate.android.ui.theme

import androidx.compose.foundation.isSystemInDarkTheme
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.darkColorScheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color

// BakersMate Brand Colors
private val BakersBrown = Color(0xFF8B4513)
private val BakersBrownDark = Color(0xFF5C2E0A)
private val BakersOrange = Color(0xFFFFA726)

private val DarkColorScheme = darkColorScheme(
    primary = BakersBrown,
    secondary = BakersOrange,
    tertiary = BakersBrownDark
)

private val LightColorScheme = lightColorScheme(
    primary = BakersBrown,
    secondary = BakersOrange,
    tertiary = BakersBrownDark
)

@Composable
fun BakersMateTheme(
    darkTheme: Boolean = isSystemInDarkTheme(),
    content: @Composable () -> Unit
) {
    val colorScheme = if (darkTheme) {
        DarkColorScheme
    } else {
        LightColorScheme
    }

    MaterialTheme(
        colorScheme = colorScheme,
        typography = Typography,
        content = content
    )
}
