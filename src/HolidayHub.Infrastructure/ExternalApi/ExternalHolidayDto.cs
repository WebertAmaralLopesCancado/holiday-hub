using System.Text.Json.Serialization;

namespace HolidayHub.Infrastructure.ExternalApi;

public sealed class ExternalHolidayDto
{
    [JsonPropertyName("date")]
    public string Date { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; init; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; init; } = string.Empty;

    [JsonPropertyName("legislation")]
    public string Legislation { get; init; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; init; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; init; } = string.Empty;

    [JsonPropertyName("variableDates")]
    public IDictionary<string, string> VariableDates { get; init; } =
        new Dictionary<string, string>();
}
