using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Staxs.Wallet.Application.DTOs.Auth;
using Staxs.Wallet.Infrastructure.Data;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace Staxs.Wallet.Tests.Integration;

public class AuthIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly AppDbContext _context;

    public AuthIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database for testing
                services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}");
                });
            });
        });

        _client = _factory.CreateClient();
        
        // Get the test database context
        using var scope = _factory.Services.CreateScope();
        _context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        _context.Database.EnsureCreated();
    }

    [Fact]
    public async Task Register_WithValidData_ShouldReturnSuccessAndCreateUser()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "integration@test.com",
            Username = "integrationuser",
            Password = "IntegrationTest123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        var authResponse = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        authResponse.Should().NotBeNull();
        authResponse!.Token.Should().NotBeNullOrEmpty();
        authResponse.User.Email.Should().Be(request.Email);
        authResponse.User.Username.Should().Be(request.Username);
        authResponse.User.Role.Should().Be("User");

        // Verify user was created in database
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userInDb = await context.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        userInDb.Should().NotBeNull();

        // Verify wallet accounts were created
        var walletAccounts = await context.WalletAccounts
            .Where(wa => wa.UserId == userInDb!.Id)
            .ToListAsync();
        walletAccounts.Should().HaveCount(3);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturnBadRequest()
    {
        // Arrange - First registration
        var firstRequest = new RegisterRequest
        {
            Email = "duplicate@test.com",
            Username = "firstuser",
            Password = "Password123!"
        };
        await _client.PostAsJsonAsync("/api/auth/register", firstRequest);

        // Second registration with same email
        var duplicateRequest = new RegisterRequest
        {
            Email = "duplicate@test.com", // Same email
            Username = "seconduser",
            Password = "Password123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", duplicateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("User with this email already exists");
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange - Register a user first
        var registerRequest = new RegisterRequest
        {
            Email = "login@test.com",
            Username = "loginuser",
            Password = "LoginTest123!"
        };
        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var loginRequest = new LoginRequest
        {
            Email = "login@test.com",
            Password = "LoginTest123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        var authResponse = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        authResponse.Should().NotBeNull();
        authResponse!.Token.Should().NotBeNullOrEmpty();
        authResponse.User.Email.Should().Be(loginRequest.Email);
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "nonexistent@test.com",
            Password = "WrongPassword123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("Invalid email or password");
    }

    [Fact]
    public async Task GetMe_WithValidToken_ShouldReturnUserProfile()
    {
        // Arrange - Register and login to get token
        var registerRequest = new RegisterRequest
        {
            Email = "profile@test.com",
            Username = "profileuser",
            Password = "ProfileTest123!"
        };
        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var loginRequest = new LoginRequest
        {
            Email = "profile@test.com",
            Password = "ProfileTest123!"
        };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var authResponse = JsonSerializer.Deserialize<AuthResponse>(loginContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Set authorization header
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResponse!.Token);

        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        var profile = JsonSerializer.Deserialize<UserProfileDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        profile.Should().NotBeNull();
        profile!.Email.Should().Be("profile@test.com");
        profile.Username.Should().Be("profileuser");
        profile.Role.Should().Be("User");
        profile.Status.Should().Be("Active");
        profile.IsFrozen.Should().BeFalse();
    }

    [Fact]
    public async Task GetMe_WithoutToken_ShouldReturnUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMe_WithInvalidToken_ShouldReturnUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid-token");

        // Act
        var response = await _client.GetAsync("/api/auth/me");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Dashboard_WithValidToken_ShouldReturnDashboardData()
    {
        // Arrange - Register and login to get token
        var registerRequest = new RegisterRequest
        {
            Email = "dashboard@test.com",
            Username = "dashboarduser",
            Password = "DashboardTest123!"
        };
        await _client.PostAsJsonAsync("/api/auth/register", registerRequest);

        var loginRequest = new LoginRequest
        {
            Email = "dashboard@test.com",
            Password = "DashboardTest123!"
        };
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", loginRequest);
        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var authResponse = JsonSerializer.Deserialize<AuthResponse>(loginContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Set authorization header
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", authResponse!.Token);

        // Act
        var response = await _client.GetAsync("/api/dashboard");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var responseContent = await response.Content.ReadAsStringAsync();
        responseContent.Should().Contain("balances");
        responseContent.Should().Contain("rates");
        responseContent.Should().Contain("priceHistory");
        responseContent.Should().Contain("recentTransactions");

        // Verify basic structure
        responseContent.Should().Contain("BTC");
        responseContent.Should().Contain("USD");
        responseContent.Should().Contain("EUR");
        responseContent.Should().Contain("BTC_USD");
        responseContent.Should().Contain("BTC_EUR");
        responseContent.Should().Contain("USD_EUR");
    }

    [Fact]
    public async Task Dashboard_WithoutToken_ShouldReturnUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/dashboard");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Health_ShouldReturnHealthy()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Be("Healthy");
    }

    [Theory]
    [InlineData("", "testuser", "Password123!")]           // Missing email
    [InlineData("invalid-email", "testuser", "Password123!")] // Invalid email format
    [InlineData("test@example.com", "", "Password123!")]    // Missing username
    [InlineData("test@example.com", "a", "Password123!")]   // Username too short
    [InlineData("test@example.com", "testuser", "")]        // Missing password
    [InlineData("test@example.com", "testuser", "short")]   // Password too short
    public async Task Register_WithInvalidData_ShouldReturnBadRequest(string email, string username, string password)
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = email,
            Username = username,
            Password = password
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    public void Dispose()
    {
        _client.Dispose();
        _context.Dispose();
        _factory.Dispose();
    }
}

/// <summary>
/// Integration test cases demonstrating C#/.NET learning concepts:
/// 
/// 1. **ASP.NET Core Integration Testing**:
///    - Using WebApplicationFactory for full application testing
///    - Testing complete HTTP request/response cycles
///    - Real middleware pipeline execution
/// 
/// 2. **In-Memory Database Testing**:
///    - Replacing real database with in-memory version for testing
///    - Service replacement in DI container for testing
///    - Database state verification across tests
/// 
/// 3. **HTTP Client Testing**:
///    - Making HTTP requests with HttpClient
///    - Testing different HTTP methods (GET, POST)
///    - JSON serialization/deserialization in tests
/// 
/// 4. **Authentication Flow Testing**:
///    - End-to-end authentication testing
///    - JWT token handling in integration tests
///    - Authorization header management
/// 
/// 5. **Test Data Management**:
///    - Creating test users through API calls
///    - Database state setup and verification
///    - Cross-test data isolation with unique database names
/// 
/// 6. **JSON Handling**:
///    - System.Text.Json usage for API testing
///    - Case-insensitive JSON deserialization
///    - Working with complex JSON responses
/// 
/// 7. **HTTP Status Code Testing**:
///    - Testing various HTTP response codes
///    - Proper error handling verification
///    - Success and failure scenario coverage
/// 
/// 8. **Theory-based Integration Testing**:
///    - Testing multiple invalid input scenarios
///    - Data validation testing at API level
///    - Parameter-driven integration tests
/// 
/// 9. **Resource Management**:
///    - Proper disposal of test resources
///    - HttpClient and DbContext lifecycle management
///    - WebApplicationFactory cleanup
/// 
/// 10. **API Contract Verification**:
///     - Testing actual API responses match expected contracts
///     - Verifying complete request/response flow
///     - Testing business logic through API layer
/// </summary>