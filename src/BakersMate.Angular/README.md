# BakersMate Angular Application

Modern Angular 18 web application for the BakersMate baking order management and scheduling system, integrated with Kotlin Multiplatform Shared SDK.

## Overview

This is the frontend application for BakersMate, built with Angular 18, TypeScript, and Angular Material. It leverages the **Kotlin Multiplatform Shared Library** (JavaScript/NPM package) to share business logic, data models, and API communication with Android and iOS platforms.

### Key Features

- **Kotlin SDK Integration** - Shared business logic via Kotlin/JS package
- **TypeScript** - Type-safe development with Angular
- **Angular Material** - Modern, responsive UI components
- **Reactive Forms** - Form validation and state management
- **JWT Authentication** - Secure token-based auth via Kotlin SDK
- **Route Guards** - Protected routes with authentication

## Technology Stack

- **Angular**: 18.2.x
- **TypeScript**: 5.5.x
- **Angular Material**: 18.x
- **RxJS**: 7.8.x
- **Kotlin/JS SDK**: `@bakersmate/shared` (from Kotlin Multiplatform)
- **SCSS**: For styling

## Prerequisites

Before you begin, ensure you have the following installed:
- **Node.js**: v18.x or higher
- **npm**: v9.x or higher
- **Kotlin Multiplatform SDK**: Built JavaScript artifact
- **Azure Functions API**: The BakersMate API running locally or in Azure

## Quickstart: Debug Against Local API

### Step-by-Step Local Development Setup

#### 1. Build the Kotlin Multiplatform SDK

The Angular app depends on the Kotlin SDK JavaScript package. Build it first:

```bash
cd src/BakersMate.Kotlin.Shared
./gradlew jsNodeProductionLibraryDistribution
```

This generates the NPM package at: `build/js/packages/BakersMate.Shared/`

#### 2. Install Angular Dependencies

```bash
cd ../BakersMate.Angular
npm install
```

This will install the Kotlin SDK from the local file reference in `package.json`:
```json
"@bakersmate/shared": "file:../BakersMate.Kotlin.Shared/build/js/packages/BakersMate.Shared"
```

#### 3. Start Your Local Azure Functions API

```bash
cd ../BakersMate.Functions
func start --port 7031
```

Verify it's running: `http://localhost:7031/api/health`

#### 4. Configure Angular App to Use Local API

The app is already pre-configured for local development in `src/environments/environment.development.ts`:

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:7031',  // Points to local Azure Functions
  apiVersion: 'v1'
};
```

**No changes needed** if your API runs on port 7031!

If your API runs on a different port, update the `apiUrl`:
```typescript
apiUrl: 'http://localhost:YOUR_PORT'
```

#### 5. Start the Angular Development Server

```bash
npm start
```

Or:
```bash
ng serve
```

The app will be available at: `http://localhost:4200`

#### 6. Verify Connection

Open the browser console (F12) and you should see:
```
[KotlinSDK] Initialized with fully-typed BakersMateSDKJS
[KotlinSDK] Base URL: http://localhost:7031
[KotlinSDK] Services available: {auth: true, orders: true, products: true, capacity: true}
```

### Switching to Production API

To use the production Azure Functions API, update `src/environments/environment.ts`:

```typescript
export const environment = {
  production: true,
  apiUrl: 'https://bakersmate-api.azurewebsites.net',
  apiVersion: 'v1'
};
```

Then build for production:
```bash
npm run build
```

## Project Structure

```
BakersMate.Angular/
├── src/
│   ├── app/
│   │   ├── components/          # UI components
│   │   │   ├── login/
│   │   │   ├── register/
│   │   │   ├── dashboard/
│   │   │   ├── order-list/
│   │   │   ├── order-form/
│   │   │   ├── product-list/
│   │   │   └── settings/
│   │   ├── core/
│   │   │   ├── guards/          # Route guards
│   │   │   ├── interfaces/      # Kotlin SDK type wrappers
│   │   │   └── services/
│   │   │       └── kotlin-sdk.service.ts  # ← Kotlin SDK integration
│   │   ├── guards/
│   │   │   └── auth.guard.ts
│   │   ├── models/              # TypeScript interfaces
│   │   │   ├── api-response.model.ts
│   │   │   ├── auth.model.ts
│   │   │   ├── order.model.ts
│   │   │   ├── product.model.ts
│   │   │   └── capacity.model.ts
│   │   ├── services/            # Angular service adapters
│   │   │   └── auth.service.ts  # ← Wraps Kotlin SDK AuthService
│   │   ├── app.component.ts
│   │   ├── app.config.ts
│   │   └── app.routes.ts
│   ├── environments/            # Environment configurations
│   │   ├── environment.ts       # Production
│   │   └── environment.development.ts  # Development
│   ├── index.html
│   ├── main.ts
│   └── styles.scss
├── package.json                 # ← Includes @bakersmate/shared dependency
├── angular.json
└── tsconfig.json
```

