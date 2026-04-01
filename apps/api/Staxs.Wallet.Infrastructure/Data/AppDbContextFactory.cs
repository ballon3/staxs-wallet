using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Staxs.Wallet.Infrastructure.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        
        // Use the connection string for development
        var connectionString = "Host=localhost;Port=5432;Database=staxs_wallet_dev;Username=staxs_user;Password=testpass";
        optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly("Staxs.Wallet.Api"));

        return new AppDbContext(optionsBuilder.Options);
    }
}