using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Application.DTOs.User;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserSearchResult>> SearchUsersAsync(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return new List<UserSearchResult>();
        }

        var normalizedQuery = query.ToLower().Trim();

        var users = await _context.Users
            .Where(u => u.Status == UserStatus.Active &&
                       (u.Username.ToLower().Contains(normalizedQuery) ||
                        u.Email.ToLower().Contains(normalizedQuery)))
            .Take(10) // Limit results to prevent performance issues
            .Select(u => new UserSearchResult
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email
            })
            .ToListAsync();

        return users;
    }

    public async Task<UserSearchResult?> GetUserByIdAsync(Guid userId)
    {
        var user = await _context.Users
            .Where(u => u.Id == userId && u.Status == UserStatus.Active)
            .Select(u => new UserSearchResult
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email
            })
            .FirstOrDefaultAsync();

        return user;
    }
}