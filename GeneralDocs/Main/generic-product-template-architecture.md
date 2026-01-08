# Product Template System - Architecture for Generic Baked Goods
## Making the System Extensible from Day 1

**Version:** 1.2  
**Last Updated:** December 28, 2024  
**Change Summary:** Restructured to support custom user-defined products as core Phase 1 feature

---

## Philosophy: Generic by Design, Sourdough by Default

The system should be architected from the beginning to handle ANY baked good, not just sourdough. This means:

1. **Data model is generic** - supports any product type with any steps and ingredients
2. **Sourdough is a seed template** - comes pre-configured but isn't hardcoded
3. **Users can create custom products** - even in Phase 1 MVP
4. **Calculations work for any recipe** - scaling, scheduling, and ingredient math

---

## Updated Requirements: Product Template System

### 2.3.1 Generic Product Template System (Phase 1 - MVP)

#### Core Template Structure
- **REQ-PROD-001:** System must support user-defined product templates with:
  - Product name (required, unique per user)
  - Product description (optional)
  - Category (Bread, Cake, Pastry, Cookie, Other)
  - Yield (e.g., "1 loaf", "12 cookies", "1 8-inch cake")
  - Active flag (can be deactivated without deletion)
  - Creation and update timestamps

#### Production Steps
- **REQ-PROD-002:** Each product template must support unlimited production steps defining:
  - Step name (e.g., "Mix dough", "First rise", "Bake")
  - Step order/sequence (1, 2, 3...)
  - Duration in hours and minutes
  - Temperature requirements (min/max, optional)
  - Is this step "active work" or "passive waiting"? (for capacity planning)
  - Equipment needed (optional)
  - Detailed instructions (optional text field)
  - Dependencies (can start only after step X completes)

#### Ingredient Lists
- **REQ-PROD-003:** Each product template must define ingredient requirements:
  - Ingredient name
  - Quantity per yield unit (e.g., per loaf, per dozen)
  - Unit of measurement
  - Baker's percentage (optional, for bread recipes)
  - Category (for grouping in shopping lists)
  - Is this a "key ingredient" that affects timing? (e.g., yeast fermentation)

#### Scaling and Capacity
- **REQ-PROD-004:** System must calculate production time accounting for:
  - Baker's capacity (how many units can be in progress simultaneously)
  - Equipment constraints (e.g., oven can fit 2 loaves at once)
  - Parallel vs. sequential step execution
  - Active work time vs. passive waiting time

### 2.3.2 Sourdough Default Template (Phase 1 - MVP)

- **REQ-PROD-005:** System must include a pre-configured sourdough template
- **REQ-PROD-006:** Sourdough template serves as:
  - Example for users to learn the system
  - Starting point for creating similar recipes
  - Default when creating bread orders (but users can select other templates)

**Sourdough Template Specification:**
```
Product Name: Classic Sourdough Loaf
Category: Bread
Yield: 1 loaf (approximately 800g)
Default Capacity: 4 loaves in parallel

Production Steps:
1. Feed Starter (0.5 hrs, active work, temp: 70-75°F)
2. Autolyse (1 hr, passive waiting)
3. Mix & Knead (0.5 hrs, active work)
4. Bulk Fermentation (5 hrs, passive waiting, temp: 70-75°F, user-configurable: 4-6 hrs)
5. Pre-shape (0.25 hrs, active work)
6. Bench Rest (0.5 hrs, passive waiting)
7. Final Shape (0.25 hrs, active work)
8. Final Proof (3 hrs, passive waiting, temp: 70-75°F, user-configurable: 2-4 hrs)
9. Score & Bake (0.75 hrs, active work, temp: 450°F, equipment: Dutch oven, capacity constraint: 2 at once)
10. Cool (1 hr, passive waiting)

Ingredients (per loaf):
- Bread Flour: 500g (100%)
- Water: 375g (75%)
- Salt: 10g (2%)
- Active Starter: 100g (20%)
```

