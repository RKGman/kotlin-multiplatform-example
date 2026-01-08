# Kotlin/JS SDK Integration - Common Error Patterns & Solutions

## Root Cause
When integrating a Kotlin Multiplatform SDK into JavaScript/TypeScript applications, **type mismatches** occur because JavaScript and Kotlin have different type systems. Plain JavaScript objects and arrays cannot be directly used where Kotlin expects its own class instances and collections.

## Common Error Patterns

### 1. ClassCastException (Most Common)
**Symptoms:**
- Error message: `ClassCastException` in errors ArrayList
- Generic error: "An unknown error occurred"
- No network request sent (fails before HTTP call)

**Cause:**
Passing plain JavaScript objects or arrays to Kotlin constructors that expect Kotlin types.

**Example Error:**
```typescript
// ❌ WRONG - Plain JavaScript object
const request = {
  workingDays: ['Mon', 'Tue', 'Wed'],  // JS array, not Kotlin List
  workingHoursStart: '08:00',
  // ...
};
await sdk.capacity.saveUserCapacity(request);
```

**Solution:**
Use SDK helper functions that create proper Kotlin instances:
```typescript
// ✅ CORRECT - Using SDK helper
const request = sdk.capacity.createUserCapacityRequest(
  ['Mon', 'Tue', 'Wed'],  // Helper converts to Kotlin List
  '08:00',
  // ...
);
await sdk.capacity.saveUserCapacity(request);
```

### 2. Data Type Mismatches
**Symptoms:**
- `JsonConvertException: Unexpected symbol '.' in numeric literal`
- Error during JSON deserialization

**Cause:**
API returns decimal numbers (e.g., `8.00`) but Kotlin DTO expects `Int` instead of `Double`.

**Example:**
```kotlin
// ❌ WRONG - API returns 8.00 but DTO expects Int
data class UserCapacityResponse(
    val maxActiveWorkHoursPerDay: Int  // Can't parse "8.00"
)
```

**Solution:**
```kotlin
// ✅ CORRECT - Match the API's data type
data class UserCapacityResponse(
    val maxActiveWorkHoursPerDay: Double  // Handles "8.00"
)
```

### 3. Kotlin Collections vs JavaScript Arrays
**Symptoms:**
- `TypeError: data.forEach is not a function`
- `TypeError: data.map is not a function`

**Cause:**
Kotlin SDK returns Kotlin `List` or `ArrayList`, which don't have JavaScript array methods.

**Example:**
```typescript
// ❌ WRONG - Kotlin List doesn't have forEach
const response = await sdk.capacity.getUserCapacity();
response.data.workingDays.forEach(day => { ... });  // Error!
```

**Solution:**
```typescript
// ✅ CORRECT - Convert to JS array first
const response = await sdk.capacity.getUserCapacity();
const workingDays = (response.data.workingDays as any).toArray
  ? (response.data.workingDays as any).toArray()
  : response.data.workingDays;
workingDays.forEach(day => { ... });  // Works!
```

### 4. Wrong HTTP Method
**Symptoms:**
- `404 Not Found` for an endpoint that exists
- Network request uses POST but API expects PUT (or vice versa)

**Cause:**
Using wrong HTTP method in Kotlin service.

**Example:**
```kotlin
// ❌ WRONG - Using POST for update operation
suspend fun saveUserCapacity(request: UserCapacityRequest) {
    return apiClient.post(endpoint = "/api/user/capacity", body = request)
}
```

**Solution:**
```kotlin
// ✅ CORRECT - Use PUT for updates
suspend fun saveUserCapacity(request: UserCapacityRequest) {
    return apiClient.put(endpoint = "/api/user/capacity", body = request)
}
```

### 5. Autocomplete Type Ambiguity
**Symptoms:**
- `TypeError: value.toLowerCase is not a function`
- Error in autocomplete filter functions

**Cause:**
Autocomplete can emit either a string (user typing) or an object (user selection).

**Example:**
```typescript
// ❌ WRONG - Assumes value is always a string
private _filterProducts(value: string): Product[] {
  const filterValue = value.toLowerCase();  // Fails if value is Product object
  // ...
}
```

