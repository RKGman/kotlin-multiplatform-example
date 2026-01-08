# BakersMate.Domain

The domain layer for BakersMate, containing core business entities, data transfer objects (DTOs), and interface definitions. This is the foundation of the application with no external dependencies.

For general project information, see the [main README](../../README.md) or the [source README](../README.md).

## Purpose

This project serves as the **core domain layer** of the application, responsible for:

- Defining business entities (database models)
- Defining data transfer objects (DTOs) for API communication
- Defining service interfaces (contracts)
- Defining response wrapper models
- No business logic implementation (only definitions)
- No external dependencies (pure C# classes)

## Project Structure

```
BakersMate.Domain/
├── DTOs/
│   ├── ApiResponse.cs              # Generic API response wrapper
│   ├── LoginRequest.cs             # Login input model
│   ├── LoginResponse.cs            # Login output model
│   ├── RegisterRequest.cs          # Registration input model
│   └── RegisterResponse.cs         # Registration output model
├── Entities/
│   └── User.cs                     # User entity (database model)
├── Interfaces/
│   └── IAuthService.cs             # Authentication service contract
└── BakersMate.Domain.csproj
```

## Design Principles

### 1. No Dependencies
The Domain layer has **zero external dependencies**. It contains only:
- Plain C# classes
- Built-in .NET types
- No NuGet packages
- No references to other projects

This ensures the core domain remains stable and reusable.

### 2. Clean Architecture
Domain is the **innermost layer**:
- All other layers depend on Domain
- Domain depends on nothing
- Changes to outer layers don't affect Domain
- Domain defines contracts (interfaces) implemented elsewhere

### 3. Separation of Concerns
- **Entities**: Database models representing persistent data
- **DTOs**: Data transfer for API communication
- **Interfaces**: Service contracts defining capabilities

## Key Components

### Entities

#### User.cs

Represents a user account in the system.

**Location:** `Entities/User.cs`

**Properties:**

| Property | Type | Description |
|----------|------|-------------|
| UserId | Guid | Primary key, unique identifier |
| Email | string | User's email address (unique) |
| PasswordHash | string | BCrypt hashed password |
| CreatedDate | DateTime | Account creation timestamp |
| UpdatedDate | DateTime? | Last update timestamp (nullable) |
| IsEmailConfirmed | bool | Email verification status |
| EmailConfirmationToken | string? | Token for email verification |
| PasswordResetToken | string? | Token for password reset |
| PasswordResetTokenExpiry | DateTime? | Reset token expiration |
| FailedLoginAttempts | int | Failed login counter for lockout |
| LockoutEnd | DateTime? | Account lockout expiration |
| IsActive | bool | Account active/inactive status |
| BakeryName | string? | User's bakery name (optional) |
| FermentationSpeed | string? | Fast, Normal, or Slow (optional) |
| MaxLoavesPerDay | int? | Daily production capacity (optional) |

**Example:**
```csharp
var user = new User
{
    UserId = Guid.NewGuid(),
    Email = "baker@example.com",
    PasswordHash = hashedPassword,
    CreatedDate = DateTime.UtcNow,
    IsActive = true,
    IsEmailConfirmed = false,
    FailedLoginAttempts = 0
};
```

### Data Transfer Objects (DTOs)

DTOs are used for API request/response communication. They're different from entities to:
- Control what data is exposed to clients
- Avoid exposing database structure
- Allow versioning without affecting database
- Include validation attributes

#### ApiResponse.cs

Generic wrapper for all API responses.

**Type:** Generic class `ApiResponse<T>`

**Properties:**
- `bool Success` - Indicates if operation succeeded
- `string Message` - Human-readable status message
- `T? Data` - Response payload (generic type)
- `List<string> Errors` - List of error messages

**Static Factories:**
```csharp
// Create success response
ApiResponse<LoginResponse>.SuccessResponse(data, "Login successful");

// Create error response
ApiResponse<LoginResponse>.ErrorResponse("Login failed", errors);
```

**Example Response:**
```json
{
  "success": true,
  "message": "User logged in successfully",
  "data": {
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "email": "baker@example.com",
    "token": "eyJhbGciOiJI...",
    "expiresInHours": 24,
    "message": "Login successful"
  },
  "errors": []
}
```

#### RegisterRequest.cs

Request model for user registration.

**Properties:**
- `string Email` - User's email address
- `string Password` - User's password (plain text, will be hashed)

**Validation:**
- Email: Required, valid format, max 256 characters
- Password: Required, minimum 8 characters, complexity requirements

**Example:**
```json
{
  "email": "baker@example.com",
  "password": "SecureP@ssw0rd!"
}
```

#### RegisterResponse.cs

Response model for successful registration.

**Properties:**
- `Guid UserId` - Newly created user ID
- `string Email` - User's email address
- `string Token` - JWT authentication token
- `string Message` - Success message

**Example:**
```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "email": "baker@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "message": "Registration successful"
}
```

#### LoginRequest.cs

Request model for user login.

**Properties:**
- `string Email` - User's email address
- `string Password` - User's password
- `bool RememberMe` - Extended session flag (default: false)

**Remember Me:**
- `false`: 24-hour token (standard)
- `true`: 720-hour token (30 days)

**Example:**
```json
{
  "email": "baker@example.com",
  "password": "SecureP@ssw0rd!",
  "rememberMe": false
}
```

#### LoginResponse.cs

Response model for successful login.

**Properties:**
- `Guid UserId` - User's ID
- `string Email` - User's email address
- `string Token` - JWT authentication token
- `int ExpiresInHours` - Token expiration time
- `string Message` - Success message

**Example:**
```json
{
  "userId": "550e8400-e29b-41d4-a716-446655440000",
  "email": "baker@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresInHours": 24,
  "message": "Login successful"
}
```

### Interfaces

Interfaces define contracts that are implemented in other layers.

#### IAuthService.cs

Service contract for authentication operations.

**Location:** `Interfaces/IAuthService.cs`

**Methods:**

```csharp
// Register new user
Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request);

// Authenticate user
Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request);

// Check if email exists
Task<bool> EmailExistsAsync(string email);

// Generate JWT token
string GenerateJwtToken(Guid userId, string email, int expiryHours);
```

**Implementation:**
- Implemented in `BakersMate.Core/Services/AuthService.cs`
- Registered in `BakersMate.Api/Program.cs` dependency injection

## Naming Conventions

### Entities
- Singular nouns (User, Order, Product)
- PascalCase for class and property names
- No suffix needed (not UserEntity, just User)

### DTOs
- Descriptive names indicating purpose
- Request suffix for input DTOs (LoginRequest, RegisterRequest)
- Response suffix for output DTOs (LoginResponse, RegisterResponse)
- PascalCase for class and property names

### Interfaces
- Start with 'I' prefix (IAuthService, IOrderService)
- Describe capability or service (not implementation)
- PascalCase naming

## Property Guidelines

### Entity Properties

**Use nullable types for:**
- Optional fields (BakeryName?, EmailConfirmationToken?)
- Fields that start as null (UpdatedDate?, LockoutEnd?)

**Use non-nullable types for:**
- Required fields (Email, PasswordHash)
- Fields with default values (IsActive, FailedLoginAttempts)

**Use DateTime not DateTimeOffset:**
- Store all times in UTC
- Convert to local time in presentation layer

### DTO Properties

**Request DTOs:**
- Keep minimal (only what user provides)
- Use non-nullable for required fields
- Use nullable for optional fields
- No validation attributes (use FluentValidation in API layer)

**Response DTOs:**
- Include only what client needs
- Never include sensitive data (PasswordHash, tokens for other users)
- Use clear, descriptive property names
- Match JSON conventions (will be converted to camelCase)

## Adding New Domain Objects

### Adding an Entity

1. **Create entity class** in `Entities/`
   ```csharp
   public class Order
   {
       public Guid OrderId { get; set; }
       public Guid UserId { get; set; }
       public DateTime OrderDate { get; set; }
       public DateTime? DeliveryDate { get; set; }
       public string CustomerName { get; set; } = string.Empty;
       public decimal TotalPrice { get; set; }
       public bool IsCompleted { get; set; }
   }
   ```

2. **Add to DbContext** in `BakersMate.Data`
3. **Create migration** in `BakersMate.Data`

### Adding DTOs

1. **Create request DTO** in `DTOs/`
   ```csharp
   public class CreateOrderRequest
   {
       public string CustomerName { get; set; } = string.Empty;
       public DateTime DeliveryDate { get; set; }
       public List<OrderItemRequest> Items { get; set; } = new();
   }
   ```

2. **Create response DTO** in `DTOs/`
   ```csharp
   public class OrderResponse
   {
       public Guid OrderId { get; set; }
       public string CustomerName { get; set; } = string.Empty;
       public DateTime OrderDate { get; set; }
       public DateTime DeliveryDate { get; set; }
       public decimal TotalPrice { get; set; }
   }
   ```

3. **Create validator** in `BakersMate.Api/Validators/`

### Adding an Interface

1. **Create interface** in `Interfaces/`
   ```csharp
   public interface IOrderService
   {
       Task<ApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request);
       Task<ApiResponse<OrderResponse>> GetOrderAsync(Guid orderId);
       Task<ApiResponse<List<OrderResponse>>> GetUserOrdersAsync(Guid userId);
   }
   ```

2. **Implement service** in `BakersMate.Core/Services/`
3. **Register in DI** in `BakersMate.Api/Program.cs`

## Best Practices

### Entity Design

1. **Use Guid for IDs**: Better for distributed systems, no sequential guessing
2. **UTC for DateTimes**: Store all times in UTC, convert in presentation layer
3. **Nullable Reference Types**: Enable for better null safety
4. **Required Properties**: Use non-nullable types and `= string.Empty` for strings
5. **No Logic in Entities**: Entities are data containers only, no methods

### DTO Design

1. **Thin DTOs**: Only include necessary properties
2. **Immutable DTOs**: Consider using records for immutability
3. **Clear Names**: Make purpose obvious (LoginRequest not UserLogin)
4. **No Entity Inheritance**: DTOs should not inherit from entities
5. **Version Tolerance**: Design for backward compatibility

### Interface Design

1. **Async Methods**: All I/O operations should return Task
2. **Return ApiResponse**: Consistent response wrapper
3. **Clear Method Names**: Indicate action (CreateAsync, GetAsync)
4. **Single Responsibility**: Each interface handles one concern
5. **Minimal Contracts**: Only expose what's needed

## Common Patterns

### Request-Response Pattern

Every API operation follows:
1. Client sends **Request DTO** (e.g., LoginRequest)
2. Service processes and returns **ApiResponse<Response DTO>**
3. API layer returns HTTP response with **ApiResponse<Response DTO>**

```
Client → LoginRequest → IAuthService → ApiResponse<LoginResponse> → Client
```

### Entity-DTO Separation

Never expose entities directly:

```csharp
// ❌ Bad: Exposing entity
public User GetUser(Guid userId) { }

// ✅ Good: Using DTO
public UserResponse GetUser(Guid userId)
{
    var user = _context.Users.Find(userId);
    return new UserResponse
    {
        UserId = user.UserId,
        Email = user.Email,
        // Only expose safe properties
    };
}
```

### Service Interface Pattern

```csharp
// Define interface in Domain
public interface IOrderService
{
    Task<ApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request);
}

// Implement in Core
public class OrderService : IOrderService
{
    public async Task<ApiResponse<OrderResponse>> CreateOrderAsync(CreateOrderRequest request)
    {
        // Implementation
    }
}

// Register in API
services.AddScoped<IOrderService, OrderService>();

// Inject in Function
public class OrderFunctions
{
    private readonly IOrderService _orderService;

    public OrderFunctions(IOrderService orderService)
    {
        _orderService = orderService;
    }
}
```

## Future Entities

Planned domain objects for future milestones:

### Orders
- Order entity
- OrderItem entity
- CreateOrderRequest/Response DTOs
- IOrderService interface

### Products
- Product entity (template for items like Sourdough Loaf)
- ProductRequest/Response DTOs
- IProductService interface

### Schedules
- Schedule entity
- Task entity
- ScheduleRequest/Response DTOs
- IScheduleService interface

## Dependencies

**None** - The Domain layer has no external dependencies by design.

## Related Documentation

- [Source README](../README.md) - Overall architecture
- [Main README](../../README.md) - Getting started guide
- [BakersMate.Api](../BakersMate.Api/README.md) - API layer
- [BakersMate.Core](../BakersMate.Core/README.md) - Business logic layer
- [BakersMate.Data](../BakersMate.Data/README.md) - Data access layer

## Support

For questions about domain modeling, entity design, or DTO patterns, refer to Clean Architecture principles or the main project documentation.
