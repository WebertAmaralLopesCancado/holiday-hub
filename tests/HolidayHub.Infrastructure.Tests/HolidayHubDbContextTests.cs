using HolidayHub.Domain;
using HolidayHub.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HolidayHub.Infrastructure.Tests;

public class HolidayHubDbContextTests
{
    [Fact]
    public async Task MigrationCreatesExpectedHolidaysSchema()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);

        await context.Database.MigrateAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA table_info('Holidays');";
        await using var reader = await command.ExecuteReaderAsync();
        var columns = new HashSet<string>(StringComparer.Ordinal);

        while (await reader.ReadAsync())
        {
            columns.Add(reader.GetString(1));
        }

        Assert.True(columns.SetEquals(
            ["Id", "Date", "Name", "Description", "Legislation", "Type", "IsManuallyModified"]));
    }

    [Fact]
    public async Task UniqueNaturalKeyRejectsDuplicateHoliday()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
        context.Holidays.Add(new Holiday("Confraternização Universal", new DateOnly(2026, 1, 1)));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        context.Holidays.Add(new Holiday("Confraternização Universal", new DateOnly(2026, 1, 1)));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task DateOnlyRoundTripsWithoutDateShift()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = CreateContext(connection);
        await context.Database.MigrateAsync();
        context.Holidays.Add(new Holiday("Natal", new DateOnly(2026, 12, 25)));
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var holiday = await context.Holidays.SingleAsync();

        Assert.Equal(new DateOnly(2026, 12, 25), holiday.Date);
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