### 2.3.3 Custom Product Template Creation (Phase 1 - MVP)

- **REQ-PROD-007:** Users must be able to create new product templates from scratch
- **REQ-PROD-008:** Users must be able to duplicate existing templates as starting points
- **REQ-PROD-009:** Users must be able to edit their custom templates at any time
- **REQ-PROD-010:** Users must be able to deactivate templates (soft delete)
- **REQ-PROD-011:** Editing a template must not affect existing orders (orders snapshot template at creation time)

#### Template Creation UI Flow:
1. **Basic Info Screen:**
   - Product name, category, description, yield
   - Default batch capacity

2. **Production Steps Screen:**
   - Add/edit/remove/reorder steps
   - Set duration, temperature, instructions for each
   - Mark steps as active work vs. passive
   - Define equipment constraints

3. **Ingredients Screen:**
   - Add/edit/remove ingredients
   - Set quantities and units
   - Optionally enter baker's percentages
   - Categorize ingredients

4. **Review & Save:**
   - Preview full template
   - Test calculation with sample order
   - Save template

### 2.3.4 Template Management

- **REQ-PROD-012:** Users must be able to view list of all their product templates
- **REQ-PROD-013:** Template list must show: Name, Category, Number of active orders using it
- **REQ-PROD-014:** Users must be able to search/filter templates by name or category
- **REQ-PROD-015:** System must prevent deletion of templates with active orders
- **REQ-PROD-016:** Users must be able to export templates (JSON format for backup)
- **REQ-PROD-017:** Users must be able to import templates (from file or template library)

### 2.3.5 Template Library (Phase 2 - Future)

- **REQ-PROD-018:** System should provide a community template library
- **REQ-PROD-019:** Users should be able to publish templates to library (with moderation)
- **REQ-PROD-020:** Users should be able to browse and import from library
- **REQ-PROD-021:** Templates should be categorized and searchable
- **REQ-PROD-022:** Popular templates should be featured

---

## Updated Database Schema

### Products Table
```sql
CREATE TABLE Products (
    ProductId UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL REFERENCES Users(UserId),
    ProductName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(1000) NULL,
    Category NVARCHAR(50) NOT NULL, -- Bread, Cake, Pastry, Cookie, Other
    YieldDescription NVARCHAR(100) NULL, -- "1 loaf", "12 cookies"
    DefaultBatchCapacity INT DEFAULT 1, -- How many can be made in parallel
    IsSystemTemplate BIT DEFAULT 0, -- True for sourdough and other pre-configured templates
    IsActive BIT DEFAULT 1,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_UserProduct UNIQUE (UserId, ProductName)
);

CREATE INDEX IX_Products_UserId_IsActive ON Products(UserId, IsActive);
```

### ProductSteps Table
```sql
CREATE TABLE ProductSteps (
    ProductStepId UNIQUEIDENTIFIER PRIMARY KEY,
    ProductId UNIQUEIDENTIFIER NOT NULL REFERENCES Products(ProductId) ON DELETE CASCADE,
    StepOrder INT NOT NULL,
    StepName NVARCHAR(200) NOT NULL,
    DurationHours INT NOT NULL DEFAULT 0,
    DurationMinutes INT NOT NULL DEFAULT 0,
    IsActiveWork BIT DEFAULT 1, -- False for passive waiting (fermentation, cooling)
    TemperatureMin DECIMAL(5,2) NULL, -- Optional, in Fahrenheit or Celsius
    TemperatureMax DECIMAL(5,2) NULL,
    EquipmentNeeded NVARCHAR(500) NULL,
    EquipmentCapacity INT NULL, -- How many units can process simultaneously (e.g., oven fits 2 loaves)
    Instructions NVARCHAR(2000) NULL,
    DependsOnStepId UNIQUEIDENTIFIER NULL REFERENCES ProductSteps(ProductStepId),
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_ProductStep_Order UNIQUE (ProductId, StepOrder)
);

CREATE INDEX IX_ProductSteps_ProductId ON ProductSteps(ProductId);
```

