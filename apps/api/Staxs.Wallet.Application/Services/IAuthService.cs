using Staxs.Wallet.Application.DTOs.Auth;

namespace Staxs.Wallet.Application.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<UserProfileDto> GetUserProfileAsync(Guid userId);
}