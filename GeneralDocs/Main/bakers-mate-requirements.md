# Baking Order Management & Scheduling System
## Requirements Document - Version 2.0

**Version:** 2.0  
**Last Updated:** December 28, 2024  
**Document Owner:** RKG

---

## Document Change History

| Version | Date | Author | Changes |
|---------|------|--------|---------|
| 1.0 | Dec 16, 2024 | RKG | Initial requirements document |
| 1.1 | Dec 28, 2024 | RKG | Moved ingredient calculation to Phase 1 MVP |
| 2.0 | Dec 28, 2024 | RKG | **MAJOR UPDATE**: Changed from single-product to generic multi-product architecture. Custom product templates now core Phase 1 feature. |

---

## Major Changes in Version 2.0

### Architectural Philosophy Change

**Previous Approach (v1.0-1.1):**
- Phase 1: Single product type (sourdough only)
- Phase 2: Add 3-5 common product types
- Future: Eventually allow custom products

**New Approach (v2.0):**
- **Phase 1: Generic product template system from day 1**
- Sourdough provided as default system template
- Users can create unlimited custom product templates
- System architecture supports ANY baked good

### Rationale for Change

1. **Prevents Technical Debt**: Building generic from start is easier than refactoring later
2. **True User Value**: Small bakers make multiple product types, not just bread
3. **Competitive Advantage**: Most scheduling tools are product-specific
4. **Scalability**: Same architecture supports home bakers and professional bakeries
5. **Flexibility**: Users aren't limited by what we pre-configure

### Impact on Timeline

- Additional 1-2 weeks in Sprint 1 for generic data model
- Saves 4+ weeks in Phase 2 (no need to add product types)
- **Net timeline: Same or better than original plan**

---

## 1. Executive Summary

This document outlines the requirements for a web and mobile application designed to help small businesses and home bakers manage orders, create baking schedules, and track production workflows. 

**Key Differentiator**: Unlike product-specific scheduling tools, this system allows users to define ANY baked good with custom production steps, ingredients, and timing requirements.

### 1.1 Target Audience
- Small bakery businesses (multiple product lines)
- Home bakers selling products in their spare time
- Hobbyist bakers managing diverse order types
- Specialty bakers (gluten-free, vegan, artisan, etc.)

### 1.2 Core Value Proposition
Automate baking schedules for ANY product type, manage order fulfillment across diverse product lines, and streamline ingredient planning—all with one flexible system that adapts to each baker's unique recipes.

---

## 2. Functional Requirements

### 2.1 User Authentication & Account Management
*(No changes from v1.0)*

---

### 2.2 Order Management
*(Updated to reference product templates)*

#### 2.2.1 Order Creation
- **REQ-ORDER-001:** Users must be able to create new orders with the following information:
  - Customer name
  - Contact information (phone/email)
  - **Product template selection** (changed from hardcoded product type)
  - Quantity (number of units based on product yield)
  - Requested delivery/pickup date
  - Special instructions/notes
  - Payment status
- **REQ-ORDER-002:** System must automatically generate a unique order ID for each order
- **REQ-ORDER-003:** System must timestamp all orders with creation date/time
- **REQ-ORDER-004:** Users must be able to save orders as drafts (incomplete orders)
- **REQ-ORDER-023 (NEW):** System must snapshot the product template at order creation time
- **REQ-ORDER-024 (NEW):** Orders must remain unaffected when product templates are edited after order creation

*(Remaining order management requirements unchanged)*

---

### 2.3 Product Template System (COMPLETELY REWRITTEN)

#### 2.3.1 Generic Product Template Architecture (Phase 1 - MVP)

**Core Template Structure**
- **REQ-PROD-001:** System must support user-defined product templates defining:
  - Product name (required, unique per user)
  - Product description (optional)
  - Category (Bread, Cake, Pastry, Cookie, Pie, QuickBread, Other)
  - Yield description (e.g., "1 loaf", "12 cookies", "1 9-inch cake")
  - Default batch capacity (how many units can be produced in parallel)
  - Active/inactive status
  - Creation and modification timestamps

**Production Steps**
- **REQ-PROD-002:** Each product template must support unlimited production steps with:
  - Step name (e.g., "Mix dough", "First rise", "Bake")
  - Step order/sequence number
  - Duration (hours and minutes)
  - Step type: Active work OR Passive waiting
  - Temperature requirements (min/max, optional)
  - Equipment needed (optional)
  - Equipment capacity constraint (optional, e.g., "oven fits 2 loaves")
  - Detailed instructions (optional)
  - Step dependencies (optional, for advanced workflows)

**Ingredient Lists**
- **REQ-PROD-003:** Each product template must define ingredient requirements:
  - Ingredient selection from global ingredient library
  - Quantity per yield unit
  - Unit of measurement
  - Baker's percentage (optional, for bread recipes)
  - Category (for shopping list grouping)
  - Sort order (for display)

