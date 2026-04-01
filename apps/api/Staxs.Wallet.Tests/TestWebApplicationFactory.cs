using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;

namespace Staxs.Wallet.Tests;

public class TestWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram> where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Set unique test database name for this test fixture
        var testDbName = $"TestDb_{Guid.NewGuid()}";
        Environment.SetEnvironmentVariable("TEST_DB_NAME", testDbName);
        
        // Set environment variables for testing
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", "DataSource=:memory:");
        Environment.SetEnvironmentVariable("JWT__SecretKey", "oJs9TeURaqVz0ZVigdudcuLBdMRW2pdQQyjBlzm/HKk=");
        Environment.SetEnvironmentVariable("JWT__Issuer", "StaxsWallet");
        Environment.SetEnvironmentVariable("JWT__Audience", "StaxsWalletUsers");
        Environment.SetEnvironmentVariable("JWT__ExpiresInMinutes", "60");

        builder.ConfigureServices(services =>
        {

            // Build the service provider to get the context and ensure database is created
            var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var context = scopedServices.GetRequiredService<AppDbContext>();
            var logger = scopedServices.GetRequiredService<ILogger<TestWebApplicationFactory<TProgram>>>();

            try
            {
                // Ensure the database is created
                context.Database.EnsureCreated();
                
                // Run seeding for test data
                var seedService = scopedServices.GetRequiredService<ISeedService>();
                seedService.SeedDataAsync().Wait();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred creating the test database.");
                throw;
            }
        });

        builder.UseEnvironment("Testing");
    }
}