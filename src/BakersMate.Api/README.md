# BakersMate.Api

The API layer for BakersMate, implemented as Azure Functions using the isolated worker model. This project contains all HTTP endpoints, request/response handling, input validation, and dependency injection configuration.

For general project information, see the [main README](../../README.md) or the [source README](../README.md).

## Purpose

This project serves as the **presentation layer** of the application, responsible for:

- Exposing HTTP endpoints via Azure Functions
- Handling HTTP requests and responses
- Input validation using FluentValidation
- Dependency injection configuration
- JSON serialization/deserialization
- Error handling and response formatting

## Project Structure

```
BakersMate.Api/
├── Functions/
│   ├── AuthFunctions.cs        # Authentication endpoints
│   └── OrderFunctions.cs       # Order management endpoints
├── Validators/
│   ├── ForgotPasswordRequestValidator.cs
│   ├── LoginRequestValidator.cs
│   ├── RegisterRequestValidator.cs
│   └── ResetPasswordRequestValidator.cs
├── Postman/
│   ├── BakersMate-API.postman_collection.json
│   ├── BakersMate-Local.postman_environment.json
│   └── BakersMate-Azure.postman_environment.json
├── Program.cs                   # DI configuration and startup
├── host.json                    # Azure Functions host configuration
└── local.settings.json          # Local development settings (not in source control)
```

## Key Components

### Functions

Azure Functions are organized by feature area:

#### AuthFunctions.cs
Contains authentication-related endpoints:
- `POST /api/auth/register` - User registration
- `POST /api/auth/login` - User login
- `POST /api/auth/forgot-password` - Request password reset
- `POST /api/auth/reset-password` - Reset password with token

#### OrderFunctions.cs
Contains order management endpoints (requires authentication):
- `POST /api/orders` - Create a new order
- `GET /api/orders/{orderId}` - Retrieve a specific order
- `GET /api/orders` - List all orders for authenticated user

Each function follows this pattern:
```csharp
[Function("FunctionName")]
public async Task<HttpResponseData> FunctionName(
    [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "path")] HttpRequestData req)
{
    // 1. Extract and validate JWT token (for protected endpoints)
    // 2. Deserialize request body
    // 3. Validate input
    // 4. Call service layer
    // 5. Return formatted response
}
```

### Validators

FluentValidation validators ensure input data meets requirements:

- **RegisterRequestValidator** - Validates registration requests (email format, password strength)
- **LoginRequestValidator** - Validates login requests (email format, required fields)

Validators are registered in `Program.cs` and injected into functions.

### Program.cs

Configures dependency injection and application services:
- JSON serialization options (camelCase output)
- Entity Framework DbContext
- Service registrations (IAuthService, etc.)
- Validator registrations
- Application Insights telemetry