**Template Management**
- **REQ-PROD-004:** Users must be able to create new product templates from scratch
- **REQ-PROD-005:** Users must be able to duplicate existing templates as starting points
- **REQ-PROD-006:** Users must be able to edit their custom templates
- **REQ-PROD-007:** Users must be able to deactivate templates (soft delete)
- **REQ-PROD-008:** Users must be able to view list of all their templates
- **REQ-PROD-009:** Users must be able to search and filter templates by name and category
- **REQ-PROD-010:** System must prevent deletion of templates with active orders
- **REQ-PROD-011:** Editing a template must not affect existing orders (orders use snapshot)
- **REQ-PROD-011a:** Product API endpoints must return active order count for each template
  - Active orders include: Pending, InProgress, and Ready statuses
  - Excludes: Completed, Cancelled, and Rejected statuses
  - GET /api/products must include `activeOrderCount` in ProductResponse
  - GET /api/products/{id} must include `activeOrderCount` in ProductDetailResponse

#### 2.3.2 System Templates (Phase 1 - MVP)

- **REQ-PROD-012:** System must provide pre-configured templates as examples
- **REQ-PROD-013:** Initial release must include "Classic Sourdough Loaf" system template
- **REQ-PROD-014:** System templates must be marked as non-editable by users
- **REQ-PROD-015:** Users must be able to duplicate system templates to create customized versions
- **REQ-PROD-016:** System templates should represent best practices for each product category

**Sourdough System Template Specification:**
```
Product Name: Classic Sourdough Loaf
Category: Bread
Yield: 1 loaf (approximately 800g)
Default Batch Capacity: 4 loaves

Production Steps:
1. Feed Starter (30 min, active, 70-75°F)
2. Autolyse (60 min, passive)
3. Mix & Knead (30 min, active)
4. Bulk Fermentation (300 min, passive, 70-75°F) [user-adjustable: 240-360 min]
5. Pre-shape (15 min, active)
6. Bench Rest (30 min, passive)
7. Final Shape (15 min, active)
8. Final Proof (180 min, passive, 70-75°F) [user-adjustable: 120-240 min]
9. Score & Bake (45 min, active, 450°F, equipment: oven, capacity: 2 loaves)
10. Cool (60 min, passive)

Ingredients:
- Bread Flour: 500g (100% baker's percentage)
- Water: 375g (75% baker's percentage)
- Salt: 10g (2% baker's percentage)
- Active Starter: 100g (20% baker's percentage)
```

#### 2.3.3 Template Creation UI/UX (Phase 1 - MVP)

- **REQ-PROD-017:** Template creation must use multi-step wizard interface:
  - Step 1: Basic information
  - Step 2: Production steps
  - Step 3: Ingredients
  - Step 4: Review and save
- **REQ-PROD-018:** Users must be able to add, edit, remove, and reorder steps
- **REQ-PROD-019:** Users must be able to add, edit, and remove ingredients
- **REQ-PROD-020:** System must validate template data before saving
- **REQ-PROD-021:** System must provide helpful examples and tooltips during creation

#### 2.3.4 Global Ingredient Library (Phase 1 - MVP)

- **REQ-PROD-022:** System must maintain a global library of common ingredients
- **REQ-PROD-023:** Initial release must include common baking ingredients:
  - Flours (All-Purpose, Bread, Whole Wheat, Cake, Pastry)
  - Liquids (Water, Milk, Buttermilk, Cream, Eggs)
  - Fats (Butter, Oil, Shortening)
  - Sweeteners (Sugar, Brown Sugar, Honey, Maple Syrup)
  - Leavening (Yeast, Baking Powder, Baking Soda, Sourdough Starter)
  - Salt, Vanilla, Chocolate, Nuts, Fruits, etc.
- **REQ-PROD-024:** Each ingredient must have default unit and category
- **REQ-PROD-025:** Users must be able to search ingredient library when building templates

#### 2.3.5 Template Library & Sharing (Phase 2 - Future)

- **REQ-PROD-026:** System should support community template library
- **REQ-PROD-027:** Users should be able to publish templates to community (with moderation)
- **REQ-PROD-028:** Users should be able to browse, search, and import community templates
- **REQ-PROD-029:** Popular templates should be featured
- **REQ-PROD-030:** Templates should be categorized and tagged for discoverability

---

### 2.4 Automatic Schedule Generation (UPDATED)

#### 2.4.1 Estimated Completion Date Calculation (UPDATED)

