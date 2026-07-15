using System.Net.Http.Json;
using System.Text.Json;
using Polly.Timeout;

namespace HolidayHub.Infrastructure.ExternalApi;

public sealed class ExternalHolidayRawClient
{
    public const string DefaultBaseUrl = "http://dadosbr.github.io/feriados/nacionais.json";

    private readonly HttpClient _httpClient;

    public ExternalHolidayRawClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress ??= new Uri(DefaultBaseUrl);
    }

    public async Task<IReadOnlyList<ExternalHolidayDto>> GetRawHolidaysAsync(CancellationToken ct)
    {
        try
        {
            using var response = await _httpClient.GetAsync(string.Empty, ct);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<ExternalHolidayDto>>(
                cancellationToken: ct) ?? [];
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (
            exception is HttpRequestException or JsonException or NotSupportedException or TimeoutRejectedException)
        {
            throw new ExternalHolidaySyncException(
                "The external holiday payload could not be retrieved or parsed.",
                exception);
        }
    }
}
