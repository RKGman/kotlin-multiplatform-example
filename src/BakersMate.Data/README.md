# BakersMate.Data

The data access layer for BakersMate, built with Entity Framework Core. This project contains the database context, entity configurations, and migrations for managing the SQL database.

For general project information, see the [main README](../../README.md) or the [source README](../README.md).

## Purpose

This project serves as the **data access layer** of the application, responsible for:

- Database context configuration (DbContext)
- Entity relationship mapping
- Database migrations (schema versioning)
- Database seeding (initial data)
- Query execution via Entity Framework Core
- Connection string management

## Project Structure

```
BakersMate.Data/
├── Migrations/
│   ├── 20241216000000_InitialCreate.cs
│   ├── 20241216000000_InitialCreate.Designer.cs
│   └── BakersMateDbContextModelSnapshot.cs
├── BakersMateDbContext.cs
└── BakersMate.Data.csproj
```

## Key Components

### BakersMateDbContext

The main database context class that inherits from `DbContext`.

**Location:** `BakersMateDbContext.cs`

**DbSets:**
```csharp
public DbSet<User> Users { get; set; }
// Future entities will be added here
```

**Configuration:**
- Entity configurations defined in `OnModelCreating`
- Indexes for performance optimization
- Unique constraints
- Default values
- Required fields
- Max lengths

### Entity Configuration

Entity configurations are defined in `OnModelCreating` method:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    // User entity configuration
    modelBuilder.Entity<User>(entity =>
    {
        // Primary key
        entity.HasKey(e => e.UserId);

        // Unique constraint on email
        entity.HasIndex(e => e.Email).IsUnique();

        // Required fields
        entity.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(256);

        entity.Property(e => e.PasswordHash)
            .IsRequired();

        // Default values
        entity.Property(e => e.IsActive)
            .HasDefaultValue(true);

        entity.Property(e => e.FailedLoginAttempts)
            .HasDefaultValue(0);
    });
}
```

## Database Schema

### Users Table

| Column Name | Type | Constraints | Description |
|------------|------|-------------|-------------|
| UserId | UNIQUEIDENTIFIER | PRIMARY KEY | User's unique identifier |
| Email | NVARCHAR(256) | UNIQUE, NOT NULL | User's email address |
| PasswordHash | NVARCHAR(MAX) | NOT NULL | BCrypt hashed password |
| CreatedDate | DATETIME2 | NOT NULL | Account creation timestamp |
| UpdatedDate | DATETIME2 | NULL | Last update timestamp |
| IsEmailConfirmed | BIT | NOT NULL, DEFAULT 0 | Email confirmation status |
| EmailConfirmationToken | NVARCHAR(MAX) | NULL | Email confirmation token |
| PasswordResetToken | NVARCHAR(MAX) | NULL | Password reset token |
| PasswordResetTokenExpiry | DATETIME2 | NULL | Reset token expiration |
| FailedLoginAttempts | INT | NOT NULL, DEFAULT 0 | Failed login counter |
| LockoutEnd | DATETIME2 | NULL | Account lockout expiration |
| IsActive | BIT | NOT NULL, DEFAULT 1 | Account active status |
| BakeryName | NVARCHAR(MAX) | NULL | User's bakery name |
| FermentationSpeed | NVARCHAR(50) | NULL | Fast, Normal, or Slow |
| MaxLoavesPerDay | INT | NULL | Maximum daily production |

**Indexes:**
- Primary Key on `UserId`
- Unique Index on `Email`

## Working with Migrations

Migrations track changes to the database schema over time, allowing version control of your database structure.

### Prerequisites

Install EF Core tools globally:
```bash
dotnet tool install --global dotnet-ef
```

Or update if already installed:
```bash
dotnet tool update --global dotnet-ef
```

### Creating Migrations

Always run migration commands from the `BakersMate.Data` directory:

```bash
cd src/BakersMate.Data

# Create a new migration
dotnet ef migrations add MigrationName --startup-project ../BakersMate.Api

# Examples:
dotnet ef migrations add AddOrdersTable --startup-project ../BakersMate.Api
dotnet ef migrations add AddProductTable --startup-project ../BakersMate.Api
```

**Why specify startup project?**
The startup project (`BakersMate.Api`) contains the connection string configuration in `local.settings.json` or `Program.cs`.

### Applying Migrations

```bash
# Apply all pending migrations to the database
dotnet ef database update --startup-project ../BakersMate.Api