- **REQ-SCHED-001:** System must automatically calculate estimated completion date when an order is created
- **REQ-SCHED-002:** Calculation must consider:
  - **Product template's total production time** (changed from hardcoded sourdough timeline)
  - Current order backlog
  - User's production capacity
  - User's working days/hours
  - Requested delivery date
  - **Equipment constraints from product template steps** (NEW)
- **REQ-SCHED-003:** System must alert user if requested delivery date is not feasible
- **REQ-SCHED-004:** System must suggest alternative delivery dates if requested date conflicts

#### 2.4.2 Baking Schedule Generation (UPDATED)

- **REQ-SCHED-005:** System must automatically generate a baking schedule based on all active orders
- **REQ-SCHED-006:** Schedule must break down each order into individual tasks based on product template steps
- **REQ-SCHED-007:** Schedule must account for:
  - **Active work time vs. passive waiting time** (NEW)
  - **Parallel production based on batch capacity** (NEW)
  - **Equipment capacity constraints** (NEW)
  - Multiple orders of different product types
- **REQ-SCHED-008:** ~~For sourdough bread, schedule must include...~~ (REMOVED - now template-based)
- **REQ-SCHED-009:** Schedule must be recalculated when orders are added, modified, or deleted
- **REQ-SCHED-010:** System must use product template snapshot from order (not current template version)

#### 2.4.3 User Capacity Configuration (NEW - Phase 1)

- **REQ-SCHED-011:** Users must be able to configure their baking capacity:
  - Working days (day-of-week selection)
  - Working hours (start and end time)
  - Maximum active work hours per day
  - Equipment availability (oven count, oven capacity, mixing bowls, proofing space)
- **REQ-SCHED-012:** Schedule calculation must respect user capacity constraints
- **REQ-SCHED-013:** System must warn when schedule requires work outside configured hours
- **REQ-SCHED-014:** System must account for equipment capacity when scheduling parallel batches

#### 2.4.4 Large Order Batch Splitting (Phase 2)

- **REQ-SCHED-015:** When an order quantity exceeds daily production capacity, system must:
  - Detect when order cannot be completed in a single production run
  - Offer option to split order into multiple production batches
  - Each batch becomes a child order linked to parent order
  - Each child order can have its own delivery date
  - Parent order maintains overall customer order details
  - Parent order status reflects aggregate status of all child orders
- **REQ-SCHED-016:** System must allow manual batch creation for large orders:
  - User can specify number of batches to create
  - User can specify quantity per batch
  - System validates total quantity matches original order
  - Each batch gets independent schedule calculation
- **REQ-SCHED-017:** Parent-child order relationship must be maintained:
  - Child orders reference parent order ID
  - Parent order displays list of child orders
  - Completing all child orders marks parent as complete
  - Cancelling parent cancels all child orders
  - Individual child orders can be completed/cancelled independently
- **REQ-SCHED-018:** Batch splitting must preserve all order context:
  - Customer information (same across all batches)
  - Product template snapshot (same template version)
  - Notes and special instructions (inherited by children)
  - Pricing information (if applicable in future)

*(Remaining schedule requirements unchanged)*

---

### 2.5 Order Priority Management
*(No changes from v1.0)*

---

### 2.6 Ingredient Management (UPDATED)

#### 2.6.1 Ingredient List Generation (Phase 1 - MVP)

- **REQ-ING-001:** System must generate an ingredient shopping list for selected orders
- **REQ-ING-002:** Users must be able to specify a date range for ingredient list generation
- **REQ-ING-003:** System must aggregate ingredients across multiple orders **of different product types** (UPDATED)
- **REQ-ING-004:** Ingredient list must display:
  - Ingredient name
  - Total quantity needed
  - Unit of measurement
  - Associated orders
  - Category grouping
- **REQ-ING-005:** Users must be able to export ingredient list (PDF, print, copy to clipboard)
- **REQ-ING-013:** Users must be able to view ingredient requirements for individual orders
- **REQ-ING-014:** Dashboard must show summary of shopping list for upcoming week

#### 2.6.2 Ingredient Scaling & Adjustments (Phase 1 - MVP)

- **REQ-ING-006:** System must automatically scale ingredient quantities based on:
  - Order quantity (number of units)
  - **Product template's ingredient definitions** (UPDATED)
  - Baker's percentage calculations (when applicable)
- **REQ-ING-007:** Users must be able to adjust wastage percentage in their profile
- **REQ-ING-008:** System must account for ingredient waste/overage (default: 5%, configurable)
- **REQ-ING-015:** System must support both weight (grams) and volume (ml) measurements
- **REQ-ING-016:** Ingredient quantities must be displayed with appropriate rounding
- **REQ-ING-017:** System must handle baker's percentage calculations for bread products
- **REQ-ING-018:** System must handle simple quantity scaling for non-bread products

*(Remaining ingredient requirements unchanged)*

---

### 2.7 Customer Storefront & Public Order Submission (Phase 2)

