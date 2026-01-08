# Milestone 1: Core Order & Schedule Foundation
## Detailed User Stories & Technical Tasks

**Milestone Goal:** Create a working system where a baker can manage orders and see when they need to start baking

**Estimated Duration:** 6-8 weeks

---

## Epic 1: User Authentication & Account Management

### User Story 1.1: Account Registration
**As a** new baker  
**I want to** create an account with my email and password  
**So that** I can start managing my baking orders

**Acceptance Criteria:**
- Registration form accepts email and password
- Password must be at least 8 characters with complexity requirements
- Email validation ensures valid format
- User receives confirmation email after registration
- User is automatically logged in after successful registration
- Duplicate email addresses are rejected with clear error message

**Technical Tasks:**
- [ ] Design database schema for Users table (UserId, Email, PasswordHash, CreatedDate, etc.)
- [ ] Create Azure SQL Database or Cosmos DB setup
- [ ] Implement User model/entity class
- [ ] Create POST /api/auth/register Azure Function endpoint
- [ ] Implement password hashing using ASP.NET Core Identity or BCrypt
- [ ] Add email validation logic
- [ ] Create email service for confirmation emails (Azure Communication Services or SendGrid)
- [ ] Write unit tests for registration endpoint
- [ ] Add input validation and error handling

**Definition of Done:**
- User can successfully register through the UI
- Password is securely hashed in database
- Duplicate registrations are prevented
- All unit tests passing
- Error messages are user-friendly

---

### User Story 1.2: User Login
**As a** registered baker  
**I want to** log in with my email and password  
**So that** I can access my orders and schedules

**Acceptance Criteria:**
- Login form accepts email and password
- Successful login redirects to dashboard
- Failed login shows clear error message
- Account lockout after 5 failed attempts
- Session persists across browser tabs
- "Remember me" option available

**Technical Tasks:**
- [ ] Create POST /api/auth/login Azure Function endpoint
- [ ] Implement JWT token generation for authentication
- [ ] Add password verification logic
- [ ] Implement failed login attempt tracking
- [ ] Create account lockout mechanism (15-minute lockout after 5 failures)
- [ ] Add JWT token validation middleware
- [ ] Store JWT securely on client (HttpOnly cookies or secure storage)
- [ ] Implement "Remember Me" functionality with refresh tokens
- [ ] Write unit tests for login scenarios (success, failure, lockout)
- [ ] Add logging for security events

**Definition of Done:**
- User can log in with correct credentials
- Invalid credentials show appropriate error
- Account lockout works after failed attempts
- Session persists correctly
- All security tests passing

---

### User Story 1.3: Password Reset
**As a** baker who forgot my password  
**I want to** reset my password via email  
**So that** I can regain access to my account

**Acceptance Criteria:**
- "Forgot Password" link on login page
- User enters email address
- User receives password reset email with secure link
- Reset link expires after 1 hour
- User can set new password through reset link
- User is automatically logged in after password reset

**Technical Tasks:**
- [ ] Create POST /api/auth/forgot-password endpoint
- [ ] Generate secure password reset tokens with expiration
- [ ] Store reset tokens in database with UserId and expiration
- [ ] Create password reset email template
- [ ] Implement email sending for reset links
- [ ] Create POST /api/auth/reset-password endpoint
- [ ] Validate reset token and expiration
- [ ] Update password in database
- [ ] Invalidate used reset tokens
- [ ] Write unit tests for password reset flow
- [ ] Add rate limiting to prevent abuse

**Definition of Done:**
- User receives password reset email
- Reset link works within 1 hour
- Expired links show appropriate error
- Password successfully updated
- All security measures in place

---

### User Story 1.4: Logout
**As a** logged-in baker  
**I want to** securely log out  
**So that** my account is protected when I'm done

**Acceptance Criteria:**
- Logout button visible when logged in
- Clicking logout immediately ends session
- User redirected to login page after logout
- Attempting to access protected pages after logout redirects to login

**Technical Tasks:**
- [ ] Create POST /api/auth/logout endpoint
- [ ] Invalidate JWT token server-side (add to blacklist or use short expiration)
- [ ] Clear client-side authentication data
- [ ] Implement authorization middleware to check token validity
- [ ] Add redirect logic for protected routes
- [ ] Write unit tests for logout functionality
- [ ] Test session invalidation

**Definition of Done:**
- User can successfully log out
- Session is immediately invalidated
- Protected pages require re-login
- All tests passing

---

## Epic 2: Order Management

### User Story 2.1: Create New Order
**As a** baker  
**I want to** create a new order with customer details and delivery date  
**So that** I can track what needs to be baked

**Acceptance Criteria:**
- Order form includes: Customer Name, Phone, Email, Product Type (Sourdough), Quantity, Delivery Date, Notes
- System generates unique Order ID automatically
- System shows estimated start date based on delivery date
- Form validates required fields
- Success message shown after order creation
- User redirected to order list after creation

**Technical Tasks:**
- [ ] Design database schema for Orders table
  - OrderId (GUID), CustomerId (future), CustomerName, CustomerPhone, CustomerEmail
  - ProductType, Quantity, RequestedDeliveryDate, EstimatedStartDate
  - Status, Notes, CreatedDate, UpdatedDate
- [ ] Create Order model/entity class
- [ ] Create POST /api/orders Azure Function endpoint
- [ ] Implement order validation logic
- [ ] Implement unique Order ID generation (GUID or sequential)
- [ ] Implement basic schedule calculation (work backwards from delivery date)
  - Sourdough timeline: 36 hours before delivery (configurable)
  - Calculate start date = delivery date - 36 hours
- [ ] Add timestamp auto-generation
- [ ] Write unit tests for order creation
- [ ] Create order creation UI form
- [ ] Add client-side form validation
- [ ] Implement success/error messaging

**Definition of Done:**
- User can create order through UI
- All required fields validated
- Order saved to database with unique ID
- Estimated start date calculated correctly
- UI shows success confirmation
- All tests passing

---

### User Story 2.2: View All Orders
**As a** baker  
**I want to** see a list of all my orders  
**So that** I can track my workload

**Acceptance Criteria:**
- Order list shows: Customer Name, Product Type, Quantity, Delivery Date, Status
- Orders sorted by delivery date (soonest first) by default
- Empty state shown when no orders exist
- Each order is clickable to view details

**Technical Tasks:**
- [ ] Create GET /api/orders Azure Function endpoint
- [ ] Implement query to fetch all orders for logged-in user
- [ ] Add sorting by delivery date
- [ ] Implement pagination (10-20 orders per page)
- [ ] Return orders as JSON response
- [ ] Write unit tests for order retrieval
- [ ] Create order list UI component
- [ ] Implement empty state UI
- [ ] Add loading indicators
- [ ] Style order list for readability

**Definition of Done:**
- Order list displays correctly
- Orders sorted by delivery date
- UI is responsive and user-friendly
- Empty state shows helpful message
- All tests passing

---

### User Story 2.3: Search Orders by Customer
**As a** baker  
**I want to** search for orders by customer name  
**So that** I can quickly find specific customer orders

**Acceptance Criteria:**
- Search box at top of order list
- Search filters orders as user types
- Search is case-insensitive
- Search matches partial customer names
- Displays "No results found" when no matches

**Technical Tasks:**
- [ ] Update GET /api/orders endpoint to accept search query parameter
- [ ] Implement case-insensitive search logic in database query
- [ ] Handle partial name matching (LIKE or CONTAINS query)
- [ ] Write unit tests for search functionality
- [ ] Create search input UI component
- [ ] Implement debounced search (300ms delay)
- [ ] Add "No results" message UI
- [ ] Test search performance

**Definition of Done:**
- Search filters orders correctly
- Search is fast and responsive
- Partial matches work
- All tests passing

---

### User Story 2.4: View Order Details
**As a** baker  
**I want to** view full details of an order  
**So that** I can see all customer information and notes

**Acceptance Criteria:**
- Clicking an order opens detail view
- Detail view shows all order information
- Shows associated schedule/tasks if applicable
- Has "Edit" and "Complete" buttons
- Can navigate back to order list

**Technical Tasks:**
- [ ] Create GET /api/orders/{orderId} Azure Function endpoint
- [ ] Implement query to fetch single order by ID
- [ ] Add authorization check (user can only view their own orders)
- [ ] Write unit tests for order detail retrieval
- [ ] Create order detail UI page/modal
- [ ] Display all order fields in readable format
- [ ] Add navigation buttons (back, edit, complete)
- [ ] Handle order not found errors

**Definition of Done:**
- Order details display correctly
- User can only view their own orders
- Navigation works properly
- Error handling in place
- All tests passing

---

### User Story 2.5: Edit Existing Order
**As a** baker  
**I want to** edit order details  
**So that** I can update information when customers make changes

**Acceptance Criteria:**
- Edit button opens pre-filled form
- All fields except Order ID can be edited
- System recalculates schedule if delivery date changes
- Shows warning if delivery date is no longer feasible
- Changes saved with timestamp
- Success message shown after save

**Technical Tasks:**
- [ ] Create PUT /api/orders/{orderId} Azure Function endpoint
- [ ] Implement order update logic
- [ ] Add validation for updated fields
- [ ] Recalculate estimated start date if delivery date changed
- [ ] Add feasibility check for new delivery date
- [ ] Update UpdatedDate timestamp
- [ ] Write unit tests for order updates
- [ ] Create order edit UI form (reuse creation form)
- [ ] Pre-populate form with existing order data
- [ ] Add warning message UI for infeasible dates
- [ ] Implement save confirmation

**Definition of Done:**
- Order can be edited successfully
- Schedule recalculated when needed
- Warnings shown for date conflicts
- Changes saved to database
- All tests passing

---

### User Story 2.6: Mark Order as Complete
**As a** baker  
**I want to** mark an order as complete  
**So that** it no longer appears in my active orders

