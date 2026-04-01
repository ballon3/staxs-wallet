using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class WalletService : IWalletService
{
    private readonly AppDbContext _context;

    public WalletService(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateWalletAccountsForUserAsync(Guid userId)
    {
        var currencies = new[] { Currency.BTC, Currency.USD, Currency.EUR };
        
        foreach (var currency in currencies)
        {
            var walletAccount = new WalletAccount
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Currency = currency,
                Balance = 0m,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.WalletAccounts.Add(walletAccount);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<List<WalletAccount>> GetUserWalletAccountsAsync(Guid userId)
    {
        return await _context.WalletAccounts
            .Where(wa => wa.UserId == userId)
            .OrderBy(wa => wa.Currency)
            .ToListAsync();
    }
}