### Ingredients Table (Global Ingredient Library)
```sql
CREATE TABLE Ingredients (
    IngredientId UNIQUEIDENTIFIER PRIMARY KEY,
    IngredientName NVARCHAR(200) NOT NULL,
    Category NVARCHAR(50) NOT NULL, -- Flour, Liquid, Fat, Sugar, Salt, Leavening, Dairy, Eggs, Other
    DefaultUnit NVARCHAR(20) NOT NULL, -- grams, ml, each, tsp, tbsp, cups
    IsSystemIngredient BIT DEFAULT 1, -- True for common ingredients, false for user-created
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX IX_Ingredients_Category ON Ingredients(Category);
CREATE INDEX IX_Ingredients_Name ON Ingredients(IngredientName);
```

### ProductIngredients Table
```sql
CREATE TABLE ProductIngredients (
    ProductIngredientId UNIQUEIDENTIFIER PRIMARY KEY,
    ProductId UNIQUEIDENTIFIER NOT NULL REFERENCES Products(ProductId) ON DELETE CASCADE,
    IngredientId UNIQUEIDENTIFIER NOT NULL REFERENCES Ingredients(IngredientId),
    QuantityPerYield DECIMAL(10,2) NOT NULL, -- Amount needed per 1 unit of yield
    Unit NVARCHAR(20) NOT NULL,
    BakersPercentage DECIMAL(5,2) NULL, -- Optional, for bread recipes
    Category NVARCHAR(50) NOT NULL, -- For shopping list grouping
    SortOrder INT DEFAULT 0,
    IsKeyIngredient BIT DEFAULT 0, -- Affects fermentation time calculations
    Notes NVARCHAR(500) NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT UQ_ProductIngredient UNIQUE (ProductId, IngredientId)
);

CREATE INDEX IX_ProductIngredients_ProductId ON ProductIngredients(ProductId);
```

### Orders Table (Updated to reference Products)
```sql
CREATE TABLE Orders (
    OrderId UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL REFERENCES Users(UserId),
    ProductId UNIQUEIDENTIFIER NOT NULL REFERENCES Products(ProductId),
    -- Store product snapshot at order creation time
    ProductSnapshotJson NVARCHAR(MAX) NULL, -- JSON of product template at time of order
    Quantity INT NOT NULL,
    CustomerName NVARCHAR(200) NOT NULL,
    CustomerPhone NVARCHAR(50) NULL,
    CustomerEmail NVARCHAR(200) NULL,
    RequestedDeliveryDate DATETIME2 NOT NULL,
    EstimatedStartDate DATETIME2 NULL,
    Status NVARCHAR(50) NOT NULL, -- Draft, Confirmed, InProgress, Ready, Completed, Cancelled
    Priority NVARCHAR(20) DEFAULT 'Normal', -- High, Normal, Low
    Notes NVARCHAR(2000) NULL,
    CreatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

CREATE INDEX IX_Orders_UserId_Status ON Orders(UserId, Status);
CREATE INDEX IX_Orders_DeliveryDate ON Orders(RequestedDeliveryDate);
```

---

## Updated API Endpoints

### Product Template Management

#### List User's Product Templates
```
GET /api/products?category={category}&isActive={true/false}
Response: List of product templates with basic info
```

#### Get Product Template Details
```
GET /api/products/{productId}
Response: Full product template including all steps and ingredients
```

#### Create New Product Template
```
POST /api/products
Body: {
    productName: "Chocolate Chip Cookies",
    description: "Classic chewy cookies",
    category: "Cookie",
    yieldDescription: "24 cookies",
    defaultBatchCapacity: 48,
    steps: [
        {
            stepOrder: 1,
            stepName: "Cream butter and sugar",
            durationHours: 0,
            durationMinutes: 10,
            isActiveWork: true,
            instructions: "Beat until fluffy"
        },
        // ... more steps
    ],
    ingredients: [
        {
            ingredientName: "All-Purpose Flour",
            quantityPerYield: 312, // for 24 cookies
            unit: "grams",
            category: "Flour"
        },
        // ... more ingredients
    ]
}
Response: Created product with ID
```

