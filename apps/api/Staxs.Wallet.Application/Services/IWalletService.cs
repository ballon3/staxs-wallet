using Staxs.Wallet.Domain.Entities;

namespace Staxs.Wallet.Application.Services;

public interface IWalletService
{
    Task CreateWalletAccountsForUserAsync(Guid userId);
    Task<List<WalletAccount>> GetUserWalletAccountsAsync(Guid userId);
}