**Acceptance Criteria:**
- "Mark Complete" button on order detail page
- Confirmation dialog before marking complete
- Order status updated to "Completed"
- Completed orders filtered from active order list
- Can still view completed orders in separate view/filter

**Technical Tasks:**
- [ ] Update PUT /api/orders/{orderId}/status endpoint
- [ ] Implement status update logic
- [ ] Add CompletedDate field to Orders table
- [ ] Update order status to "Completed"
- [ ] Set CompletedDate timestamp
- [ ] Write unit tests for status updates
- [ ] Create "Mark Complete" button UI
- [ ] Add confirmation dialog
- [ ] Update order list to filter by status
- [ ] Add "Show Completed" toggle option

**Definition of Done:**
- Order status updates correctly
- Completed orders filtered appropriately
- User can toggle completed order visibility
- All tests passing

---

## Epic 3: Product Template System

### User Story 3.1: Generic Product Template Data Model
**As a** system  
**I need** a flexible product template structure  
**So that** any type of baked good can be defined

**Acceptance Criteria:**
- Product templates support unlimited custom steps
- Each step can be active work or passive waiting
- Steps have configurable durations and optional temperature/equipment requirements
- Templates include ingredient lists with quantities
- Templates can be created, edited, duplicated, and deactivated

**Technical Tasks:**
- [ ] Design database schema for Products table
  - ProductId, UserId, ProductName, Description, Category
  - YieldDescription, DefaultBatchCapacity, IsSystemTemplate, IsActive
- [ ] Design database schema for ProductSteps table
  - ProductStepId, ProductId, StepOrder, StepName
  - DurationHours, DurationMinutes, IsActiveWork
  - TemperatureMin, TemperatureMax, EquipmentNeeded, EquipmentCapacity
  - Instructions, DependsOnStepId
- [ ] Update Ingredients table to be global library (not user-specific)
- [ ] Update ProductIngredients table with proper foreign keys
- [ ] Create Product, ProductStep models/entities
- [ ] Update Order model to reference ProductId instead of hardcoded product type
- [ ] Add ProductSnapshotJson to Orders table (stores template at order creation time)
- [ ] Write migration scripts
- [ ] Create seed data for sourdough template
- [ ] Write unit tests for product data models

**Definition of Done:**
- Database schema supports any product type
- Models properly represent relationships
- Sourdough exists as system template in database
- Migrations run successfully
- All tests passing

---

### User Story 3.2: Sourdough System Template
**As a** new user  
**I want** a pre-configured sourdough template  
**So that** I can start using the system immediately

**Acceptance Criteria:**
- Sourdough template available to all users
- Template includes all production steps with realistic timings
- Template includes all ingredients with baker's percentages
- Template is marked as system template (cannot be edited by users)
- Users can duplicate sourdough to create custom variations

**Technical Tasks:**
- [ ] Create seed migration for sourdough template
  - Product: Classic Sourdough Loaf
  - Category: Bread, Yield: 1 loaf (800g)
  - DefaultBatchCapacity: 4
- [ ] Add all production steps:
  1. Feed Starter (30 min, active)
  2. Autolyse (60 min, passive)
  3. Mix & Knead (30 min, active)
  4. Bulk Fermentation (300 min, passive, configurable)
  5. Pre-shape (15 min, active)
  6. Bench Rest (30 min, passive)
  7. Final Shape (15 min, active)
  8. Final Proof (180 min, passive, configurable)
  9. Score & Bake (45 min, active, 450°F, oven capacity: 2)
  10. Cool (60 min, passive)
- [ ] Add all ingredients with baker's percentages:
  - Bread Flour: 500g (100%)
  - Water: 375g (75%)
  - Salt: 10g (2%)
  - Active Starter: 100g (20%)
- [ ] Mark as system template (IsSystemTemplate = true)
- [ ] Write unit tests verifying seed data
- [ ] Document sourdough template specification

**Definition of Done:**
- Sourdough template exists in all environments
- All steps and ingredients properly configured
- Template cannot be edited (UI enforces this)
- Template can be duplicated
- Documentation complete

---

### User Story 3.3: Create Custom Product Template
**As a** baker  
**I want to** create my own recipe templates  
**So that** I can schedule any baked good I make

**Acceptance Criteria:**
- Can create new template from scratch
- Template wizard guides through: basic info → steps → ingredients → review
- Can add/edit/remove steps with durations
- Can mark steps as active work or passive waiting
- Can add/edit/remove ingredients with quantities
- Template saves successfully
- Template appears in product list

**Technical Tasks:**
- [ ] Create POST /api/products endpoint
- [ ] Implement product validation logic
  - Name required and unique per user
  - At least one step required
  - At least one ingredient required
  - Step durations must be positive
  - Ingredient quantities must be positive
- [ ] Write unit tests for product creation
- [ ] Create product template creation UI wizard
  - Step 1: Basic info form (name, category, yield, capacity)
  - Step 2: Steps builder (add/edit/remove/reorder steps)
  - Step 3: Ingredients builder (add/edit/remove ingredients)
  - Step 4: Review and save
- [ ] Implement multi-step wizard component
- [ ] Add drag-and-drop for reordering steps
- [ ] Add form validation on each wizard step
- [ ] Create success confirmation

**Definition of Done:**
- User can create custom template through UI
- All validation works correctly
- Template saves to database
- UI is intuitive and user-friendly
- All tests passing

---

### User Story 3.4: Support Custom Ingredients with "Other" Option
**As a** baker
**I want to** select "Other" and specify a custom ingredient name
**So that** I can use ingredients not in the predefined list while maintaining data integrity for common ingredients

**Acceptance Criteria:**
- Ingredient dropdown includes an "Other" option
- When "Other" is selected, a "Custom Ingredient Name" field appears
- Custom ingredient name is required when "Other" is selected
- Custom ingredient name is stored separately in the database
- Display shows custom name when "Other" ingredient is used
- Validation ensures custom name is provided for "Other" ingredients
- Review section displays custom ingredient names correctly

**Technical Tasks:**
- [x] Add `CustomIngredientName` field to `ProductIngredient` entity
- [x] Update `CreateProductIngredientRequest` DTO to include `CustomIngredientName`
- [x] Update `ProductIngredientResponse` DTO to include `CustomIngredientName`
- [x] Update database schema with `CustomIngredientName` column (nullable)
- [x] Modify validation logic to require custom name when "Other" is selected
- [x] Update product creation logic to save custom ingredient names
- [x] Add "Other" ingredient to seed data
- [x] Update Angular form to include `customIngredientName` field
- [x] Show/hide custom name input based on ingredient selection
- [x] Update display logic to show custom names when appropriate
- [x] Add client-side validation for "Other" ingredient custom name
- [x] Update review section to display custom ingredient names

**Definition of Done:**
- Users can select "Other" from ingredient dropdown
- Custom ingredient name field appears when "Other" selected
- Custom names are validated and saved correctly
- Display shows appropriate ingredient name (predefined or custom)
- All existing ingredients continue to work normally
- Database maintains referential integrity
- All tests passing

---

### User Story 3.5: Comprehensive Ingredient Database
**As a** baker
**I want** access to a comprehensive list of common baking ingredients
**So that** I can quickly select ingredients without always using "Other"

**Acceptance Criteria:**
- System includes 100-150 common baking ingredients organized by category
- Ingredients cover all major categories:
  - Flours (All-Purpose, Whole Wheat, Bread, Cake, Rye, Spelt, etc.)
  - Liquids (Water, Milk, Buttermilk, Cream, Coffee, etc.)
  - Sweeteners (Granulated Sugar, Brown Sugar, Honey, Molasses, Maple Syrup, etc.)
  - Fats (Butter, Oil varieties, Shortening, Lard, etc.)
  - Leavening (Active Dry Yeast, Instant Yeast, Sourdough Starter, Baking Powder, Baking Soda, etc.)
  - Dairy (Eggs, Milk Powder, Cheese, Yogurt, Sour Cream, etc.)
  - Salt (Table Salt, Sea Salt, Kosher Salt, etc.)
  - Spices & Flavorings (Vanilla, Cinnamon, Nutmeg, Cardamom, etc.)
  - Add-ins (Chocolate chips, Nuts, Dried fruit, Seeds, etc.)
- Each ingredient has appropriate default unit (grams, ml, each, tsp, etc.)
- Ingredients marked as system ingredients (read-only for users)
- "Other" option still available for unlisted ingredients
- Ingredient list is version-controlled and easy to maintain

**Technical Tasks:**
- [ ] Create comprehensive ingredient list in CSV format
  - Include columns: IngredientName, Category, DefaultUnit, IsSystemIngredient
  - Organize ~100-150 common baking ingredients across all categories
  - Store CSV file in `src/BakersMate.Data/SeedData/ingredients.csv`
  - Version control CSV file for easy maintenance
- [ ] Create migration to import ingredients from CSV
  - Read `ingredients.csv` during migration
  - Parse CSV and insert system ingredients
  - Use deterministic GUIDs based on ingredient name (for consistency)
  - Skip ingredients that already exist (idempotent migration)
  - Migration name: `SeedComprehensiveIngredients`
- [ ] Update ingredient dropdown to show all system ingredients
  - Group ingredients by category in dropdown (optional enhancement)
  - Maintain "Other" option at end of list
- [ ] Update documentation
  - Document how to add new system ingredients to CSV
  - Explain migration approach for future updates
- [ ] Write unit tests
  - Test CSV parsing logic
  - Test ingredient import with duplicate detection
  - Verify all categories represented

**Future Enhancement (Not in this User Story):**
- [ ] User-specific custom ingredients (Phase 2)
  - Allow users to add their own ingredients to personal library
  - `Ingredient` table gets `UserId` field (nullable - null = system)
  - Dropdown shows: System ingredients + User's custom ingredients + "Other"
  - Users can manage their custom ingredient library
  - Custom ingredients only visible to creating user

