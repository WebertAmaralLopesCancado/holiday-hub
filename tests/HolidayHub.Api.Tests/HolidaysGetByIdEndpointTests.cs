using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HolidayHub.Api.Tests;

public class HolidaysGetByIdEndpointTests(HolidayHubWebApplicationFactory factory)
    : IClassFixture<HolidayHubWebApplicationFactory>
{
    [Fact]
    public async Task ExistingHolidayReturnsOkWithCompleteResponseContract()
    {
        using var client = factory.CreateClient();
        var creation = await client.PostAsJsonAsync(
            "/api/holidays",
            new
            {
                name = "Independência",
                date = "2026-09-07",
                description = "Independência do Brasil",
                legislation = "Lei federal",
                type = "feriado"
            });
        var created = await creation.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();

        var response = await client.GetAsync($"/api/holidays/{id}");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id, body.GetProperty("id").GetInt32());
        Assert.Equal("2026-09-07", body.GetProperty("date").GetString());
        Assert.Equal("Independência", body.GetProperty("name").GetString());
        Assert.Equal("Independência do Brasil", body.GetProperty("description").GetString());
        Assert.Equal("Lei federal", body.GetProperty("legislation").GetString());
        Assert.Equal("feriado", body.GetProperty("type").GetString());
        Assert.False(body.GetProperty("isManuallyModified").GetBoolean());
    }

    [Fact]
    public async Task MissingHolidayReturnsNotFound()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/holidays/2147483647");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
