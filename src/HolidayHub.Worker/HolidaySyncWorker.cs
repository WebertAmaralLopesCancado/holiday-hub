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
        SynchronizationResult? result = null;

        logger.LogInformation(
            "Holiday synchronization cycle started for sync year {SyncYear}.",
            syncYear);

        await transaction.ExecuteAsync(
            async token => result = await synchronizationService.SynchronizeAsync(syncYear, token),
            ct);

        if (result is null)
        {
            throw new InvalidOperationException("The synchronization cycle completed without a result.");
        }

        logger.LogInformation(
            "Holiday synchronization cycle completed. Inserted {InsertedCount}, updated {UpdatedCount}, protected {ProtectedCount}, unresolved {UnresolvedCount}.",
            result.InsertedCount,
            result.UpdatedCount,
            result.ProtectedCount,
            result.UnresolvedCount);
    }

    private int GetSyncYear() => timeProvider.GetUtcNow().Year;
}