**Definition of Done:**
- CSV file contains 100-150 common baking ingredients
- Migration successfully imports all ingredients
- Ingredient dropdown in product wizard shows comprehensive list
- Ingredients properly categorized with correct default units
- "Other" option still works for edge cases
- CSV file is documented and maintainable
- All tests passing

**Implementation Notes:**
- Use CSV format for easy maintenance (non-developers can edit)
- Embed CSV as resource OR place in known location
- GUIDs should be deterministic (hash of ingredient name) for consistency across environments
- Keep existing "Other" ingredient functionality intact
- This is a hybrid approach: comprehensive system list + "Other" for flexibility
- Sets foundation for future user-generated ingredients

**Sample CSV Structure:**
```csv
IngredientName,Category,DefaultUnit,IsSystemIngredient
All-Purpose Flour,Flour,grams,true
Bread Flour,Flour,grams,true
Whole Wheat Flour,Flour,grams,true
Cake Flour,Flour,grams,true
Granulated Sugar,Sugar,grams,true
Brown Sugar,Sugar,grams,true
Unsalted Butter,Fat,grams,true
Vegetable Oil,Fat,ml,true
Whole Milk,Liquid,ml,true
Large Eggs,Eggs,each,true
Active Dry Yeast,Leavening,grams,true
Baking Powder,Leavening,tsp,true
Vanilla Extract,Flavoring,tsp,true
```

---

### User Story 3.6: Duplicate and Modify Templates
**As a** baker  
**I want to** duplicate an existing template and modify it  
**So that** I can create variations of recipes easily

**Acceptance Criteria:**
- "Duplicate" button on template list and detail view
- Duplication creates independent copy with new name
- All steps and ingredients copied
- Can immediately edit the duplicate
- Original template unchanged

**Technical Tasks:**
- [ ] Create POST /api/products/{productId}/duplicate endpoint
- [ ] Implement duplication logic
  - Create new Product record with copied data
  - Copy all ProductSteps with new ProductId
  - Copy all ProductIngredients with new ProductId
  - Generate unique name (e.g., "Copy of Classic Sourdough")
- [ ] Write unit tests for duplication
- [ ] Add "Duplicate" button to template list
- [ ] Add "Duplicate" button to template detail page
- [ ] Show name input dialog for new template
- [ ] Redirect to edit page after duplication
- [ ] Add success message

**Definition of Done:**
- Duplication creates full copy
- User can rename during duplication
- Copy is independent of original
- All tests passing

---

### User Story 3.7: Edit Product Templates
**As a** baker  
**I want to** edit my custom templates  
**So that** I can refine recipes over time

**Acceptance Criteria:**
- Can edit all fields except for system templates
- Changes save successfully
- Existing orders using this template remain unchanged (use snapshot)
- Warning shown if template has active orders
- Can add/remove/reorder steps and ingredients

**Technical Tasks:**
- [ ] Create PUT /api/products/{productId} endpoint
- [ ] Implement update logic with validation
- [ ] Add authorization check (user owns template)
- [ ] Prevent editing system templates (return 403)
- [ ] Enhance GET /api/products/{productId} to include active order count
  - Count orders with matching ProductId
  - Filter by status (Pending, InProgress, Ready)
  - Return `activeOrderCount` in ProductDetailResponse
- [ ] Write unit tests for updates
- [ ] Create product template edit UI (reuse creation wizard)
- [ ] Pre-populate form with existing data
- [ ] Show warning if active orders exist (using activeOrderCount from API)
- [ ] Implement save confirmation
- [ ] Handle concurrent update conflicts

**Definition of Done:**
- Templates can be edited
- System templates protected
- Validation prevents invalid edits
- UI shows helpful warnings
- All tests passing

---

### User Story 3.8: View and Manage Template List
**As a** baker  
**I want to** see all my recipe templates  
**So that** I can manage my collection

**Acceptance Criteria:**
- List shows all user's templates plus system templates
- Can search by name
- Can filter by category
- Shows active order count per template
- Can activate/deactivate templates
- Cannot delete templates with active orders

**Technical Tasks:**
- [ ] Create GET /api/products endpoint
- [ ] Support query parameters: search, category, isActive
- [ ] Include active order count in response
  - Count orders with matching ProductId for each template
  - Filter by status (Pending, InProgress, Ready)
  - Return `activeOrderCount` in ProductResponse
- [ ] Write unit tests for listing/filtering
- [ ] Create product template list page
- [ ] Display templates in cards or table
- [ ] Add search input with debounce
- [ ] Add category filter dropdown
- [ ] Show active/inactive toggle
- [ ] Add "New Template" button
- [ ] Show order count per template
- [ ] Add edit/duplicate/delete buttons
- [ ] Implement soft delete (set IsActive = false)

**Definition of Done:**
- Template list displays correctly
- Search and filtering work
- Order counts accurate
- Cannot delete templates in use
- All tests passing

---

### User Story 3.9: Template-Aware Schedule Calculation
**As a** system  
**I need to** calculate schedules based on any product template  
**So that** custom recipes schedule correctly

**Acceptance Criteria:**
- Schedule calculation reads from product template
- Works for any product type (bread, cookies, cakes, etc.)
- Sums all step durations
- Accounts for active vs passive work
- Calculates realistic start dates

**Technical Tasks:**
- [ ] Update ScheduleCalculator to be template-agnostic
- [ ] Implement GetProductTemplate method
  - Try to load from order snapshot first
  - Fall back to current template if no snapshot
- [ ] Update CalculateStartDate to work with any product
  - Get all steps from template
  - Sum durations
  - Work backwards from delivery date
- [ ] Add feasibility check for any product
- [ ] Update task generation to use template steps
- [ ] Write unit tests for different product types
  - Test with sourdough (long fermentation)
  - Test with cookies (quick recipe)
  - Test with cake (multi-step)
- [ ] Update order creation to snapshot template

**Definition of Done:**
- Schedule calculation works for any template
- Calculations accurate for different recipe types
- Order snapshots preserve template at creation time
- All tests passing

---

### User Story 3.10: Basic User Capacity Configuration
**As a** baker  
**I want to** configure my working hours and capacity  
**So that** schedules fit my availability

**Acceptance Criteria:**
- User profile has capacity settings
- Can set working days (checkboxes for each day)
- Can set working hours (start and end time)
- Can set equipment constraints (oven count, oven capacity)
- Settings used in schedule validation
- Default settings provided for new users

**Technical Tasks:**
- [ ] Design UserCapacity table schema
  - UserId, WorkingDays (JSON or flags), WorkingStartTime, WorkingEndTime
  - MaxActiveWorkHoursPerDay, OvenCount, OvenCapacity
  - MixingBowls, ProofingCapacity
- [ ] Create UserCapacity model
- [ ] Create GET /api/users/capacity endpoint
- [ ] Create PUT /api/users/capacity endpoint
- [ ] Create default capacity record on user registration
- [ ] Write unit tests for capacity management
- [ ] Create user capacity settings page
- [ ] Add working days checkboxes
- [ ] Add time pickers for working hours
- [ ] Add number inputs for equipment
- [ ] Update schedule validation to check working hours
  - For MVP: Just warn if task outside working hours
  - Phase 2: Automatically adjust schedule

**Definition of Done:**
- User can configure capacity settings
- Settings persist correctly
- Schedule validation uses capacity settings
- UI is clear and easy to use
- All tests passing

---

### User Story 3.11: Schedule Validation Against Capacity Constraints
**As a** baker
**I want** the system to validate schedules against my configured capacity
**So that** I'm warned when orders require work outside my availability

**Requirements:** REQ-SCHED-012, REQ-SCHED-013

**Acceptance Criteria:**
- Schedule calculation respects configured working days constraint
- Schedule calculation respects configured working hours constraint
- System warns when active work hours exceed configured maximum per day
- System warns when equipment capacity is insufficient for order
- Warnings appear during order creation/editing flow
- User can still save order despite warnings (warnings are informational)
- Warnings are clear and actionable

**Technical Tasks:**
- [ ] Extend ScheduleCalculator to accept UserCapacity parameter
- [ ] Add capacity validation logic to schedule calculation
  - Check if any steps fall outside working days
  - Check if any steps fall outside working hours
  - Calculate total active work hours per day
  - Check equipment capacity vs order quantity
- [ ] Create CapacityWarning DTO with warning type and message
- [ ] Update ScheduleCalculationResult to include warnings list
- [ ] Update CreateOrder/UpdateOrder endpoints to return warnings
- [ ] Display capacity warnings in Angular order form
- [ ] Add warning indicators to order list view
- [ ] Add capacity utilization indicator to dashboard (optional)
- [ ] Write unit tests for capacity validation scenarios
- [ ] Write integration tests for order creation with warnings

**Definition of Done:**
- Schedules respect working days and hours constraints
- System generates appropriate warnings for capacity violations
- Warnings display clearly in UI during order flow
- Users can save orders with warnings
- All validation logic has test coverage
- Edge cases handled (no capacity configured, conflicting constraints)

**Estimated Effort:** 2-3 hours

---

### User Story 3.12: Advanced Capacity Validation
**As a** baker
**I want** the system to prevent me from saving illogical capacity settings
**So that** my capacity configuration is always valid and meaningful

**Acceptance Criteria:**
- Working hours end must be after working hours start
- Max active work hours cannot exceed total working hours (end - start)
- System prevents saving illogical configurations
- Helpful error messages guide user to fix issues
- Cross-field validation happens on frontend and backend
- Validation errors are clear and specific

**Technical Tasks:**
- [ ] Add custom validator in UserCapacityRequestValidator
  - Validate end time > start time
  - Calculate working hours duration from start/end times
  - Validate maxActiveWorkHours <= working hours duration
- [ ] Add cross-field validation in Angular settings component
  - Create custom validator for time range
  - Create custom validator for max active hours
  - Display validation errors inline on form fields
