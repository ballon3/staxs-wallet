using Staxs.Wallet.Application.DTOs.Dashboard;

namespace Staxs.Wallet.Application.Services;

public interface IDashboardService
{
    Task<DashboardResponse> GetDashboardDataAsync(Guid userId);
}