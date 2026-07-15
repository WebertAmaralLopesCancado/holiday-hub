using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HolidayHub.Api.Tests;

public class OpenApiDocumentTests(HolidayHubWebApplicationFactory factory)
    : IClassFixture<HolidayHubWebApplicationFactory>
{
    [Fact]
    public async Task DocumentDescribesHolidayEndpointsContractsAndDateOnly()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/v1/swagger.json");
        var document = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var paths = document.GetProperty("paths");
        Assert.True(paths.GetProperty("/api/holidays").TryGetProperty("post", out _));
        Assert.True(paths.GetProperty("/api/holidays").TryGetProperty("get", out var list));
        Assert.True(paths.GetProperty("/api/holidays/{id}").TryGetProperty("get", out _));
        Assert.True(paths.GetProperty("/api/holidays/{id}").TryGetProperty("put", out _));
        Assert.True(paths.GetProperty("/api/holidays/{id}").TryGetProperty("delete", out _));

        var queryNames = list.GetProperty("parameters").EnumerateArray()
            .Select(parameter => parameter.GetProperty("name").GetString())
            .ToArray();
        Assert.All(new[] { "page", "pageSize", "name", "date" }, name => Assert.Contains(name, queryNames));

        var schemas = document.GetProperty("components").GetProperty("schemas");
        Assert.True(schemas.TryGetProperty("CreateHolidayRequest", out _));
        Assert.True(schemas.TryGetProperty("UpdateHolidayRequest", out _));
        Assert.True(schemas.TryGetProperty("HolidayResponse", out var holiday));
        Assert.True(schemas.TryGetProperty("PagedHolidayResponse", out _));
        var date = holiday.GetProperty("properties").GetProperty("date");
        Assert.Equal("string", date.GetProperty("type").GetString());
        Assert.Equal("date", date.GetProperty("format").GetString());
        Assert.DoesNotContain("date-time", document.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task SwaggerUiIsAvailableInDevelopment()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/swagger/index.html");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
