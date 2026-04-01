using Staxs.Wallet.Domain.Entities;

namespace Staxs.Wallet.Application.Services;

public interface IJwtService
{
    string GenerateToken(User user);
    Guid? GetUserIdFromToken(string token);
}