using BakersMate.Data;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Entities;
using BakersMate.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BakersMate.Core.Services;

public class ProductService : IProductService
{
    private readonly BakersMateDbContext _context;
    private readonly ILogger<ProductService> _logger;

    public ProductService(BakersMateDbContext context, ILogger<ProductService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ApiResponse<List<ProductResponse>>> GetAllProductsAsync(Guid userId, string? search = null, string? category = null, bool? isActive = null)
    {
        try
        {
            // Start with base query: system templates and user's own products (exclude deleted)
            var query = _context.Products
                .Where(p => !p.IsDeleted && (p.IsSystemTemplate || p.UserId == userId));

            // Apply isActive filter
            if (isActive.HasValue)
            {
                query = query.Where(p => p.IsActive == isActive.Value);
            }
            // If isActive is null, don't filter by IsActive (show all active and inactive products)

            // Apply search filter (searches product name)
            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchLower = search.ToLower();
                query = query.Where(p => p.ProductName.ToLower().Contains(searchLower));
            }

            // Apply category filter
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(p => p.Category == category);
            }

            var products = await query
                .OrderBy(p => p.IsSystemTemplate ? 0 : 1) // System templates first
                .ThenBy(p => p.ProductName)
                .ToListAsync();

            // Get product IDs for active order count calculation
            var productIds = products.Select(p => p.Id).ToList();

            // Calculate active order counts for all products in one query
            // Active orders are Pending or InProgress (not Completed or Cancelled)
            var activeOrderCounts = await _context.Orders
                .Where(o => o.ProductId.HasValue &&
                           productIds.Contains(o.ProductId.Value) &&
                           (o.Status == OrderStatus.Pending || o.Status == OrderStatus.InProgress))
                .GroupBy(o => o.ProductId.Value)
                .Select(g => new { ProductId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.ProductId, x => x.Count);

            var responses = products.Select(p =>
                MapToProductResponse(p, activeOrderCounts.GetValueOrDefault(p.Id, 0))
            ).ToList();

            _logger.LogInformation(
                "Retrieved {ProductCount} products for user {UserId}",
                responses.Count,
                userId
            );

            return ApiResponse<List<ProductResponse>>.SuccessResponse(responses);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving products for user {UserId}", userId);
            return ApiResponse<List<ProductResponse>>.ErrorResponse(
                "Failed to retrieve products",
                new List<string> { "An unexpected error occurred while retrieving products" }
            );
        }
    }

    public async Task<ApiResponse<ProductDetailResponse>> GetProductByIdAsync(Guid productId, Guid userId)
    {
        try
        {
            // Get product with steps and ingredients
            var product = await _context.Products
                .Include(p => p.Steps)
                .Include(p => p.Ingredients)
                    .ThenInclude(pi => pi.Ingredient)
                .Where(p => p.Id == productId && !p.IsDeleted)
                .Where(p => p.IsSystemTemplate || p.UserId == userId) // Can access system templates or own products
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Product not found",
                    new List<string> { "The requested product does not exist or you do not have permission to view it" }
                );
            }

            // Calculate active order count for this product
            // Active orders are Pending or InProgress (not Completed or Cancelled)
            var activeOrderCount = await _context.Orders
                .Where(o => o.ProductId == productId &&
                           (o.Status == OrderStatus.Pending || o.Status == OrderStatus.InProgress))
                .CountAsync();

            var response = MapToProductDetailResponse(product, activeOrderCount);

            _logger.LogInformation(
                "Retrieved product {ProductId} for user {UserId}",
                productId,
                userId
            );

