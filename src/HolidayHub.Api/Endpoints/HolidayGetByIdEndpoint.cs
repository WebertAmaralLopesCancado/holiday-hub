using HolidayHub.Api.Contracts;
using HolidayHub.Application.Services;
using HolidayHub.Application.Exceptions;

namespace HolidayHub.Api.Endpoints;

public static class HolidayGetByIdEndpoint
{
    public static IEndpointRouteBuilder MapHolidayGetById(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/holidays/{id:int}", GetByIdAsync)
            .Produces<HolidayResponse>()
            .Produces(StatusCodes.Status404NotFound);
        return endpoints;
    }

    private static async Task<IResult> GetByIdAsync(
        int id,
        IHolidayService service,
        CancellationToken cancellationToken)
    {
        var holiday = await service.GetByIdAsync(id, cancellationToken);

        if (holiday is null)
        {
            throw new HolidayNotFoundException(id);
        }

        return Results.Ok(HolidayResponse.FromDomain(holiday));
    }
}