**Solution:**
```typescript
// ✅ CORRECT - Handle both string and object
private _filterProducts(value: string | Product): Product[] {
  const filterValue = typeof value === 'string'
    ? value.toLowerCase()
    : this.getProductDisplayName(value).toLowerCase();
  // ...
}
```

## Solution Pattern: SDK Helper Functions

### Strategy
Create helper functions in Kotlin `*ServiceJS.kt` wrappers that:
1. Accept JavaScript primitive types and arrays
2. Convert them to Kotlin types internally
3. Return proper Kotlin class instances

### Implementation Template

```kotlin
// In Kotlin SDK: src/jsMain/kotlin/.../wrappers/MyServiceJS.kt

@JsExport
class MyServiceJS(private val service: MyService) {

    // Original service method
    fun doSomething(request: MyRequest): Promise<ApiResponse<MyResponse>> = GlobalScope.promise {
        service.doSomething(request)
    }

    // Helper function for JavaScript callers
    fun createMyRequest(
        items: Array<String>,  // Accept JS Array
        name: String,
        value: Double
    ): MyRequest {
        return MyRequest(
            items = items.toList(),  // Convert to Kotlin List
            name = name,
            value = value
        )
    }
}
```

### Usage in Angular/TypeScript

```typescript
// In Angular component
async onSubmit() {
  const jsArray = ['item1', 'item2', 'item3'];

  // Use helper to create Kotlin instance
  const request = this.sdk.myService.createMyRequest(
    jsArray,
    'My Name',
    42.0
  );

  // Pass Kotlin instance to service method
  const response = await this.sdk.myService.doSomething(request);
}
```

## Completed Fixes in This Project

### CapacityService
- **Helper:** `createUserCapacityRequest()`
- **Converts:** `workingDays` array → Kotlin `List<String>`
- **Components:** `settings.component.ts`

### ProductService
- **Helpers:**
  - `createProductStepRequest()` - individual step objects
  - `createProductIngredientRequest()` - individual ingredient objects
  - `createProductRequest()` - full product with Lists
- **Converts:** `steps` and `ingredients` arrays → Kotlin `List<T>`
- **Components:** `product-wizard.component.ts`

### OrderService
- **Helpers:**
  - `createOrderRequest()` - for creating orders
  - `updateOrderRequest()` - for updating orders
- **Components:** `order-form.component.ts`, `order-detail.component.ts`

## Debugging Checklist

When you see "An unknown error occurred" or generic errors:

1. ✅ **Check browser console** for actual error (ClassCastException, JsonException, etc.)
2. ✅ **Check Network tab** - Is request being sent? What's the status code?
3. ✅ **Check response errors array** - Convert Kotlin ArrayList to JS array:
   ```typescript
   const errors = (response.errors as any).toArray?.() || response.errors;
   console.log('Errors:', errors);
   ```
4. ✅ **Verify data types** - Match Kotlin DTO types with API response types
5. ✅ **Check HTTP method** - POST vs PUT vs PATCH for your operation
6. ✅ **Use SDK helpers** - Don't create plain JS objects for Kotlin DTOs
7. ✅ **Restart dev server** - After SDK changes, always restart Angular

## Best Practices

1. **Always use SDK helper functions** for creating request objects
2. **Convert Kotlin Lists to JS arrays** immediately after receiving them
3. **Match Kotlin DTO data types** exactly with API response types (Int vs Double)
4. **Add detailed logging** when creating requests to debug ClassCastException
5. **Restart Angular dev server** after any Kotlin SDK rebuild
6. **Clear Angular cache** (`rm -rf .angular/cache dist`) when changes don't reflect

## Quick Reference: Build & Deploy

```bash
# After changing Kotlin SDK
cd src/BakersMate.Kotlin.Shared
./gradlew clean
./gradlew jsBrowserProductionWebpack

# Update Angular app
cd ../BakersMate.Angular
npm install
rm -rf .angular/cache dist
npm start  # Restart dev server
```
