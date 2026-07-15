using System.Net;
using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Services;
using HolidayHub.Infrastructure.Persistence;
using HolidayHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HolidayHub.Api.Tests;

public class ApiBootstrapTests(HolidayHubWebApplicationFactory factory)
    : IClassFixture<HolidayHubWebApplicationFactory>
{
    [Fact]
    public async Task ApiStartsAndCoreDependenciesAreResolvable()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var scope = factory.Services.CreateScope();
        Assert.IsType<HolidayHubDbContext>(scope.ServiceProvider.GetRequiredService<HolidayHubDbContext>());
        Assert.IsType<HolidayRepository>(scope.ServiceProvider.GetRequiredService<IHolidayRepository>());
        Assert.IsType<HolidayService>(scope.ServiceProvider.GetRequiredService<IHolidayService>());
    }

    [Fact]
    public async Task StartupAppliesMigrationToNewSqliteDatabase()
    {
        using var client = factory.CreateClient();
        _ = await client.GetAsync("/");
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolidayHubDbContext>();

        var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
        var holidaysTableExists = await context.Database
            .SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM sqlite_master WHERE type = 'table' AND name = 'Holidays'")
            .SingleAsync();

        Assert.Contains(appliedMigrations, migration => migration.EndsWith("_InitialCreate"));
        Assert.Equal(1, holidaysTableExists);
    }
}
