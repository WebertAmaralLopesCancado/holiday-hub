using System.Net.Http.Json;

namespace HolidayHub.Infrastructure.ExternalApi;

public sealed class ExternalHolidayApiClient
{
    public const string DefaultBaseUrl = "http://dadosbr.github.io/feriados/nacionais.json";

    private readonly HttpClient _httpClient;

    public ExternalHolidayApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress ??= new Uri(DefaultBaseUrl);
    }

    public async Task<IReadOnlyList<ExternalHolidayDto>> GetRawHolidaysAsync(
        CancellationToken ct)
    {
        using var response = await _httpClient.GetAsync(string.Empty, ct);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List<ExternalHolidayDto>>(cancellationToken: ct)
            ?? [];
    }
}
