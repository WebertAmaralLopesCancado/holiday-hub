using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HolidayHub.Api.Tests;

public class HolidaysListEndpointTests
{
    [Fact]
    public async Task EmptyCollectionReturnsSuccessfulDefaultPage()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/holidays");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(body.GetProperty("items").EnumerateArray());
        Assert.Equal(0, body.GetProperty("totalCount").GetInt32());
        Assert.Equal(1, body.GetProperty("page").GetInt32());
        Assert.Equal(5, body.GetProperty("pageSize").GetInt32());
    }

    [Fact]
    public async Task SecondPageUsesDefaultPageSizeAndPreservesTotalAndOrdering()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        for (var day = 12; day >= 1; day--)
        {
            await CreateHolidayAsync(client, $"Holiday {day:00}", $"2026-01-{day:00}");
        }

        var response = await client.GetAsync("/api/holidays?page=2");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var items = body.GetProperty("items").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(5, items.Length);
        Assert.Equal(12, body.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, body.GetProperty("page").GetInt32());
        Assert.Equal(5, body.GetProperty("pageSize").GetInt32());
        Assert.Equal(
            ["2026-01-06", "2026-01-07", "2026-01-08", "2026-01-09", "2026-01-10"],
            items.Select(item => item.GetProperty("date").GetString()).ToArray());
    }

    [Fact]
    public async Task NameFilterIsPartialAndCaseInsensitive()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        await CreateHolidayAsync(client, "Natal", "2026-12-25");
        await CreateHolidayAsync(client, "Véspera de Natal", "2026-12-24");
        await CreateHolidayAsync(client, "Páscoa", "2026-04-05");

        var response = await client.GetAsync("/api/holidays?name=natal");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var names = body.GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("name").GetString())
            .ToArray();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, body.GetProperty("totalCount").GetInt32());
        Assert.Equal(["Véspera de Natal", "Natal"], names);
    }

    [Fact]
    public async Task DateFilterUsesExactDateOnlyContract()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        await CreateHolidayAsync(client, "Natal 2025", "2025-12-25");
        await CreateHolidayAsync(client, "Natal", "2026-12-25");

        var response = await client.GetAsync("/api/holidays?date=2026-12-25");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var item = Assert.Single(body.GetProperty("items").EnumerateArray());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, body.GetProperty("totalCount").GetInt32());
        Assert.Equal("2026-12-25", item.GetProperty("date").GetString());
        Assert.Equal("Natal", item.GetProperty("name").GetString());
    }

    [Fact]
    public async Task PageSizeAboveMaximumIsCappedAtFifty()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/holidays?pageSize=100");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(50, body.GetProperty("pageSize").GetInt32());
    }

    [Fact]
    public async Task PageWithoutItemsRemainsSuccessfulAndKeepsFilteredTotal()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        await CreateHolidayAsync(client, "Natal", "2026-12-25");

        var response = await client.GetAsync("/api/holidays?page=2");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Empty(body.GetProperty("items").EnumerateArray());
        Assert.Equal(1, body.GetProperty("totalCount").GetInt32());
    }

    [Theory]
    [InlineData("/api/holidays?page=0")]
    [InlineData("/api/holidays?date=25-12-2026")]
    public async Task InvalidDocumentedQueryParameterReturnsBadRequest(string url)
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task CreateHolidayAsync(HttpClient client, string name, string date)
    {
        var response = await client.PostAsJsonAsync("/api/holidays", new { name, date });
        response.EnsureSuccessStatusCode();
    }
}
