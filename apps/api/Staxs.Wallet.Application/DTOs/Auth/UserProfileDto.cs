namespace Staxs.Wallet.Application.DTOs.Auth;

public class UserProfileDto
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string Username { get; set; }
    public required string Role { get; set; }
    public required string Status { get; set; }
    public bool IsFrozen { get; set; }
}