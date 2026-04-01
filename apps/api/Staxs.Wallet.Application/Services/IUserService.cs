using Staxs.Wallet.Application.DTOs.User;

namespace Staxs.Wallet.Application.Services;

public interface IUserService
{
    Task<List<UserSearchResult>> SearchUsersAsync(string query);
    Task<UserSearchResult?> GetUserByIdAsync(Guid userId);
}