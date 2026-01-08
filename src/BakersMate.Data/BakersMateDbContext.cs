using BakersMate.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BakersMate.Data;

public class BakersMateDbContext : DbContext
{
    public BakersMateDbContext(DbContextOptions<BakersMateDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<BlacklistedToken> BlacklistedTokens { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<ProductStep> ProductSteps { get; set; } = null!;
    public DbSet<Ingredient> Ingredients { get; set; } = null!;
    public DbSet<ProductIngredient> ProductIngredients { get; set; } = null!;
    public DbSet<UserCapacity> UserCapacities { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure User entity
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.HasIndex(e => e.Email)
                .IsUnique();

            entity.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.CreatedDate)
                .IsRequired();

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.IsEmailConfirmed)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.FailedLoginAttempts)
                .IsRequired()
                .HasDefaultValue(0);

            entity.Property(e => e.BakeryName)
                .HasMaxLength(200);

            entity.Property(e => e.FermentationSpeed)
                .HasMaxLength(20);
        });

        // Configure BlacklistedToken entity
        modelBuilder.Entity<BlacklistedToken>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TokenJti)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(e => e.TokenJti)
                .IsUnique();

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.BlacklistedAt)
                .IsRequired();

            entity.Property(e => e.ExpiresAt)
                .IsRequired();

            // Index on ExpiresAt for efficient cleanup of expired tokens
            entity.HasIndex(e => e.ExpiresAt);
        });

        // Configure Order entity
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.CustomerName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.CustomerPhone)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.CustomerEmail)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.ProductType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Quantity)
                .IsRequired();

            entity.Property(e => e.RequestedDeliveryDate)
                .IsRequired();

            entity.Property(e => e.EstimatedStartDate)
                .IsRequired();

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<string>(); // Store enum as string in database

            entity.Property(e => e.Notes)
                .HasMaxLength(1000);

            entity.Property(e => e.CreatedDate)
                .IsRequired();

            entity.Property(e => e.UpdatedDate)
                .IsRequired();

            // Foreign key relationships
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Product)
                .WithMany(p => p.Orders)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict) // Prevent deletion of products with orders
                .IsRequired(false); // Optional during transition period

            // Indexes for common queries
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.RequestedDeliveryDate);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => new { e.UserId, e.RequestedDeliveryDate });
        });

        // Configure Product entity
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.ProductName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(1000);

            entity.Property(e => e.Category)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.YieldDescription)
                .HasMaxLength(100);

            entity.Property(e => e.DefaultBatchCapacity)
                .IsRequired()
                .HasDefaultValue(1);

            entity.Property(e => e.IsSystemTemplate)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedDate)
                .IsRequired();

            entity.Property(e => e.UpdatedDate)
                .IsRequired();

            // Foreign key relationship
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => new { e.UserId, e.IsActive });
        });

        // Configure ProductStep entity
        modelBuilder.Entity<ProductStep>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ProductId)
                .IsRequired();

            entity.Property(e => e.StepOrder)
                .IsRequired();

            entity.Property(e => e.StepName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.DurationHours)
                .IsRequired()
                .HasDefaultValue(0);

            entity.Property(e => e.DurationMinutes)
                .IsRequired()
                .HasDefaultValue(0);

            entity.Property(e => e.IsActiveWork)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.TemperatureMin)
                .HasPrecision(5, 2);

            entity.Property(e => e.TemperatureMax)
                .HasPrecision(5, 2);

            entity.Property(e => e.EquipmentNeeded)
                .HasMaxLength(200);

            entity.Property(e => e.Instructions)
                .HasMaxLength(2000);

            entity.Property(e => e.CreatedDate)
                .IsRequired();

            entity.Property(e => e.UpdatedDate)
                .IsRequired();

            // Foreign key relationships
            entity.HasOne(e => e.Product)
                .WithMany(p => p.Steps)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.DependsOnStep)
                .WithMany()
                .HasForeignKey(e => e.DependsOnStepId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => new { e.ProductId, e.StepOrder });
        });

        // Configure Ingredient entity
        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.IngredientName)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Category)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.DefaultUnit)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.IsSystemIngredient)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedDate)
                .IsRequired();

            // Indexes
            entity.HasIndex(e => e.IngredientName);
            entity.HasIndex(e => e.Category);
        });

        // Configure ProductIngredient entity
        modelBuilder.Entity<ProductIngredient>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.ProductId)
                .IsRequired();

            entity.Property(e => e.IngredientId)
                .IsRequired();

            entity.Property(e => e.CustomIngredientName)
                .HasMaxLength(200);

            entity.Property(e => e.QuantityPerYield)
                .IsRequired()
                .HasPrecision(10, 3);

            entity.Property(e => e.Unit)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.BakersPercentage)
                .HasPrecision(6, 2);

            entity.Property(e => e.Category)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.SortOrder)
                .IsRequired()
                .HasDefaultValue(0);

            entity.Property(e => e.IsKeyIngredient)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.Notes)
                .HasMaxLength(500);

            entity.Property(e => e.CreatedDate)
                .IsRequired();

            entity.Property(e => e.UpdatedDate)
                .IsRequired();

            // Foreign key relationships
            entity.HasOne(e => e.Product)
                .WithMany(p => p.Ingredients)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Ingredient)
                .WithMany(i => i.ProductIngredients)
                .HasForeignKey(e => e.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            entity.HasIndex(e => e.ProductId);
            entity.HasIndex(e => new { e.ProductId, e.SortOrder });
        });

        // Configure UserCapacity entity
        modelBuilder.Entity<UserCapacity>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.WorkingDays)
                .IsRequired()
                .HasMaxLength(50); // Enough for "Mon,Tue,Wed,Thu,Fri,Sat,Sun"

            entity.Property(e => e.WorkingHoursStart)
                .IsRequired();

            entity.Property(e => e.WorkingHoursEnd)
                .IsRequired();

            entity.Property(e => e.MaxActiveWorkHoursPerDay)
                .IsRequired()
                .HasPrecision(4, 2); // Allows values like 12.50

            entity.Property(e => e.NumberOfOvens)
                .IsRequired()
                .HasDefaultValue(1);

            entity.Property(e => e.OvenCapacity)
                .IsRequired()
                .HasDefaultValue(2);

            entity.Property(e => e.NumberOfMixingBowls)
                .IsRequired()
                .HasDefaultValue(2);

            entity.Property(e => e.NumberOfProofingBaskets)
                .IsRequired()
                .HasDefaultValue(4);

            entity.Property(e => e.CreatedDate)
                .IsRequired();

            entity.Property(e => e.UpdatedDate)
                .IsRequired();

            // Foreign key relationship
            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique index on UserId (one capacity config per user)
            entity.HasIndex(e => e.UserId)
                .IsUnique();
        });
    }
}
