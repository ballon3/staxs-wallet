using Staxs.Wallet.Application.DTOs.Admin;

namespace Staxs.Wallet.Application.Services;

public interface IAdminService
{
    Task<List<AdminUserDto>> GetAllUsersAsync(Guid adminUserId);
    Task<TopUpResponse> TopUpUserAccountAsync(Guid adminUserId, TopUpRequest request);
    Task<UserActionResponse> BanUserAsync(Guid adminUserId, Guid targetUserId);
    Task<UserActionResponse> UnbanUserAsync(Guid adminUserId, Guid targetUserId);
    Task<UserActionResponse> FreezeUserAsync(Guid adminUserId, Guid targetUserId);
    Task<UserActionResponse> UnfreezeUserAsync(Guid adminUserId, Guid targetUserId);
}