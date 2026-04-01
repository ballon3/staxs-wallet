using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Staxs.Wallet.Application.DTOs.Conversion;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class ConversionService : IConversionService
{
    private readonly AppDbContext _context;
    private readonly ICoinGeckoService _coinGeckoService;
    private readonly ILogger<ConversionService> _logger;

    public ConversionService(
        AppDbContext context, 
        ICoinGeckoService coinGeckoService,
        ILogger<ConversionService> logger)
    {
        _context = context;
        _coinGeckoService = coinGeckoService;
        _logger = logger;
    }

    public async Task<ConversionResponse> ConvertCurrencyAsync(Guid userId, ConversionRequest request)
    {
        // Parse currencies
        if (!Enum.TryParse<Currency>(request.FromCurrency, true, out var fromCurrency))
        {
            throw new ArgumentException($"Invalid from currency: {request.FromCurrency}");
        }

        if (!Enum.TryParse<Currency>(request.ToCurrency, true, out var toCurrency))
        {
            throw new ArgumentException($"Invalid to currency: {request.ToCurrency}");
        }

        // Validate currencies are different
        if (fromCurrency == toCurrency)
        {
            throw new ArgumentException("From and To currencies must be different");
        }

        // Start database transaction for atomic operation
        Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? dbTransaction = null;
        try
        {
            dbTransaction = await _context.Database.BeginTransactionAsync();
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("TransactionIgnoredWarning"))
        {
            // InMemory database doesn't support transactions, which is fine for tests
            dbTransaction = null;
        }
        
        try
        {
            // Validate user exists and is active
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId && u.Status == UserStatus.Active);
            
            if (user == null)
            {
                throw new UnauthorizedAccessException("User not found or inactive");
            }

            // Get user's FROM wallet account
            var fromAccount = await _context.WalletAccounts
                .FirstOrDefaultAsync(wa => wa.UserId == userId && wa.Currency == fromCurrency);
            
            if (fromAccount == null)
            {
                throw new InvalidOperationException($"User does not have a {fromCurrency} account");
            }

            // Get user's TO wallet account
            var toAccount = await _context.WalletAccounts
                .FirstOrDefaultAsync(wa => wa.UserId == userId && wa.Currency == toCurrency);
            
            if (toAccount == null)
            {
                throw new InvalidOperationException($"User does not have a {toCurrency} account");
            }

            // Check user has sufficient funds
            if (fromAccount.Balance < request.Amount)
            {
                throw new InvalidOperationException($"Insufficient {fromCurrency} balance. Available: {fromAccount.Balance}, Required: {request.Amount}");
            }

            // Get exchange rate
            var exchangeRate = await GetExchangeRateAsync(request.FromCurrency, request.ToCurrency);

            // Calculate converted amount
            var convertedAmount = request.Amount * exchangeRate;

            // For BTC conversions, ensure proper precision (8 decimal places)
            if (toCurrency == Currency.BTC)
            {
                convertedAmount = Math.Round(convertedAmount, 8, MidpointRounding.AwayFromZero);
            }
            else
            {
                convertedAmount = Math.Round(convertedAmount, 2, MidpointRounding.AwayFromZero);
            }

            // Create reference group ID for this conversion (groups the debit and credit transactions)
            var referenceGroupId = Guid.NewGuid();

            // Debit from account
            fromAccount.Balance -= request.Amount;
            fromAccount.UpdatedAt = DateTime.UtcNow;

            // Credit to account
            toAccount.Balance += convertedAmount;
            toAccount.UpdatedAt = DateTime.UtcNow;

            // Create debit transaction (removing from fromCurrency)
            var debitTransaction = new Transaction
            {
                Id = Guid.NewGuid(),
                FromUserId = userId,
                ToUserId = userId, // Same user for conversion
                FromWalletAccountId = fromAccount.Id,
                ToWalletAccountId = toAccount.Id,
                Type = TransactionType.Conversion,
                Status = TransactionStatus.Completed,
                Currency = fromCurrency,
                Amount = request.Amount, // Amount debited from the account
                Description = $"Convert {request.Amount} {fromCurrency} to {convertedAmount} {toCurrency}",
                FromCurrency = fromCurrency,
                ToCurrency = toCurrency,
                ExchangeRate = exchangeRate,
                ReferenceGroupId = referenceGroupId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create credit transaction (adding to toCurrency)
            var creditTransaction = new Transaction
            {
                Id = Guid.NewGuid(),
                FromUserId = userId,
                ToUserId = userId, // Same user for conversion
                FromWalletAccountId = fromAccount.Id,
                ToWalletAccountId = toAccount.Id,
                Type = TransactionType.Conversion,
                Status = TransactionStatus.Completed,
                Currency = toCurrency,
                Amount = convertedAmount, // Amount credited to the account
                Description = $"Convert {request.Amount} {fromCurrency} to {convertedAmount} {toCurrency}",
                FromCurrency = fromCurrency,
                ToCurrency = toCurrency,
                ExchangeRate = exchangeRate,
                ReferenceGroupId = referenceGroupId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Add transactions to database
            _context.Transactions.Add(debitTransaction);
            _context.Transactions.Add(creditTransaction);

            // Save all changes
            await _context.SaveChangesAsync();

            // Commit the transaction
            if (dbTransaction != null)
            {
                await dbTransaction.CommitAsync();
            }

            return new ConversionResponse
            {
                Success = true,
                ReferenceGroupId = referenceGroupId,
                Rate = exchangeRate,
                FromAmount = request.Amount,
                ToAmount = convertedAmount
            };
        }
        catch
        {
            // Rollback on any error
            if (dbTransaction != null)
            {
                await dbTransaction.RollbackAsync();
            }
            throw;
        }
        finally
        {
            dbTransaction?.Dispose();
        }
    }

    public async Task<decimal> GetExchangeRateAsync(string fromCurrency, string toCurrency)
    {
        // Parse currencies
        if (!Enum.TryParse<Currency>(fromCurrency, true, out var fromCur))
        {
            throw new ArgumentException($"Invalid from currency: {fromCurrency}");
        }

        if (!Enum.TryParse<Currency>(toCurrency, true, out var toCur))
        {
            throw new ArgumentException($"Invalid to currency: {toCurrency}");
        }

        // First try to get live rates from CoinGecko (for BTC rates)
        if (fromCur == Currency.BTC || toCur == Currency.BTC)
        {
            try
            {
                var liveRates = await _coinGeckoService.GetExchangeRatesAsync();
                var rateKey = $"{fromCurrency}_{toCurrency}".ToUpper();
                
                if (liveRates.TryGetValue(rateKey, out var liveRate))
                {
                    _logger.LogInformation("Using live CoinGecko rate for {From} to {To}: {Rate}", 
                        fromCurrency, toCurrency, liveRate);
                    return liveRate;
                }

                // Try reverse rate
                var reverseKey = $"{toCurrency}_{fromCurrency}".ToUpper();
                if (liveRates.TryGetValue(reverseKey, out var reverseLiveRate))
                {
                    var rate = 1m / reverseLiveRate;
                    _logger.LogInformation("Using inverse live CoinGecko rate for {From} to {To}: {Rate}", 
                        fromCurrency, toCurrency, rate);
                    return rate;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to get live rates from CoinGecko, falling back to database");
            }
        }

        // Fallback to database rates
        // Look for direct exchange rate
        var exchangeRate = await _context.ExchangeRates
            .Where(er => er.FromCurrency == fromCur && er.ToCurrency == toCur && er.IsActive)
            .OrderByDescending(er => er.CreatedAt)
            .FirstOrDefaultAsync();

        if (exchangeRate != null)
        {
            _logger.LogInformation("Using database rate for {From} to {To}: {Rate}", 
                fromCurrency, toCurrency, exchangeRate.Rate);
            return exchangeRate.Rate;
        }

        // If no direct rate, try reverse rate (and calculate inverse)
        var reverseRate = await _context.ExchangeRates
            .Where(er => er.FromCurrency == toCur && er.ToCurrency == fromCur && er.IsActive)
            .OrderByDescending(er => er.CreatedAt)
            .FirstOrDefaultAsync();

        if (reverseRate != null)
        {
            var rate = 1 / reverseRate.Rate;
            _logger.LogInformation("Using inverse database rate for {From} to {To}: {Rate}", 
                fromCurrency, toCurrency, rate);
            return rate;
        }

        // If no direct or reverse rate, try to find a path through USD
        if (fromCur != Currency.USD && toCur != Currency.USD)
        {
            try
            {
                var fromToUsd = await GetExchangeRateAsync(fromCurrency, "USD");
                var usdToTo = await GetExchangeRateAsync("USD", toCurrency);
                var rate = fromToUsd * usdToTo;
                _logger.LogInformation("Using USD path rate for {From} to {To}: {Rate}", 
                    fromCurrency, toCurrency, rate);
                return rate;
            }
            catch (InvalidOperationException)
            {
                // If USD path doesn't work, fall through to throw exception below
            }
        }

        throw new InvalidOperationException($"Exchange rate not found for {fromCurrency} to {toCurrency}");
    }
}