#### Update Product Template
```
PUT /api/products/{productId}
Body: Same as create
Response: Updated product
```

#### Duplicate Product Template
```
POST /api/products/{productId}/duplicate
Body: { newName: "My Custom Sourdough" }
Response: New product ID with copied steps and ingredients
```

#### Deactivate Product Template
```
DELETE /api/products/{productId}
Response: Success (soft delete - sets IsActive = false)
```

#### Export Product Template
```
GET /api/products/{productId}/export
Response: JSON file download
```

#### Import Product Template
```
POST /api/products/import
Body: JSON file content
Response: Created product ID
```

---

## Updated Schedule Calculation Algorithm

### Current Simple Approach (Works for Single Product Type)
1. Get product template
2. Sum all step durations
3. Subtract from delivery date
4. Return start date

### Enhanced Approach (Works for ANY Product, Multiple Orders)

```csharp
public class ScheduleCalculator 
{
    public ScheduleResult CalculateSchedule(
        List<Order> orders, 
        UserCapacity userCapacity,
        DateTime startDate,
        DateTime endDate)
    {
        var schedule = new Schedule();
        
        // 1. Get all orders in date range, sorted by delivery date then priority
        var orderedOrders = orders
            .Where(o => o.RequestedDeliveryDate >= startDate && 
                       o.RequestedDeliveryDate <= endDate)
            .OrderBy(o => o.RequestedDeliveryDate)
            .ThenBy(o => GetPriorityValue(o.Priority))
            .ToList();
        
        foreach (var order in orderedOrders)
        {
            // 2. Get product template (from snapshot if exists, else current)
            var product = GetProductTemplate(order);
            
            // 3. Calculate total production time
            var totalDuration = product.Steps.Sum(s => 
                TimeSpan.FromHours(s.DurationHours) + 
                TimeSpan.FromMinutes(s.DurationMinutes));
            
            // 4. Work backwards from delivery date
            var idealStartTime = order.RequestedDeliveryDate - totalDuration;
            
            // 5. Check capacity constraints and adjust if needed
            var actualStartTime = FindEarliestAvailableSlot(
                idealStartTime, 
                product, 
                order.Quantity,
                userCapacity,
                schedule);
            
            // 6. Generate tasks for each step
            var currentTime = actualStartTime;
            foreach (var step in product.Steps.OrderBy(s => s.StepOrder))
            {
                // Check if multiple batches can run in parallel
                var batchCount = CalculateBatchCount(
                    order.Quantity, 
                    product.DefaultBatchCapacity,
                    step.EquipmentCapacity);
                
                // Create task(s) for this step
                for (int batch = 0; batch < batchCount; batch++)
                {
                    var task = new Task
                    {
                        OrderId = order.OrderId,
                        StepName = step.StepName,
                        BatchNumber = batchCount > 1 ? batch + 1 : null,
                        ScheduledStartTime = currentTime,
                        ScheduledEndTime = currentTime + 
                            TimeSpan.FromHours(step.DurationHours) + 
                            TimeSpan.FromMinutes(step.DurationMinutes),
                        IsActiveWork = step.IsActiveWork
                    };
                    
                    schedule.Tasks.Add(task);
                }
                
                // Advance time for next step
                currentTime = currentTime + 
                    TimeSpan.FromHours(step.DurationHours) + 
                    TimeSpan.FromMinutes(step.DurationMinutes);
            }
            
            // 7. Update order with actual start date
            order.EstimatedStartDate = actualStartTime;
        }
        
        return new ScheduleResult 
        { 
            Schedule = schedule,
            Warnings = CheckForConflicts(schedule),
            TotalActiveWorkHours = CalculateActiveWorkHours(schedule)
        };
    }
    
    private DateTime FindEarliestAvailableSlot(
        DateTime idealStart, 
        Product product, 
        int quantity,
        UserCapacity capacity,
        Schedule existingSchedule)
    {
        // Check user's working hours
        // Check for conflicts with existing scheduled tasks
        // Check equipment capacity constraints
        // Return earliest feasible start time
        
        // For MVP: Just return idealStart (no conflict checking)
        // Phase 2: Implement full constraint-based scheduling
        return idealStart;
    }
}
```

