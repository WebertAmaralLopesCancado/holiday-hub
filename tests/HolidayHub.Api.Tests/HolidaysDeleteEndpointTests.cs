using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HolidayHub.Api.Tests;

public class HolidaysDeleteEndpointTests
{
    [Fact]
    public async Task ExistingHolidayIsPhysicallyDeletedAndReturnsNoContent()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        var creation = await client.PostAsJsonAsync(
            "/api/holidays",
            new { name = "Holiday to delete", date = "2026-06-01" });
        var created = await creation.Content.ReadFromJsonAsync<JsonElement>();
        var id = created.GetProperty("id").GetInt32();

        var response = await client.DeleteAsync($"/api/holidays/{id}");
        var lookup = await client.GetAsync($"/api/holidays/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(0, response.Content.Headers.ContentLength);
        Assert.Equal(string.Empty, await response.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.NotFound, lookup.StatusCode);
    }

    [Fact]
    public async Task MissingHolidayReturnsNotFound()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync("/api/holidays/2147483647");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
