using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Application.DTOs.Payment;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class PaymentService : IPaymentService
{
    private readonly AppDbContext _context;

    public PaymentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SendMoneyResponse> SendMoneyAsync(Guid senderId, SendMoneyRequest request)
    {
        // Parse currency
        if (!Enum.TryParse<Currency>(request.Currency, true, out var currency))
        {
            throw new ArgumentException($"Invalid currency: {request.Currency}");
        }

        // Start database transaction for atomic operation
        using var dbTransaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            // Validate sender exists and is active
            var sender = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == senderId && u.Status == UserStatus.Active);
            
            if (sender == null)
            {
                throw new UnauthorizedAccessException("Sender not found or inactive");
            }

            // Check if sender is frozen
            if (sender.IsFrozen)
            {
                throw new InvalidOperationException("Your account is frozen and cannot make transactions");
            }

            // Validate recipient exists and is active
            var recipient = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == request.RecipientUserId && u.Status == UserStatus.Active);
            
            if (recipient == null)
            {
                throw new InvalidOperationException("Recipient not found or inactive");
            }

            // Recipients can receive money even if frozen, no additional check needed

            // Can't send money to yourself
            if (senderId == request.RecipientUserId)
            {
                throw new InvalidOperationException("Cannot send money to yourself");
            }

            // Get sender's wallet account for this currency
            var senderAccount = await _context.WalletAccounts
                .FirstOrDefaultAsync(wa => wa.UserId == senderId && wa.Currency == currency);
            
            if (senderAccount == null)
            {
                throw new InvalidOperationException($"Sender does not have a {currency} account");
            }

            // Get recipient's wallet account for this currency
            var recipientAccount = await _context.WalletAccounts
                .FirstOrDefaultAsync(wa => wa.UserId == request.RecipientUserId && wa.Currency == currency);
            
            if (recipientAccount == null)
            {
                throw new InvalidOperationException($"Recipient does not have a {currency} account");
            }

            // Check sender has sufficient funds
            if (senderAccount.Balance < request.Amount)
            {
                // Format the numbers nicely for user display
                var availableFormatted = currency == Currency.BTC ? 
                    $"{senderAccount.Balance:F8}" : $"{senderAccount.Balance:N2}";
                var requiredFormatted = currency == Currency.BTC ? 
                    $"{request.Amount:F8}" : $"{request.Amount:N2}";
                    
                throw new InvalidOperationException(
                    $"Insufficient {currency} balance. You don't have enough {currency}. Available: {availableFormatted}, Required: {requiredFormatted}");
            }

            // Create reference group ID for this transfer (groups the debit and credit transactions)
            var referenceGroupId = Guid.NewGuid();

            // Debit sender's account
            senderAccount.Balance -= request.Amount;
            senderAccount.UpdatedAt = DateTime.UtcNow;

            // Credit recipient's account
            recipientAccount.Balance += request.Amount;
            recipientAccount.UpdatedAt = DateTime.UtcNow;

            // Create debit transaction for sender
            var debitTransaction = new Transaction
            {
                Id = Guid.NewGuid(),
                FromUserId = senderId,
                ToUserId = request.RecipientUserId,
                FromWalletAccountId = senderAccount.Id,
                ToWalletAccountId = recipientAccount.Id,
                Type = TransactionType.Transfer,
                Status = TransactionStatus.Completed,
                Currency = currency,
                Amount = request.Amount, // Positive amount (the transfer amount)
                Description = request.Description ?? $"Transfer to {recipient.Username}",
                ReferenceGroupId = referenceGroupId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create credit transaction for recipient (same transaction, different perspective)
            // Note: In this design, we create one transaction record that represents the transfer
            // The PaymentHistory will show different perspectives based on the viewing user

            // Add transaction to database
            _context.Transactions.Add(debitTransaction);

            // Save all changes
            await _context.SaveChangesAsync();

            // Commit the transaction
            await dbTransaction.CommitAsync();

            return new SendMoneyResponse
            {
                Success = true,
                ReferenceGroupId = referenceGroupId
            };
        }
        catch
        {
            // Rollback on any error
            await dbTransaction.RollbackAsync();
            throw;
        }
    }

    public async Task<List<PaymentHistoryItem>> GetPaymentHistoryAsync(Guid userId)
    {
        var transactions = await _context.Transactions
            .Include(t => t.FromUser)
            .Include(t => t.ToUser)
            .Where(t => (t.FromUserId == userId || t.ToUserId == userId) && 
                       (t.Type == TransactionType.Transfer || t.Type == TransactionType.Conversion))
            .OrderByDescending(t => t.CreatedAt)
            .Take(50) // Limit to last 50 transactions
            .ToListAsync();

        var historyItems = new List<PaymentHistoryItem>();

        foreach (var transaction in transactions)
        {
            if (transaction.Type == TransactionType.Transfer)
            {
                // Handle transfer transactions
                var isSender = transaction.FromUserId == userId;
                var counterpartyUsername = "Unknown";
                
                if (isSender && transaction.ToUser != null)
                {
                    counterpartyUsername = transaction.ToUser.Username;
                }
                else if (!isSender && transaction.FromUser != null)
                {
                    counterpartyUsername = transaction.FromUser.Username;
                }

                historyItems.Add(new PaymentHistoryItem
                {
                    Id = transaction.Id,
                    Type = "transfer",
                    Status = transaction.Status.ToString().ToLower(),
                    Currency = transaction.Currency.ToString(),
                    Amount = transaction.Amount,
                    Direction = isSender ? "debit" : "credit",
                    Description = transaction.Description,
                    CounterpartyUsername = counterpartyUsername,
                    CreatedAt = transaction.CreatedAt
                });
            }
            else if (transaction.Type == TransactionType.Conversion)
            {
                // Handle conversion transactions
                // For conversions, we'll show them as separate debit/credit entries
                // Determine if this is a debit (from account) or credit (to account) based on currency
                var isDebit = transaction.Currency == transaction.FromCurrency;
                
                historyItems.Add(new PaymentHistoryItem
                {
                    Id = transaction.Id,
                    Type = "conversion",
                    Status = transaction.Status.ToString().ToLower(),
                    Currency = transaction.Currency.ToString(),
                    Amount = transaction.Amount,
                    Direction = isDebit ? "debit" : "credit",
                    Description = transaction.Description,
                    CounterpartyUsername = "Currency Conversion",
                    CreatedAt = transaction.CreatedAt
                });
            }
        }

        return historyItems;
    }
}
