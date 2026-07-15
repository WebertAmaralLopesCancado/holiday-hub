using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using HolidayHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HolidayHub.Api.Tests;

public class HolidaysCreateEndpointTests(HolidayHubWebApplicationFactory factory)
    : IClassFixture<HolidayHubWebApplicationFactory>
{
    [Fact]
    public async Task ValidRequestReturnsCreatedResponseLocationAndPersistsHoliday()
    {
        using var client = factory.CreateClient();
        var request = new
        {
            name = "Tiradentes",
            date = "2026-04-21",
            description = "Herói nacional",
            legislation = "Lei",
            type = "feriado"
        };

        var response = await client.PostAsJsonAsync("/api/holidays", request);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var id = body.GetProperty("id").GetInt32();
        Assert.True(id > 0);
        Assert.Equal($"/api/holidays/{id}", response.Headers.Location?.OriginalString);
        Assert.Equal("2026-04-21", body.GetProperty("date").GetString());
        Assert.Equal("Tiradentes", body.GetProperty("name").GetString());

        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<HolidayHubDbContext>();
        Assert.True(await context.Holidays.AnyAsync(holiday => holiday.Id == id));
    }

    [Fact]
    public async Task DuplicateNaturalKeyReturnsConflict()
    {
        using var client = factory.CreateClient();
        var request = new { name = "Duplicado", date = "2026-08-15" };
        var first = await client.PostAsJsonAsync("/api/holidays", request);

        var duplicate = await client.PostAsJsonAsync("/api/holidays", request);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);
    }

    [Fact]
    public async Task EmptyNameReturnsBadRequestIdentifyingNameField()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/holidays",
            new { name = "", date = "2026-12-25" });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("name", body, StringComparison.OrdinalIgnoreCase);
    }
}
