using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HolidayHub.Api.Tests;

public class HolidaysUpdateEndpointTests
{
    [Fact]
    public async Task ExistingHolidayReturnsUpdatedResponseAndPersistsManualFlag()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        var id = await CreateHolidayAsync(client);
        var request = new
        {
            name = "Natal Atualizado",
            date = "2026-12-24",
            description = "Descrição atualizada",
            legislation = "Nova legislação",
            type = "ponto facultativo"
        };

        var response = await client.PutAsJsonAsync($"/api/holidays/{id}", request);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id, body.GetProperty("id").GetInt32());
        Assert.Equal("2026-12-24", body.GetProperty("date").GetString());
        Assert.Equal("Natal Atualizado", body.GetProperty("name").GetString());
        Assert.Equal("Descrição atualizada", body.GetProperty("description").GetString());
        Assert.Equal("Nova legislação", body.GetProperty("legislation").GetString());
        Assert.Equal("ponto facultativo", body.GetProperty("type").GetString());
        Assert.True(body.GetProperty("isManuallyModified").GetBoolean());

        var persisted = await client.GetFromJsonAsync<JsonElement>($"/api/holidays/{id}");
        Assert.Equal("Natal Atualizado", persisted.GetProperty("name").GetString());
        Assert.Equal("2026-12-24", persisted.GetProperty("date").GetString());
        Assert.True(persisted.GetProperty("isManuallyModified").GetBoolean());
    }

    [Fact]
    public async Task MissingHolidayReturnsNotFound()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();

        var response = await client.PutAsJsonAsync(
            "/api/holidays/2147483647",
            new { name = "Inexistente", date = "2026-01-01" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task EmptyNameReturnsBadRequestIdentifyingNameField()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        var id = await CreateHolidayAsync(client);

        var response = await client.PutAsJsonAsync(
            $"/api/holidays/{id}",
            new { name = "", date = "2026-12-25" });
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("name", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task InvalidDateContractReturnsBadRequest()
    {
        using var factory = new HolidayHubWebApplicationFactory();
        using var client = factory.CreateClient();
        var id = await CreateHolidayAsync(client);

        var response = await client.PutAsJsonAsync(
            $"/api/holidays/{id}",
            new { name = "Natal", date = "25/12/2026" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<int> CreateHolidayAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            "/api/holidays",
            new { name = "Natal", date = "2026-12-25" });
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("id").GetInt32();
    }
}
