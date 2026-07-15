using HolidayHub.Domain;
using HolidayHub.Infrastructure.Persistence;
using HolidayHub.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HolidayHub.Infrastructure.Tests;

public class SynchronizationTransactionTests
{
    [Fact]
    public async Task ExecuteAsyncCommitsEveryWriteInSuccessfulBatchAndPropagatesCancellation()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
        var repository = new HolidayRepository(context);
        var transaction = new SynchronizationTransaction(context);
        using var cancellationSource = new CancellationTokenSource();
        CancellationToken receivedToken = default;

        await transaction.ExecuteAsync(
            async ct =>
            {
                receivedToken = ct;
                await repository.AddAsync(new Holiday("Alpha", new DateOnly(2026, 1, 1)), ct);
                await repository.AddAsync(new Holiday("Beta", new DateOnly(2026, 4, 21)), ct);
                await repository.AddAsync(new Holiday("Gamma", new DateOnly(2026, 12, 25)), ct);
            },
            cancellationSource.Token);

        context.ChangeTracker.Clear();
        Assert.Equal(3, await context.Holidays.CountAsync());
        Assert.Equal(cancellationSource.Token, receivedToken);
    }

    [Fact]
    public async Task ExecuteAsyncRollsBackEntireBatchWhenSecondWriteFails()
    {
        await using var connection = await OpenConnectionAsync();

        await using (var context = CreateContext(connection))
        {
            await context.Database.MigrateAsync();
            var repository = new HolidayRepository(context);
            var transaction = new SynchronizationTransaction(context);

            await Assert.ThrowsAsync<DbUpdateException>(() => transaction.ExecuteAsync(
                async ct =>
                {
                    await repository.AddAsync(
                        new Holiday("Natal", new DateOnly(2026, 12, 25)), ct);
                    await repository.AddAsync(
                        new Holiday("Natal", new DateOnly(2026, 12, 25)), ct);
                    await repository.AddAsync(
                        new Holiday("Nunca persistido", new DateOnly(2026, 12, 26)), ct);
                },
                default));
        }

        await using var verificationContext = CreateContext(connection);
        Assert.Equal(0, await verificationContext.Holidays.CountAsync());
    }

    private static async Task<SqliteConnection> OpenConnectionAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        return connection;
    }

    private static HolidayHubDbContext CreateContext(SqliteConnection connection)
    {
        var options = new DbContextOptionsBuilder<HolidayHubDbContext>()
            .UseSqlite(connection)
            .Options;

        return new HolidayHubDbContext(options);
    }
}