This section defines requirements for the customer-facing storefront that allows bakers to share a public link where customers can view products and place orders.

#### 2.7.1 Storefront Setup & Customization

- **REQ-STORE-001:** Each baker must have a unique public storefront URL (e.g., bakersmate.com/store/username or custom subdomain)
- **REQ-STORE-002:** Bakers must be able to enable/disable their public storefront
- **REQ-STORE-003:** Bakers must be able to customize their storefront with:
  - Business name
  - Logo/profile image
  - Banner/cover image
  - Color scheme/theme
  - Business description/bio
  - Contact information (optional display)
  - Business hours
  - Location/service area
- **REQ-STORE-004:** Storefront must be mobile-responsive
- **REQ-STORE-005:** Bakers must be able to preview their storefront before publishing
- **REQ-STORE-006:** System must generate a shareable link that bakers can distribute

#### 2.7.2 Public Product Catalog

- **REQ-STORE-007:** Bakers must be able to select which product templates to display publicly
- **REQ-STORE-008:** Each public product must have:
  - Product name
  - Product photo(s)
  - Description
  - Base price (optional)
  - Available quantities/sizes
  - Lead time information
- **REQ-STORE-009:** Bakers must be able to mark products as "Available," "Out of Stock," or "By Request Only"
- **REQ-STORE-010:** Product catalog must display products in baker-defined order
- **REQ-STORE-011:** Customers must be able to view product details (full description, ingredients, allergen info)
- **REQ-STORE-012:** Bakers must be able to hide/show products without deleting them

#### 2.7.3 Availability Display

- **REQ-STORE-013:** Storefront must display real-time availability based on baker's capacity and existing orders
- **REQ-STORE-014:** System must show available delivery dates based on:
  - Product lead time
  - Baker's working days and hours (from capacity settings)
  - Current order load
  - Baker-defined cutoff dates
- **REQ-STORE-015:** System must warn customers when requesting dates near capacity limits
- **REQ-STORE-016:** Bakers must be able to block out specific dates (holidays, vacations)
- **REQ-STORE-017:** System must prevent customers from selecting dates that are impossible to fulfill

#### 2.7.4 Customer Order Submission

- **REQ-STORE-018:** Customers must be able to select products and quantities without creating an account
- **REQ-STORE-019:** Customers must provide:
  - Name
  - Email address
  - Phone number
  - Requested delivery/pickup date
  - Optional special instructions/notes
- **REQ-STORE-020:** System must validate customer order against current capacity
- **REQ-STORE-021:** Bakers must be able to offer a custom order form for special requests (e.g., custom cakes, dietary restrictions)
- **REQ-STORE-022:** Custom order form responses must be captured and displayed to baker
- **REQ-STORE-023:** System must calculate and display estimated total price (if pricing enabled)
- **REQ-STORE-024:** Customer must be able to review order summary before submission
- **REQ-STORE-025:** All customer-submitted orders must be created with "Pending Review" status

#### 2.7.5 Order Review & Approval Workflow

- **REQ-STORE-026:** Baker must receive notification (email/in-app) when new order is submitted
- **REQ-STORE-027:** Baker must be able to view all pending orders in a dedicated queue
- **REQ-STORE-028:** Baker must be able to review order details including:
  - Customer information
  - Products and quantities
  - Requested delivery date
  - Special instructions
  - Estimated schedule impact
- **REQ-STORE-029:** Baker must be able to accept or reject pending orders
- **REQ-STORE-030:** Accepting an order must:
  - Move order to "Confirmed" status
  - Send confirmation email to customer
  - Add order to baker's schedule
  - Block capacity for that delivery date
- **REQ-STORE-031:** Rejecting an order must:
  - Move order to "Rejected" status
  - Prompt baker to provide rejection reason
  - Send rejection email to customer with reason
  - Suggest alternative delivery dates (optional)
  - Provide link for customer to reorder with different date
- **REQ-STORE-032:** Baker must be able to communicate with customer before accepting/rejecting (optional messaging)
- **REQ-STORE-033:** System must track order approval/rejection history

#### 2.7.6 Payment Processing (Phase 2)

- **REQ-STORE-034:** System must integrate with payment processor (Stripe recommended)
- **REQ-STORE-035:** Bakers must be able to configure payment settings:
  - Enable/disable online payments
  - Payment processor credentials
  - Accepted payment methods
  - Tax rate settings
  - Deposit vs. full payment options
- **REQ-STORE-036:** Customers must be able to pay deposit or full amount at order submission
- **REQ-STORE-037:** System must support multiple payment options:
  - Credit/debit card
  - Digital wallets (Apple Pay, Google Pay)
  - ACH/bank transfer (future)
