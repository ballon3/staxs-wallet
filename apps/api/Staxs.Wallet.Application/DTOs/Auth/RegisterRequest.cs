using System.ComponentModel.DataAnnotations;

namespace Staxs.Wallet.Application.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [EmailAddress]
    [MaxLength(255)]
    public required string Email { get; set; }

    [Required]
    [MinLength(2)]
    [MaxLength(50)]
    public required string Username { get; set; }

    [Required]
    [MinLength(8)]
    [MaxLength(128)]
    public required string Password { get; set; }
}