- [ ] Update error messages to be more helpful
  - "Working hours end (17:00) must be after start (08:00)"
  - "Max active hours (10) cannot exceed working hours (9)"
- [ ] Write unit tests for all validation scenarios
- [ ] Test edge cases (midnight crossing, same start/end, etc.)

**Definition of Done:**
- Users cannot save invalid capacity configurations
- All cross-field validations work on frontend and backend
- Error messages are clear and actionable
- Edge cases handled appropriately
- All validation logic has test coverage

**Estimated Effort:** 1 hour

---

### User Story 3.13: Large Order Batch Splitting
**As a** baker receiving orders beyond my capacity
**I want** the system to split large orders into manageable batches
**So that** I can fulfill orders that exceed my daily capacity across multiple production days

**Acceptance Criteria:**
- System detects when order quantity exceeds daily capacity based on user capacity settings
- System offers to automatically split order into batches
- User can manually specify number of batches and quantity distribution
- Each batch becomes a child order linked to parent order
- Parent order displays:
  - Total quantity across all batches
  - List of child orders with their quantities and delivery dates
  - Aggregate status based on child order statuses
- Child orders:
  - Reference parent order ID
  - Inherit customer information, product template, notes
  - Can be individually managed (started, completed, cancelled)
  - Display relationship to parent
- Completing all child orders marks parent as complete
- Cancelling parent order cancels all child orders
- Individual child orders can be cancelled without affecting siblings
- UI clearly indicates parent-child relationships in order list and detail views

**Requirements:** REQ-SCHED-015, REQ-SCHED-016, REQ-SCHED-017, REQ-SCHED-018

**Technical Tasks:**
- [ ] Add ParentOrderId field to Order entity (nullable Guid, self-referencing FK)
- [ ] Create database migration for parent-child relationship
- [ ] Create batch detection service:
  - Calculate order capacity requirements (loaves, oven space, etc.)
  - Compare against user capacity settings
  - Determine suggested number of batches
- [ ] Implement batch creation logic:
  - Accept number of batches and quantity distribution
  - Validate total quantity matches original order
  - Create parent order with full details
  - Create child orders with distributed quantities
  - Link children to parent via ParentOrderId
  - Copy customer info, template snapshot, notes to children
- [ ] Create OrderBatchRequest DTO:
  - Original order details
  - Number of batches
  - Quantity per batch array
  - Delivery dates per batch (optional)
- [ ] Add batch splitting endpoints:
  - POST /api/orders/batch/suggest - Returns suggested batch split
  - POST /api/orders/batch/create - Creates parent and child orders
- [ ] Update GetOrders endpoint to include parent-child relationships
- [ ] Update GetOrderById to include:
  - List of child orders if parent
  - Parent order reference if child
- [ ] Implement status aggregation logic:
  - Parent status = "InProgress" if any child is InProgress
  - Parent status = "Completed" if all children are Completed
  - Parent status = "Cancelled" if all children are Cancelled
  - Parent status = "Mixed" if children have different statuses
- [ ] Update order cancellation logic:
  - Cancelling parent cancels all children
  - Update parent status when child is cancelled/completed
- [ ] Frontend: Create batch split wizard component
  - Display capacity warning when creating large order
  - Show suggested batch distribution
  - Allow manual adjustment of batches
  - Preview of resulting orders
- [ ] Frontend: Update order list component
  - Visual indicator for parent orders (expandable to show children)
  - Visual indicator for child orders (link to parent)
  - Filter options for parent/child/standalone orders
- [ ] Frontend: Update order detail component
  - Display child order list for parents
  - Display parent order reference for children
  - Show aggregate status and progress
- [ ] Add comprehensive tests:
  - Capacity calculation and batch suggestion
  - Batch creation with various distributions
  - Status aggregation scenarios
  - Cascading cancellation
  - Parent-child relationship queries

**Definition of Done:**
- System accurately detects when orders exceed capacity
- Batch suggestion algorithm provides reasonable splits
- Parent-child orders created correctly with proper linking
- Customer information and template preserved across batches
- Status aggregation works for all scenarios
- Cancelling parent cancels all children
- UI clearly shows parent-child relationships
- Order list and detail views handle batches intuitively
- All batch operations validated and tested
- No orphaned child orders or broken relationships

**Estimated Effort:** 5-6 hours

---

## Epic 4: Schedule Calculation & Generation

### User Story 4.1: Calculate Estimated Start Date
**As a** baker creating an order  
**I want** the system to tell me when to start baking  
**So that** the order will be ready on time

**Acceptance Criteria:**
- When delivery date is entered, system calculates start date
- Start date accounts for all production steps
- Start date shown immediately on order form
- Start date updated if delivery date changes

**Technical Tasks:**
- [ ] Create ScheduleCalculator service class
- [ ] Implement CalculateStartDate method
  - Input: Delivery date, Product type, Fermentation speed
  - Logic: Work backwards from delivery date
  - Sum all step durations
  - Subtract total duration from delivery date
  - Output: Estimated start date/time
- [ ] Write comprehensive unit tests for schedule calculation
  - Test with different delivery dates
  - Test with different fermentation speeds
  - Test edge cases (overnight, weekends if applicable)
- [ ] Integrate calculation into order creation endpoint
- [ ] Return estimated start date in API response
- [ ] Display start date on order form UI

**Definition of Done:**
- Start date calculated accurately
- Calculation logic well-tested
- Start date displayed to user
- All tests passing

---

### User Story 4.2: Validate Feasibility of Delivery Date
**As a** baker  
**I want to** know if a requested delivery date is too soon  
**So that** I can set realistic expectations with customers

**Acceptance Criteria:**
- System calculates minimum time needed for order
- If delivery date is before minimum, show warning
- Warning message explains the issue
- Suggests earliest possible delivery date
- User can still proceed with order but acknowledges warning

**Technical Tasks:**
- [ ] Implement feasibility check in ScheduleCalculator
- [ ] Calculate minimum lead time (sum of all step durations)
- [ ] Compare requested delivery date to minimum
- [ ] Return feasibility status and suggested date
- [ ] Add validation to order creation endpoint
- [ ] Write unit tests for feasibility checking
- [ ] Create warning message UI component
- [ ] Display warning when delivery date too soon
- [ ] Show suggested alternative date
- [ ] Add acknowledgment checkbox

**Definition of Done:**
- Infeasible dates are detected
- Clear warning message shown
- Alternative date suggested
- User can acknowledge and proceed
- All tests passing

---

### User Story 4.3: Generate Task Schedule for Order
**As a** system  
**I need to** break down orders into individual timed tasks  
**So that** bakers know exactly what to do and when

**Technical Tasks:**
- [ ] Design database schema for Tasks table
  - TaskId, OrderId, ProductStepId, TaskName, ScheduledStartTime
  - ScheduledEndTime, Status (Pending, InProgress, Completed, Skipped)
  - CompletedTime, Notes
- [ ] Create Task model/entity class
- [ ] Implement GenerateTasksForOrder method in ScheduleCalculator
  - Input: Order with delivery date
  - Retrieve product steps
  - Calculate start time for each step
  - Create Task entity for each step
  - Set ScheduledStartTime and ScheduledEndTime
  - Link tasks to order
- [ ] Save generated tasks to database
- [ ] Call task generation when order is created
- [ ] Regenerate tasks when order delivery date is updated
- [ ] Write unit tests for task generation
- [ ] Create GET /api/orders/{orderId}/tasks endpoint

**Definition of Done:**
- Tasks generated for each order
- Each task has correct start/end times
- Tasks linked to parent order
- Tasks can be retrieved via API
- All tests passing

---

## Epic 5: Daily Task Dashboard

### User Story 5.1: View Today's Tasks
**As a** baker  
**I want to** see all tasks I need to complete today  
**So that** I can follow my baking schedule

**Acceptance Criteria:**
- Dashboard shows tasks for current day
- Tasks displayed in chronological order
- Each task shows: Task name, Order details, Start time, Duration
- Overdue tasks highlighted in red
- Upcoming tasks (next 2-4 hours) highlighted
- Dashboard updates when tasks are completed

