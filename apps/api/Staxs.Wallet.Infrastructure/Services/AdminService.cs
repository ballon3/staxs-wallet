using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Staxs.Wallet.Application.DTOs.Admin;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _context;
    private readonly ILogger<AdminService> _logger;

    public AdminService(AppDbContext context, ILogger<AdminService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<AdminUserDto>> GetAllUsersAsync(Guid adminUserId)
    {
        // Validate admin exists and is admin role
        var admin = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == adminUserId && u.Role == UserRole.Admin);
        
        if (admin == null)
        {
            throw new UnauthorizedAccessException("Only administrators can view all users");
        }

        // Get all users with admin-relevant information
        var users = await _context.Users
            .OrderBy(u => u.Username)
            .ToListAsync();

        return users.Select(u => new AdminUserDto
        {
            Id = u.Id,
            Username = u.Username,
            Email = u.Email,
            Role = u.Role.ToString(),
            Status = u.Status.ToString(),
            IsFrozen = u.IsFrozen,
            CreatedAt = u.CreatedAt
        }).ToList();
    }

    public async Task<TopUpResponse> TopUpUserAccountAsync(Guid adminUserId, TopUpRequest request)
    {
        // Parse currency
        if (!Enum.TryParse<Currency>(request.Currency, true, out var currency))
        {
            throw new ArgumentException($"Invalid currency: {request.Currency}");
        }

        // Validate amount
        if (request.Amount <= 0)
        {
            throw new ArgumentException("Top-up amount must be greater than zero");
        }

        // Start database transaction for atomic operation (skip for in-memory testing)
        var isInMemory = _context.Database.ProviderName == "Microsoft.EntityFrameworkCore.InMemory";
        using var dbTransaction = isInMemory ? null : await _context.Database.BeginTransactionAsync();
        
        try
        {
            // Validate admin exists and is admin role
            var admin = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == adminUserId && u.Role == UserRole.Admin);
            
            if (admin == null)
            {
                throw new UnauthorizedAccessException("Only administrators can perform top-up operations");
            }

            // Validate target user exists
            var targetUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.UserId);
            
            if (targetUser == null)
            {
                throw new InvalidOperationException("Target user not found");
            }

            // Get target user's wallet account for this currency
            var targetAccount = await _context.WalletAccounts
                .FirstOrDefaultAsync(wa => wa.UserId == request.UserId && wa.Currency == currency);
            
            if (targetAccount == null)
            {
                throw new InvalidOperationException($"Target user does not have a {currency} account");
            }

            // Credit target's account
            var originalBalance = targetAccount.Balance;
            targetAccount.Balance += request.Amount;
            targetAccount.UpdatedAt = DateTime.UtcNow;

            // Create top-up transaction
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                FromUserId = adminUserId, // Admin as source
                ToUserId = request.UserId, // Target user as recipient
                FromWalletAccountId = null, // No source wallet for admin top-ups
                ToWalletAccountId = targetAccount.Id,
                Type = TransactionType.Topup,
                Status = TransactionStatus.Completed,
                Currency = currency,
                Amount = request.Amount,
                Description = !string.IsNullOrEmpty(request.Description) ? 
                    request.Description : $"Admin top-up: {request.Amount} {currency}",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create admin action record
            var adminAction = new AdminAction
            {
                Id = Guid.NewGuid(),
                AdminUserId = adminUserId,
                TargetUserId = request.UserId,
                Type = AdminActionType.Topup,
                Description = $"Top-up: {request.Amount} {currency} to {targetUser.Username}",
                CreatedAt = DateTime.UtcNow
            };

            // Save all changes
            _context.Transactions.Add(transaction);
            _context.AdminActions.Add(adminAction);
            await _context.SaveChangesAsync();
            if (dbTransaction != null)
            {
                await dbTransaction.CommitAsync();
            }

            _logger.LogInformation("Admin {AdminId} topped up {Amount} {Currency} to user {UserId}. New balance: {NewBalance}", 
                adminUserId, request.Amount, currency, request.UserId, targetAccount.Balance);

            return new TopUpResponse
            {
                Success = true,
                TransactionId = transaction.Id,
                NewBalance = targetAccount.Balance
            };
        }
        catch
        {
            if (dbTransaction != null)
            {
                await dbTransaction.RollbackAsync();
            }
            throw;
        }
    }

    public async Task<UserActionResponse> BanUserAsync(Guid adminUserId, Guid targetUserId)
    {
        try
        {
            // Validate admin exists and is admin role
            var admin = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == adminUserId && u.Role == UserRole.Admin);
            
            if (admin == null)
            {
                throw new UnauthorizedAccessException("Only administrators can ban users");
            }

            // Validate target user exists and is not already banned
            var targetUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == targetUserId);
            
            if (targetUser == null)
            {
                throw new InvalidOperationException("Target user not found");
            }

            if (targetUser.Status == UserStatus.Banned)
            {
                return new UserActionResponse
                {
                    Success = false,
                    Message = "User is already banned"
                };
            }

            // Can't ban another admin
            if (targetUser.Role == UserRole.Admin)
            {
                throw new InvalidOperationException("Cannot ban another administrator");
            }

            // Ban the user
            targetUser.Status = UserStatus.Banned;
            targetUser.UpdatedAt = DateTime.UtcNow;

            // Create admin action record
            var adminAction = new AdminAction
            {
                Id = Guid.NewGuid(),
                AdminUserId = adminUserId,
                TargetUserId = targetUserId,
                Type = AdminActionType.UserBan,
                Description = $"Banned user {targetUser.Username}",
                CreatedAt = DateTime.UtcNow
            };

            _context.AdminActions.Add(adminAction);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin {AdminId} banned user {UserId} ({Username})", 
                adminUserId, targetUserId, targetUser.Username);

            return new UserActionResponse
            {
                Success = true,
                Message = $"User {targetUser.Username} has been banned successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to ban user {UserId}", targetUserId);
            throw;
        }
    }

    public async Task<UserActionResponse> UnbanUserAsync(Guid adminUserId, Guid targetUserId)
    {
        try
        {
            // Validate admin exists and is admin role
            var admin = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == adminUserId && u.Role == UserRole.Admin);
            
            if (admin == null)
            {
                throw new UnauthorizedAccessException("Only administrators can unban users");
            }

            // Validate target user exists and is banned
            var targetUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == targetUserId);
            
            if (targetUser == null)
            {
                throw new InvalidOperationException("Target user not found");
            }

            if (targetUser.Status != UserStatus.Banned)
            {
                return new UserActionResponse
                {
                    Success = false,
                    Message = "User is not currently banned"
                };
            }

            // Unban the user (set back to Active status)
            targetUser.Status = UserStatus.Active;
            targetUser.UpdatedAt = DateTime.UtcNow;

            // Create admin action record
            var adminAction = new AdminAction
            {
                Id = Guid.NewGuid(),
                AdminUserId = adminUserId,
                TargetUserId = targetUserId,
                Type = AdminActionType.UserUnban,
                Description = $"Unbanned user {targetUser.Username}",
                CreatedAt = DateTime.UtcNow
            };

            _context.AdminActions.Add(adminAction);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin {AdminId} unbanned user {UserId} ({Username})", 
                adminUserId, targetUserId, targetUser.Username);

            return new UserActionResponse
            {
                Success = true,
                Message = $"User {targetUser.Username} has been unbanned successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unban user {UserId}", targetUserId);
            throw;
        }
    }

    public async Task<UserActionResponse> FreezeUserAsync(Guid adminUserId, Guid targetUserId)
    {
        try
        {
            // Validate admin exists and is admin role
            var admin = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == adminUserId && u.Role == UserRole.Admin);
            
            if (admin == null)
            {
                throw new UnauthorizedAccessException("Only administrators can freeze users");
            }

            // Validate target user exists and is not already frozen
            var targetUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == targetUserId);
            
            if (targetUser == null)
            {
                throw new InvalidOperationException("Target user not found");
            }

            if (targetUser.IsFrozen)
            {
                return new UserActionResponse
                {
                    Success = false,
                    Message = "User is already frozen"
                };
            }

            // Can't freeze another admin
            if (targetUser.Role == UserRole.Admin)
            {
                throw new InvalidOperationException("Cannot freeze another administrator");
            }

            // Freeze the user
            targetUser.IsFrozen = true;
            targetUser.UpdatedAt = DateTime.UtcNow;

            // Create admin action record
            var adminAction = new AdminAction
            {
                Id = Guid.NewGuid(),
                AdminUserId = adminUserId,
                TargetUserId = targetUserId,
                Type = AdminActionType.UserFreeze,
                Description = $"Froze user {targetUser.Username}",
                CreatedAt = DateTime.UtcNow
            };

            _context.AdminActions.Add(adminAction);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin {AdminId} froze user {UserId} ({Username})", 
                adminUserId, targetUserId, targetUser.Username);

            return new UserActionResponse
            {
                Success = true,
                Message = $"User {targetUser.Username} has been frozen successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to freeze user {UserId}", targetUserId);
            throw;
        }
    }

    public async Task<UserActionResponse> UnfreezeUserAsync(Guid adminUserId, Guid targetUserId)
    {
        try
        {
            // Validate admin exists and is admin role
            var admin = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == adminUserId && u.Role == UserRole.Admin);
            
            if (admin == null)
            {
                throw new UnauthorizedAccessException("Only administrators can unfreeze users");
            }

            // Validate target user exists and is frozen
            var targetUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == targetUserId);
            
            if (targetUser == null)
            {
                throw new InvalidOperationException("Target user not found");
            }

            if (!targetUser.IsFrozen)
            {
                return new UserActionResponse
                {
                    Success = false,
                    Message = "User is not currently frozen"
                };
            }

            // Unfreeze the user
            targetUser.IsFrozen = false;
            targetUser.UpdatedAt = DateTime.UtcNow;

            // Create admin action record
            var adminAction = new AdminAction
            {
                Id = Guid.NewGuid(),
                AdminUserId = adminUserId,
                TargetUserId = targetUserId,
                Type = AdminActionType.UserUnfreeze,
                Description = $"Unfroze user {targetUser.Username}",
                CreatedAt = DateTime.UtcNow
            };

            _context.AdminActions.Add(adminAction);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin {AdminId} unfroze user {UserId} ({Username})", 
                adminUserId, targetUserId, targetUser.Username);

            return new UserActionResponse
            {
                Success = true,
                Message = $"User {targetUser.Username} has been unfrozen successfully"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to unfreeze user {UserId}", targetUserId);
            throw;
        }
    }
}