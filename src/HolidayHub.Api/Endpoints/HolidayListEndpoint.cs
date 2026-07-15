using System.Globalization;
using HolidayHub.Api.Contracts;
using HolidayHub.Application.Queries;
using HolidayHub.Application.Services;

namespace HolidayHub.Api.Endpoints;

public static class HolidayListEndpoint
{
    private const int DefaultPage = 1;
    private const int DefaultPageSize = 5;
    private const int MaximumPageSize = 50;

    public static IEndpointRouteBuilder MapHolidayList(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/holidays", GetPagedAsync)
            .Produces<PagedHolidayResponse>()
            .Produces(StatusCodes.Status400BadRequest);
        return endpoints;
    }

    private static async Task<IResult> GetPagedAsync(
        IHolidayService service,
        CancellationToken cancellationToken,
        int page = DefaultPage,
        int pageSize = DefaultPageSize,
        string? name = null,
        string? date = null)
    {
        if (page < 1)
        {
            throw new ArgumentException("Page must be at least 1.", nameof(page));
        }

        DateOnly? dateFilter = null;
        if (date is not null)
        {
            if (!DateOnly.TryParseExact(
                    date,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var parsedDate))
            {
                throw new ArgumentException("Date must use yyyy-MM-dd format.", nameof(date));
            }

            dateFilter = parsedDate;
        }

        var query = new HolidayQuery(
            page,
            Math.Min(pageSize, MaximumPageSize),
            name,
            dateFilter);
        var result = await service.GetPagedAsync(query, cancellationToken);

        return Results.Ok(PagedHolidayResponse.FromApplication(result));
    }
}