            return ApiResponse<ProductDetailResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving product {ProductId} for user {UserId}", productId, userId);
            return ApiResponse<ProductDetailResponse>.ErrorResponse(
                "Failed to retrieve product",
                new List<string> { "An unexpected error occurred while retrieving the product" }
            );
        }
    }

    public async Task<ApiResponse<ProductDetailResponse>> CreateProductAsync(CreateProductRequest request, Guid userId)
    {
        try
        {
            // Validate the request
            var validationErrors = ValidateCreateProductRequest(request, userId);
            if (validationErrors.Any())
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Product validation failed",
                    validationErrors
                );
            }

            var now = DateTime.UtcNow;

            // Create the product entity
            var product = new Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProductName = request.ProductName.Trim(),
                Description = request.Description?.Trim(),
                Category = request.Category.Trim(),
                YieldDescription = request.YieldDescription?.Trim(),
                DefaultBatchCapacity = request.DefaultBatchCapacity,
                IsSystemTemplate = false, // User-created products are never system templates
                IsActive = true,
                CreatedDate = now,
                UpdatedDate = now
            };

            // Create product steps
            foreach (var stepRequest in request.Steps)
            {
                var step = new Domain.Entities.ProductStep
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    StepOrder = stepRequest.StepOrder,
                    StepName = stepRequest.StepName.Trim(),
                    DurationHours = stepRequest.DurationHours,
                    DurationMinutes = stepRequest.DurationMinutes,
                    IsActiveWork = stepRequest.IsActiveWork,
                    TemperatureMin = stepRequest.TemperatureMin,
                    TemperatureMax = stepRequest.TemperatureMax,
                    EquipmentNeeded = stepRequest.EquipmentNeeded?.Trim(),
                    EquipmentCapacity = stepRequest.EquipmentCapacity,
                    Instructions = stepRequest.Instructions?.Trim(),
                    DependsOnStepId = null, // Not supporting dependencies in MVP
                    CreatedDate = now,
                    UpdatedDate = now
                };
                product.Steps.Add(step);
            }

            // Create product ingredients
            foreach (var ingredientRequest in request.Ingredients)
            {
                // Parse ingredient ID from string to Guid
                if (!Guid.TryParse(ingredientRequest.IngredientId, out var ingredientGuid))
                {
                    _logger.LogError("Invalid ingredient ID format: {IngredientId}", ingredientRequest.IngredientId);
                    return ApiResponse<ProductDetailResponse>.ErrorResponse(
                        "Invalid ingredient ID",
                        new List<string> { $"Ingredient ID '{ingredientRequest.IngredientId}' is not in a valid format" }
                    );
                }

                var productIngredient = new Domain.Entities.ProductIngredient
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    IngredientId = ingredientGuid,
                    CustomIngredientName = ingredientRequest.CustomIngredientName?.Trim(),
                    QuantityPerYield = ingredientRequest.QuantityPerYield,
                    Unit = ingredientRequest.Unit.Trim(),
                    BakersPercentage = ingredientRequest.BakersPercentage,
                    Category = ingredientRequest.Category.Trim(),
                    SortOrder = ingredientRequest.SortOrder,
                    IsKeyIngredient = ingredientRequest.IsKeyIngredient,
                    Notes = ingredientRequest.Notes?.Trim(),
                    CreatedDate = now,
                    UpdatedDate = now
                };
                product.Ingredients.Add(productIngredient);
            }

            // Save to database
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product {ProductId} created successfully for user {UserId}", product.Id, userId);

            // Reload product with ingredients to get ingredient names
            var createdProduct = await _context.Products
                .Include(p => p.Steps)
                .Include(p => p.Ingredients)
                    .ThenInclude(pi => pi.Ingredient)
                .FirstOrDefaultAsync(p => p.Id == product.Id);

            if (createdProduct == null)
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Failed to retrieve created product",
                    new List<string> { "Product was created but could not be retrieved" }
                );
            }

            var response = MapToProductDetailResponse(createdProduct);
            return ApiResponse<ProductDetailResponse>.SuccessResponse(response, "Product created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating product for user {UserId}", userId);
            return ApiResponse<ProductDetailResponse>.ErrorResponse(
                "Failed to create product",
                new List<string> { "An unexpected error occurred while creating the product" }
            );
        }
    }

    private List<string> ValidateCreateProductRequest(CreateProductRequest request, Guid userId)
    {
        var errors = new List<string>();

        // Validate product name
        if (string.IsNullOrWhiteSpace(request.ProductName))
        {
            errors.Add("Product name is required");
        }
        else if (request.ProductName.Length > 200)
        {
            errors.Add("Product name must be 200 characters or less");
        }
        else
        {
            // Check for duplicate product name for this user
            var existingProduct = _context.Products
                .Where(p => p.UserId == userId && !p.IsDeleted && p.IsActive && p.ProductName == request.ProductName.Trim())
                .FirstOrDefault();

            if (existingProduct != null)
            {
                errors.Add("A product with this name already exists");
            }
        }

        // Validate category
        if (string.IsNullOrWhiteSpace(request.Category))
        {
            errors.Add("Category is required");
        }
        else if (request.Category.Length > 50)
        {
            errors.Add("Category must be 50 characters or less");
        }

        // Validate batch capacity
        if (request.DefaultBatchCapacity < 1)
        {
            errors.Add("Default batch capacity must be at least 1");
        }
        else if (request.DefaultBatchCapacity > 1000)
        {
            errors.Add("Default batch capacity must be 1000 or less");
        }

        // Validate steps
        if (request.Steps == null || request.Steps.Count == 0)
        {
            errors.Add("At least one production step is required");
        }
        else
        {
            for (int i = 0; i < request.Steps.Count; i++)
            {
                var step = request.Steps[i];

                if (string.IsNullOrWhiteSpace(step.StepName))
                {
                    errors.Add($"Step {i + 1}: Step name is required");
                }

                if (step.DurationHours < 0 || step.DurationMinutes < 0)
                {
                    errors.Add($"Step {i + 1} ({step.StepName}): Duration must be non-negative");
                }

                if (step.DurationHours == 0 && step.DurationMinutes == 0)
                {
                    errors.Add($"Step {i + 1} ({step.StepName}): Duration must be greater than 0");
                }

                if (step.TemperatureMin.HasValue && step.TemperatureMax.HasValue && step.TemperatureMin > step.TemperatureMax)
                {
                    errors.Add($"Step {i + 1} ({step.StepName}): Minimum temperature cannot be greater than maximum temperature");
                }
            }

            // Check for duplicate step orders
            var duplicateOrders = request.Steps
                .GroupBy(s => s.StepOrder)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateOrders.Any())
            {
                errors.Add($"Duplicate step orders found: {string.Join(", ", duplicateOrders)}");
            }
        }

        // Validate ingredients
        if (request.Ingredients == null || request.Ingredients.Count == 0)
        {
            errors.Add("At least one ingredient is required");
        }
        else
        {
            // Get "Other" ingredient ID for validation
            var otherIngredient = _context.Ingredients
                .FirstOrDefault(i => i.IngredientName.ToLower() == "other");
            var otherIngredientId = otherIngredient?.Id.ToString() ?? string.Empty;

            for (int i = 0; i < request.Ingredients.Count; i++)
            {
                var ingredient = request.Ingredients[i];

                if (string.IsNullOrWhiteSpace(ingredient.IngredientId) || ingredient.IngredientId == Guid.Empty.ToString())
                {
                    errors.Add($"Ingredient {i + 1}: Ingredient ID is required");
                }

                // If "Other" is selected, CustomIngredientName is required
                if (ingredient.IngredientId == otherIngredientId &&
                    string.IsNullOrWhiteSpace(ingredient.CustomIngredientName))
                {
                    errors.Add($"Ingredient {i + 1}: Custom ingredient name is required when 'Other' is selected");
                }

                if (ingredient.QuantityPerYield <= 0)
                {
                    errors.Add($"Ingredient {i + 1}: Quantity must be greater than 0");
                }

                if (string.IsNullOrWhiteSpace(ingredient.Unit))
                {
                    errors.Add($"Ingredient {i + 1}: Unit is required");
                }

                if (ingredient.BakersPercentage.HasValue && ingredient.BakersPercentage < 0)
                {
                    errors.Add($"Ingredient {i + 1}: Baker's percentage cannot be negative");
                }
            }

            // Check for duplicate ingredient IDs (excluding "Other")
            var duplicateIngredients = request.Ingredients
                .Where(i => !string.IsNullOrWhiteSpace(otherIngredientId) && i.IngredientId != otherIngredientId)
                .GroupBy(i => i.IngredientId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIngredients.Any())
            {
                errors.Add($"Duplicate ingredients found");
            }

            // Check for duplicate sort orders
            var duplicateSortOrders = request.Ingredients
                .GroupBy(i => i.SortOrder)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateSortOrders.Any())
            {
                errors.Add($"Duplicate ingredient sort orders found: {string.Join(", ", duplicateSortOrders)}");
            }

            // Verify all ingredients exist
            var ingredientIds = request.Ingredients
                .Select(i => Guid.TryParse(i.IngredientId, out var guid) ? guid : Guid.Empty)
                .Where(g => g != Guid.Empty)
                .ToList();
            var existingIngredients = _context.Ingredients
                .Where(i => ingredientIds.Contains(i.Id))
                .Select(i => i.Id)
                .ToList();

            var missingIngredients = ingredientIds.Except(existingIngredients).ToList();
            if (missingIngredients.Any())
            {
                errors.Add($"One or more ingredients do not exist in the system");
            }
        }

        return errors;
    }

    private ProductResponse MapToProductResponse(Domain.Entities.Product product, int activeOrderCount = 0)
    {
        return new ProductResponse
        {
            ProductId = product.Id,
            ProductName = product.ProductName,
            Description = product.Description,
            Category = product.Category,
            YieldDescription = product.YieldDescription,
            DefaultBatchCapacity = product.DefaultBatchCapacity,
            IsSystemTemplate = product.IsSystemTemplate,
            IsActive = product.IsActive,
            CreatedDate = product.CreatedDate,
            UpdatedDate = product.UpdatedDate,
            ActiveOrderCount = activeOrderCount
        };
    }

    public async Task<ApiResponse<ProductDetailResponse>> UpdateProductAsync(Guid productId, UpdateProductRequest request, Guid userId)
    {
        try
        {
            // Find the existing product WITH tracking (default behavior)
            var product = await _context.Products
                .Where(p => p.Id == productId && !p.IsDeleted && p.IsActive)
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Product not found",
                    new List<string> { "The requested product does not exist" }
                );
            }

            // Users can only update their own products, not system templates
            if (product.UserId != userId)
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Permission denied",
                    new List<string> { "You do not have permission to update this product" }
                );
            }

            // Validate the request (excluding duplicate name check for same product)
            var validationErrors = ValidateUpdateProductRequest(request, userId, productId);
            if (validationErrors.Any())
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Product validation failed",
                    validationErrors
                );
            }

            var now = DateTime.UtcNow;

            // Update product properties on the tracked entity
            product.ProductName = request.ProductName.Trim();
            product.Description = request.Description?.Trim();
            product.Category = request.Category.Trim();
            product.YieldDescription = request.YieldDescription?.Trim();
            product.DefaultBatchCapacity = request.DefaultBatchCapacity;
            product.UpdatedDate = now;

            // Save the product update
            await _context.SaveChangesAsync();

            // Use raw SQL to ensure UpdatedDate is updated in the database
            await _context.Database.ExecuteSqlInterpolatedAsync(
                $"UPDATE Products SET UpdatedDate = {now} WHERE Id = {productId}");

            // Detach the product entity to avoid tracking conflicts
            _context.Entry(product).State = Microsoft.EntityFrameworkCore.EntityState.Detached;

            // Now handle steps and ingredients in separate operations
            // Delete existing steps and ingredients
            await _context.ProductSteps
                .Where(s => s.ProductId == productId)
                .ExecuteDeleteAsync();

            await _context.ProductIngredients
                .Where(i => i.ProductId == productId)
                .ExecuteDeleteAsync();

            // Add new steps
            var newSteps = new List<Domain.Entities.ProductStep>();
            foreach (var stepRequest in request.Steps)
            {
                var step = new Domain.Entities.ProductStep
                {
                    Id = Guid.NewGuid(),
                    ProductId = productId,
                    StepOrder = stepRequest.StepOrder,
                    StepName = stepRequest.StepName.Trim(),
                    DurationHours = stepRequest.DurationHours,
                    DurationMinutes = stepRequest.DurationMinutes,
                    IsActiveWork = stepRequest.IsActiveWork,
                    TemperatureMin = stepRequest.TemperatureMin,
                    TemperatureMax = stepRequest.TemperatureMax,
                    EquipmentNeeded = stepRequest.EquipmentNeeded?.Trim(),
                    EquipmentCapacity = stepRequest.EquipmentCapacity,
                    Instructions = stepRequest.Instructions?.Trim(),
                    DependsOnStepId = null,
                    CreatedDate = now,
                    UpdatedDate = now
                };
                newSteps.Add(step);
            }
            _context.ProductSteps.AddRange(newSteps);

            // Add new ingredients
            var newIngredients = new List<Domain.Entities.ProductIngredient>();
            foreach (var ingredientRequest in request.Ingredients)
            {
                // Parse ingredient ID from string to Guid
                if (!Guid.TryParse(ingredientRequest.IngredientId, out var ingredientGuid))
                {
                    _logger.LogError("Invalid ingredient ID format: {IngredientId}", ingredientRequest.IngredientId);
                    return ApiResponse<ProductDetailResponse>.ErrorResponse(
                        "Invalid ingredient ID",
                        new List<string> { $"Ingredient ID '{ingredientRequest.IngredientId}' is not in a valid format" }
                    );
                }

                var productIngredient = new Domain.Entities.ProductIngredient
                {
                    Id = Guid.NewGuid(),
                    ProductId = productId,
                    IngredientId = ingredientGuid,
                    CustomIngredientName = ingredientRequest.CustomIngredientName?.Trim(),
                    QuantityPerYield = ingredientRequest.QuantityPerYield,
                    Unit = ingredientRequest.Unit.Trim(),
                    BakersPercentage = ingredientRequest.BakersPercentage,
                    Category = ingredientRequest.Category.Trim(),
                    SortOrder = ingredientRequest.SortOrder,
                    IsKeyIngredient = ingredientRequest.IsKeyIngredient,
                    Notes = ingredientRequest.Notes?.Trim(),
                    CreatedDate = now,
                    UpdatedDate = now
                };
                newIngredients.Add(productIngredient);
            }
            _context.ProductIngredients.AddRange(newIngredients);

            // Save the new steps and ingredients
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product {ProductId} updated successfully by user {UserId}", productId, userId);

            // Reload product with ingredients
            var updatedProduct = await _context.Products
                .Include(p => p.Steps)
                .Include(p => p.Ingredients)
                    .ThenInclude(pi => pi.Ingredient)
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (updatedProduct == null)
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Failed to retrieve updated product",
                    new List<string> { "Product was updated but could not be retrieved" }
                );
            }

            var response = MapToProductDetailResponse(updatedProduct);
            return ApiResponse<ProductDetailResponse>.SuccessResponse(response, "Product updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product {ProductId} for user {UserId}", productId, userId);
            return ApiResponse<ProductDetailResponse>.ErrorResponse(
                "Failed to update product",
                new List<string> { "An unexpected error occurred while updating the product" }
            );
        }
    }

    public async Task<ApiResponse<ProductDetailResponse>> DuplicateProductAsync(Guid productId, Guid userId)
    {
        try
        {
            // Find the source product
            var sourceProduct = await _context.Products
                .Include(p => p.Steps)
                .Include(p => p.Ingredients)
                    .ThenInclude(pi => pi.Ingredient)
                .Where(p => p.Id == productId && !p.IsDeleted)
                .Where(p => p.IsSystemTemplate || p.UserId == userId) // Can duplicate system templates or own products
                .FirstOrDefaultAsync();

            if (sourceProduct == null)
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Product not found",
                    new List<string> { "The requested product does not exist or you do not have permission to duplicate it" }
                );
            }

            var now = DateTime.UtcNow;

            // Create duplicate product name
            var baseName = sourceProduct.ProductName;
            var duplicateName = $"{baseName} (Copy)";
            var counter = 1;

            // Ensure unique name
            while (await _context.Products.AnyAsync(p => p.UserId == userId && !p.IsDeleted && p.IsActive && p.ProductName == duplicateName))
            {
                counter++;
                duplicateName = $"{baseName} (Copy {counter})";
            }

            // Create new product
            var newProduct = new Domain.Entities.Product
            {
                Id = Guid.NewGuid(),
                UserId = userId, // Assign to current user (even if duplicating a system template)
                ProductName = duplicateName,
                Description = sourceProduct.Description,
                Category = sourceProduct.Category,
                YieldDescription = sourceProduct.YieldDescription,
                DefaultBatchCapacity = sourceProduct.DefaultBatchCapacity,
                IsSystemTemplate = false, // Duplicates are never system templates
                IsActive = true,
                CreatedDate = now,
                UpdatedDate = now
            };

            // Copy steps
            foreach (var sourceStep in sourceProduct.Steps.OrderBy(s => s.StepOrder))
            {
                var newStep = new Domain.Entities.ProductStep
                {
                    Id = Guid.NewGuid(),
                    ProductId = newProduct.Id,
                    StepOrder = sourceStep.StepOrder,
                    StepName = sourceStep.StepName,
                    DurationHours = sourceStep.DurationHours,
                    DurationMinutes = sourceStep.DurationMinutes,
                    IsActiveWork = sourceStep.IsActiveWork,
                    TemperatureMin = sourceStep.TemperatureMin,
                    TemperatureMax = sourceStep.TemperatureMax,
                    EquipmentNeeded = sourceStep.EquipmentNeeded,
                    EquipmentCapacity = sourceStep.EquipmentCapacity,
                    Instructions = sourceStep.Instructions,
                    DependsOnStepId = null,
                    CreatedDate = now,
                    UpdatedDate = now
                };
                newProduct.Steps.Add(newStep);
            }

            // Copy ingredients
            foreach (var sourceIngredient in sourceProduct.Ingredients.OrderBy(i => i.SortOrder))
            {
                var newIngredient = new Domain.Entities.ProductIngredient
                {
                    Id = Guid.NewGuid(),
                    ProductId = newProduct.Id,
                    IngredientId = sourceIngredient.IngredientId,
                    CustomIngredientName = sourceIngredient.CustomIngredientName,
                    QuantityPerYield = sourceIngredient.QuantityPerYield,
                    Unit = sourceIngredient.Unit,
                    BakersPercentage = sourceIngredient.BakersPercentage,
                    Category = sourceIngredient.Category,
                    SortOrder = sourceIngredient.SortOrder,
                    IsKeyIngredient = sourceIngredient.IsKeyIngredient,
                    Notes = sourceIngredient.Notes,
                    CreatedDate = now,
                    UpdatedDate = now
                };
                newProduct.Ingredients.Add(newIngredient);
            }

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product {ProductId} duplicated as {NewProductId} for user {UserId}", productId, newProduct.Id, userId);

            // Reload product with ingredients
            var duplicatedProduct = await _context.Products
                .Include(p => p.Steps)
                .Include(p => p.Ingredients)
                    .ThenInclude(pi => pi.Ingredient)
                .FirstOrDefaultAsync(p => p.Id == newProduct.Id);

            if (duplicatedProduct == null)
            {
                return ApiResponse<ProductDetailResponse>.ErrorResponse(
                    "Failed to retrieve duplicated product",
                    new List<string> { "Product was duplicated but could not be retrieved" }
                );
            }

            var response = MapToProductDetailResponse(duplicatedProduct);
            return ApiResponse<ProductDetailResponse>.SuccessResponse(response, "Product duplicated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error duplicating product {ProductId} for user {UserId}", productId, userId);
            return ApiResponse<ProductDetailResponse>.ErrorResponse(
                "Failed to duplicate product",
                new List<string> { "An unexpected error occurred while duplicating the product" }
            );
        }
    }

    public async Task<ApiResponse<object>> DeleteProductAsync(Guid productId, Guid userId)
    {
        try
        {
            // Find the product (exclude already deleted products)
            var product = await _context.Products
                .Where(p => p.Id == productId && !p.IsDeleted)
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return ApiResponse<object>.ErrorResponse(
                    "Product not found",
                    new List<string> { "The requested product does not exist" }
                );
            }

            // Users can only delete their own products, not system templates
            if (product.IsSystemTemplate || product.UserId != userId)
            {
                return ApiResponse<object>.ErrorResponse(
                    "Permission denied",
                    new List<string> { "You do not have permission to delete this product" }
                );
            }

            // Check for active orders using this product
            var activeOrderCount = await _context.Orders
                .Where(o => o.ProductId == productId &&
                           (o.Status == OrderStatus.Pending || o.Status == OrderStatus.InProgress))
                .CountAsync();

            if (activeOrderCount > 0)
            {
                return ApiResponse<object>.ErrorResponse(
                    "Cannot delete product",
                    new List<string> { $"This product has {activeOrderCount} active order(s) and cannot be deleted" }
                );
            }

            // Soft delete: set IsDeleted to true
            product.IsDeleted = true;
            product.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product {ProductId} soft deleted by user {UserId}", productId, userId);

            return ApiResponse<object>.SuccessResponse(null, "Product deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting product {ProductId} for user {UserId}", productId, userId);
            return ApiResponse<object>.ErrorResponse(
                "Failed to delete product",
                new List<string> { "An unexpected error occurred while deleting the product" }
            );
        }
    }

    public async Task<ApiResponse<ProductResponse>> UpdateProductStatusAsync(Guid productId, Guid userId, bool isActive)
    {
        try
        {
            // Find the product (include inactive products for reactivation)
            var product = await _context.Products
                .Where(p => p.Id == productId)
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return ApiResponse<ProductResponse>.ErrorResponse(
                    "Product not found",
                    new List<string> { "The requested product does not exist" }
                );
            }

            // Users can only update their own products (but can deactivate system templates)
            if (!product.IsSystemTemplate && product.UserId != userId)
            {
                return ApiResponse<ProductResponse>.ErrorResponse(
                    "Permission denied",
                    new List<string> { "You do not have permission to update this product" }
                );
            }

            // Update status
            product.IsActive = isActive;
            product.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product {ProductId} status updated to {IsActive} by user {UserId}", productId, isActive, userId);

            // Calculate active order count
            var activeOrderCount = await _context.Orders
                .Where(o => o.ProductId == productId &&
                           (o.Status == OrderStatus.Pending || o.Status == OrderStatus.InProgress))
                .CountAsync();

            var response = MapToProductResponse(product, activeOrderCount);
            return ApiResponse<ProductResponse>.SuccessResponse(
                response,
                $"Product {(isActive ? "activated" : "deactivated")} successfully"
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating product status {ProductId} for user {UserId}", productId, userId);
            return ApiResponse<ProductResponse>.ErrorResponse(
                "Failed to update product status",
                new List<string> { "An unexpected error occurred while updating the product status" }
            );
        }
    }

    private List<string> ValidateUpdateProductRequest(UpdateProductRequest request, Guid userId, Guid productId)
    {
        var errors = new List<string>();

        // Validate product name
        if (string.IsNullOrWhiteSpace(request.ProductName))
        {
            errors.Add("Product name is required");
        }
        else if (request.ProductName.Length > 200)
        {
            errors.Add("Product name must be 200 characters or less");
        }
        else
        {
            // Check for duplicate product name for this user (excluding current product)
            var existingProduct = _context.Products
                .Where(p => p.UserId == userId && !p.IsDeleted && p.IsActive && p.ProductName == request.ProductName.Trim() && p.Id != productId)
                .FirstOrDefault();

            if (existingProduct != null)
            {
                errors.Add("A product with this name already exists");
            }
        }

        // Validate category
        if (string.IsNullOrWhiteSpace(request.Category))
        {
            errors.Add("Category is required");
        }
        else if (request.Category.Length > 50)
        {
            errors.Add("Category must be 50 characters or less");
        }

        // Validate batch capacity
        if (request.DefaultBatchCapacity < 1)
        {
            errors.Add("Default batch capacity must be at least 1");
        }
        else if (request.DefaultBatchCapacity > 1000)
        {
            errors.Add("Default batch capacity must be 1000 or less");
        }

        // Validate steps
        if (request.Steps == null || request.Steps.Count == 0)
        {
            errors.Add("At least one production step is required");
        }
        else
        {
            for (int i = 0; i < request.Steps.Count; i++)
            {
                var step = request.Steps[i];

                if (string.IsNullOrWhiteSpace(step.StepName))
                {
                    errors.Add($"Step {i + 1}: Step name is required");
                }

                if (step.DurationHours < 0 || step.DurationMinutes < 0)
                {
                    errors.Add($"Step {i + 1} ({step.StepName}): Duration must be non-negative");
                }

                if (step.DurationHours == 0 && step.DurationMinutes == 0)
                {
                    errors.Add($"Step {i + 1} ({step.StepName}): Duration must be greater than 0");
                }

                if (step.TemperatureMin.HasValue && step.TemperatureMax.HasValue && step.TemperatureMin > step.TemperatureMax)
                {
                    errors.Add($"Step {i + 1} ({step.StepName}): Minimum temperature cannot be greater than maximum temperature");
                }
            }

            // Check for duplicate step orders
            var duplicateOrders = request.Steps
                .GroupBy(s => s.StepOrder)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateOrders.Any())
            {
                errors.Add($"Duplicate step orders found: {string.Join(", ", duplicateOrders)}");
            }
        }

        // Validate ingredients (same as create)
        if (request.Ingredients == null || request.Ingredients.Count == 0)
        {
            errors.Add("At least one ingredient is required");
        }
        else
        {
            var otherIngredient = _context.Ingredients
                .FirstOrDefault(i => i.IngredientName.ToLower() == "other");
            var otherIngredientId = otherIngredient?.Id.ToString() ?? string.Empty;

            for (int i = 0; i < request.Ingredients.Count; i++)
            {
                var ingredient = request.Ingredients[i];

                if (string.IsNullOrWhiteSpace(ingredient.IngredientId) || ingredient.IngredientId == Guid.Empty.ToString())
                {
                    errors.Add($"Ingredient {i + 1}: Ingredient ID is required");
                }

                if (ingredient.IngredientId == otherIngredientId &&
                    string.IsNullOrWhiteSpace(ingredient.CustomIngredientName))
                {
                    errors.Add($"Ingredient {i + 1}: Custom ingredient name is required when 'Other' is selected");
                }

                if (ingredient.QuantityPerYield <= 0)
                {
                    errors.Add($"Ingredient {i + 1}: Quantity must be greater than 0");
                }

                if (string.IsNullOrWhiteSpace(ingredient.Unit))
                {
                    errors.Add($"Ingredient {i + 1}: Unit is required");
                }

                if (ingredient.BakersPercentage.HasValue && ingredient.BakersPercentage < 0)
                {
                    errors.Add($"Ingredient {i + 1}: Baker's percentage cannot be negative");
                }
            }

            var duplicateIngredients = request.Ingredients
                .Where(i => !string.IsNullOrWhiteSpace(otherIngredientId) && i.IngredientId != otherIngredientId)
                .GroupBy(i => i.IngredientId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIngredients.Any())
            {
                errors.Add($"Duplicate ingredients found");
            }

            var duplicateSortOrders = request.Ingredients
                .GroupBy(i => i.SortOrder)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateSortOrders.Any())
            {
                errors.Add($"Duplicate ingredient sort orders found: {string.Join(", ", duplicateSortOrders)}");
            }

            var ingredientIds = request.Ingredients
                .Select(i => Guid.TryParse(i.IngredientId, out var guid) ? guid : Guid.Empty)
                .Where(g => g != Guid.Empty)
                .ToList();
            var existingIngredients = _context.Ingredients
                .Where(i => ingredientIds.Contains(i.Id))
                .Select(i => i.Id)
                .ToList();

            var missingIngredients = ingredientIds.Except(existingIngredients).ToList();
            if (missingIngredients.Any())
            {
                errors.Add($"One or more ingredients do not exist in the system");
            }
        }

        return errors;
    }

    private ProductDetailResponse MapToProductDetailResponse(Domain.Entities.Product product, int activeOrderCount = 0)
    {
        return new ProductDetailResponse
        {
            ProductId = product.Id,
            ProductName = product.ProductName,
            Description = product.Description,
            Category = product.Category,
            YieldDescription = product.YieldDescription,
            DefaultBatchCapacity = product.DefaultBatchCapacity,
            IsSystemTemplate = product.IsSystemTemplate,
            IsActive = product.IsActive,
            CreatedDate = product.CreatedDate,
            UpdatedDate = product.UpdatedDate,
            ActiveOrderCount = activeOrderCount,
            Steps = product.Steps
                .OrderBy(s => s.StepOrder)
                .Select(s => new ProductStepResponse
                {
                    StepId = s.Id,
                    StepOrder = s.StepOrder,
                    StepName = s.StepName,
                    DurationHours = s.DurationHours,
                    DurationMinutes = s.DurationMinutes,
                    IsActiveWork = s.IsActiveWork,
                    TemperatureMin = s.TemperatureMin,
                    TemperatureMax = s.TemperatureMax,
                    EquipmentNeeded = s.EquipmentNeeded,
                    EquipmentCapacity = s.EquipmentCapacity,
                    Instructions = s.Instructions
                })
                .ToList(),
            Ingredients = product.Ingredients
                .OrderBy(pi => pi.SortOrder)
                .Select(pi => new ProductIngredientResponse
                {
                    IngredientId = pi.IngredientId,
                    IngredientName = pi.Ingredient.IngredientName,
                    CustomIngredientName = pi.CustomIngredientName,
                    QuantityPerYield = pi.QuantityPerYield,
                    Unit = pi.Unit,
                    BakersPercentage = pi.BakersPercentage,
                    Category = pi.Category,
                    SortOrder = pi.SortOrder,
                    IsKeyIngredient = pi.IsKeyIngredient,
                    Notes = pi.Notes
                })
                .ToList()
        };
    }
}
