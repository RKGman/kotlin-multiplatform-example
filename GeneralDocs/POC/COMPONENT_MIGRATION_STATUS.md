# Component Migration to Kotlin SDK - Status

## Date: January 1, 2026

## Summary

**Status**: Migration IN PROGRESS (80% complete)

All component service injections have been updated to use `KotlinSdkService`, but Observable → Promise conversions still need to be completed for most components.

## What's Been Completed ✅

### 1. Service Injections Updated
All components now inject `KotlinSdkService` instead of individual services:

```typescript
// OLD
constructor(
  private authService: AuthService,
  private orderService: OrderService,
  private productService: ProductService
) {}

// NEW ✅
constructor(
  private sdk: KotlinSdkService
) {}
```

### 2. Service Call Syntax Updated
All service calls use the facade pattern:

```typescript
// OLD
this.authService.login(...)
this.orderService.getOrders()
this.productService.getProducts()

// NEW ✅
this.sdk.auth.login(...)
this.sdk.orders.getOrders()
this.sdk.products.getProducts()
```

### 3. Login Component Fully Migrated ✅
The login component is fully converted to async/await:

```typescript
async onSubmit(): Promise<void> {
  try {
    const response = await this.sdk.auth.login(request);
    if (response.success) {
      this.router.navigate(['/dashboard']);
    }
  } catch (error) {
    this.errorMessage = 'Login failed';
  }
}
```

## What Still Needs Work ⏳

### Observable → Promise Conversion

The remaining 11 components still use Observable `.subscribe()` pattern, which doesn't work with the Kotlin SDK (returns Promises).

**Components Needing Conversion**:
1. `register.component.ts`
2. `forgot-password.component.ts`
3. `reset-password.component.ts`
4. `dashboard.component.ts`
5. `order-list.component.ts`
6. `order-detail.component.ts`
7. `order-form.component.ts`
8. `product-list.component.ts`
9. `product-detail.component.ts`
10. `product-wizard.component.ts`
11. `settings.component.ts`

### Specific Issues from Build

**1. Observable.subscribe() → async/await**

```typescript
// OLD (doesn't work with Kotlin SDK)
this.sdk.auth.logout().subscribe({
  next: (response) => { ... },
  error: (error) => { ... }
});

// NEW (needs to be changed to)
try {
  const response = await this.sdk.auth.logout();
  // handle response
} catch (error) {
  // handle error
}
```

**2. Method Name Mismatches**

Some old service methods have different names:

```typescript
// OLD
this.sdk.products.getAllProducts()  // ❌ Doesn't exist

// NEW
this.sdk.products.getProducts()     // ✅ Correct
```

**3. Parameter Mismatches**

```typescript
// OLD
this.sdk.auth.forgotPassword({ email })  // ❌ Wrong parameter type

// NEW
this.sdk.auth.forgotPassword(email)      // ✅ Correct (string, not object)
```

**4. Property Access**

```typescript
// OLD
this.sdk.auth.currentUserValue  // ❌ Doesn't exist
this.sdk.auth.currentUser$      // ❌ Doesn't exist (Observable)

// NEW
this.sdk.auth.currentUser       // ✅ Correct (direct property)
```

## Conversion Pattern

### Step-by-Step for Each Component:

**1. Find all `.subscribe()` calls**
```bash
grep -n "\.subscribe(" component.ts
```

**2. Make the method `async`**
```typescript
// Before
onSomething(): void {

// After
async onSomething(): Promise<void> {
```

**3. Convert subscribe to try/catch**
```typescript
// Before
this.sdk.service.method().subscribe({
  next: (response) => {
    // success handling
  },
  error: (error) => {
    // error handling
  }
});

// After
try {
  const response = await this.sdk.service.method();
  // success handling
} catch (error) {
  // error handling
}
```

**4. Remove Observable imports**
```typescript
// Remove if no longer needed
import { Observable } from 'rxjs';
```

## Detailed Example: Register Component

### Before (Observable):
```typescript
import { Observable } from 'rxjs';

onSubmit(): void {
  const request = { email, password };

  this.sdk.auth.register(request).subscribe({
    next: (response) => {
      if (response.success) {
        this.router.navigate(['/dashboard']);
      } else {
        this.errorMessage = response.message;
      }
    },
    error: (error) => {
      this.errorMessage = 'Registration failed';
      console.error(error);
    }
  });
}
```

### After (Promise):
```typescript
// Remove Observable import if not used elsewhere

async onSubmit(): Promise<void> {
  const request = { email, password };

  try {
    const response = await this.sdk.auth.register(request);

    if (response.success) {
      this.router.navigate(['/dashboard']);
    } else {
      this.errorMessage = response.message;
    }
  } catch (error) {
    this.errorMessage = 'Registration failed';
    console.error(error);
  }
}
```

## Build Errors Summary

Current build has ~15-20 TypeScript errors, all related to:
- `.subscribe()` on Promises (needs async/await)
- Method name mismatches (needs interface method names)
- Parameter type mismatches (needs correct parameters)
- Property access (use correct property names)

**Good News**: These are all compile-time errors that guide us to exactly what needs fixing!

## Recommended Approach

### Option 1: Fix All at Once (2-3 hours)
- Go through each component systematically
- Convert all Observable patterns to async/await
- Test each component after conversion
- Build will succeed when all are converted

### Option 2: Fix Incrementally (Safer)
- Fix one component at a time
- Test that component
- Commit working changes
- Move to next component

### Option 3: Automated Script (Risky)
- Create sed/awk script to convert patterns
- Review all changes carefully
- Test thoroughly

## Testing Strategy

After each component conversion:

1. **Compile Check**
```bash
npm run build
```

2. **Runtime Test**
- Start dev server: `npm start`
- Navigate to the component
- Test all functionality
- Check browser console for errors

3. **E2E Test** (if available)
- Run e2e tests for the component

## Current Build Command

```bash
cd src/BakersMate.Angular
npm run build
```

**Current Status**: ❌ Build fails with ~15-20 TypeScript errors (expected)

**After Conversion**: ✅ Build should succeed

## Benefits When Complete

- ✅ **Single Service Injection**: Components inject one service (`KotlinSdkService`)
- ✅ **Kotlin SDK Used**: All API calls go through Kotlin SDK
- ✅ **Type Safe**: TypeScript interfaces ensure correctness
- ✅ **Consistent**: Same API logic across web, Android, iOS
- ✅ **Modern**: async/await is more readable than .subscribe()

## Estimated Effort

- **Per Component**: 15-30 minutes
- **Total**: 3-5 hours for all 11 components
- **Complexity**: Low (mechanical changes following pattern)

## Files Reference

**Migration Pattern**: See `login.component.ts` (fully migrated)

**Interfaces**:
- `IAuthSDK` - Auth service interface
- `IOrderSDK` - Order service interface
- `IProductSDK` - Product service interface
- `ICapacitySDK` - Capacity service interface

**Facade**: `kotlin-sdk.service.ts` - Entry point to Kotlin SDK

## Next Steps

1. Choose migration approach (all at once vs incremental)
2. Follow conversion pattern for each component
3. Build and test after each component
4. Remove old service files when complete
5. Celebrate full Kotlin SDK integration! 🎉