## Kotlin SDK Integration

This Angular app uses the **Kotlin Multiplatform Shared Library** for all business logic and API communication.

### What the Kotlin SDK Provides

✅ **All HTTP requests** to the Azure Functions API
✅ **Authentication** with automatic token management
✅ **Type-safe data models** (Order, Product, User, etc.)
✅ **Error handling** with consistent `ApiResponse<T>` wrapper
✅ **Cross-platform consistency** - Same logic as Android/iOS

### Key Files

- **`kotlin-sdk.service.ts`** - Main SDK integration point
- **`auth.service.ts`** - Angular adapter for Kotlin SDK's AuthService
- **`package.json`** - SDK dependency: `@bakersmate/shared`

For detailed information on how the Kotlin SDK is integrated, see: [KOTLIN_SDK_INTEGRATION.md](KOTLIN_SDK_INTEGRATION.md)

## Installation

### 1. Install Dependencies

```bash
cd src/BakersMate.Angular
npm install
```

### 2. Verify Kotlin SDK

Check that the Kotlin SDK package is installed:
```bash
ls node_modules/@bakersmate/shared
```

You should see:
```
kotlin/
  BakersMate.Shared.js
  BakersMate.Shared.d.ts
package.json
```

## Running the Application

### Development Server

1. **Start the API** (Azure Functions):
   ```bash
   cd src/BakersMate.Functions
   func start --port 7031
   ```

2. **Start Angular**:
   ```bash
   cd src/BakersMate.Angular
   npm start
   ```

3. **Open browser**: `http://localhost:4200`

The application will automatically reload if you change any source files.

### Production Build

Build the project for production:

```bash
npm run build
```

The build artifacts will be stored in the `dist/` directory.

### Running Tests

```bash
npm test
```

## Environment Configuration

### Development (`src/environments/environment.development.ts`)

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:7031',
  apiVersion: 'v1'
};
```

### Production (`src/environments/environment.ts`)

```typescript
export const environment = {
  production: true,
  apiUrl: 'https://bakersmate-api.azurewebsites.net',
  apiVersion: 'v1'
};
```

## Features Implemented

### ✅ Kotlin SDK Integration
- **JavaScript/NPM package** from Kotlin Multiplatform
- **KotlinSdkService** - Singleton SDK instance
- **Type-safe API calls** via Kotlin SDK
- **Automatic token management** in localStorage
- **No manual HTTP requests** - all via SDK

### ✅ Authentication
- Login form with Angular Material
- Registration flow
- Password visibility toggle
- Remember Me functionality (24h vs 30-day tokens)
- JWT token storage via Kotlin SDK
- Auth guard for protected routes
- Automatic logout on token expiration
- Dashboard with user display

### ✅ Order Management
- View all orders with search/filtering
- Order status display with color coding
- Order detail view
- Create/edit order forms
- Delete orders with confirmation

### ✅ Product Catalog
- Browse products with search
- Product categories and filtering
- View product details with ingredients
- Product wizard for creation
- Duplicate product functionality

### ✅ Capacity Settings
- View bakery capacity settings
- Update working hours
- Configure equipment (ovens, bowls, baskets)
- Save settings with validation

### 🔒 Security
- JWT token storage (via Kotlin SDK `SecureStorage`)
- Automatic token injection (via Kotlin SDK `ApiClient`)
- Route protection with auth guard
- Redirect to login on unauthorized access

## API Integration

**All HTTP requests are handled by the Kotlin Multiplatform SDK.**

The Angular app does NOT make direct HTTP calls. Instead, it uses the Kotlin SDK's services:

```typescript
// Example: Login via Kotlin SDK
const response = await this.kotlinSdk.auth.login(request);

// Example: Fetch orders via Kotlin SDK
const response = await this.kotlinSdk.orders.getAllOrders();
```

For detailed information, see: [KOTLIN_SDK_INTEGRATION.md](KOTLIN_SDK_INTEGRATION.md)

## Development

### Code Scaffolding

```bash
ng generate component component-name
ng generate service service-name
ng generate module module-name
```

### Debugging

#### Browser Console

Press `F12` to open DevTools and check:
- **Console** - SDK logs and errors
- **Network** - HTTP requests (to Azure Functions)
- **Application → Local Storage** - View stored auth tokens

#### Kotlin SDK Logs

The SDK logs initialization and API calls:
```
[KotlinSDK] Initialized with fully-typed BakersMateSDKJS
[ApiClient] Making POST request to http://localhost:7031/api/auth/login
[ApiClient] Response: 200 OK
```

### Common Filters

In browser console, filter by:
- `[KotlinSDK]` - SDK initialization
- `[ApiClient]` - HTTP requests/responses
- `[AuthService]` - Authentication flow

## Troubleshooting

### Build Errors

**Error**: `Cannot find module '@bakersmate/shared'`

**Solution**: Build the Kotlin SDK first:
```bash
cd ../BakersMate.Kotlin.Shared
./gradlew jsNodeProductionLibraryDistribution
cd ../BakersMate.Angular
npm install
```

**Error**: `Module not found: Error: Can't resolve '@bakersmate/shared'`