**Technical Tasks:**
- [ ] Create GET /api/tasks/today Azure Function endpoint
- [ ] Implement query to fetch today's tasks for logged-in user
- [ ] Filter tasks by ScheduledStartTime (today's date)
- [ ] Join with Orders table to get order details
- [ ] Sort by ScheduledStartTime ascending
- [ ] Write unit tests for today's task retrieval
- [ ] Create dashboard UI page (set as home/default page)
- [ ] Create task card component
- [ ] Display task name, order customer, start time, duration
- [ ] Add color coding for task status
  - Red: Overdue (start time passed, not completed)
  - Yellow: Starting soon (within next 2 hours)
  - Green: Completed
  - Gray: Upcoming
- [ ] Implement auto-refresh or real-time updates

**Definition of Done:**
- Dashboard displays today's tasks correctly
- Tasks sorted chronologically
- Color coding works
- UI is clean and easy to read
- All tests passing

---

### User Story 5.2: Mark Task as Complete
**As a** baker  
**I want to** check off tasks as I complete them  
**So that** I can track my progress through the day

**Acceptance Criteria:**
- Each task has a checkbox or "Complete" button
- Clicking checkbox marks task as complete
- Completed tasks show checkmark and gray out
- Task completion time recorded
- Task status updated to "Completed"

**Technical Tasks:**
- [ ] Create PUT /api/tasks/{taskId}/complete endpoint
- [ ] Update task Status to "Completed"
- [ ] Set CompletedTime to current timestamp
- [ ] Add validation (task belongs to logged-in user)
- [ ] Write unit tests for task completion
- [ ] Add checkbox/button to task card UI
- [ ] Implement click handler for task completion
- [ ] Update UI to show completed state
- [ ] Add optimistic UI update (show complete immediately)
- [ ] Handle errors gracefully

**Definition of Done:**
- Tasks can be marked complete
- UI updates immediately
- Completion time recorded
- Status persists across page refresh
- All tests passing

---

### User Story 5.3: View Task Details
**As a** baker  
**I want to** see detailed information about a task  
**So that** I know exactly what to do

**Acceptance Criteria:**
- Clicking task opens detail view/modal
- Shows: Task name, Description, Duration, Temperature requirements
- Shows associated order information (customer, quantity)
- Shows notes from order if applicable
- Can mark complete from detail view

**Technical Tasks:**
- [ ] Create GET /api/tasks/{taskId} endpoint
- [ ] Retrieve task with related order and product step details
- [ ] Write unit tests for task detail retrieval
- [ ] Create task detail modal/page UI
- [ ] Display all task information
- [ ] Show product step description and notes
- [ ] Include order customer and product info
- [ ] Add complete button in modal
- [ ] Implement close/back navigation

**Definition of Done:**
- Task details display correctly
- All relevant information shown
- User can complete task from detail view
- Modal/page navigation works
- All tests passing

---

## Epic 6: Ingredient Calculation & Shopping Lists

### User Story 6.1: Define Ingredient Requirements for Sourdough
**As a** system  
**I need to** know the ingredient quantities for sourdough bread  
**So that** I can calculate shopping lists for orders

**Acceptance Criteria:**
- Sourdough product template includes ingredient list with quantities
- Ingredients defined using baker's percentages
- Base recipe scales according to number of loaves
- Ingredient quantities include reasonable overage/waste percentage

**Technical Tasks:**
- [ ] Design database schema for Ingredients table
  - IngredientId, IngredientName, Category (Flour, Water, Salt, Starter, etc.)
  - DefaultUnit (grams, ml, each, etc.)
  - Notes
- [ ] Design database schema for ProductIngredients table (ingredients per product)
  - ProductIngredientId, ProductId, IngredientId
  - BakersPercentage (percentage relative to flour)
  - BaseQuantity (for non-flour ingredients)
  - Unit, WastagePercentage
  - Notes
- [ ] Create Ingredient and ProductIngredient models
- [ ] Create seed data for sourdough ingredients:
  - Bread Flour: 100% (500g base per loaf)
  - Water: 75% (375g per loaf)
  - Salt: 2% (10g per loaf)
  - Active Starter: 20% (100g per loaf)
- [ ] Add 5% default wastage to all ingredients
- [ ] Create GET /api/products/{productId}/ingredients endpoint
- [ ] Write unit tests for ingredient data retrieval
- [ ] Document baker's percentage calculation logic

**Definition of Done:**
- Sourdough ingredients defined in database
- Ingredients retrievable via API
- Baker's percentages correctly stored
- Documentation complete

---

### User Story 6.2: Calculate Ingredients for Single Order
**As a** baker  
**I want to** see the ingredient quantities needed for a specific order  
**So that** I know exactly what to measure out for this bake

**Acceptance Criteria:**
- Order detail page shows ingredient list
- Quantities scaled based on number of loaves in order
- Shows both weight (grams) and volume estimates where applicable
- Includes wastage in calculations
- Can toggle between "exact" and "with wastage" views

**Technical Tasks:**
- [ ] Create IngredientCalculator service class
- [ ] Implement CalculateIngredientsForOrder method
  - Input: OrderId, Quantity
  - Retrieve product ingredients
  - Calculate scaled quantities based on loaves
  - Apply baker's percentages
  - Add wastage percentage
  - Output: List of ingredients with quantities
- [ ] Create GET /api/orders/{orderId}/ingredients endpoint
- [ ] Add query parameter for includeWastage (default: true)
- [ ] Write unit tests for ingredient calculations
  - Test scaling (1 loaf, 5 loaves, 10 loaves)
  - Test with/without wastage
  - Test baker's percentage calculations
- [ ] Create ingredient list UI component for order detail page
- [ ] Display ingredient name, quantity, and unit
- [ ] Add toggle for wastage inclusion
- [ ] Format numbers for readability (e.g., "525 g" not "525.0000")
- [ ] Add "Print" button for ingredient list

**Definition of Done:**
- Ingredient quantities calculated correctly
- UI displays ingredient list on order detail page
- Calculations scale properly with quantity
- All tests passing
- Print functionality works

---

### User Story 6.3: Generate Shopping List for Time Period
**As a** baker  
**I want to** see all ingredients needed for the next week  
**So that** I can buy everything I need in one shopping trip

**Acceptance Criteria:**
- Shopping list feature accessible from main navigation
- Default view shows next 7 days
- Can select custom date range
- Aggregates ingredients across all orders in date range
- Groups ingredients by category (Flours, Liquids, Other)
- Shows total quantity needed per ingredient
- Lists which orders use each ingredient
- Can export/print shopping list

**Technical Tasks:**
- [ ] Create GET /api/ingredients/shopping-list endpoint
- [ ] Add query parameters:
  - startDate (default: today)
  - endDate (default: today + 7 days)
  - includeWastage (default: true)
- [ ] Implement shopping list generation logic:
  - Get all orders with delivery dates in range
  - Calculate ingredients for each order
  - Aggregate quantities by ingredient
  - Group by category
  - Sort by category, then ingredient name
- [ ] Create ShoppingListItem response model:
  - IngredientName, Category, TotalQuantity, Unit
  - AssociatedOrders (list of order IDs/customers)
- [ ] Write unit tests for shopping list generation
  - Test aggregation (multiple orders with same ingredient)
  - Test date range filtering
  - Test with different fermentation speeds
- [ ] Create shopping list page UI
- [ ] Add date range picker (default: next 7 days)
- [ ] Display categorized ingredient list
- [ ] Show total per ingredient with unit
- [ ] Add expandable section to show which orders need each ingredient
- [ ] Implement export to PDF functionality
- [ ] Add print-friendly styling
- [ ] Add "Copy to Clipboard" button for plain text list

**Definition of Done:**
- Shopping list generates correctly for date ranges
- Ingredients properly aggregated
- UI is clear and easy to read
- Export and print work
- All tests passing

---

### User Story 6.4: View Shopping List Summary
**As a** baker  
**I want to** see a quick summary of my shopping list  
**So that** I know at a glance what I need to buy

**Acceptance Criteria:**
- Dashboard shows shopping list widget for upcoming week
- Summary displays top 3-4 most-needed ingredients
- Shows total number of orders in next 7 days
- Click to view full shopping list
- Updates automatically when orders are added/changed

**Technical Tasks:**
- [ ] Create GET /api/ingredients/shopping-list/summary endpoint
- [ ] Return top ingredients by quantity (limit 4)
- [ ] Include total order count for date range
- [ ] Add caching for performance (cache for 5 minutes)
- [ ] Write unit tests for summary generation
- [ ] Create shopping list summary widget for dashboard
- [ ] Display top ingredients with quantities
- [ ] Show order count
- [ ] Add "View Full List" link
- [ ] Implement auto-refresh on order changes

**Definition of Done:**
- Summary shows correct information
- Widget integrates well with dashboard
- Performance is acceptable
- All tests passing

---

### User Story 6.5: Adjust Ingredient Quantities
**As a** baker  
**I want to** adjust the wastage percentage  
**So that** ingredient calculations match my actual needs

**Acceptance Criteria:**
- User profile has configurable wastage percentage
- Default wastage is 5%
- Can set different wastage per ingredient category
- Shopping lists reflect custom wastage settings
- Can temporarily override wastage for specific shopping list

**Technical Tasks:**
- [ ] Add WastageSettings to Users table (JSON or separate table)
- [ ] Create user settings page for wastage configuration
- [ ] Create PUT /api/users/settings/wastage endpoint
- [ ] Update ingredient calculations to use user wastage settings
- [ ] Add optional wastageOverride parameter to shopping list endpoint
- [ ] Write unit tests for custom wastage calculations
- [ ] Create wastage settings UI
- [ ] Add wastage override input to shopping list page
- [ ] Display current wastage percentage being used
- [ ] Add helpful tooltips explaining wastage

**Definition of Done:**
- User can configure wastage settings
- Calculations use custom wastage
- Override works for one-off adjustments
- All tests passing

---

## Epic 7: Cross-Cutting Technical Setup

### Technical Story 7.1: Azure Infrastructure Setup
**Technical Tasks:**
- [ ] Create Azure Resource Group
- [ ] Set up Azure Functions App (Consumption or Premium plan)
- [ ] Configure Azure SQL Database (or Cosmos DB)
- [ ] Set up Application Insights for monitoring
- [ ] Configure connection strings in Azure Key Vault
- [ ] Set up Azure AD B2C tenant (if using for auth)
- [ ] Configure CORS for Function App
- [ ] Set up deployment slots (dev, staging, production)
- [ ] Create Azure Storage Account for function artifacts
- [ ] Document infrastructure architecture

---

### Technical Story 7.2: Backend Project Setup
**Technical Tasks:**
- [ ] Create .NET 8 Azure Functions project (Isolated process)
- [ ] Set up solution structure (separate projects for Functions, Models, Data, Business Logic)
- [ ] Configure dependency injection
- [ ] Add required NuGet packages:
  - Microsoft.Azure.Functions.Worker
  - Microsoft.EntityFrameworkCore.SqlServer
  - Microsoft.AspNetCore.Authentication.JwtBearer
  - BCrypt.Net-Next (for password hashing)
  - FluentValidation
- [ ] Set up Entity Framework Core DbContext
- [ ] Configure logging with Application Insights
- [ ] Create appsettings.json for local development
- [ ] Set up local.settings.json for Azure Functions local dev
- [ ] Configure automated database migrations
- [ ] Create base repository pattern classes
- [ ] Set up API response wrapper for consistent responses

---

### Technical Story 7.3: Frontend Project Setup
**Technical Tasks:**
- [ ] Choose frontend framework (Angular, React, or Vue - recommend React or Angular given your experience)
- [ ] Create frontend project with TypeScript
- [ ] Set up routing
- [ ] Configure API client/HTTP service
- [ ] Add UI component library (Material-UI, Ant Design, or Bootstrap)
- [ ] Set up authentication context/service
- [ ] Configure protected routes
- [ ] Add form validation library (React Hook Form, Formik, or Angular Forms)
- [ ] Set up state management (Redux, Zustand, or Context API)
- [ ] Configure build pipeline
- [ ] Set up environment variables for API endpoints
- [ ] Create reusable UI components (buttons, inputs, cards, modals)

---

### Technical Story 7.4: Testing Infrastructure
**Technical Tasks:**
- [ ] Set up MSTest or xUnit test project
- [ ] Configure test database (in-memory or separate test DB)
- [ ] Create test data builders/factories
- [ ] Set up mocking framework (Moq)
- [ ] Write example unit tests for each layer
- [ ] Configure code coverage reporting
- [ ] Set up integration test project
- [ ] Create API test client
- [ ] Document testing standards and patterns
- [ ] Configure test execution in CI/CD pipeline

---

### Technical Story 7.5: CI/CD Pipeline
**Technical Tasks:**
- [ ] Set up GitHub/Azure DevOps repository
- [ ] Create build pipeline for backend
  - Restore NuGet packages
  - Build solution
  - Run unit tests
  - Run code analysis
- [ ] Create build pipeline for frontend
  - Install dependencies
  - Build production bundle
  - Run linting
- [ ] Create release pipeline for backend
  - Deploy to Azure Functions
  - Run database migrations
  - Smoke tests
- [ ] Create release pipeline for frontend
  - Deploy to Azure Static Web Apps or Azure App Service
- [ ] Configure deployment approvals for production
- [ ] Set up automated rollback on failure
- [ ] Configure secrets management

---

## Epic 8: Customer Storefront & Public Order Submission (Phase 2)

### User Story 8.1: Storefront Setup & Customization
**As a** baker
**I want to** create and customize a public storefront for my business
**So that** customers can discover my products and place orders online

**Acceptance Criteria:**
- Each baker has a unique public URL (e.g., bakersmate.com/store/username)
- Baker can enable/disable their storefront
- Baker can customize:
  - Business name and description
  - Logo and banner images
  - Color scheme/theme
  - Contact information
  - Business hours and location
- Storefront is mobile-responsive
- Baker can preview storefront before publishing
- System generates shareable link for distribution

**Requirements:** REQ-STORE-001, REQ-STORE-002, REQ-STORE-003, REQ-STORE-004, REQ-STORE-005, REQ-STORE-006

**Technical Tasks:**
- [ ] Add StorefrontSettings entity:
  - Id, UserId (FK to Users)
  - IsEnabled (bool)
  - StorefrontUrl (string, unique)
  - BusinessName, BusinessDescription
  - LogoImageUrl, BannerImageUrl
  - PrimaryColor, SecondaryColor
  - ContactEmail, ContactPhone (optional)
  - BusinessHours, Location, ServiceArea
  - CreatedDate, UpdatedDate
- [ ] Create database migration for StorefrontSettings
- [ ] Create StorefrontSettingsRequest/Response DTOs
- [ ] Create IStorefrontService interface
- [ ] Implement StorefrontService with:
  - GetStorefrontSettingsAsync(userId)
  - SaveStorefrontSettingsAsync(userId, request)
  - ValidateStorefrontUrl(url) - ensure uniqueness
- [ ] Create StorefrontSettingsFunctions:
  - GET /api/storefront/settings - Get baker's settings
  - PUT /api/storefront/settings - Update settings
  - GET /api/storefront/check-url/{url} - Check URL availability
- [ ] Frontend: Create storefront-settings.service.ts
- [ ] Frontend: Create storefront-settings component (form)
  - Business info section
  - Branding section (image uploads)
  - Theme customization (color pickers)
  - Preview button
- [ ] Frontend: Create storefront-preview component
  - Shows what customers will see
  - Live update as settings change
- [ ] Implement image upload to Azure Blob Storage
- [ ] Add route: /settings/storefront
- [ ] Add navigation link in settings menu

**Definition of Done:**
- Baker can access storefront settings page
- All customization options work correctly
- Image uploads function properly
- URL uniqueness validated
- Preview shows accurate representation
- Settings save and persist correctly
- Mobile-responsive design verified

**Estimated Effort:** 6-8 hours

---

### User Story 8.2: Public Product Catalog
**As a** baker
**I want to** select which products to display on my storefront
**So that** customers can browse and order my available products

**Acceptance Criteria:**
- Baker can select product templates to display publicly
- Each public product has name, photo(s), description, price
- Baker can mark products as "Available," "Out of Stock," or "By Request Only"
- Baker can set display order for products
- Customers can view product details without logging in
- Baker can show/hide products without deleting them

**Requirements:** REQ-STORE-007, REQ-STORE-008, REQ-STORE-009, REQ-STORE-010, REQ-STORE-011, REQ-STORE-012

**Technical Tasks:**
- [ ] Add fields to ProductTemplate entity:
  - IsPublic (bool, default false)
  - PublicStatus (enum: Available, OutOfStock, ByRequest)
  - PublicDisplayOrder (int)
  - PublicPrice (decimal, nullable)
  - PublicPhotoUrls (string, JSON array)
  - PublicDescription (string, can differ from internal notes)
- [ ] Create database migration for public product fields
- [ ] Update ProductTemplateResponse DTO to include public fields
- [ ] Update ProductTemplateService to handle public settings
- [ ] Create public API endpoint (no auth required):
  - GET /api/public/storefront/{username} - Get storefront and products
- [ ] Implement GetPublicStorefrontAsync(username):
  - Return storefront settings
  - Return list of public products
  - Filter by IsPublic = true
  - Order by PublicDisplayOrder
- [ ] Frontend: Update product-wizard to include public settings step
- [ ] Frontend: Create storefront-products-manager component
  - List of products with public status toggles
  - Drag-and-drop reordering
  - Quick status changes
- [ ] Frontend: Create public storefront page (no auth):
  - Route: /store/{username}
  - Display storefront branding
  - Show product grid/list
  - Product detail modal/page
- [ ] Add "View My Storefront" button in baker's dashboard

**Definition of Done:**
- Baker can mark products as public/private
- Baker can set product availability status
- Baker can reorder products for display
- Public storefront page displays correctly
- Product photos display properly
- No authentication required to view storefront
- Storefront matches baker's branding
- Mobile experience tested and working

**Estimated Effort:** 8-10 hours

---

### User Story 8.3: Availability Display & Capacity Integration
**As a** customer
**I want to** see available delivery dates when ordering
**So that** I know when I can realistically receive my order

**Acceptance Criteria:**
- Storefront displays available delivery dates based on baker capacity
- System calculates lead time per product
- System blocks dates that exceed baker's capacity
- Baker can block specific dates (holidays, vacations)
- Customers see warning when selecting dates near capacity
- System prevents impossible delivery dates

**Requirements:** REQ-STORE-013, REQ-STORE-014, REQ-STORE-015, REQ-STORE-016, REQ-STORE-017

**Technical Tasks:**
- [ ] Create BlockedDate entity:
  - Id, UserId, BlockedDate, Reason, CreatedDate
- [ ] Create database migration for BlockedDates
- [ ] Create IAvailabilityService interface
- [ ] Implement AvailabilityService:
  - GetAvailableDatesAsync(userId, productId, quantity)
  - Calculate based on UserCapacity + existing orders + blocked dates
  - Return list of available dates with capacity % used
- [ ] Create BlockedDateFunctions:
  - GET /api/availability/blocked - Get baker's blocked dates
  - POST /api/availability/blocked - Add blocked date
  - DELETE /api/availability/blocked/{id} - Remove blocked date
- [ ] Create public endpoint:
  - GET /api/public/availability/{username}?productId={id}&quantity={qty}
  - Returns available dates array with capacity info
- [ ] Frontend: Create blocked-dates-manager component
  - Calendar view
  - Add/remove blocked dates
  - Reason input
- [ ] Frontend: Update public storefront to use availability API
  - Date picker shows only available dates
  - Display capacity warnings
  - Show next available date if selection is full
- [ ] Integrate with UserCapacity settings
- [ ] Integrate with existing Orders to calculate current load

**Definition of Done:**
- System accurately calculates available dates
- Baker can block dates via calendar interface
- Customers see only realistic delivery dates
- Capacity warnings display correctly
- Blocked dates prevent customer selection
- Performance acceptable (< 1 second for availability check)

**Estimated Effort:** 10-12 hours

---

### User Story 8.4: Customer Order Submission
**As a** customer
**I want to** place an order through the baker's storefront
**So that** I can request products without needing to contact the baker directly

**Acceptance Criteria:**
- Customers can select products and quantities without account
- Customers provide name, email, phone, delivery date
- Customers can add special instructions
- Optional custom order form for special requests
- System validates order against capacity
- Order submitted as "Pending Review" status
- Customer receives order submission confirmation email

**Requirements:** REQ-STORE-018, REQ-STORE-019, REQ-STORE-020, REQ-STORE-021, REQ-STORE-022, REQ-STORE-023, REQ-STORE-024, REQ-STORE-025, REQ-STORE-043

**Technical Tasks:**
- [ ] Add OrderSource enum to Order entity:
  - Manual (baker created)
  - CustomerStorefront
- [ ] Add OrderStatus enum values:
  - PendingReview
  - Confirmed
  - Rejected
- [ ] Update Order entity:
  - Source (OrderSource enum)
  - RejectionReason (string, nullable)
- [ ] Create database migration for order source/status changes
- [ ] Create PublicOrderRequest DTO:
  - ProductTemplateId, Quantity
  - CustomerName, CustomerEmail, CustomerPhone
  - RequestedDeliveryDate
  - SpecialInstructions
  - CustomOrderFormResponses (JSON, optional)
- [ ] Create public endpoint:
  - POST /api/public/storefront/{username}/orders
  - Creates order with Status = PendingReview
  - Validates against availability
  - Sends confirmation email to customer
  - Sends notification email to baker
- [ ] Create email template: customer-order-submitted
  - Order number
  - Products and quantities
  - Requested date
  - Status: Pending Review
  - Expected response time
- [ ] Create email template: baker-new-order-notification
  - Order details
  - Customer info
  - Link to review order in baker's dashboard
- [ ] Frontend: Create public order form component
  - Product selection
  - Customer info form
  - Date picker (only available dates)
  - Special instructions textarea
  - Optional custom form fields
  - Order summary
  - Submit button
- [ ] Frontend: Create order confirmation page
  - Thank you message
  - Order number
  - What to expect next
- [ ] Implement rate limiting to prevent spam submissions

**Definition of Done:**
- Customers can successfully submit orders
- Order appears in baker's dashboard as Pending
- Validation prevents invalid submissions
- Customer receives confirmation email
- Baker receives notification email
- Custom order form works when configured
- Rate limiting prevents abuse
- All fields validated properly

**Estimated Effort:** 10-12 hours

---

### User Story 8.5: Order Review & Approval Workflow
**As a** baker
**I want to** review and approve/reject customer orders
**So that** I can control my schedule and only accept orders I can fulfill

**Acceptance Criteria:**
- Baker sees pending orders in dedicated queue
- Baker can review order details and capacity impact
- Baker can accept order (moves to Confirmed, emails customer)
- Baker can reject order with reason (emails customer with alternatives)
- Rejection email includes link to reorder
- Accepted orders block capacity
- Order history tracks approval/rejection

**Requirements:** REQ-STORE-026, REQ-STORE-027, REQ-STORE-028, REQ-STORE-029, REQ-STORE-030, REQ-STORE-031, REQ-STORE-032, REQ-STORE-033, REQ-STORE-044, REQ-STORE-045

**Technical Tasks:**
- [ ] Create OrderReviewRequest DTO:
  - Action (Accept/Reject enum)
  - RejectionReason (string, required if rejecting)
  - SuggestedAlternativeDates (array, optional)
- [ ] Create OrderReviewFunctions:
  - GET /api/orders/pending - Get all pending orders
  - POST /api/orders/{id}/review - Accept or reject order
- [ ] Implement OrderService.ReviewOrderAsync:
  - Validate order is in PendingReview status
  - If Accept: Update status to Confirmed, send acceptance email, block capacity
  - If Reject: Update status to Rejected, save reason, send rejection email
  - Track review timestamp and action
- [ ] Create email template: customer-order-accepted
  - Confirmation of acceptance
  - Confirmed delivery date/time
  - Baker contact info
  - Pickup/delivery instructions
- [ ] Create email template: customer-order-rejected
  - Polite rejection notice
  - Reason for rejection
  - Suggested alternative dates
  - Link to reorder: /store/{username}?reorder={orderId}
  - Baker contact info
- [ ] Frontend: Create pending-orders component
  - List view of pending orders
  - Filter/search capability
  - Order detail view with capacity impact
  - Accept/Reject buttons
- [ ] Frontend: Create order-review-modal
  - Order summary
  - Capacity visualization
  - Accept button (with confirmation)
  - Reject form (reason + suggested dates)
- [ ] Update dashboard to show pending order count badge
- [ ] Add OrderHistory entity to track all status changes:
  - OrderId, PreviousStatus, NewStatus, Reason, Timestamp, ChangedBy

**Definition of Done:**
- Baker can view all pending orders
- Baker can accept orders successfully
- Acceptance email sent to customer
- Baker can reject orders with reason
- Rejection email sent with reorder link
- Capacity updates when order accepted
- Order history tracked
- UI clearly shows pending vs confirmed orders
- All status transitions logged

**Estimated Effort:** 8-10 hours

---

### User Story 8.6: Payment Processing Integration
**As a** baker
**I want to** accept online payments for orders
**So that** I can secure deposits and streamline payment collection

**Acceptance Criteria:**
- Baker can configure Stripe payment settings
- Customers can pay deposit or full amount at order submission
- Payment authorized but not captured until order accepted
- If order rejected, payment authorization released
- Payment status tracked in order record
- Baker receives payment confirmation
- Customer receives payment receipt via email
- System complies with PCI-DSS requirements

**Requirements:** REQ-STORE-034, REQ-STORE-035, REQ-STORE-036, REQ-STORE-037, REQ-STORE-038, REQ-STORE-039, REQ-STORE-040, REQ-STORE-041, REQ-STORE-042, REQ-STORE-046, REQ-STORE-047, REQ-STORE-048, REQ-STORE-049

**Technical Tasks:**
- [ ] Create PaymentSettings entity:
  - UserId, IsPaymentEnabled, StripeAccountId, StripePublishableKey
  - AcceptedPaymentMethods (JSON array)
  - TaxRate, RequireDepositOnly, DepositPercentage
- [ ] Create Payment entity:
  - Id, OrderId, Amount, Currency, Status
  - PaymentIntentId (Stripe), PaymentMethod
  - CapturedAt, RefundedAt, FailureReason
  - CreatedDate, UpdatedDate
- [ ] Create database migrations for payment tables
- [ ] Add Stripe.NET NuGet package
- [ ] Create IPaymentService interface
- [ ] Implement StripePaymentService:
  - CreatePaymentIntentAsync(orderId, amount)
  - CapturePaymentAsync(paymentId)
  - RefundPaymentAsync(paymentId, reason)
  - GetPaymentStatusAsync(paymentId)
- [ ] Create PaymentSettingsFunctions:
  - GET /api/payment/settings
  - PUT /api/payment/settings
  - POST /api/payment/stripe/connect - Stripe Connect onboarding
- [ ] Create public payment endpoint:
  - POST /api/public/payment/create-intent
  - Returns client secret for Stripe Elements
- [ ] Create PaymentWebhook function:
  - POST /api/webhooks/stripe
  - Handle payment_intent.succeeded
  - Handle payment_intent.payment_failed
  - Handle charge.refunded
- [ ] Update OrderService.ReviewOrderAsync:
  - On Accept: Capture payment
  - On Reject: Refund/release payment authorization
- [ ] Create email template: payment-confirmation
  - Transaction ID, amount, payment method
  - Order details
  - Receipt/invoice PDF attachment
- [ ] Frontend: Create payment-settings component
  - Stripe Connect button
  - Payment configuration form
  - Test mode toggle
- [ ] Frontend: Integrate Stripe Elements in public order form
  - Card input component
  - Apple Pay / Google Pay buttons
  - Payment amount display
  - Secure checkout flow
- [ ] Frontend: Create payment-reports component
  - Transaction history
  - Revenue summary
  - Export to CSV
- [ ] Implement PCI-DSS compliant practices:
  - Never store card details
  - Use Stripe Elements (hosted fields)
  - HTTPS only
  - Log all payment events
- [ ] Add comprehensive error handling for payment failures
- [ ] Create unit tests for payment flows

**Definition of Done:**
- Baker can connect Stripe account
- Customers can pay with card/wallet
- Payments authorized at order submission
- Payments captured when order accepted
- Payments refunded when order rejected
- Payment status tracked accurately
- Email confirmations sent
- Webhook events processed correctly
- PCI-DSS compliance verified
- Payment reports accessible to baker
- All payment errors handled gracefully
- No sensitive payment data stored locally

**Estimated Effort:** 16-20 hours

**Note:** This story is the most complex due to payment security requirements. Consider using Stripe Checkout or Payment Links as a simpler alternative to custom Stripe Elements integration, which would reduce effort to 10-12 hours.

---

### User Story 8.7: Email Template Customization
**As a** baker
**I want to** customize email templates sent to customers
**So that** my communications reflect my brand and voice

**Acceptance Criteria:**
- Baker can customize email templates for:
  - Order submission confirmation
  - Order acceptance
  - Order rejection
  - Payment confirmation
- Templates include baker's logo and colors
- Baker can use merge fields (customer name, order details, etc.)
- Preview functionality shows how email will look
- System provides default templates
- Email delivery tracked

**Requirements:** REQ-STORE-047, REQ-STORE-048, REQ-STORE-049

**Technical Tasks:**
- [ ] Create EmailTemplate entity:
  - UserId, TemplateType (enum), Subject, HtmlBody, TextBody
  - IsCustomized (bool), CreatedDate, UpdatedDate
- [ ] Create database migration for EmailTemplate
- [ ] Create email template types enum:
  - OrderSubmitted, OrderAccepted, OrderRejected, PaymentConfirmation
- [ ] Create IEmailService interface
- [ ] Implement EmailService using Azure Communication Services or SendGrid:
  - SendEmailAsync(to, templateType, mergeData)
  - RenderTemplateAsync(templateType, mergeData)
  - TrackDeliveryAsync(emailId)
- [ ] Create default email templates with merge field support:
  - {{customerName}}, {{orderNumber}}, {{deliveryDate}}, etc.
  - Include branding placeholders: {{logoUrl}}, {{primaryColor}}
- [ ] Create EmailTemplateFunctions:
  - GET /api/email-templates - Get all templates
  - GET /api/email-templates/{type} - Get specific template
  - PUT /api/email-templates/{type} - Update template
  - POST /api/email-templates/{type}/preview - Preview with sample data
  - POST /api/email-templates/{type}/reset - Reset to default
- [ ] Frontend: Create email-templates component
  - List of template types
  - Rich text editor for HTML body
  - Plain text editor for fallback
  - Merge field helper (dropdown/buttons to insert)
  - Preview pane
  - Send test email button
- [ ] Implement email tracking:
  - Log all sent emails to EmailLog table
  - Track: SentAt, DeliveredAt, OpenedAt, FailureReason
- [ ] Add email delivery status webhook handler
- [ ] Create email-logs component for viewing sent emails

**Definition of Done:**
- Baker can edit all email templates
- Templates render correctly with merge fields
- Preview shows accurate representation
- Logo and colors applied to emails
- Test emails can be sent
- Default templates can be restored
- Email delivery tracked
- Logs accessible to baker
- Mobile-friendly email rendering

**Estimated Effort:** 6-8 hours

---

## Development Order Recommendation

**Note:** This plan assumes Epics 1 (Authentication) and 2 (Order Management) are already complete.

### Sprint 1 (Week 1-2): Generic Product Template Foundation
1. Epic 3 - Product Template Data Model (3.1)
2. Epic 3 - Sourdough System Template (3.2)
3. Epic 3 - Template-Aware Schedule Calculation (3.9)
4. Epic 4 - Basic Schedule Calculation (4.1, 4.2)

**Deliverable:** Database supports any product type, sourdough works as before, schedule calculation is generic

---

### Sprint 2 (Week 3-4): Custom Templates & Ingredients
1. Epic 3 - Create Custom Templates (3.3, 3.4)
2. Epic 3 - Comprehensive Ingredient Database (3.5)
3. Epic 3 - Duplicate & Edit Templates (3.6, 3.7)
4. Epic 6 - Ingredient System (6.1 - Define ingredients)
5. Epic 6 - Single Order Ingredients (6.2)

**Deliverable:** Users can create/edit custom recipes with comprehensive ingredient list, see ingredients per order

---

### Sprint 3 (Week 5-6): Task Generation, Dashboard & Shopping Lists
1. Epic 4 - Task Generation (4.3)
2. Epic 5 - Daily Dashboard (5.1, 5.2, 5.3)
3. Epic 6 - Shopping List Generation (6.3, 6.4)
4. Epic 3 - Template Management (3.8)

**Deliverable:** Dashboard works, shopping lists aggregate across any products

---

### Sprint 4 (Week 7-8): Capacity, Polish & Testing
1. Epic 3 - User Capacity Configuration (3.10)
2. Epic 6 - Wastage Customization (6.5)
3. Epic 7 - Testing Infrastructure (7.4)
4. Epic 7 - CI/CD Pipeline (7.5)
5. Comprehensive testing across product types
6. UI/UX polish
7. Documentation

**Deliverable:** Complete MVP with capacity planning, fully tested and documented

---

## Testing Checklist

### Functional Testing
- [ ] User can register with valid email/password
- [ ] User cannot register with duplicate email
- [ ] User can login with correct credentials
- [ ] User cannot login with incorrect credentials
- [ ] User can reset password via email
- [ ] User can create order with all required fields
- [ ] System calculates correct start date for orders
- [ ] System warns when delivery date is too soon
- [ ] User can view list of all orders
- [ ] User can search orders by customer name
- [ ] User can view order details
- [ ] User can edit existing orders
- [ ] User can mark orders as complete
- [ ] System generates tasks for each order
- [ ] User can view today's tasks on dashboard
- [ ] User can mark tasks as complete
- [ ] Tasks show correct order information
- [ ] **User can create custom product template from scratch**
- [ ] **User can duplicate existing template**
- [ ] **User can edit custom template**
- [ ] **Cannot edit system templates (like sourdough)**
- [ ] **Template list shows all user and system templates**
- [ ] **Can search and filter templates**
- [ ] **Orders can use any product template**
- [ ] **Schedule calculation works for bread, cookies, cakes**
- [ ] **User can configure working hours and capacity**
- [ ] Ingredient list shows on order detail page
- [ ] Ingredient quantities scale correctly with order quantity
- [ ] **Ingredients calculate correctly for different product types**
- [ ] Shopping list generates for date range
- [ ] Shopping list aggregates ingredients across multiple orders
- [ ] **Shopping list aggregates different product types**
- [ ] Shopping list exports to PDF
- [ ] Dashboard shows shopping list summary widget
- [ ] Wastage settings affect ingredient calculations

### Non-Functional Testing
- [ ] All API endpoints return within 2 seconds
- [ ] UI is responsive on mobile devices (768px width)
- [ ] All forms have proper validation
- [ ] Error messages are user-friendly
- [ ] Application handles network errors gracefully
- [ ] Database queries are optimized (no N+1 problems)
- [ ] Passwords are securely hashed
- [ ] JWT tokens expire appropriately
- [ ] Code coverage above 70%

---

## Success Metrics for Milestone 1

### Technical Metrics
- All unit tests passing (target: 70%+ code coverage)
- All API endpoints functional and documented
- Database schema supports all required features
- Application deployable to Azure
- No critical bugs or security vulnerabilities
- **Ingredient calculations accurate to within 1 gram**

### User Experience Metrics
- User can complete order creation in under 2 minutes
- Dashboard loads in under 1 second
- Schedule calculation is accurate for test cases
- UI is intuitive (can use without documentation)
- **Shopping list generates in under 2 seconds**
- **Ingredient calculations are immediately visible on order details**

### Business Metrics
- 5 beta users successfully using the application
- Each beta user creates at least 3 orders
- Positive feedback on schedule accuracy
- No data loss or corruption incidents
- 99% uptime during testing period
- **Beta users report shopping lists save them time**
- **Ingredient calculations match users' manual calculations**

---

## Known Risks & Mitigation

### Risk 1: Schedule Calculation Complexity
**Risk:** Algorithm may not account for real-world baking variations  
**Mitigation:** Start simple, get baker feedback, iterate on algorithm

### Risk 2: User Authentication Security
**Risk:** Custom auth implementation may have vulnerabilities  
**Mitigation:** Use established libraries (ASP.NET Identity), security code review

### Risk 3: Database Schema Changes
**Risk:** Schema may need changes, affecting existing data  
**Mitigation:** Use EF migrations, maintain backward compatibility, plan data migration strategy

### Risk 4: Scope Creep
**Risk:** Temptation to add features beyond MVP  
**Mitigation:** Strict adherence to milestone scope, maintain feature backlog for future milestones

---

## Documentation Deliverables

- [ ] API documentation (Swagger/OpenAPI)
- [ ] Database schema diagram
- [ ] Architecture overview document
- [ ] Deployment guide
- [ ] User guide / getting started
- [ ] Development setup instructions
- [ ] Testing strategy document

---

## Questions to Answer During Development

1. **What time of day should be default for task start times?**
   - Recommendation: Make configurable in user profile (e.g., "I usually start baking at 8 AM")

2. **How to handle orders that span multiple days?**
   - For MVP: Show all related tasks across days
   - Future: Multi-day calendar view

3. **What happens if user doesn't complete a task on time?**
   - For MVP: Just mark it red/overdue
   - Future: Suggest reschedule, adjust dependent tasks

4. **Should completed orders be archived or just filtered?**
   - Recommendation: Soft delete (mark inactive), add "Show Completed" toggle

5. **How many decimal places for fermentation times?**
   - Recommendation: Quarter hour increments (0.25, 0.5, 0.75) for simplicity

6. **What units should be supported for ingredients?**
   - Recommendation: Start with grams (g), milliliters (ml), and "each" for countable items
   - Future: Add support for cups, ounces, pounds for US users

7. **Should ingredient quantities be rounded or shown precisely?**
   - Recommendation: Round to nearest 5g for quantities over 100g, nearest 1g for smaller amounts
   - Display "525 g" not "524.7 g" for usability

8. **How to handle ingredient substitutions (e.g., different flour types)?**
   - For MVP: Not supported, just show base ingredients
   - Future: Allow users to define substitution rules

9. **Should shopping list consider existing inventory?**
   - For MVP: No inventory tracking, just show what's needed
   - Future: Subtract on-hand inventory from shopping list (Epic from requirements doc)

10. **What default wastage percentage to use?**
    - Recommendation: 5% as reasonable default for home bakers
    - Professional bakeries might use 2-3%

11. **Should users be able to create templates with dependencies between steps?**
    - For MVP: Steps run sequentially in order
    - Future: Add DependsOnStepId to allow branching workflows

12. **How detailed should equipment constraints be?**
    - For MVP: Just oven count and capacity
    - Future: Track mixing bowls, proofing boxes, stand mixers, etc.

13. **Should system templates be editable by users?**
    - Recommendation: No - users should duplicate and modify
    - Prevents accidental changes to "known good" templates

14. **What happens when a user edits a template that has active orders?**
    - Recommendation: Orders snapshot the template at creation time
    - Editing template doesn't affect existing orders
    - Show warning: "5 active orders use this template. Changes won't affect existing orders."

15. **Should there be a maximum number of steps or ingredients per template?**
    - Recommendation: Reasonable limits (e.g., 50 steps, 100 ingredients) to prevent abuse
    - Most recipes won't come close to these limits

16. **How to handle fractional quantities for ingredients (e.g., "1.5 eggs")?**
    - Recommendation: Allow decimals in database, round up in UI
    - Show "2 eggs" instead of "1.5 eggs" for practicality

17. **Should the comprehensive ingredient database use an API or be fetched from server?**
    - For MVP: Frontend has hardcoded list (updated from CSV during frontend build)
    - Future: Create GET /api/ingredients endpoint to fetch from database
    - Rationale: Hardcoded list is faster, no database query needed for every wizard load
    - When user ingredients are added (Phase 2), switch to API approach

18. **How should ingredients be organized in the dropdown?**
    - Recommendation: Alphabetical within each category group
    - Categories shown in logical order (Flour, Liquid, Fat, Sugar, etc.)
    - Consider mat-optgroup in Angular Material for category grouping
    - Search/filter capability highly recommended for 100+ ingredients

19. **What happens to existing products that use "Other" ingredient when comprehensive list is added?**
    - Existing products with "Other" + customIngredientName remain unchanged
    - Those custom ingredients are NOT automatically matched to new system ingredients
    - Gives user opportunity to edit template and switch to system ingredient if desired
    - Future: Could offer migration tool to suggest matches
