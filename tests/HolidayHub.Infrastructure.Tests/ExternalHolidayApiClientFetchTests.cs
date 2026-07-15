using System.Net;
using System.Text;
using HolidayHub.Infrastructure.ExternalApi;

namespace HolidayHub.Infrastructure.Tests;

public class ExternalHolidayApiClientFetchTests
{
    [Fact]
    public async Task GetRawHolidaysAsyncDeserializesObservedPayload()
    {
        const string json = """
            [
              {
                "date": "25/12",
                "title": "Natal",
                "description": "Celebração natalina",
                "legislation": "Lei nº 10.607",
                "type": "feriado",
                "startTime": "",
                "endTime": "",
                "variableDates": {}
              },
              {
                "date": "",
                "title": "Sexta-Feira da Paixão",
                "description": "Paixão de Cristo",
                "legislation": "Lei nº 9.093",
                "type": "feriado",
                "startTime": "",
                "endTime": "",
                "variableDates": { "2020": "10/04" }
              }
            ]
            """;
        var handler = new StubHttpMessageHandler(json);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://example.test/feriados/nacionais.json")
        };
        var client = new ExternalHolidayRawClient(httpClient);

        var holidays = await client.GetRawHolidaysAsync(default);

        Assert.Equal(2, holidays.Count);
        Assert.Equal(new Uri("http://example.test/feriados/nacionais.json"), handler.RequestUri);

        var fixedHoliday = holidays[0];
        Assert.Equal("25/12", fixedHoliday.Date);
        Assert.Equal("Natal", fixedHoliday.Title);
        Assert.Equal("Celebração natalina", fixedHoliday.Description);
        Assert.Equal("Lei nº 10.607", fixedHoliday.Legislation);
        Assert.Equal("feriado", fixedHoliday.Type);
        Assert.Equal("", fixedHoliday.StartTime);
        Assert.Equal("", fixedHoliday.EndTime);
        Assert.Empty(fixedHoliday.VariableDates);

        var variableHoliday = holidays[1];
        Assert.Equal("", variableHoliday.Date);
        Assert.Equal("Sexta-Feira da Paixão", variableHoliday.Title);
        Assert.Equal("Paixão de Cristo", variableHoliday.Description);
        Assert.Equal("Lei nº 9.093", variableHoliday.Legislation);
        Assert.Equal("feriado", variableHoliday.Type);
        Assert.Equal("", variableHoliday.StartTime);
        Assert.Equal("", variableHoliday.EndTime);
        Assert.Equal("10/04", variableHoliday.VariableDates["2020"]);
    }

    private sealed class StubHttpMessageHandler(string responseContent) : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            });
        }
    }
}