**Solution**: Re-install dependencies:
```bash
rm -rf node_modules package-lock.json
npm install
```

### Runtime Errors

**Error**: Network errors or connection refused

**Solution**: Verify Azure Functions API is running on the correct port:
```bash
# Check if API is running
curl http://localhost:7031/api/health

# Or visit in browser:
http://localhost:7031/api/health
```

**Error**: CORS errors in browser console

**Solution**: Azure Functions should have CORS enabled for `http://localhost:4200`. Check your API's CORS configuration.

### Authentication Issues

**Error**: Login works but redirects back to login

**Solution**:
1. Check browser console for errors
2. Verify token is stored: DevTools → Application → Local Storage → `bakersmate_auth_token`
3. Check that `AuthGuard` is working correctly

### SDK Issues

**Error**: `TypeError: Cannot read properties of undefined (reading 'auth')`

**Solution**: The Kotlin SDK wasn't initialized properly. Check:
1. Kotlin SDK is built: `ls node_modules/@bakersmate/shared/kotlin/`
2. KotlinSdkService is provided in `app.config.ts`
3. Browser console for SDK initialization logs

## Updating the Kotlin SDK

When the Kotlin Multiplatform library is updated:

1. **Rebuild the SDK**:
   ```bash
   cd ../BakersMate.Kotlin.Shared
   ./gradlew clean jsNodeProductionLibraryDistribution
   ```

2. **Re-install in Angular**:
   ```bash
   cd ../BakersMate.Angular
   rm -rf node_modules/@bakersmate
   npm install
   ```

3. **Restart Angular dev server**:
   ```bash
   npm start
   ```

## Architecture

This app follows **Angular best practices** with Kotlin SDK integration:

### Layers

1. **UI Layer** (Components)
   - Angular Material components
   - Reactive forms
   - Route-based navigation

2. **Service Layer** (Angular Services)
   - Thin wrappers around Kotlin SDK
   - RxJS Observable adapters
   - Angular-specific state management

3. **Data Layer** (Kotlin Multiplatform SDK)
   - API communication via Ktor
   - Data models and DTOs
   - Secure storage abstraction
   - Business logic

### Dependency Flow

```
Angular Components
    ↓ inject
Angular Services (auth.service.ts)
    ↓ uses
KotlinSdkService
    ↓ calls
Kotlin SDK (from @bakersmate/shared NPM package)
    ↓ makes HTTP calls
Azure Functions API
```

## Testing Strategy

### Unit Tests
```bash
npm test
```

### E2E Tests
```bash
npm run e2e
```

### Manual Testing Checklist

- [ ] Login with valid credentials
- [ ] Login with invalid credentials (verify error)
- [ ] Register new user
- [ ] View orders list
- [ ] Create new order
- [ ] Edit order
- [ ] Delete order
- [ ] Search/filter orders
- [ ] Browse products
- [ ] View product details
- [ ] Update capacity settings
- [ ] Logout

## Next Steps

Planned features:
- [ ] Enhanced error handling with toast notifications
- [ ] Offline support with service workers
- [ ] Real-time updates with WebSockets
- [ ] Advanced filtering and sorting
- [ ] Export functionality (CSV, PDF)
- [ ] User profile management

## Related Documentation

- [Kotlin SDK Integration Guide](KOTLIN_SDK_INTEGRATION.md)
- [Kotlin Multiplatform Shared Library](../BakersMate.Kotlin.Shared/README.md)
- [KOTLIN_ADVANCED_MILESTONES.md](../../Documents/POC/KOTLIN_ADVANCED_MILESTONES.md)
- [Azure Functions API](../BakersMate.Functions/README.md)

## Contributing

When making changes:

1. Follow Angular style guide
2. Use Kotlin SDK for all API calls (no direct HTTP)
3. Maintain TypeScript strict mode
4. Add unit tests for new features
5. Update documentation

## License

Copyright © 2026 BakersMate. All rights reserved.

---

**Built with Angular 18 | Powered by Kotlin Multiplatform**
