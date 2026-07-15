using System.Globalization;
using Microsoft.Extensions.Configuration;

namespace HolidayHub.Infrastructure.ExternalApi;

public sealed class ExternalApiOptions
{
    public const string SectionName = "Worker:ExternalApi";

    public string BaseUrl { get; set; } = ExternalHolidayRawClient.DefaultBaseUrl;

    public double TimeoutSeconds { get; set; } = 10;

    public int MaxRetryAttempts { get; set; } = 3;

    public double RetryBackoffSeconds { get; set; } = 2;

    public static ExternalApiOptions FromConfiguration(IConfiguration configuration)
    {
        var defaults = new ExternalApiOptions();
        var prefix = $"{SectionName}:";

        return new ExternalApiOptions
        {
            BaseUrl = configuration[$"{prefix}BaseUrl"] ?? defaults.BaseUrl,
            TimeoutSeconds = ReadDouble(configuration, $"{prefix}TimeoutSeconds", defaults.TimeoutSeconds),
            MaxRetryAttempts = ReadInt(
                configuration,
                $"{prefix}MaxRetryAttempts",
                defaults.MaxRetryAttempts),
            RetryBackoffSeconds = ReadDouble(
                configuration,
                $"{prefix}RetryBackoffSeconds",
                defaults.RetryBackoffSeconds)
        };
    }

    private static double ReadDouble(IConfiguration configuration, string key, double defaultValue) =>
        double.TryParse(
            configuration[key],
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out var value)
            ? value
            : defaultValue;

    private static int ReadInt(IConfiguration configuration, string key, int defaultValue) =>
        int.TryParse(
            configuration[key],
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var value)
            ? value
            : defaultValue;
}
