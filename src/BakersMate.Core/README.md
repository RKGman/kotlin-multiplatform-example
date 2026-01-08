# BakersMate.Core

The business logic layer for BakersMate. This project contains service implementations, business rules, and application logic that operates independently of the presentation and data access layers.

For general project information, see the [main README](../../README.md) or the [source README](../README.md).

## Purpose

This project serves as the **business logic layer** of the application, responsible for:

- Implementing business rules and workflows
- Service layer implementations
- Orchestrating operations across multiple entities
- Password hashing and verification
- JWT token generation
- Account security features (lockout, failed attempts tracking)
- Business validation logic

## Project Structure

```
BakersMate.Core/
├── Services/
│   └── AuthService.cs          # Authentication business logic
└── BakersMate.Core.csproj
```

## Key Components

### Services

#### AuthService

The `AuthService` class implements `IAuthService` and provides comprehensive authentication functionality.

**Location:** `Services/AuthService.cs`

**Responsibilities:**
- User registration with password hashing
- User login with credential verification
- Failed login attempt tracking
- Account lockout management (5 attempts = 15 minute lockout)
- JWT token generation with configurable expiry
- Remember Me functionality (extended token lifetime)
- Account status validation

**Key Methods:**

```csharp
// Register a new user
Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)

// Authenticate user and return JWT token
Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)

// Check if email is already registered
Task<bool> EmailExistsAsync(string email)

// Generate JWT token with custom expiry
string GenerateJwtToken(Guid userId, string email, int expiryHours)
```

## Business Rules

### User Registration

1. **Email Uniqueness**: Email addresses must be unique across all users
2. **Password Requirements**:
   - Minimum 8 characters
   - At least one uppercase letter
   - At least one lowercase letter
   - At least one number
   - At least one special character
3. **Password Storage**: Passwords are hashed using BCrypt with automatic salt generation
4. **Default Values**:
   - `IsActive` = true
   - `FailedLoginAttempts` = 0
   - `IsEmailConfirmed` = false
   - `CreatedDate` = UTC now
5. **Automatic Token**: JWT token generated upon successful registration (24-hour expiry)

### User Login

1. **Email Lookup**: Case-insensitive email comparison
2. **Account Status Check**: User must have `IsActive = true`
3. **Account Lockout Check**:
   - Locked if `LockoutEnd` is set and in the future
   - Shows remaining lockout time in error message
4. **Password Verification**: BCrypt verification against stored hash
5. **Failed Attempt Tracking**:
   - Increment `FailedLoginAttempts` on wrong password
   - Lock account for 15 minutes after 5 failed attempts
   - Reset counter to 0 on successful login
6. **Remember Me**:
   - Standard login: 24-hour token (configurable)
   - Remember Me: 720-hour (30-day) token
7. **Security**: Generic error messages to prevent user enumeration

### Account Lockout

The account lockout mechanism protects against brute-force attacks:

- **Trigger**: 5 failed login attempts
- **Duration**: 15 minutes
- **Behavior**:
  - Login attempts during lockout return remaining time
  - Lockout automatically expires after duration
  - Failed attempts reset on successful login
- **User Feedback**: Clear error messages with countdown timer

### JWT Token Generation

Tokens are signed using HS256 algorithm and include:

**Claims:**
- `sub` - User ID (GUID)
- `email` - User email address
- `jti` - Unique token ID (GUID)
- `iat` - Issued at timestamp

**Configuration:**
- **Signing Key**: Minimum 32 characters (configured in API)
- **Issuer**: Identifies the token issuer
- **Audience**: Identifies intended token recipients
- **Expiry**: Configurable (24h standard, 720h Remember Me)

## Password Security

### BCrypt Hashing

The service uses BCrypt.Net-Next for password hashing:

```csharp
// Hash password during registration
string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

// Verify password during login
bool isValid = BCrypt.Net.BCrypt.Verify(password, passwordHash);
```

**Benefits:**
- Automatic salt generation (no need to store salt separately)
- Adaptive hashing (computationally expensive to slow down attacks)
- One-way function (cannot reverse hash to get password)
- Industry-standard algorithm

**Work Factor:** BCrypt uses default work factor of 11 (2^11 iterations), providing good security while maintaining acceptable performance.

## Error Handling

Services return `ApiResponse<T>` objects with consistent structure:

### Success Response
```csharp
return ApiResponse<LoginResponse>.SuccessResponse(
    data: loginResponse,
    message: "User logged in successfully"
);
```

### Error Response
```csharp
return ApiResponse<LoginResponse>.ErrorResponse(
    message: "Invalid email or password",
    errors: new List<string> { "The email or password you entered is incorrect" }
);
```

### Exception Handling
```csharp
try
{
    // Business logic
}
catch (Exception ex)
{
    return ApiResponse<T>.ErrorResponse(
        "An error occurred during operation",
        new List<string> { ex.Message }
    );
}
```

## Security Considerations

### User Enumeration Prevention

The service prevents attackers from determining which emails are registered:

- **Same Error Message**: Invalid credentials return same message whether email exists or not
- **Timing Attacks**: BCrypt verification runs even for non-existent users (timing parity)
- **Generic Messages**: Never reveal "email not found" vs "wrong password"

Example:
```csharp
// Instead of: "Email not found" or "Wrong password"
// Always use: "Invalid email or password"
```

### Account Lockout Security

- **Per-User Lockout**: Each user has independent lockout state
- **Temporary Duration**: 15 minutes balances security and usability
- **Clear Communication**: Users informed of lockout and remaining time
- **Automatic Expiry**: No manual intervention required

### Token Security