## Running Locally

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Azure Functions Core Tools](https://docs.microsoft.com/azure/azure-functions/functions-run-local) v4.x
- SQL Server LocalDB or SQL Server Express

### Start the Functions Host

```bash
cd src/BakersMate.Api
func start
```

The API will be available at: `http://localhost:7071`

### Configuration

Create a `local.settings.json` file (not tracked in source control):

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "Jwt:Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Jwt:Issuer": "BakersMateApi",
    "Jwt:Audience": "BakersMateClient",
    "Jwt:ExpiryHours": "24"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BakersMateDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

## API Endpoints

### Authentication

#### POST /api/auth/register

Register a new user account.

**Request:**
```json
{
  "email": "baker@example.com",
  "password": "SecureP@ssw0rd!"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "message": "User registered successfully",
  "data": {
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "email": "baker@example.com",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "message": "Registration successful"
  },
  "errors": []
}
```

#### POST /api/auth/login

Authenticate user and receive JWT token.

**Request:**
```json
{
  "email": "baker@example.com",
  "password": "SecureP@ssw0rd!",
  "rememberMe": false
}
```

**Response (200 OK):**
```json
{
  "success": true,
  "message": "User logged in successfully",
  "data": {
    "userId": "550e8400-e29b-41d4-a716-446655440000",
    "email": "baker@example.com",
    "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
    "expiresInHours": 24,
    "message": "Login successful"
  },
  "errors": []
}
```

### Order Management

All order endpoints require authentication. Include the JWT token in the Authorization header:
```
Authorization: Bearer {your-jwt-token}
```

#### POST /api/orders

Create a new order with automatic start date calculation.

**Request:**
```json
{
  "customerName": "John Doe",
  "customerPhone": "(555) 123-4567",
  "customerEmail": "john.doe@example.com",
  "productType": "Sourdough",
  "quantity": 2,
  "requestedDeliveryDate": "2025-12-25T10:00:00Z",
  "notes": "Extra crispy crust please"
}
```

**Response (201 Created):**
```json
{
  "success": true,
  "message": "Order created successfully",
  "data": {
    "orderId": "123e4567-e89b-12d3-a456-426614174000",
    "customerName": "John Doe",
    "customerPhone": "(555) 123-4567",
    "customerEmail": "john.doe@example.com",
    "productType": "Sourdough",
    "quantity": 2,
    "requestedDeliveryDate": "2025-12-25T10:00:00Z",
    "estimatedStartDate": "2025-12-23T22:00:00Z",
    "status": "Pending",
    "notes": "Extra crispy crust please",
    "createdDate": "2025-12-21T15:30:00Z",
    "updatedDate": "2025-12-21T15:30:00Z",
    "message": "Order created successfully"
  },
  "errors": []
}
```

**Validation:**
- Customer name: Required, max 200 characters
- Customer phone: Required, max 50 characters
- Customer email: Required, valid format, max 255 characters
- Product type: Required, max 100 characters
- Quantity: Required, between 1 and 1000
- Requested delivery date: Required, must allow for 36-hour lead time
- Notes: Optional, max 1000 characters

**Business Logic:**
- Estimated start date is automatically calculated as delivery date minus 36 hours (Sourdough lead time)
- Orders are rejected if the calculated start date is in the past
- System suggests earliest possible delivery date if requested date is too soon

#### GET /api/orders/{orderId}

Retrieve a specific order by ID. Users can only access their own orders.

**Response (200 OK):**
```json
{
  "success": true,
  "message": "",
  "data": {
    "orderId": "123e4567-e89b-12d3-a456-426614174000",
    "customerName": "John Doe",
    "customerPhone": "(555) 123-4567",
    "customerEmail": "john.doe@example.com",
    "productType": "Sourdough",
    "quantity": 2,
    "requestedDeliveryDate": "2025-12-25T10:00:00Z",
    "estimatedStartDate": "2025-12-23T22:00:00Z",
    "status": "Pending",
    "notes": "Extra crispy crust please",
    "createdDate": "2025-12-21T15:30:00Z",
    "updatedDate": "2025-12-21T15:30:00Z",
    "message": ""
  },
  "errors": []
}
```

**Error (404 Not Found):**
```json
{
  "success": false,
  "message": "Order not found",
  "data": null,
  "errors": [
    "The requested order does not exist or you do not have permission to view it"
  ]
}
```

#### GET /api/orders

List all orders for the authenticated user, sorted by delivery date (soonest first).

**Response (200 OK):**
```json
{
  "success": true,
  "message": "",
  "data": [
    {
      "orderId": "123e4567-e89b-12d3-a456-426614174000",
      "customerName": "John Doe",
      "productType": "Sourdough",
      "quantity": 2,
      "requestedDeliveryDate": "2025-12-25T10:00:00Z",
      "estimatedStartDate": "2025-12-23T22:00:00Z",
      "status": "Pending",
      ...
    },
    {
      "orderId": "456e7890-f12c-34d5-b678-901234567890",
      "customerName": "Jane Smith",
      "productType": "Sourdough",
      "quantity": 4,
      "requestedDeliveryDate": "2025-12-26T14:00:00Z",
      "estimatedStartDate": "2025-12-25T02:00:00Z",
      "status": "Pending",
      ...
    }
  ],
  "errors": []
}
```

## Response Format

All API responses follow a consistent format using `ApiResponse<T>`:

### Success Response
```json
{
  "success": true,
  "message": "Operation completed successfully",
  "data": { /* response data */ },
  "errors": []
}
```

### Error Response
```json
{
  "success": false,
  "message": "Operation failed",
  "data": null,
  "errors": [
    "Error message 1",
    "Error message 2"
  ]
}
```

## HTTP Status Codes

The API uses standard HTTP status codes:

| Code | Description | Usage |
|------|-------------|-------|
| 200 | OK | Successful GET, PUT, PATCH, DELETE |
| 201 | Created | Successful POST creating a resource |
| 400 | Bad Request | Validation errors |
| 401 | Unauthorized | Authentication failed or missing |
| 403 | Forbidden | Authenticated but not authorized |
| 404 | Not Found | Resource not found |
| 409 | Conflict | Duplicate resource (e.g., email exists) |
| 500 | Internal Server Error | Unexpected server error |

## Testing with Postman

The `Postman/` directory contains a comprehensive test collection:

### Files
- **BakersMate-API.postman_collection.json** - Complete test suite with 20+ tests
- **BakersMate-Local.postman_environment.json** - Local development environment
- **BakersMate-Azure.postman_environment.json** - Azure production environment

### Import and Use

1. Import the collection and environment into Postman
2. Select the appropriate environment (Local or Azure)
3. Run individual requests or entire folders
4. Tests run automatically and validate responses

### Test Coverage

The collection includes tests for:

**Authentication:**
- User registration with automatic email generation
- User login (standard and Remember Me)
- Account lockout after 5 failed attempts
- Security (user enumeration prevention)
- Validation (missing fields, invalid format)
- Password reset flow (forgot password, reset with token)
- Complete authentication workflow

**Order Management:**
- Order creation with automatic delivery date calculation
- Order validation (missing fields, invalid data)
- Feasibility checking (delivery date too soon)
- Retrieving orders by ID
- Listing all user orders with sorting
- Authorization (users can only access their own orders)
- Estimated start date calculation (36-hour lead time)

## Adding New Endpoints

To add a new endpoint:

1. **Create DTOs** in `BakersMate.Domain/DTOs/`
2. **Define interface** in `BakersMate.Domain/Interfaces/`
3. **Implement service** in `BakersMate.Core/Services/`
4. **Create validator** in `Validators/` (if needed)
5. **Add function** to appropriate Functions class or create new one
6. **Register dependencies** in `Program.cs`

Example:
```csharp
// In Program.cs
services.AddScoped<IYourService, YourService>();
services.AddScoped<IValidator<YourRequest>, YourRequestValidator>();

// In YourFunctions.cs
[Function("YourFunction")]
public async Task<HttpResponseData> YourFunction(
    [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "your/route")]
    HttpRequestData req)
{
    // Implementation
}
```

## Dependency Injection

The application uses constructor injection for all dependencies:

```csharp
public class AuthFunctions
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterRequest> _registerValidator;
    private readonly ILogger<AuthFunctions> _logger;

    public AuthFunctions(
        IAuthService authService,
        IValidator<RegisterRequest> registerValidator,
        ILogger<AuthFunctions> logger)
    {
        _authService = authService;
        _registerValidator = registerValidator;
        _logger = logger;
    }
}
```

## JSON Serialization

The API uses `System.Text.Json` with the following configuration:
- **Property naming**: camelCase output (C# `UserId` → JSON `userId`)
- **Case insensitive**: Accepts both camelCase and PascalCase input
- **Null handling**: Omits null properties from output

Configured in `Program.cs`:
```csharp
services.Configure<JsonSerializerOptions>(options =>
{
    options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    options.PropertyNameCaseInsensitive = true;
});
```

## Logging

Use `ILogger<T>` for structured logging:

```csharp
_logger.LogInformation("Processing request");
_logger.LogWarning("Validation failed: {Errors}", errors);
_logger.LogError(ex, "Error processing request");
```

Logs are visible in:
- Console output during local development
- Application Insights when deployed to Azure

## Deployment to Azure

### Prerequisites
- Azure subscription
- Azure Functions resource
- Azure SQL Database

### Deployment Steps

1. **Create Azure Resources**
   ```bash
   az functionapp create --resource-group YourResourceGroup \
     --name YourFunctionAppName \
     --storage-account YourStorageAccount \
     --functions-version 4 \
     --runtime dotnet-isolated \
     --runtime-version 8
   ```

2. **Configure Application Settings**
   - Add JWT configuration (Secret, Issuer, Audience, ExpiryHours)
   - Add connection string to Azure SQL Database

3. **Deploy**
   ```bash
   func azure functionapp publish YourFunctionAppName
   ```

### Azure Configuration

Set these application settings in Azure Portal:
- `Jwt:Secret`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:ExpiryHours`

Add connection string:
- Name: `DefaultConnection`
- Value: Your Azure SQL Database connection string

## Security Considerations

- **Authentication**: JWT tokens for authenticated endpoints
- **HTTPS**: Always use HTTPS in production
- **Secrets**: Never commit `local.settings.json` to source control
- **CORS**: Configure CORS policy for production
- **Rate Limiting**: Consider implementing rate limiting
- **Input Validation**: All inputs validated using FluentValidation

## Dependencies

```xml
<PackageReference Include="Microsoft.Azure.Functions.Worker" Version="1.21.0" />
<PackageReference Include="Microsoft.Azure.Functions.Worker.Sdk" Version="1.17.2" />
<PackageReference Include="Microsoft.Azure.Functions.Worker.Extensions.Http" Version="3.1.0" />
<PackageReference Include="Microsoft.ApplicationInsights.WorkerService" Version="2.21.0" />
<PackageReference Include="Microsoft.Azure.Functions.Worker.ApplicationInsights" Version="1.1.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.11" />
<PackageReference Include="FluentValidation" Version="11.11.0" />
```

## Troubleshooting

### Function not found
- Ensure function has `[Function("Name")]` attribute
- Check `host.json` configuration
- Restart functions host

### Database connection errors
- Verify connection string in `local.settings.json`
- Ensure database exists and migrations are applied
- Check SQL Server is running

### 500 Internal Server Error
- Check console output for exceptions
- Review Application Insights logs
- Enable detailed error messages in development

## Related Documentation

- [Source README](../README.md) - Overall architecture
- [Main README](../../README.md) - Getting started guide
- [BakersMate.Core](../BakersMate.Core/README.md) - Business logic layer
- [Postman Collection](Postman/) - API testing documentation

## Support

For issues or questions about the API layer, refer to the main documentation or check the Azure Functions documentation at https://docs.microsoft.com/azure/azure-functions/.
