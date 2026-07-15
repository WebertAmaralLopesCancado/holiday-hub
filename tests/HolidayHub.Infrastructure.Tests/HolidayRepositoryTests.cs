using HolidayHub.Application.Queries;
using HolidayHub.Domain;
using HolidayHub.Infrastructure.Persistence;
using HolidayHub.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HolidayHub.Infrastructure.Tests;

public class HolidayRepositoryTests
{
    [Fact]
    public async Task CrudMethodsAndNaturalKeyOperateAgainstSqlite()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
        var repository = new HolidayRepository(context);
        var holiday = new Holiday("Natal", new DateOnly(2026, 12, 25));

        await repository.AddAsync(holiday, default);

        Assert.True(holiday.Id > 0);
        Assert.Same(holiday, await repository.GetByIdAsync(holiday.Id, default));
        Assert.Same(
            holiday,
            await repository.GetByNaturalKeyAsync(holiday.Date, holiday.Name, default));

        holiday.Update("Natal Nacional", holiday.Date, "Celebração");
        await repository.UpdateAsync(holiday, default);
        context.ChangeTracker.Clear();

        var updated = await repository.GetByIdAsync(holiday.Id, default);
        Assert.Equal("Natal Nacional", updated!.Name);
        Assert.Equal("Celebração", updated.Description);

        await repository.DeleteAsync(updated, default);

        Assert.Null(await repository.GetByIdAsync(holiday.Id, default));
    }

    [Fact]
    public async Task GetPagedAsyncOrdersAndPaginatesInDatabaseWithTotalBeforePaging()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
        await SeedAsync(context);
        var repository = new HolidayRepository(context);

        var result = await repository.GetPagedAsync(new HolidayQuery(2, 2), default);

        Assert.Equal(4, result.TotalCount);
        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Collection(
            result.Items,
            holiday => Assert.Equal("Tiradentes", holiday.Name),
            holiday => Assert.Equal("Natal", holiday.Name));
    }

    [Fact]
    public async Task GetPagedAsyncAppliesCaseInsensitiveContainsNameFilter()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
        await SeedAsync(context);
        var repository = new HolidayRepository(context);

        var result = await repository.GetPagedAsync(new HolidayQuery(1, 10, "nAt"), default);

        var holiday = Assert.Single(result.Items);
        Assert.Equal("Natal", holiday.Name);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task GetPagedAsyncAppliesExactDateFilter()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
        await SeedAsync(context);
        var repository = new HolidayRepository(context);
        var date = new DateOnly(2026, 1, 1);

        var result = await repository.GetPagedAsync(new HolidayQuery(1, 10, DateFilter: date), default);

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, holiday => Assert.Equal(date, holiday.Date));
        Assert.Equal(["Alpha", "Beta"], result.Items.Select(holiday => holiday.Name));
    }

    [Fact]
    public async Task AddedHolidayPersistsAfterFileDatabaseContextIsReopened()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"holidayhub-{Guid.NewGuid():N}.db");

        try
        {
            var options = new DbContextOptionsBuilder<HolidayHubDbContext>()
                .UseSqlite($"Data Source={databasePath};Pooling=False")
                .Options;

            await using (var writeContext = new HolidayHubDbContext(options))
            {
                await writeContext.Database.MigrateAsync();
                await new HolidayRepository(writeContext).AddAsync(
                    new Holiday("Natal", new DateOnly(2026, 12, 25)),
                    default);
            }

            await using (var readContext = new HolidayHubDbContext(options))
            {
                var persisted = await new HolidayRepository(readContext).GetByNaturalKeyAsync(
                    new DateOnly(2026, 12, 25),
                    "Natal",
                    default);

                Assert.NotNull(persisted);
            }
        }
        finally
        {
            File.Delete(databasePath);
        }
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

    private static async Task SeedAsync(HolidayHubDbContext context)
    {
        context.Holidays.AddRange(
            new Holiday("Beta", new DateOnly(2026, 1, 1)),
            new Holiday("Natal", new DateOnly(2026, 12, 25)),
            new Holiday("Alpha", new DateOnly(2026, 1, 1)),
            new Holiday("Tiradentes", new DateOnly(2026, 4, 21)));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
    }
}
