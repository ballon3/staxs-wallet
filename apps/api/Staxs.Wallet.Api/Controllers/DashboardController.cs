using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Staxs.Wallet.Application.DTOs.Dashboard;
using Staxs.Wallet.Application.Services;
using System.Security.Claims;

namespace Staxs.Wallet.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> GetDashboard()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
            {
                return Unauthorized(new { message = "Invalid token" });
            }

            var dashboard = await _dashboardService.GetDashboardDataAsync(userId);
            return Ok(dashboard);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while fetching dashboard data" });
        }
    }
}