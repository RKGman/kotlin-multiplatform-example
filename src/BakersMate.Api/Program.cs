using BakersMate.Api.Validators;
using BakersMate.Core.Services;
using BakersMate.Data;
using BakersMate.Domain.DTOs;
using BakersMate.Domain.Interfaces;
using FluentValidation;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using System.Text.Json.Serialization;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        var configuration = context.Configuration;

        // Configure JSON serialization to use camelCase
        services.Configure<JsonSerializerOptions>(options =>
        {
            options.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            options.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.PropertyNameCaseInsensitive = true;
        });

        // Configure Entity Framework with SQL Server
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=(localdb)\\mssqllocaldb;Database=BakersMateDb;Trusted_Connection=True;MultipleActiveResultSets=true";

        services.AddDbContext<BakersMateDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Register services
        services.AddScoped<IAuthService>(sp =>
        {
            var dbContext = sp.GetRequiredService<BakersMateDbContext>();
            var jwtSecret = configuration["Jwt:Secret"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
            var jwtIssuer = configuration["Jwt:Issuer"] ?? "BakersMateApi";
            var jwtAudience = configuration["Jwt:Audience"] ?? "BakersMateClient";
            var jwtExpiryHours = int.Parse(configuration["Jwt:ExpiryHours"] ?? "24");

            return new AuthService(dbContext, jwtSecret, jwtIssuer, jwtAudience, jwtExpiryHours);
        });

        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IScheduleCalculator, ScheduleCalculator>();
        services.AddScoped<IUserCapacityService, UserCapacityService>();

        // Register validators
        services.AddScoped<IValidator<RegisterRequest>, RegisterRequestValidator>();
        services.AddScoped<IValidator<LoginRequest>, LoginRequestValidator>();
        services.AddScoped<IValidator<ForgotPasswordRequest>, ForgotPasswordRequestValidator>();
        services.AddScoped<IValidator<ResetPasswordRequest>, ResetPasswordRequestValidator>();
        services.AddScoped<IValidator<UserCapacityRequest>, UserCapacityRequestValidator>();

        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();
    })
    .Build();

host.Run();
