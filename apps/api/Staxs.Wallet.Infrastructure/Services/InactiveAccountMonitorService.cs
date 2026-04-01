using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Staxs.Wallet.Infrastructure.Services;

public class InactiveAccountMonitorService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<InactiveAccountMonitorService> _logger;
    private readonly TimeSpan _checkInterval;

    public InactiveAccountMonitorService(
        IServiceScopeFactory scopeFactory,
        ILogger<InactiveAccountMonitorService> logger,
        IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var intervalMinutes = configuration.GetValue<int?>("AUTO_FREEZE_CHECK_INTERVAL_MINUTES") ?? 60 * 24;
        _checkInterval = TimeSpan.FromMinutes(Math.Clamp(intervalMinutes, 60, 60 * 24 * 7));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Inactive account monitor started. Interval: {Interval} minutes", _checkInterval.TotalMinutes);

        try
        {
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
        }
        catch (TaskCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunFreezeCycleAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to process inactive accounts");
            }

            try
            {
                await Task.Delay(_checkInterval, stoppingToken);
            }
            catch (TaskCanceledException)
            {
                break;
            }
        }
    }

    private async Task RunFreezeCycleAsync(CancellationToken token)
    {
        using var scope = _scopeFactory.CreateScope();
        var processor = scope.ServiceProvider.GetRequiredService<IInactiveAccountService>();
        var frozenCount = await processor.FreezeInactiveAccountsAsync(token);

        if (frozenCount > 0)
        {
            _logger.LogInformation("Auto-freeze monitor completed: {Count} accounts frozen", frozenCount);
        }
        else
        {
            _logger.LogInformation("Auto-freeze monitor completed: no inactive accounts detected");
        }
    }
}