---

## User Capacity Configuration

### New User Profile Fields
- **REQ-USER-001:** Users must be able to configure their baking capacity:
  - Working days (Monday-Sunday checkboxes)
  - Working hours (e.g., 8 AM - 8 PM)
  - Maximum active work hours per day (e.g., 4 hours)
  - Equipment constraints:
    - Number of ovens
    - Oven capacity (how many loaves/pans fit)
    - Number of mixing bowls
    - Proofing space (how many loaves can proof at once)

### Capacity Database Schema
```sql
CREATE TABLE UserCapacity (
    UserId UNIQUEIDENTIFIER PRIMARY KEY REFERENCES Users(UserId),
    WorkingDays NVARCHAR(50) NOT NULL, -- JSON: ["Monday","Tuesday",...] or bit flags
    WorkingStartTime TIME NOT NULL DEFAULT '08:00',
    WorkingEndTime TIME NOT NULL DEFAULT '20:00',
    MaxActiveWorkHoursPerDay DECIMAL(4,2) DEFAULT 8.0,
    OvenCount INT DEFAULT 1,
    OvenCapacity INT DEFAULT 2, -- loaves/pans
    MixingBowls INT DEFAULT 2,
    ProofingCapacity INT DEFAULT 4,
    Notes NVARCHAR(500) NULL,
    UpdatedDate DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
```

---

## Phase 1 MVP Feature Set (Updated)

### Must Have:
✅ Generic product template system  
✅ Pre-configured sourdough template  
✅ Create custom product templates  
✅ Duplicate and modify templates  
✅ Orders reference any product template  
✅ Schedule calculation works for any product  
✅ Ingredient calculation works for any product  
✅ Shopping list aggregates across different products  

### Nice to Have (Can defer to Phase 2):
⏸️ Template library / community sharing  
⏸️ Advanced capacity constraint checking  
⏸️ Equipment-based scheduling optimization  
⏸️ Import/export templates  
⏸️ Parallel batch scheduling  

### Phase 2:
- Template versioning (track changes over time)
- Recipe scaling wizard (double/halve recipes)
- Ingredient substitutions
- Advanced constraint solver for scheduling
- Nutrition calculation
- Cost calculation per recipe

---

## Example User Flows

### Flow 1: Create Custom Cookie Recipe
1. User clicks "New Product Template"
2. Enters: "Sugar Cookies", Category: Cookie, Yield: "36 cookies"
3. Adds steps:
   - Cream butter/sugar (15 min, active)
   - Add eggs and vanilla (5 min, active)
   - Mix in dry ingredients (10 min, active)
   - Chill dough (30 min, passive)
   - Roll and cut (20 min, active)
   - Bake (12 min, active, 350°F, oven capacity: 24 cookies)
   - Cool (15 min, passive)
4. Adds ingredients:
   - Butter: 227g
   - Sugar: 300g
   - Eggs: 2 each
   - Vanilla: 5ml
   - Flour: 375g
   - Baking powder: 10g
   - Salt: 3g
5. Saves template
6. Creates order for 72 cookies (2 batches)
7. System calculates schedule accounting for 2 batches

