package com.bakersmate.android.ui.products

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.automirrored.filled.ArrowBack
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import com.bakersmate.shared.dto.products.ProductDetail
import com.bakersmate.shared.dto.products.ProductIngredient
import com.bakersmate.shared.dto.products.ProductStep
import org.koin.androidx.compose.koinViewModel

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun ProductDetailScreen(
    productId: String,
    onNavigateBack: () -> Unit,
    viewModel: ProductDetailViewModel = koinViewModel()
) {
    val uiState by viewModel.uiState.collectAsState()

    // Load product when screen is first composed
    LaunchedEffect(productId) {
        viewModel.loadProduct(productId)
    }

    Scaffold(
        topBar = {
            TopAppBar(
                title = { Text(uiState.product?.productName ?: "Product Details") },
                navigationIcon = {
                    IconButton(onClick = onNavigateBack) {
                        Icon(Icons.AutoMirrored.Filled.ArrowBack, "Back")
                    }
                }
            )
        }
    ) { padding ->
        Box(
            modifier = Modifier
                .fillMaxSize()
                .padding(padding)
        ) {
            when {
                uiState.isLoading -> {
                    CircularProgressIndicator(
                        modifier = Modifier.align(Alignment.Center)
                    )
                }

                uiState.error != null -> {
                    Column(
                        modifier = Modifier
                            .align(Alignment.Center)
                            .padding(16.dp),
                        horizontalAlignment = Alignment.CenterHorizontally
                    ) {
                        Text(
                            text = uiState.error ?: "Error",
                            color = MaterialTheme.colorScheme.error,
                            style = MaterialTheme.typography.bodyLarge
                        )
                        Spacer(modifier = Modifier.height(16.dp))
                        Button(onClick = { viewModel.retry(productId) }) {
                            Text("Retry")
                        }
                    }
                }

                uiState.product != null -> {
                    ProductDetailContent(product = uiState.product!!)
                }
            }
        }
    }
}

@Composable
fun ProductDetailContent(product: ProductDetail) {
    LazyColumn(
        modifier = Modifier.fillMaxSize(),
        contentPadding = PaddingValues(16.dp),
        verticalArrangement = Arrangement.spacedBy(16.dp)
    ) {
        // Header Card
        item {
            ProductHeaderCard(product)
        }

        // Ingredients Section
        item {
            Text(
                text = "Ingredients (${product.ingredients.size})",
                style = MaterialTheme.typography.titleLarge,
                fontWeight = FontWeight.Bold
            )
        }

        // Group ingredients by category
        val groupedIngredients = product.ingredients.groupBy { it.category }
        groupedIngredients.forEach { (category, ingredients) ->
            item {
                IngredientCategoryCard(
                    category = category,
                    ingredients = ingredients
                )
            }
        }

        // Preparation Steps Section
        if (product.steps.isNotEmpty()) {
            item {
                Spacer(modifier = Modifier.height(8.dp))
                Text(
                    text = "Preparation Steps (${product.steps.size})",
                    style = MaterialTheme.typography.titleLarge,
                    fontWeight = FontWeight.Bold
                )
            }

            items(product.steps.sortedBy { it.stepOrder }) { step ->
                StepCard(step)
            }
        }
    }
}

@Composable
fun ProductHeaderCard(product: ProductDetail) {
    Card(
        modifier = Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.primaryContainer
        )
    ) {
        Column(
            modifier = Modifier.padding(16.dp)
        ) {
            Text(
                text = product.productName,
                style = MaterialTheme.typography.headlineMedium,
                fontWeight = FontWeight.Bold,
                color = MaterialTheme.colorScheme.onPrimaryContainer
            )

            Spacer(modifier = Modifier.height(8.dp))

            product.description?.let { desc ->
                if (desc.isNotBlank()) {
                    Text(
                        text = desc,
                        style = MaterialTheme.typography.bodyMedium,
                        color = MaterialTheme.colorScheme.onPrimaryContainer
                    )
                    Spacer(modifier = Modifier.height(8.dp))
                }
            }

            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween
            ) {
                Column {
                    InfoRow(label = "Category", value = product.category)
                    product.yieldDescription?.let {
                        InfoRow(label = "Yield", value = it)
                    }
                }
                Column(horizontalAlignment = Alignment.End) {
                    InfoRow(label = "Batch Capacity", value = product.defaultBatchCapacity.toString())
                    if (product.activeOrderCount > 0) {
                        InfoRow(label = "Active Orders", value = product.activeOrderCount.toString())
                    }
                }
            }

            if (product.isSystemTemplate) {
                Spacer(modifier = Modifier.height(8.dp))
                AssistChip(
                    onClick = {},
                    label = { Text("System Template") },
                    enabled = false
                )
            }
        }
    }
}

@Composable
fun InfoRow(label: String, value: String) {
    Row {
        Text(
            text = "$label: ",
            style = MaterialTheme.typography.bodySmall,
            fontWeight = FontWeight.Bold
        )
        Text(
            text = value,
            style = MaterialTheme.typography.bodySmall
        )
    }
}