- **REQ-STORE-038:** Payment must be authorized but not captured until baker accepts order
- **REQ-STORE-039:** If baker rejects order, payment authorization must be released/refunded
- **REQ-STORE-040:** System must track payment status for each order:
  - Unpaid
  - Deposit Paid
  - Fully Paid
  - Refunded
  - Payment Failed
- **REQ-STORE-041:** Bakers must be able to view payment reports and transaction history
- **REQ-STORE-042:** System must comply with PCI-DSS requirements for payment security

#### 2.7.7 Email Notifications & Confirmations

- **REQ-STORE-043:** System must send order submission confirmation to customer with:
  - Order number
  - Products and quantities
  - Requested delivery date
  - Status: "Pending Baker Review"
  - Expected response time
- **REQ-STORE-044:** System must send order acceptance confirmation to customer with:
  - Order number
  - Confirmed delivery date and time
  - Final price breakdown
  - Payment status
  - Baker contact information
  - Pickup/delivery instructions
- **REQ-STORE-045:** System must send order rejection notification to customer with:
  - Order number
  - Rejection reason
  - Suggested alternative dates (if provided)
  - Link to reorder on storefront
  - Baker contact information (optional)
- **REQ-STORE-046:** System must send payment confirmation email when payment is processed with:
  - Transaction ID
  - Amount paid
  - Payment method
  - Order details
  - Receipt/invoice (PDF attachment)
- **REQ-STORE-047:** All customer emails must include baker's branding (logo, colors)
- **REQ-STORE-048:** Bakers must be able to customize email templates with personalized messages
- **REQ-STORE-049:** System must track email delivery status and log all customer communications

#### 2.7.8 Storefront Analytics (Future Enhancement)

- **REQ-STORE-050:** System should track storefront metrics:
  - Page views
  - Order submission rate
  - Product popularity
  - Conversion rate
  - Peak traffic times
- **REQ-STORE-051:** Bakers should be able to view analytics dashboard for their storefront
- **REQ-STORE-052:** System should provide insights on optimal pricing and availability

---

## 3. Non-Functional Requirements

### 3.1 Platform Requirements
*(No changes)*

### 3.2 Performance Requirements
*(No changes)*

### 3.3 Security Requirements
*(No changes)*

### 3.4 Scalability Requirements (UPDATED)

- **REQ-SCALE-001:** System must support at least 100 active users initially
- **REQ-SCALE-002:** System must handle at least 1,000 orders per user
- **REQ-SCALE-003:** System must handle at least 100 product templates per user (NEW)
- **REQ-SCALE-004:** Database must efficiently query across thousands of templates and orders
- **REQ-SCALE-005:** Schedule calculation must complete in under 5 seconds for typical workloads (NEW)

### 3.5 Data Requirements (NEW)

- **REQ-DATA-001:** Product template snapshots must be stored with each order
- **REQ-DATA-002:** System must maintain audit trail of template changes
- **REQ-DATA-003:** Deleting a template must be soft delete (mark inactive, not remove)
- **REQ-DATA-004:** System must prevent orphaned data (cascading deletes where appropriate)

---

## 4. Technical Architecture (UPDATED)

### 4.1 Database Schema Overview (NEW SECTION)

**Core Tables:**
- **Users**: User accounts and authentication
- **UserCapacity**: User's working hours and equipment constraints
- **Products**: Product templates (user-created and system templates)
- **ProductSteps**: Production steps for each product
- **Ingredients**: Global ingredient library
- **ProductIngredients**: Ingredients required for each product
- **Orders**: Customer orders (references Products via ProductId)
- **Tasks**: Generated schedule tasks for each order
- **ShoppingLists**: (Optional) Saved shopping lists

**Key Relationships:**
- Orders → Products (many-to-one, with snapshot)
- Products → ProductSteps (one-to-many)
- Products → ProductIngredients (one-to-many)
- ProductIngredients → Ingredients (many-to-one)
- Orders → Tasks (one-to-many)
- Users → Products (one-to-many)
- Users → Orders (one-to-many)

### 4.2 API Architecture

**Product Template Endpoints:**
- `GET /api/products` - List user's templates
- `GET /api/products/{id}` - Get template details
- `POST /api/products` - Create new template
- `PUT /api/products/{id}` - Update template
- `DELETE /api/products/{id}` - Deactivate template
- `POST /api/products/{id}/duplicate` - Duplicate template
- `GET /api/products/{id}/export` - Export template as JSON
- `POST /api/products/import` - Import template from JSON

**Order Endpoints (Updated):**
- `POST /api/orders` - Now includes productId and snapshots template
- *(Other order endpoints unchanged)*

**Schedule Calculation Endpoints:**
- `POST /api/schedule/calculate` - Calculate schedule for orders
- `GET /api/schedule/conflicts` - Check for scheduling conflicts