- **Signed Tokens**: HMAC-SHA256 signature prevents tampering
- **Time-Limited**: All tokens have expiration
- **Unique IDs**: Each token has unique identifier (`jti` claim)
- **Secure Secrets**: Signing keys must be 32+ characters

## Dependencies

### NuGet Packages

```xml
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.11" />
<PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="8.3.1" />
```

### Project References

- **BakersMate.Data** - Database access
- **BakersMate.Domain** - Entities, DTOs, and interfaces

## Testing

### Unit Testing Approach

When adding unit tests (future), mock the following:

```csharp
// Mock DbContext
Mock<BakersMateDbContext> mockContext = new Mock<BakersMateDbContext>();

// Test service with mocked dependencies
var service = new AuthService(
    mockContext.Object,
    jwtSecret: "test-secret-key-32-characters-long",
    jwtIssuer: "TestIssuer",
    jwtAudience: "TestAudience",
    jwtExpiryHours: 24
);
```

### Test Scenarios to Cover

**Registration:**
- ✓ Successful registration
- ✓ Duplicate email rejection
- ✓ Password hashing verification
- ✓ Token generation

**Login:**
- ✓ Successful login with valid credentials
- ✓ Failed login with wrong password
- ✓ Failed login with non-existent email
- ✓ Account lockout after 5 failures
- ✓ Login blocked during lockout
- ✓ Lockout expiry
- ✓ Failed attempts reset on success
- ✓ Inactive account rejection
- ✓ Remember Me token expiry

**Security:**
- ✓ User enumeration prevention
- ✓ Generic error messages
- ✓ Password not exposed in logs/responses
- ✓ Token signature validation

## Adding New Services

When creating a new service:

1. **Define interface** in `BakersMate.Domain/Interfaces/`
   ```csharp
   public interface IYourService
   {
       Task<ApiResponse<YourResponse>> YourMethodAsync(YourRequest request);
   }
   ```

2. **Implement service** in `BakersMate.Core/Services/`
   ```csharp
   public class YourService : IYourService
   {
       private readonly BakersMateDbContext _context;

       public YourService(BakersMateDbContext context)
       {
           _context = context;
       }

       public async Task<ApiResponse<YourResponse>> YourMethodAsync(YourRequest request)
       {
           try
           {
               // Business logic here
               return ApiResponse<YourResponse>.SuccessResponse(data, message);
           }
           catch (Exception ex)
           {
               return ApiResponse<YourResponse>.ErrorResponse(message, errors);
           }
       }
   }
   ```

3. **Register in DI** in `BakersMate.Api/Program.cs`
   ```csharp
   services.AddScoped<IYourService, YourService>();
   ```

## Best Practices

### Service Design

1. **Single Responsibility**: Each service handles one business domain
2. **Interface-Based**: All services implement interfaces for testability
3. **Async Operations**: Use async/await for all I/O operations
4. **Error Handling**: Catch exceptions and return ApiResponse
5. **Logging**: Log important operations and errors
6. **Transactions**: Use transactions for multi-step operations

### Security

1. **Never Log Passwords**: Don't log passwords or tokens
2. **Hash Immediately**: Hash passwords as soon as received
3. **Validate Input**: Check for null/empty before processing
4. **Use Parameterized Queries**: EF Core handles this automatically
5. **Secure Defaults**: Default to most secure settings

### Performance

1. **Async All The Way**: Don't block async operations
2. **Minimize Database Calls**: Use eager loading where appropriate
3. **Cache Static Data**: Cache data that doesn't change often
4. **Pagination**: Return paginated results for large datasets

## Configuration

Services receive configuration through constructor injection:

```csharp
public AuthService(
    BakersMateDbContext context,
    string jwtSecret,        // From configuration
    string jwtIssuer,        // From configuration
    string jwtAudience,      // From configuration
    int jwtExpiryHours)      // From configuration
{
    _context = context;
    _jwtSecret = jwtSecret;
    _jwtIssuer = jwtIssuer;
    _jwtAudience = jwtAudience;
    _jwtExpiryHours = jwtExpiryHours;
}
```

Configuration values come from `BakersMate.Api/Program.cs`:
```csharp
services.AddScoped<IAuthService>(sp =>
{
    var dbContext = sp.GetRequiredService<BakersMateDbContext>();
    var jwtSecret = configuration["Jwt:Secret"] ?? "DefaultSecret";
    var jwtIssuer = configuration["Jwt:Issuer"] ?? "DefaultIssuer";
    var jwtAudience = configuration["Jwt:Audience"] ?? "DefaultAudience";
    var jwtExpiryHours = int.Parse(configuration["Jwt:ExpiryHours"] ?? "24");

    return new AuthService(dbContext, jwtSecret, jwtIssuer, jwtAudience, jwtExpiryHours);
});
```

## Future Enhancements

Planned additions to the Core layer:

- **Email Service**: Send confirmation and notification emails
- **Order Service**: Manage baking orders
- **Schedule Service**: Generate baking schedules
- **Product Service**: Manage product templates
- **Task Service**: Track task completion
- **Refresh Token Service**: Long-lived refresh tokens
- **Password Reset Service**: Secure password reset flow

## Related Documentation

- [Source README](../README.md) - Overall architecture
- [Main README](../../README.md) - Getting started guide
- [BakersMate.Api](../BakersMate.Api/README.md) - API layer
- [BakersMate.Data](../BakersMate.Data/README.md) - Data access layer
- [BakersMate.Domain](../BakersMate.Domain/README.md) - Domain models

## Support

For questions about business logic implementation or service design, refer to the main documentation or review the existing service implementations.