@Composable
fun IngredientCategoryCard(category: String, ingredients: List<ProductIngredient>) {
    var expanded by remember { mutableStateOf(true) }

    Card(
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(modifier = Modifier.padding(16.dp)) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Text(
                    text = "$category (${ingredients.size})",
                    style = MaterialTheme.typography.titleMedium,
                    fontWeight = FontWeight.Bold
                )
                TextButton(onClick = { expanded = !expanded }) {
                    Text(if (expanded) "Collapse" else "Expand")
                }
            }

            if (expanded) {
                Spacer(modifier = Modifier.height(8.dp))
                HorizontalDivider()
                Spacer(modifier = Modifier.height(8.dp))

                ingredients.sortedBy { it.sortOrder }.forEach { ingredient ->
                    IngredientRow(ingredient)
                    Spacer(modifier = Modifier.height(8.dp))
                }
            }
        }
    }
}

@Composable
fun IngredientRow(ingredient: ProductIngredient) {
    Row(
        modifier = Modifier.fillMaxWidth(),
        horizontalArrangement = Arrangement.SpaceBetween
    ) {
        Column(modifier = Modifier.weight(1f)) {
            Row(verticalAlignment = Alignment.CenterVertically) {
                Text(
                    text = ingredient.customIngredientName ?: ingredient.ingredientName,
                    style = MaterialTheme.typography.bodyMedium,
                    fontWeight = if (ingredient.isKeyIngredient) FontWeight.Bold else FontWeight.Normal
                )
                if (ingredient.isKeyIngredient) {
                    Spacer(modifier = Modifier.width(4.dp))
                    AssistChip(
                        onClick = {},
                        label = { Text("Key", style = MaterialTheme.typography.labelSmall) },
                        modifier = Modifier.height(20.dp),
                        enabled = false
                    )
                }
            }

            ingredient.notes?.let {
                Text(
                    text = it,
                    style = MaterialTheme.typography.bodySmall,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
            }
        }

        Column(horizontalAlignment = Alignment.End) {
            Text(
                text = "${ingredient.quantityPerYield} ${ingredient.unit}",
                style = MaterialTheme.typography.bodyMedium,
                fontWeight = FontWeight.Medium
            )
            ingredient.bakersPercentage?.let {
                Text(
                    text = "${it}%",
                    style = MaterialTheme.typography.bodySmall,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
            }
        }
    }
}

@Composable
fun StepCard(step: ProductStep) {
    Card(
        modifier = Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.secondaryContainer
        )
    ) {
        Column(
            modifier = Modifier.padding(16.dp)
        ) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.CenterVertically
            ) {
                Text(
                    text = "Step ${step.stepOrder}",
                    style = MaterialTheme.typography.labelLarge,
                    color = MaterialTheme.colorScheme.onSecondaryContainer
                )
                if (step.isActiveWork) {
                    AssistChip(
                        onClick = {},
                        label = { Text("Active Work") },
                        enabled = false
                    )
                }
            }

            Spacer(modifier = Modifier.height(4.dp))

            Text(
                text = step.stepName,
                style = MaterialTheme.typography.titleMedium,
                fontWeight = FontWeight.Bold,
                color = MaterialTheme.colorScheme.onSecondaryContainer
            )

            Spacer(modifier = Modifier.height(8.dp))

            // Duration
            val hours = step.durationHours
            val minutes = step.durationMinutes
            val durationText = when {
                hours > 0 && minutes > 0 -> "${hours}h ${minutes}m"
                hours > 0 -> "${hours}h"
                else -> "${minutes}m"
            }
            Text(
                text = "Duration: $durationText",
                style = MaterialTheme.typography.bodyMedium,
                color = MaterialTheme.colorScheme.onSecondaryContainer
            )

            // Temperature range
            if (step.temperatureMin != null || step.temperatureMax != null) {
                val tempText = when {
                    step.temperatureMin != null && step.temperatureMax != null ->
                        "Temperature: ${step.temperatureMin}°F - ${step.temperatureMax}°F"
                    step.temperatureMin != null ->
                        "Min Temperature: ${step.temperatureMin}°F"
                    else ->
                        "Max Temperature: ${step.temperatureMax}°F"
                }
                Text(
                    text = tempText,
                    style = MaterialTheme.typography.bodyMedium,
                    color = MaterialTheme.colorScheme.onSecondaryContainer
                )
            }

            // Equipment
            step.equipmentNeeded?.let { equipment ->
                val equipmentText = if (step.equipmentCapacity != null) {
                    "$equipment (Capacity: ${step.equipmentCapacity})"
                } else {
                    equipment
                }
                Text(
                    text = "Equipment: $equipmentText",
                    style = MaterialTheme.typography.bodyMedium,
                    color = MaterialTheme.colorScheme.onSecondaryContainer
                )
            }

            // Instructions
            step.instructions?.let {
                Spacer(modifier = Modifier.height(8.dp))
                HorizontalDivider()
                Spacer(modifier = Modifier.height(8.dp))
                Text(
                    text = it,
                    style = MaterialTheme.typography.bodyMedium,
                    color = MaterialTheme.colorScheme.onSecondaryContainer
                )
            }
        }
    }
}
