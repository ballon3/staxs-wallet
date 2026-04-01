using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<WalletAccount> WalletAccounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Workspace> Workspaces { get; set; }
    public DbSet<WorkspaceMember> WorkspaceMembers { get; set; }
    public DbSet<Bounty> Bounties { get; set; }
    public DbSet<ExchangeRate> ExchangeRates { get; set; }
    public DbSet<PriceHistory> PriceHistories { get; set; }
    public DbSet<AdminAction> AdminActions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Email).HasMaxLength(255).IsRequired();
            entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).HasConversion<string>();
            entity.Property(u => u.Status).HasConversion<string>();
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(u => u.UpdatedAt).HasDefaultValueSql("NOW()");
        });

        // WalletAccount configuration
        modelBuilder.Entity<WalletAccount>(entity =>
        {
            entity.HasKey(wa => wa.Id);
            entity.HasIndex(wa => new { wa.UserId, wa.Currency }).IsUnique();
            entity.Property(wa => wa.Currency).HasConversion<string>();
            entity.Property(wa => wa.Balance).HasPrecision(18, 8);
            entity.Property(wa => wa.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(wa => wa.UpdatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(wa => wa.User)
                  .WithMany(u => u.WalletAccounts)
                  .HasForeignKey(wa => wa.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Transaction configuration
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Type).HasConversion<string>();
            entity.Property(t => t.Status).HasConversion<string>();
            entity.Property(t => t.Currency).HasConversion<string>();
            entity.Property(t => t.Amount).HasPrecision(18, 8);
            entity.Property(t => t.FromCurrency).HasConversion<string>();
            entity.Property(t => t.ToCurrency).HasConversion<string>();
            entity.Property(t => t.ExchangeRate).HasPrecision(18, 8);
            entity.Property(t => t.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(t => t.UpdatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(t => t.FromUser)
                  .WithMany(u => u.SentTransactions)
                  .HasForeignKey(t => t.FromUserId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(t => t.ToUser)
                  .WithMany(u => u.ReceivedTransactions)
                  .HasForeignKey(t => t.ToUserId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(t => t.FromWalletAccount)
                  .WithMany(wa => wa.DebitTransactions)
                  .HasForeignKey(t => t.FromWalletAccountId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(t => t.ToWalletAccount)
                  .WithMany(wa => wa.CreditTransactions)
                  .HasForeignKey(t => t.ToWalletAccountId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(t => t.Bounty)
                  .WithMany(b => b.Transactions)
                  .HasForeignKey(t => t.BountyId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // Workspace configuration
        modelBuilder.Entity<Workspace>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Name).HasMaxLength(100).IsRequired();
            entity.Property(w => w.Description).HasMaxLength(500);
            entity.Property(w => w.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(w => w.UpdatedAt).HasDefaultValueSql("NOW()");
        });

        // WorkspaceMember configuration
        modelBuilder.Entity<WorkspaceMember>(entity =>
        {
            entity.HasKey(wm => wm.Id);
            entity.HasIndex(wm => new { wm.WorkspaceId, wm.UserId }).IsUnique();
            entity.Property(wm => wm.Role).HasConversion<string>();
            entity.Property(wm => wm.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(wm => wm.Workspace)
                  .WithMany(w => w.Members)
                  .HasForeignKey(wm => wm.WorkspaceId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(wm => wm.User)
                  .WithMany(u => u.WorkspaceMembers)
                  .HasForeignKey(wm => wm.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Bounty configuration
        modelBuilder.Entity<Bounty>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).HasMaxLength(200).IsRequired();
            entity.Property(b => b.Description).HasMaxLength(2000);
            entity.Property(b => b.RewardCurrency).HasConversion<string>();
            entity.Property(b => b.RewardAmount).HasPrecision(18, 8);
            entity.Property(b => b.Status).HasConversion<string>();
            entity.Property(b => b.CreatedAt).HasDefaultValueSql("NOW()");
            entity.Property(b => b.UpdatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(b => b.Workspace)
                  .WithMany(w => w.Bounties)
                  .HasForeignKey(b => b.WorkspaceId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(b => b.AssigneeUser)
                  .WithMany(u => u.AssignedBounties)
                  .HasForeignKey(b => b.AssigneeUserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ExchangeRate configuration
        modelBuilder.Entity<ExchangeRate>(entity =>
        {
            entity.HasKey(er => er.Id);
            entity.HasIndex(er => new { er.FromCurrency, er.ToCurrency, er.CreatedAt });
            entity.Property(er => er.FromCurrency).HasConversion<string>();
            entity.Property(er => er.ToCurrency).HasConversion<string>();
            entity.Property(er => er.Rate).HasPrecision(18, 8);
            entity.Property(er => er.CreatedAt).HasDefaultValueSql("NOW()");
        });

        // PriceHistory configuration
        modelBuilder.Entity<PriceHistory>(entity =>
        {
            entity.HasKey(ph => ph.Id);
            entity.Property(ph => ph.CoinId).HasMaxLength(50).IsRequired();
            entity.Property(ph => ph.Currency).HasConversion<string>().IsRequired();
            entity.Property(ph => ph.Price).HasPrecision(18, 8).IsRequired();
            entity.Property(ph => ph.Timestamp).IsRequired();
            entity.Property(ph => ph.CreatedAt).HasDefaultValueSql("NOW()");

            // Index for efficient queries
            entity.HasIndex(ph => new { ph.CoinId, ph.Currency, ph.Timestamp })
                  .HasDatabaseName("IX_PriceHistories_CoinId_Currency_Timestamp");
        });

        // AdminAction configuration
        modelBuilder.Entity<AdminAction>(entity =>
        {
            entity.HasKey(aa => aa.Id);
            entity.Property(aa => aa.Type).HasConversion<string>();
            entity.Property(aa => aa.Description).HasMaxLength(500);
            entity.Property(aa => aa.CreatedAt).HasDefaultValueSql("NOW()");

            entity.HasOne(aa => aa.AdminUser)
                  .WithMany(u => u.AdminActions)
                  .HasForeignKey(aa => aa.AdminUserId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(aa => aa.TargetUser)
                  .WithMany()
                  .HasForeignKey(aa => aa.TargetUserId)
                  .OnDelete(DeleteBehavior.SetNull);
        });
    }
}