using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Application.DTOs.Dashboard;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;
    private readonly IConversionService _conversionService;

    public DashboardService(AppDbContext context, IConversionService conversionService)
    {
        _context = context;
        _conversionService = conversionService;
    }

    public async Task<DashboardResponse> GetDashboardDataAsync(Guid userId)
    {
        // Get user wallet balances
        var walletAccounts = await _context.WalletAccounts
            .Where(wa => wa.UserId == userId)
            .ToListAsync();

        var balances = walletAccounts.Select(wa => new BalanceDto
        {
            Currency = wa.Currency.ToString(),
            Balance = wa.Balance
        }).ToList();

        // Get current exchange rates from conversion service (with fallback)
        var rates = new Dictionary<string, decimal>();
        
        try
        {
            var btcToUsd = await _conversionService.GetExchangeRateAsync("BTC", "USD");
            var btcToEur = await _conversionService.GetExchangeRateAsync("BTC", "EUR");
            var usdToEur = await _conversionService.GetExchangeRateAsync("USD", "EUR");
            
            rates = new Dictionary<string, decimal>
            {
                { "BTC_USD", btcToUsd },
                { "BTC_EUR", btcToEur },
                { "USD_EUR", usdToEur }
            };
        }
        catch
        {
            // Fallback to static rates if conversion service fails
            rates = new Dictionary<string, decimal>
            {
                { "BTC_USD", 70000.0m },
                { "BTC_EUR", 64500.0m },
                { "USD_EUR", 0.92m }
            };
        }

        // Get price history (stub data for now)
        var priceHistory = new List<PriceHistoryDto>
        {
            new() { Date = "2026-03-01", Usd = 68000.0m, Eur = 62500.0m },
            new() { Date = "2026-03-02", Usd = 68250.0m, Eur = 62700.0m },
            new() { Date = "2026-03-03", Usd = 69000.0m, Eur = 63400.0m },
            new() { Date = "2026-03-04", Usd = 70000.0m, Eur = 64500.0m }
        };

        // Get recent transactions
        var transactions = await _context.Transactions
            .Where(t => t.FromUserId == userId || t.ToUserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            // Fetch extra rows since conversions create 2 ledger entries.
            .Take(50)
            .Include(t => t.FromUser)
            .Include(t => t.ToUser)
            .ToListAsync();

        // Recent feed: show 1 entry per conversion (grouped) to avoid duplicates.
        var recentTransactions = new List<RecentTransactionDto>();

        // Conversions: group by ReferenceGroupId, pick the debit leg as the single feed item.
        foreach (var group in transactions
                     .Where(t => t.Type == TransactionType.Conversion)
                     .GroupBy(t => t.ReferenceGroupId ?? t.Id)
                     .OrderByDescending(g => g.Max(t => t.CreatedAt)))
        {
            var debitLeg = group.FirstOrDefault(t => t.FromCurrency.HasValue && t.Currency == t.FromCurrency.Value)
                          ?? group.OrderByDescending(t => t.CreatedAt).First();

            recentTransactions.Add(new RecentTransactionDto
            {
                Id = group.Key,
                Type = "conversion",
                Status = debitLeg.Status.ToString().ToLower(),
                Currency = debitLeg.Currency.ToString(),
                Amount = debitLeg.Amount,
                Direction = "debit",
                Description = debitLeg.Description ?? GetDefaultDescription(TransactionType.Conversion),
                CounterpartyUsername = string.Empty,
                CreatedAt = debitLeg.CreatedAt
            });
        }

        // Non-conversions: include as-is.
        foreach (var t in transactions.Where(t => t.Type != TransactionType.Conversion))
        {
            var isDebit = t.FromUserId == userId;
            var counterpartyUser = isDebit ? t.ToUser : t.FromUser;

            recentTransactions.Add(new RecentTransactionDto
            {
                Id = t.Id,
                Type = t.Type.ToString().ToLower(),
                Status = t.Status.ToString().ToLower(),
                Currency = t.Currency.ToString(),
                Amount = t.Amount,
                Direction = isDebit ? "debit" : "credit",
                Description = t.Description ?? GetDefaultDescription(t.Type),
                CounterpartyUsername = counterpartyUser?.Username,
                CreatedAt = t.CreatedAt
            });
        }

        recentTransactions = recentTransactions
            .OrderByDescending(t => t.CreatedAt)
            .Take(10)
            .ToList();

        return new DashboardResponse
        {
            Balances = balances,
            Rates = rates,
            PriceHistory = priceHistory,
            RecentTransactions = recentTransactions
        };
    }

    private static string GetDefaultDescription(TransactionType type)
    {
        return type switch
        {
            TransactionType.Transfer => "Transfer",
            TransactionType.Conversion => "Currency conversion",
            TransactionType.Topup => "Account top-up",
            TransactionType.BountyFunding => "Bounty funding",
            TransactionType.BountyPayout => "Bounty payout",
            TransactionType.AdminAction => "Admin action",
            _ => "Transaction"
        };
    }
}
