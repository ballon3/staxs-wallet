using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using System.Text.Json;

namespace Staxs.Wallet.Infrastructure.Services;

public interface IInactiveAccountService
{
    Task<int> FreezeInactiveAccountsAsync(CancellationToken cancellationToken = default);
}

public class InactiveAccountService : IInactiveAccountService
{
    private readonly AppDbContext _context;
    private readonly ILogger<InactiveAccountService> _logger;
    private readonly TimeSpan _inactivityThreshold;

    public InactiveAccountService(
        AppDbContext context,
        ILogger<InactiveAccountService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _logger = logger;

        var inactivityDays = configuration.GetValue<int?>("AUTO_FREEZE_INACTIVITY_DAYS") ?? 90;
        _inactivityThreshold = TimeSpan.FromDays(Math.Clamp(inactivityDays, 7, 365));
    }

    public async Task<int> FreezeInactiveAccountsAsync(CancellationToken cancellationToken = default)
    {
        var adminUser = await _context.Users
            .Where(u => u.Role == UserRole.Admin)
            .OrderBy(u => u.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (adminUser == null)
        {
            _logger.LogWarning("Auto-freeze skipped: no admin user available");
            return 0;
        }

        var now = DateTime.UtcNow;
        var cutoff = now - _inactivityThreshold;

        var candidates = await _context.Users
            .Where(u => !u.IsFrozen && u.Status == UserStatus.Active && u.Role != UserRole.Admin)
            .ToListAsync(cancellationToken);

        if (candidates.Count == 0)
        {
            return 0;
        }

        var frozenCount = 0;

        foreach (var user in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var lastActivity = await GetLastActivityAsync(user.Id, cancellationToken) ?? user.CreatedAt;

            if (lastActivity <= cutoff)
            {
                user.IsFrozen = true;
                user.UpdatedAt = now;

                _context.AdminActions.Add(new AdminAction
                {
                    Id = Guid.NewGuid(),
                    AdminUserId = adminUser.Id,
                    TargetUserId = user.Id,
                    Type = AdminActionType.UserFreeze,
                    Description = "Auto-freeze: Inactive for threshold period",
                    Metadata = JsonSerializer.Serialize(new
                    {
                        Reason = "auto-freeze",
                        LastActivityUtc = lastActivity,
                        ThresholdDays = _inactivityThreshold.TotalDays
                    })
                });

                frozenCount++;
            }
        }

        if (frozenCount > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        return frozenCount;
    }

    private async Task<DateTime?> GetLastActivityAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _context.Transactions
            .Where(t => t.FromUserId == userId || t.ToUserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => (DateTime?)t.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