**Ingredient Endpoints:**
- `GET /api/ingredients` - Global ingredient library
- `GET /api/orders/{id}/ingredients` - Ingredients for one order
- `GET /api/ingredients/shopping-list` - Aggregated shopping list

### 4.3 Business Logic Components (NEW)

**ScheduleCalculator Service:**
- Reads product template (from snapshot or current)
- Calculates total production time
- Accounts for batch capacity and equipment constraints
- Generates tasks for each step
- Validates against user capacity

**IngredientCalculator Service:**
- Scales ingredients based on order quantity
- Applies baker's percentages (for bread)
- Aggregates across multiple orders and product types
- Applies wastage percentage
- Groups by category for shopping lists

**TemplateValidator Service:**
- Validates product template data
- Ensures steps are properly ordered
- Validates ingredient quantities
- Checks for duplicate names per user

---

## 5. User Stories (UPDATED)

### 5.1 User Story: Create Custom Recipe Template (NEW)

**As a** baker who makes chocolate chip cookies  
**I want to** create a recipe template for my cookies  
**So that** I can schedule cookie orders just like I schedule bread orders

**Acceptance Criteria:**
- I can create a new product template from scratch
- I can add all my production steps (mix, chill, bake, cool)
- I can add all my ingredients with quantities
- I can specify that cookies bake in batches of 24
- Template saves and appears in my recipe list
- I can use this template when creating orders

### 5.2 User Story: Duplicate and Customize Template (NEW)

**As a** baker  
**I want to** create a whole wheat version of the sourdough template  
**So that** I can offer different bread varieties

**Acceptance Criteria:**
- I can duplicate the sourdough template
- I can rename it "Whole Wheat Sourdough"
- I can modify the ingredients (change flour types, adjust water)
- I can adjust fermentation times
- Both templates remain independent
- I can create orders using either template

### 5.3 User Story: Schedule Multiple Product Types (NEW)

**As a** baker  
**I want to** see a schedule that includes both bread and cookie orders  
**So that** I can manage my full production schedule

**Acceptance Criteria:**
- I can create orders for different product types
- Schedule shows all tasks for all product types
- Tasks are sorted chronologically regardless of product type
- I can see which product each task belongs to
- Schedule accounts for different production timelines

### 5.4 User Story: Shopping List Across Products (NEW)

**As a** baker  
**I want** a shopping list that includes ingredients for all my products  
**So that** I can buy everything I need in one trip

**Acceptance Criteria:**
- Shopping list aggregates ingredients across bread, cookies, cakes, etc.
- Common ingredients are combined (e.g., total flour needed)
- Ingredients are grouped by category
- List shows which orders/products need each ingredient

### 5.5 User Story: View Daily Tasks from Any Product (UPDATED)

**As a** baker  
**I want to** see today's tasks regardless of product type  
**So that** I know what to work on next

**Acceptance Criteria:**
- Dashboard shows tasks for bread, cookies, cakes, etc.
- Each task clearly indicates which product it's for
- Tasks show relevant details (temperature, timing, equipment)
- I can check off tasks as I complete them

*(Original user stories 5.1-5.4 renumbered to 5.6-5.9)*

---

## 6. Future Enhancements & Ideas (UPDATED)

### 6.1 Template Enhancements (Phase 2-3)
- Template versioning (track changes over time)
- Recipe scaling wizard (double/halve recipes)
- Ingredient substitution rules
- Nutrition calculation per template
- Cost calculation per template
- Template categories and tagging
- Template ratings and reviews (for community templates)

### 6.2 Advanced Scheduling (Phase 2-3)
- Constraint-based optimization for complex schedules
- Automatic rescheduling when tasks run late
- Multi-day production planning calendar
- Team task assignment (for bakeries with staff)
- Equipment utilization reports

### 6.3 Customer Portal (Phase 3+)
- Customers can browse available products (from templates)
- Custom order forms per product type
- Online payment integration
- Order tracking and notifications

*(Original future enhancements remain, renumbered as 6.4-6.7)*

---

## 7. Open Questions & Decisions Needed (UPDATED)

### 7.1 Business Logic Questions

1. **How should the system handle overlapping tasks for different products?**
   - Can bread proof while cookies bake?
   - What are realistic equipment sharing constraints?

2. **Should system templates be editable by admins?**
   - Allow Anthropic to update/improve system templates?
   - Push updates to users who haven't customized?

3. **How many templates should users be allowed to create?**
   - Limit to prevent database bloat?
   - Recommend: 100 templates per user (far more than needed)

4. **Should there be "public" vs "private" templates?**
   - Share templates with other users?
   - Template marketplace?

### 7.2 Technical Decisions

