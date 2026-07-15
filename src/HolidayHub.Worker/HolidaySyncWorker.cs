using HolidayHub.Application.Services;
using HolidayHub.Infrastructure.Persistence;

namespace HolidayHub.Worker;

public sealed class HolidaySyncWorker(
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    WorkerOptions options,
    ILogger<HolidaySyncWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(
            TimeSpan.FromHours(options.SyncIntervalHours),
            timeProvider);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunCycleAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Holiday synchronization cycle failed.");
            }

            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken))
                {
                    break;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task RunCycleAsync(CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var synchronizationService = scope.ServiceProvider
            .GetRequiredService<IHolidaySynchronizationService>();
        var transaction = scope.ServiceProvider.GetRequiredService<SynchronizationTransaction>();
        var syncYear = GetSyncYear();

        await transaction.ExecuteAsync(
            token => synchronizationService.SynchronizeAsync(syncYear, token),
            ct);
    }

    private int GetSyncYear() => timeProvider.GetUtcNow().Year;
}
