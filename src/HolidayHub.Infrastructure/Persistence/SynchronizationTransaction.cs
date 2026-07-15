namespace HolidayHub.Infrastructure.Persistence;

public sealed class SynchronizationTransaction(HolidayHubDbContext context)
{
    public async Task ExecuteAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct)
    {
        await using var transaction = await context.Database.BeginTransactionAsync(ct);

        try
        {
            await operation(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