1. **How to store product template snapshots?**
   - Option A: JSON column in Orders table (simpler)
   - Option B: Separate OrderSnapshot table (more normalized)
   - Recommendation: JSON column for MVP, migrate to table if needed

2. **How to handle template dependencies?**
   - What if user deletes an ingredient used in templates?
   - Soft delete ingredients? Prevent deletion?

3. **Template validation complexity?**
   - How strict should validation be?
   - Allow "weird" recipes (e.g., 0-minute steps)?

4. **Import/export format?**
   - JSON for MVP
   - Future: Support common recipe formats (schema.org Recipe)?

### 7.3 User Experience Questions

1. **How prominent should template management be?**
   - Main navigation item?
   - Settings submenu?
   - Recommendation: Main nav - it's core functionality

2. **Should users be prompted to create templates on first use?**
   - Onboarding wizard: "Let's create your first recipe"
   - Or just provide sourdough as example?

3. **How to handle "template versioning" for users?**
   - Show history of template changes?
   - Allow rollback to previous versions?
   - Phase 2 feature or MVP?

---

## 8. Success Metrics (UPDATED)

### 8.1 User Engagement Metrics
- Daily active users (DAU) / Monthly active users (MAU)
- Average session duration
- Feature adoption rates
- User retention rate
- **Average templates per active user** (NEW)
- **Percentage of users creating custom templates** (NEW)
- **Template diversity (how many different categories used)** (NEW)

### 8.2 Business Value Metrics
- Time saved in schedule planning (self-reported)
- Order fulfillment rate improvement
- Reduction in missed delivery dates
- User satisfaction scores
- **Number of product types managed per user** (NEW)
- **Percentage of orders using custom templates** (NEW)

### 8.3 Technical Performance Metrics
- Application uptime (target: 99.9%)
- Average response time
- Error rate
- Schedule generation accuracy
- **Template creation success rate** (NEW)
- **Average schedule calculation time** (NEW - target: <2 seconds)

---

## 9. Development Phases (COMPLETELY UPDATED)

### Phase 1: MVP (Minimum Viable Product)
**Timeline: 3-4 months** (or 6-8 weeks if Auth and Order Management complete)

**Included Features:**
- Basic user authentication (email/password)
- Order management (create, view, edit, delete)
- **Generic product template system** (NEW)
  - Create custom templates from scratch
  - Duplicate and modify templates
  - Edit and manage templates
  - Template list with search/filter
- **Sourdough system template** (provided as example)
- **User capacity configuration** (NEW)
  - Working hours/days
  - Equipment constraints
- Template-based schedule generation
- Daily task dashboard (works for any product type)
- Simple priority management
- **Ingredient calculation for any product type**
- **Shopping list aggregation across products**
- **Ingredient scaling and wastage**
- Web application only

**Success Criteria:**
- User can create an account
- User can create custom recipe templates
- User can enter orders for any product type
- User can see automatic completion dates
- User can view daily tasks across product types
- User can generate shopping lists for multiple products
- **At least 70% of beta users create at least one custom template**
- **System correctly schedules at least 3 different product types**

### Phase 2: Enhanced Features
**Timeline: 2-3 months after MVP**

**Included Features:**
- Additional system templates (5-10 common recipes as examples)
- Template import/export
- Advanced schedule views (calendar, weekly, timeline)
- Improved priority management with conflict resolution
- Inventory management (track ingredients on hand)
- OAuth social login support
- Basic mobile responsiveness improvements
- Order status tracking and history
- Template versioning
- Recipe scaling wizard

### Phase 3: Community & Expansion
**Timeline: 3-4 months after Phase 2**

**Included Features:**
- Community template library
- Template sharing and importing
- Mobile apps (iOS/Android)
- Push notifications
- Customer portal basics
- Advanced reporting and analytics
- Nutrition calculation
- Cost tracking per template

### Phase 4: Professional Features
**Timeline: Ongoing**

**Included Features:**
- Multi-user/team support
- Advanced constraint-based scheduling
- Integrations (calendar, accounting, POS)
- Template marketplace
- API for third-party integrations
- White-label options for bakeries

---

## 10. Migration & Backward Compatibility

### 10.1 For New Implementations

Start fresh with the generic architecture described in v2.0. This is the recommended approach.

### 10.2 For Existing v1.x Implementations

**If you've already started with hardcoded sourdough:**

1. Create Products, ProductSteps, ProductIngredients tables
2. Migrate hardcoded sourdough data to database as system template
3. Update Orders table to add ProductId and ProductSnapshotJson
4. Update existing orders to reference sourdough template
5. Update schedule calculation to read from templates
6. Add template management UI

**Estimated migration effort: 1-2 weeks**

Benefit: Unlocks true multi-product functionality immediately

---

## 11. Appendix

### 11.1 Glossary (UPDATED)

