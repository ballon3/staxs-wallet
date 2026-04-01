using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Staxs.Wallet.Application.DTOs.User;
using Staxs.Wallet.Application.Services;

namespace Staxs.Wallet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<UserSearchResult>>> SearchUsers([FromQuery] string q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return BadRequest("Search query is required");
        }

        var results = await _userService.SearchUsersAsync(q);
        return Ok(results);
    }
}