# Apply migrations up to a specific migration
dotnet ef database update MigrationName --startup-project ../BakersMate.Api

# Roll back to previous migration
dotnet ef database update PreviousMigrationName --startup-project ../BakersMate.Api

# Roll back all migrations (empty database)
dotnet ef database update 0 --startup-project ../BakersMate.Api
```

### Managing Migrations

```bash
# List all migrations
dotnet ef migrations list --startup-project ../BakersMate.Api

# Remove last migration (only if not applied to database)
dotnet ef migrations remove --startup-project ../BakersMate.Api

# Generate SQL script for a migration
dotnet ef migrations script --startup-project ../BakersMate.Api

# Generate SQL script for specific range
dotnet ef migrations script FromMigration ToMigration --startup-project ../BakersMate.Api
```

### Migration Files

Each migration creates three files:

1. **YYYYMMDDHHmmss_MigrationName.cs** - Migration operations (Up/Down methods)
2. **YYYYMMDDHHmmss_MigrationName.Designer.cs** - Migration metadata
3. **BakersMateDbContextModelSnapshot.cs** - Current model snapshot (updated)

Example migration:
```csharp
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Create tables, add columns, etc.
        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                UserId = table.Column<Guid>(nullable: false),
                Email = table.Column<string>(maxLength: 256, nullable: false),
                // ... other columns
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.UserId);
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Reverse the changes
        migrationBuilder.DropTable(name: "Users");
    }
}
```

## Database Operations

### Connection Strings

Development:
```json
"Server=(localdb)\\mssqllocaldb;Database=BakersMateDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

Production (Azure SQL):
```json
"Server=tcp:yourserver.database.windows.net,1433;Database=BakersMateDb;User ID=yourusername;Password=yourpassword;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

### Database Creation

```bash
# Create database and apply all migrations
dotnet ef database update --startup-project ../BakersMate.Api

# Drop and recreate database (WARNING: destroys data)
dotnet ef database drop --startup-project ../BakersMate.Api
dotnet ef database update --startup-project ../BakersMate.Api
```

### Database Information

```bash
# View DbContext information
dotnet ef dbcontext info --startup-project ../BakersMate.Api

# Generate SQL script to create entire database
dotnet ef dbcontext script --startup-project ../BakersMate.Api
```

## Querying Data

Services in `BakersMate.Core` use the DbContext to query data:

### Basic Queries

```csharp
// Find by primary key
var user = await _context.Users.FindAsync(userId);

// Query with condition
var user = await _context.Users
    .FirstOrDefaultAsync(u => u.Email == email);

// Get multiple records
var users = await _context.Users
    .Where(u => u.IsActive)
    .ToListAsync();
```

### Advanced Queries

```csharp
// Include related entities (when relationships exist)
var user = await _context.Users
    .Include(u => u.Orders)
    .FirstOrDefaultAsync(u => u.UserId == userId);

// Projection
var userEmails = await _context.Users
    .Where(u => u.IsActive)
    .Select(u => u.Email)
    .ToListAsync();

// Ordering
var users = await _context.Users
    .OrderBy(u => u.CreatedDate)
    .ToListAsync();
```

### Modifying Data

```csharp
// Add new entity
var user = new User { /* properties */ };
_context.Users.Add(user);
await _context.SaveChangesAsync();

// Update existing entity
var user = await _context.Users.FindAsync(userId);
user.Email = "newemail@example.com";
user.UpdatedDate = DateTime.UtcNow;
await _context.SaveChangesAsync();

// Delete entity
var user = await _context.Users.FindAsync(userId);
_context.Users.Remove(user);
await _context.SaveChangesAsync();
```

## Best Practices

### Migration Best Practices

1. **Descriptive Names**: Use clear migration names (e.g., `AddOrderTable`, not `Update1`)
2. **Small Increments**: Create focused migrations for specific changes
3. **Test Rollback**: Verify Down() method works before deploying
4. **Idempotent Scripts**: Ensure scripts can run multiple times safely
5. **Backup Production**: Always backup before applying migrations to production

### Query Best Practices

1. **Async Operations**: Always use async methods (FindAsync, ToListAsync, etc.)
2. **Explicit Loading**: Use `.Include()` to eagerly load related entities
3. **Projection**: Use `.Select()` to retrieve only needed columns
4. **No Tracking**: Use `.AsNoTracking()` for read-only queries
5. **Parameterization**: EF Core automatically parameterizes queries (SQL injection safe)

### Performance Optimization

```csharp
// Good: AsNoTracking for read-only queries
var users = await _context.Users
    .AsNoTracking()
    .Where(u => u.IsActive)
    .ToListAsync();