- **Product Template:** User-defined recipe with steps and ingredients
- **System Template:** Pre-configured template provided by the application (e.g., sourdough)
- **Template Snapshot:** Copy of product template stored with order at creation time
- **Active Work:** Production steps requiring baker's attention (mixing, shaping, baking)
- **Passive Waiting:** Production steps that don't require attention (fermentation, cooling)
- **Batch Capacity:** Maximum number of units that can be produced simultaneously
- **Equipment Capacity:** Maximum number of units that can use equipment simultaneously (e.g., oven fits 2 loaves)
- **Baker's Percentage:** Ingredient quantities expressed as percentage of flour weight (bread recipes)
- **Yield:** Output of one recipe execution (e.g., "1 loaf", "24 cookies")

*(Previous glossary terms retained)*

---

## 12. Example Templates (NEW SECTION)

To illustrate the flexibility of the system, here are examples of different product types:

### 12.1 Bread Example: Classic Sourdough
*(See Section 2.3.2 for full specification)*

### 12.2 Cookie Example: Chocolate Chip Cookies

```
Product Name: Chocolate Chip Cookies
Category: Cookie
Yield: 24 cookies
Batch Capacity: 48 cookies

Steps:
1. Cream butter and sugar (10 min, active)
2. Add eggs and vanilla (5 min, active)
3. Mix in dry ingredients (10 min, active)
4. Fold in chocolate chips (5 min, active)
5. Chill dough (30 min, passive)
6. Portion and place on sheets (15 min, active)
7. Bake (12 min, active, 350°F, oven capacity: 24 cookies)
8. Cool on rack (15 min, passive)

Ingredients (per 24 cookies):
- Butter: 227g
- Granulated Sugar: 150g
- Brown Sugar: 150g
- Eggs: 2 each
- Vanilla Extract: 5ml
- All-Purpose Flour: 312g
- Baking Soda: 5g
- Salt: 3g
- Chocolate Chips: 340g
```

### 12.3 Cake Example: Yellow Layer Cake

```
Product Name: Classic Yellow Cake
Category: Cake
Yield: 2 9-inch layers
Batch Capacity: 1 cake

Steps:
1. Prep pans and preheat oven (10 min, active, 350°F)
2. Cream butter and sugar (8 min, active)
3. Add eggs one at a time (5 min, active)
4. Alternately add dry and wet ingredients (10 min, active)
5. Pour into pans (5 min, active)
6. Bake (30 min, active, 350°F, oven capacity: 2 layers)
7. Cool in pans (10 min, passive)
8. Turn out and cool completely (30 min, passive)

Ingredients (per 2-layer cake):
- Butter: 170g
- Sugar: 400g
- Eggs: 4 each
- All-Purpose Flour: 312g
- Baking Powder: 15g
- Salt: 3g
- Milk: 240ml
- Vanilla Extract: 10ml
```

### 12.4 Pastry Example: Croissants

```
Product Name: Butter Croissants
Category: Pastry
Yield: 12 croissants
Batch Capacity: 24 croissants

Steps:
1. Make dough (20 min, active)
2. Chill dough (60 min, passive)
3. Prepare butter block (15 min, active)
4. Laminate - First fold (20 min, active)
5. Chill (30 min, passive)
6. Laminate - Second fold (20 min, active)
7. Chill (30 min, passive)
8. Laminate - Third fold (20 min, active)
9. Chill overnight (480 min, passive, 40°F)
10. Roll and shape (45 min, active)
11. Proof (120 min, passive, 75°F)
12. Egg wash (5 min, active)
13. Bake (18 min, active, 400°F, oven capacity: 12 croissants)
14. Cool (15 min, passive)

Ingredients (per 12 croissants):
- Bread Flour: 500g
- Water: 150ml
- Milk: 100ml
- Sugar: 50g
- Salt: 10g
- Instant Yeast: 10g
- Butter (for lamination): 280g
- Egg (for wash): 1 each
```

---

## Summary of Changes: v1.0 → v2.0

**Removed:**
- Hardcoded sourdough as only product type
- Phase 2 feature: "Add 3-5 product types"
- Phase future: "Eventually allow custom products"

**Added:**
- Generic product template system (Phase 1)
- User capacity configuration (Phase 1)
- Template creation, editing, duplication (Phase 1)
- Active vs passive work distinction
- Equipment capacity constraints
- Template snapshot for orders
- Global ingredient library
- 30+ new requirements
- Example templates for cookies, cakes, pastries

**Changed:**
- Order management references templates, not hardcoded types
- Schedule calculation reads from templates
- Ingredient calculation works across product types
- Success metrics include template usage

**Result:**
A fundamentally more powerful and flexible system that serves the real needs of small bakers who make multiple product types, not just bread.

---

**END OF REQUIREMENTS DOCUMENT v2.0**
