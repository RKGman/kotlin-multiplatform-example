# BakersMate Source Code

This directory contains the source code for the BakersMate application, organized using Clean Architecture principles with clear separation of concerns.

For general project information, setup instructions, and API documentation, see the [main README](../README.md).

## Solution Structure

```
src/
├── BakersMate.Angular/     # Angular 18 frontend application
├── BakersMate.Api/         # Azure Functions HTTP endpoints
├── BakersMate.Core/        # Business logic and services
├── BakersMate.Data/        # Database context and migrations
├── BakersMate.Domain/      # Entities, DTOs, and interfaces
└── BakersMate.sln          # .NET solution file
```

## Architecture Overview

The solution follows a **full-stack architecture** with frontend and backend layers:

```
┌─────────────────────────────────────────┐
│       BakersMate.Angular                │  ← Frontend (Angular 18)
│       - UI Components                   │
│       - Routing & Guards                │
│       - HTTP Client                     │
└─────────────────┬───────────────────────┘
                  │ HTTP/REST API
┌─────────────────▼───────────────────────┐
│         BakersMate.Api                  │  ← API Layer (Azure Functions)
│         - HTTP Endpoints                │
│         - Request/Response Handling     │
│         - Validation                    │
└─────────────────┬───────────────────────┘
                  │ depends on
┌─────────────────▼───────────────────────┐
│         BakersMate.Core                 │  ← Business Logic Layer
│         - Services                      │
│         - Business Rules                │
└─────────────────┬───────────────────────┘
                  │ depends on
┌─────────────────▼───────────────────────┐
│         BakersMate.Data                 │  ← Data Access Layer
│         - DbContext                     │
│         - EF Core Configuration         │
│         - Migrations                    │
└─────────────────┬───────────────────────┘
                  │ depends on
┌─────────────────▼───────────────────────┐
│         BakersMate.Domain               │  ← Core Domain Layer
│         - Entities                      │
│         - DTOs                          │
│         - Interfaces                    │
└─────────────────────────────────────────┘
```

### Layer Responsibilities

| Layer | Purpose | Dependencies |
|-------|---------|--------------|
| **BakersMate.Angular** | Frontend UI with Angular 18, TypeScript, Angular Material. | None (consumes API) |
| **BakersMate.Api** | HTTP endpoints, validation, request/response handling. | Domain, Core, Data |
| **BakersMate.Core** | Business logic, service implementations. | Domain, Data |
| **BakersMate.Data** | Database access using Entity Framework Core. | Domain |
| **BakersMate.Domain** | Core domain models, DTOs, and interfaces. No dependencies on other layers. | None |

## Building the Solution

### Full Solution Build

```bash
# From the src directory
dotnet build BakersMate.sln
```

### Individual Project Build

```bash
# Build a specific project
dotnet build BakersMate.Api
dotnet build BakersMate.Core
dotnet build BakersMate.Data
dotnet build BakersMate.Domain
```

### Clean and Rebuild

```bash
dotnet clean
dotnet build
```

## Running Tests

```bash
# Once tests are added
dotnet test
```

## Database Migrations

All database operations should be run from the `BakersMate.Data` directory:

```bash
cd BakersMate.Data

# Create a new migration
dotnet ef migrations add MigrationName --startup-project ../BakersMate.Api

# Apply migrations to database
dotnet ef database update --startup-project ../BakersMate.Api

# Remove last migration (if not applied)
dotnet ef migrations remove --startup-project ../BakersMate.Api

# List all migrations
dotnet ef migrations list --startup-project ../BakersMate.Api
```

## Project Details

Each project has its own README with detailed information:

- **[BakersMate.Angular](BakersMate.Angular/README.md)** - Angular 18 frontend application
- **[BakersMate.Api](BakersMate.Api/README.md)** - Azure Functions API endpoints
- **[BakersMate.Core](BakersMate.Core/README.md)** - Business logic and services
- **[BakersMate.Data](BakersMate.Data/README.md)** - Entity Framework Core and database access
- **[BakersMate.Domain](BakersMate.Domain/README.md)** - Domain models, DTOs, and interfaces

## Adding New Features

When adding new functionality, follow this pattern:

1. **Define the contract** in `BakersMate.Domain`:
   - Create DTOs for request/response
   - Define service interface
   - Add entity if needed

2. **Implement business logic** in `BakersMate.Core`:
   - Create service implementation
   - Implement business rules and validation

3. **Update database** in `BakersMate.Data`:
   - Configure entity relationships
   - Create and apply migration

4. **Create endpoint** in `BakersMate.Api`:
   - Add Azure Function endpoint
   - Add FluentValidation validator
   - Register dependencies in Program.cs

## Dependency Injection

Services are registered in `BakersMate.Api/Program.cs`:

```csharp
// Example service registration
services.AddScoped<IAuthService, AuthService>();
services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
```

## Code Style Guidelines

- Use **PascalCase** for class names, methods, and public properties
- Use **camelCase** for local variables and parameters
- Use **async/await** for all I/O operations
- Follow **SOLID principles**
- Keep methods focused and single-purpose
- Add XML documentation comments for public APIs

## Technology Stack

### Frontend
- **Angular 18** - Frontend framework
- **TypeScript 5.5** - Type-safe JavaScript
- **Angular Material 18** - UI component library
- **RxJS 7.8** - Reactive programming

### Backend
- **.NET 8.0** - Target framework
- **Azure Functions (Isolated Worker)** - Serverless hosting
- **Entity Framework Core 8.0** - ORM
- **FluentValidation 11.11** - Input validation
- **BCrypt.Net-Next 4.0** - Password hashing
- **System.IdentityModel.Tokens.Jwt** - JWT token generation

## Current Implementation Status

### ✅ Completed Features

**Backend:**
- User registration with email/password
- User login with JWT authentication
- User logout with token blacklisting
- Password reset flow
- Account lockout after failed login attempts
- Remember Me functionality
- Password hashing with BCrypt
- Input validation with FluentValidation
- JWT token generation and validation
- Database migrations for Users and BlacklistedTokens tables

**Frontend:**
- Angular 18 project setup
- Authentication service with JWT integration
- HTTP interceptor for automatic token injection
- Auth guard for route protection
- Component structure for auth pages (Login, Register, Dashboard, Forgot Password)
- Environment configuration for dev/prod
- API proxy for CORS-free development

### 🚧 In Progress

- Frontend UI implementation with Angular Material
- Additional features per milestone document

## Related Documentation

- [Main Project README](../README.md) - Overview and getting started
- [Requirements Document](../Documents/Requirements.md) - Detailed requirements
- [Milestones Document](../Documents/Milestones.md) - Development roadmap
- [Postman Collection](BakersMate.Api/Postman/) - API testing

## Support

For questions about the architecture or implementation, refer to the individual project READMEs or the main documentation in the `Documents/` folder.