// Good: Only select needed properties
var userEmails = await _context.Users
    .Where(u => u.IsActive)
    .Select(u => new { u.UserId, u.Email })
    .ToListAsync();

// Avoid: Loading entire object when not needed
var users = await _context.Users.ToListAsync(); // Loads everything
```

### Transaction Handling

```csharp
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    // Multiple operations
    _context.Users.Add(user);
    await _context.SaveChangesAsync();

    _context.Orders.Add(order);
    await _context.SaveChangesAsync();

    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

## Adding New Entities

When adding a new entity:

1. **Create Entity** in `BakersMate.Domain/Entities/`
   ```csharp
   public class Order
   {
       public Guid OrderId { get; set; }
       public Guid UserId { get; set; }
       public DateTime OrderDate { get; set; }
       // ... other properties
   }
   ```

2. **Add DbSet** to `BakersMateDbContext.cs`
   ```csharp
   public DbSet<Order> Orders { get; set; }
   ```

3. **Configure Entity** in `OnModelCreating`
   ```csharp
   modelBuilder.Entity<Order>(entity =>
   {
       entity.HasKey(e => e.OrderId);
       entity.Property(e => e.OrderDate).IsRequired();
       // ... other configurations
   });
   ```

4. **Create Migration**
   ```bash
   dotnet ef migrations add AddOrdersTable --startup-project ../BakersMate.Api
   ```

5. **Apply Migration**
   ```bash
   dotnet ef database update --startup-project ../BakersMate.Api
   ```

## Dependencies

### NuGet Packages

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.11" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.11" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.11">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
```

### Project References

- **BakersMate.Domain** - Entity definitions

## Troubleshooting

### Common Issues

**"No migrations configuration type was found"**
- Ensure you're running commands from `BakersMate.Data` directory
- Specify `--startup-project ../BakersMate.Api`

**"Unable to create an object of type 'BakersMateDbContext'"**
- Connection string not found in startup project
- Verify `local.settings.json` exists and has ConnectionStrings section

**"There is already an object named 'Users' in the database"**
- Migration already applied manually or by another process
- Use `dotnet ef migrations list` to check status
- Consider using `--force` flag or dropping/recreating database

**"The migration 'XXX' has already been applied to the database"**
- Migration already applied; no action needed
- To modify, create a new migration with changes

### Database Reset

To completely reset the database (destroys all data):

```bash
# Drop database
dotnet ef database drop --force --startup-project ../BakersMate.Api

# Recreate and apply migrations
dotnet ef database update --startup-project ../BakersMate.Api
```

## Testing

### Integration Testing

When writing integration tests:

```csharp
// Use in-memory database for testing
var options = new DbContextOptionsBuilder<BakersMateDbContext>()
    .UseInMemoryDatabase(databaseName: "TestDatabase")
    .Options;

using var context = new BakersMateDbContext(options);

// Test database operations
context.Users.Add(new User { /* properties */ });
await context.SaveChangesAsync();

var user = await context.Users.FirstOrDefaultAsync();
Assert.NotNull(user);
```

## Future Enhancements

Planned additions to the Data layer:

- **Orders Table**: Store customer orders
- **Products Table**: Product templates (e.g., Sourdough Loaf)
- **Schedules Table**: Generated baking schedules
- **Tasks Table**: Individual baking tasks
- **Relationships**: Foreign keys between tables
- **Indexes**: Performance optimization for common queries
- **Stored Procedures**: Complex query optimization
- **Views**: Simplified data access patterns

## Related Documentation

- [Source README](../README.md) - Overall architecture
- [Main README](../../README.md) - Getting started guide
- [BakersMate.Api](../BakersMate.Api/README.md) - API layer
- [BakersMate.Core](../BakersMate.Core/README.md) - Business logic layer
- [BakersMate.Domain](../BakersMate.Domain/README.md) - Domain models
- [EF Core Documentation](https://docs.microsoft.com/ef/core/) - Official EF Core docs

## Support

For questions about database operations, migrations, or Entity Framework Core, refer to the official EF Core documentation or the main project documentation.
