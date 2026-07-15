using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HolidayHub.Api.Tests;

public class HealthCheckEndpointTests
{
    [Fact]
    public async Task AccessibleSqliteDatabaseReturnsHealthy()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Healthy", body.GetProperty("status").GetString());

        var openApi = await client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        Assert.False(openApi.GetProperty("paths").TryGetProperty("/health", out _));
    }

    [Fact]
    public async Task UnavailableSqliteDatabaseReturnsUnhealthy()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        await client.GetAsync("/");
        File.Delete(factory.DatabasePath);
        Directory.CreateDirectory(factory.DatabasePath);

        var response = await client.GetAsync("/health");
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Unhealthy", body.GetProperty("status").GetString());
    }
}