### Flow 2: Modify Sourdough for Whole Wheat
1. User selects sourdough template
2. Clicks "Duplicate"
3. Renames to "Whole Wheat Sourdough"
4. Modifies ingredients:
   - Changes Bread Flour to 250g (50%)
   - Adds Whole Wheat Flour: 250g (50%)
   - Increases water to 400g (80% hydration)
5. Adjusts fermentation times:
   - Bulk: 6 hours (whole wheat ferments faster)
   - Final proof: 2.5 hours
6. Saves as new template
7. Uses for future orders

---

## Testing Requirements for Generic System

### Template Creation Tests
- [ ] Create template with minimum required fields
- [ ] Create template with all optional fields
- [ ] Cannot create template with duplicate name for same user
- [ ] Different users can have templates with same name
- [ ] Steps are ordered correctly
- [ ] Ingredients are associated correctly

### Template Management Tests
- [ ] List all templates for user
- [ ] Filter templates by category
- [ ] Search templates by name
- [ ] Duplicate template creates independent copy
- [ ] Edit template updates data correctly
- [ ] Deactivate template sets IsActive = false
- [ ] Cannot delete template with active orders

### Schedule Calculation Tests
- [ ] Calculate schedule for bread (long fermentation)
- [ ] Calculate schedule for cookies (quick recipe)
- [ ] Calculate schedule for cake (multiple layers/stages)
- [ ] Handle products with different step types
- [ ] Scale timing for batch quantities
- [ ] Respect equipment capacity constraints

### Ingredient Calculation Tests
- [ ] Calculate ingredients for template without baker's percentages
- [ ] Calculate ingredients for bread with baker's percentages
- [ ] Scale ingredients for multiple batches
- [ ] Aggregate different products in shopping list
- [ ] Shopping list groups by ingredient category correctly

---

## Migration Path for Existing Milestone

### If You've Already Started with Hardcoded Sourdough:

**Option A: Refactor Now (Recommended if < 2 weeks into development)**
1. Migrate hardcoded sourdough data to Products/ProductSteps/ProductIngredients tables
2. Create seed migration that inserts sourdough as system template
3. Update order creation to reference ProductId instead of hardcoded product
4. Update calculation logic to read from product template

**Option B: Iterative Migration (If already deeply into implementation)**
1. Keep current hardcoded sourdough working
2. Add product template tables alongside
3. Create UI for custom templates
4. Gradually migrate orders to reference templates
5. Deprecate hardcoded version in Phase 2

**Recommendation:** Option A - The refactor is worth it even if it costs a few days now, because it prevents technical debt and makes the system genuinely useful from day 1.

---

## UI Mockup Considerations

### Product Template List Page
```
+--------------------------------------------------+
| My Recipes                          [+ New Recipe] |
+--------------------------------------------------+
| Search: [____________]  Category: [All ▼]         |
+--------------------------------------------------+
| ☑️ Classic Sourdough Loaf        (Bread)          |
|    12 active orders | Edit | Duplicate             |
+--------------------------------------------------+
| ☑️ Chocolate Chip Cookies        (Cookie)         |
|    3 active orders | Edit | Duplicate              |
+--------------------------------------------------+
| ☐ Whole Wheat Sourdough         (Bread)          |
|    No active orders | Edit | Duplicate | Delete    |
+--------------------------------------------------+
```

### Product Template Editor
```
+--------------------------------------------------+
| Create New Recipe                                 |
+--------------------------------------------------+
| Basic Info | Steps | Ingredients | Review         |
+--------------------------------------------------+
| Recipe Name: [_______________________________]    |
| Category:    [Bread ▼]                            |
| Yield:       [_______] (e.g., "1 loaf", "12 cookies") |
| Batch Capacity: [__] (how many can you make at once) |
|                                                   |
| Description:                                      |
| [____________________________________________]    |
| [____________________________________________]    |
|                                                   |
|                     [Cancel]  [Next: Add Steps →] |
+--------------------------------------------------+
```

This approach makes your system genuinely flexible while providing great defaults!
