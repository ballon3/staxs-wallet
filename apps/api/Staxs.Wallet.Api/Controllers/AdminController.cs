using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Staxs.Wallet.Application.DTOs.Admin;
using Staxs.Wallet.Application.Services;
using System.Security.Claims;

namespace Staxs.Wallet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(IAdminService adminService, ILogger<AdminController> logger)
    {
        _adminService = adminService;
        _logger = logger;
    }

    /// <summary>
    /// Get all users for admin management
    /// </summary>
    [HttpGet("users")]
    public async Task<ActionResult<List<AdminUserDto>>> GetAllUsers()
    {
        var adminUserId = GetCurrentUserId();
        var users = await _adminService.GetAllUsersAsync(adminUserId);
        return Ok(users);
    }

    /// <summary>
    /// Admin-only endpoint to credit a user's account
    /// </summary>
    [HttpPost("topups")]
    public async Task<ActionResult<TopUpResponse>> TopUpUser([FromBody] TopUpRequest request)
    {
        var adminUserId = GetCurrentUserId();
        var response = await _adminService.TopUpUserAccountAsync(adminUserId, request);
        return Ok(response);
    }

    /// <summary>
    /// Admin can ban a user, banned user cannot log in
    /// </summary>
    [HttpPost("users/{userId:guid}/ban")]
    public async Task<ActionResult<UserActionResponse>> BanUser(Guid userId)
    {
        var adminUserId = GetCurrentUserId();
        var response = await _adminService.BanUserAsync(adminUserId, userId);
        return Ok(response);
    }

    /// <summary>
    /// Admin can unban a previously banned user
    /// </summary>
    [HttpPost("users/{userId:guid}/unban")]
    public async Task<ActionResult<UserActionResponse>> UnbanUser(Guid userId)
    {
        var adminUserId = GetCurrentUserId();
        var response = await _adminService.UnbanUserAsync(adminUserId, userId);
        return Ok(response);
    }

    /// <summary>
    /// Admin can freeze an account; frozen account cannot transact
    /// </summary>
    [HttpPost("users/{userId:guid}/freeze")]
    public async Task<ActionResult<UserActionResponse>> FreezeUser(Guid userId)
    {
        var adminUserId = GetCurrentUserId();
        var response = await _adminService.FreezeUserAsync(adminUserId, userId);
        return Ok(response);
    }

    /// <summary>
    /// Admin can unfreeze a previously frozen account
    /// </summary>
    [HttpPost("users/{userId:guid}/unfreeze")]
    public async Task<ActionResult<UserActionResponse>> UnfreezeUser(Guid userId)
    {
        var adminUserId = GetCurrentUserId();
        var response = await _adminService.UnfreezeUserAsync(adminUserId, userId);
        return Ok(response);
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("User ID not found in token");
        }
        return userId;
    }
}