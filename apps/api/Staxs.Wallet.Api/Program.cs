
using DotNetEnv;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Staxs.Wallet.Api.Middleware;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using System.Security.Claims;
using System.Text;

// Load environment variables from .env file if it exists
var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if (File.Exists(envPath))
{
    Env.Load(envPath);
    Console.WriteLine($"Loaded .env file from: {envPath}");
    Console.WriteLine($"COINGECKO_API_KEY loaded: {!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("COINGECKO_API_KEY"))}");
}
else
{
    Console.WriteLine($"No .env file found at: {envPath}");
}

var builder = WebApplication.CreateBuilder(args);

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Information);

// Configure port for Railway deployment
var appPort = Environment.GetEnvironmentVariable("PORT") ?? "5200";
builder.WebHost.UseUrls($"http://0.0.0.0:{appPort}");

// Add services to the container
builder.Services.AddControllers();

// Configure Entity Framework
if (builder.Environment.IsEnvironment("Testing"))
{
    // Use InMemory database for testing
    var testDbName = Environment.GetEnvironmentVariable("TEST_DB_NAME") ?? "TestDb";
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseInMemoryDatabase(testDbName));
}
else
{
    // First try to use Railway's DATABASE_URL if available
    var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");
    
    if (string.IsNullOrEmpty(connectionString))
    {
        // Fallback to building connection string from individual environment variables
        var host = Environment.GetEnvironmentVariable("POSTGRES_HOST") ?? "localhost";
        var port = Environment.GetEnvironmentVariable("POSTGRES_PORT") ?? "5432";
        var database = Environment.GetEnvironmentVariable("POSTGRES_DB") ?? "staxs_wallet_dev";
        var username = Environment.GetEnvironmentVariable("POSTGRES_USER") ?? "staxs_user";
        var password = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD") ?? "testpass";
        
        connectionString = $"Host={host};Port={port};Database={database};Username={username};Password={password}";
    }
    else
    {
        // Convert PostgreSQL URL format to Npgsql connection string format if needed
        // Railway provides: postgresql://user:password@host:port/database
        // Npgsql expects: Host=host;Port=port;Database=database;Username=user;Password=password
        if (connectionString.StartsWith("postgresql://") || connectionString.StartsWith("postgres://"))
        {
            var uri = new Uri(connectionString);
            var userInfo = uri.UserInfo.Split(':', 2);
            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.Port > 0 ? uri.Port : 5432,
                Database = uri.LocalPath.TrimStart('/'),
                Username = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : string.Empty,
                Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty
            };

            foreach (var queryPart in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                var segments = queryPart.Split('=', 2);
                var key = Uri.UnescapeDataString(segments[0]).ToLowerInvariant();
                var value = segments.Length > 1 ? Uri.UnescapeDataString(segments[1]) : string.Empty;

                switch (key)
                {
                    case "sslmode":
                        if (Enum.TryParse<SslMode>(value, true, out var sslMode))
                        {
                            builder.SslMode = sslMode;
                        }
                        break;
                    case "trustservercertificate":
                    case "trust_server_certificate":
                        if (bool.TryParse(value, out var trustServerCertificate))
                        {
                            builder.TrustServerCertificate = trustServerCertificate;
                        }
                        break;
                    case "pooling":
                        if (bool.TryParse(value, out var pooling))
                        {
                            builder.Pooling = pooling;
                        }
                        break;
                    case "timeout":
                        if (int.TryParse(value, out var timeout))
                        {
                            builder.Timeout = timeout;
                        }
                        break;
                    case "commandtimeout":
                    case "command_timeout":
                        if (int.TryParse(value, out var commandTimeout))
                        {
                            builder.CommandTimeout = commandTimeout;
                        }
                        break;
                }
            }

            connectionString = builder.ConnectionString;
        }
    }
    
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connectionString, b => b.MigrationsAssembly("Staxs.Wallet.Api")));
}

// Configure JWT Authentication
var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") ?? throw new InvalidOperationException("JWT_SECRET_KEY environment variable is required");
var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "StaxsWallet";
var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "StaxsWalletUsers";
var expiresInMinutes = int.Parse(Environment.GetEnvironmentVariable("JWT_EXPIRES_IN_MINUTES") ?? "60");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            NameClaimType = ClaimTypes.NameIdentifier
        };
    });

builder.Services.AddAuthorization();

// Configure Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Title = "Staxs Wallet API", 
        Version = "v1",
        Description = "Public API Documentation for Staxs Wallet"
    });
});

// Register FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<Staxs.Wallet.Application.DTOs.Auth.RegisterRequest>();

// Register HttpClient for CoinGecko
builder.Services.AddHttpClient<CoinGeckoService>();

// Register application services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IWalletService, WalletService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ISeedService, SeedService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IConversionService, ConversionService>();
builder.Services.AddScoped<ICoinGeckoService, CoinGeckoService>();
builder.Services.AddScoped<IPriceService, PriceService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IInactiveAccountService, InactiveAccountService>();
if (!builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddHostedService<InactiveAccountMonitorService>();
}

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var corsOrigins = Environment.GetEnvironmentVariable("CORS_ORIGINS")?.Split(',') 
            ?? new[] { "https://wallet.staxs.dev", "https://staxs.dev", "http://localhost:5173", "https://localhost:5173" };
        
        policy.WithOrigins(corsOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Add health checks
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configure the HTTP request pipeline
app.UseGlobalExceptionHandler();

// Enable Swagger BEFORE other middleware 
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Staxs Wallet API v1");
    c.RoutePrefix = "swagger"; // Swagger UI available at /swagger
    c.DocumentTitle = "Staxs Wallet API Documentation";
    c.DefaultModelsExpandDepth(-1);
    c.DisplayRequestDuration();
    c.EnableDeepLinking();
    c.EnableFilter();
    c.ShowExtensions();
});

app.UseHttpsRedirection();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    
    if (app.Environment.IsEnvironment("Testing"))
    {
        // For InMemory database, ensure it's created
        await context.Database.EnsureCreatedAsync();
    }
    else
    {
        // For relational databases, run migrations
        await context.Database.MigrateAsync();
    }
    
    var seedService = scope.ServiceProvider.GetRequiredService<ISeedService>();
    await seedService.SeedDataAsync();
}

app.Run();
