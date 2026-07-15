using HolidayHub.Api.Contracts;
using HolidayHub.Application.Services;

namespace HolidayHub.Api.Endpoints;

public static class HolidayGetByIdEndpoint
{
    public static IEndpointRouteBuilder MapHolidayGetById(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/holidays/{id:int}", GetByIdAsync);
        return endpoints;
    }

    private static async Task<IResult> GetByIdAsync(
        int id,
        IHolidayService service,
        CancellationToken cancellationToken)
    {
        var holiday = await service.GetByIdAsync(id, cancellationToken);

        return holiday is null
            ? Results.NotFound()
            : Results.Ok(HolidayResponse.FromDomain(holiday));
    }
}
