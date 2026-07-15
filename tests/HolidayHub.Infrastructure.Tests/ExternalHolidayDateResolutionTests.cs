using System.Net;
using System.Text;
using HolidayHub.Application.Abstractions;
using HolidayHub.Infrastructure.ExternalApi;
using Microsoft.Extensions.Logging;

namespace HolidayHub.Infrastructure.Tests;

public class ExternalHolidayDateResolutionTests
{
    [Fact]
    public async Task FixedHolidayUsesSyncYearAndMapsResolvedFields()
    {
        var (client, _) = CreateClient("""
            {"date":"25/12","title":"  Natal  ","description":"Celebração","legislation":"Lei","type":"feriado","startTime":"00:00","endTime":"23:59","variableDates":{}}
            """);

        var holidays = await client.GetResolvedHolidaysAsync(2026, default);

        var holiday = Assert.Single(holidays);
        Assert.Equal("Natal", holiday.Name);
        Assert.Equal(new DateOnly(2026, 12, 25), holiday.Date);
        Assert.Equal("Celebração", holiday.Description);
        Assert.Equal("Lei", holiday.Legislation);
        Assert.Equal("feriado", holiday.Type);
    }

    [Fact]
    public async Task VariableHolidayUsesEntryForSyncYear()
    {
        var (client, _) = CreateClient("""
            {"date":"","title":"Sexta-Feira da Paixão","description":"Paixão","legislation":"Lei","type":"feriado","startTime":"","endTime":"","variableDates":{"2026":"03/04"}}
            """);

        var holidays = await client.GetResolvedHolidaysAsync(2026, default);

        Assert.Equal(new DateOnly(2026, 4, 3), Assert.Single(holidays).Date);
    }

    [Fact]
    public async Task VariableHolidayWithoutSyncYearIsIgnoredWithWarning()
    {
        var (client, logger) = CreateClient("""
            {"date":"","title":"Corpus Christi","description":"","legislation":"","type":"feriado","startTime":"","endTime":"","variableDates":{"2025":"19/06"}}
            """);

        var holidays = await client.GetResolvedHolidaysAsync(2026, default);

        Assert.Empty(holidays);
        Assert.Contains(logger.Warnings, warning =>
            warning.Contains("Corpus Christi") && warning.Contains("2026"));
    }

    [Fact]
    public async Task EmptyVariableDatesIsIgnoredWithWarning()
    {
        var (client, logger) = CreateClient("""
            {"date":"","title":"Feriado móvel","description":"","legislation":"","type":"feriado","startTime":"","endTime":"","variableDates":{}}
            """);

        var holidays = await client.GetResolvedHolidaysAsync(2026, default);

        Assert.Empty(holidays);
        Assert.Contains(logger.Warnings, warning => warning.Contains("Feriado móvel"));
    }

    [Theory]
    [InlineData("data-inválida")]
    [InlineData("31/02")]
    public async Task InvalidDateIsIgnoredWithWarning(string date)
    {
        var (client, logger) = CreateClient(
            "{\"date\":\"" + date +
            "\",\"title\":\"Data problemática\",\"description\":\"\",\"legislation\":\"\"," +
            "\"type\":\"feriado\",\"startTime\":\"\",\"endTime\":\"\",\"variableDates\":{}}");

        var holidays = await client.GetResolvedHolidaysAsync(2026, default);

        Assert.Empty(holidays);
        Assert.Contains(logger.Warnings, warning =>
            warning.Contains("Data problemática") && warning.Contains("inválida"));
    }

    private static (IExternalHolidayApiClient Client, RecordingLogger Logger) CreateClient(
        string holidayJson)
    {
        var handler = new StubHttpMessageHandler($"[{holidayJson}]");
        var rawClient = new ExternalHolidayRawClient(new HttpClient(handler)
        {
            BaseAddress = new Uri("http://example.test/feriados.json")
        });
        var logger = new RecordingLogger();
        IExternalHolidayApiClient client = new ExternalHolidayApiClient(
            rawClient,
            new HolidayDateResolver(),
            logger);

        return (client, logger);
    }

    private sealed class StubHttpMessageHandler(string responseContent) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            });
    }

    private sealed class RecordingLogger : ILogger<ExternalHolidayApiClient>
    {
        public List<string> Warnings { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning)
            {
                Warnings.Add(formatter(state, exception));
            }
        }
    }
}
