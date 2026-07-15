using HolidayHub.Api.Contracts;
using HolidayHub.Application.Exceptions;
using HolidayHub.Application.Services;

namespace HolidayHub.Api.Endpoints;

public static class HolidayUpdateEndpoint
{
    public static IEndpointRouteBuilder MapHolidayUpdate(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPut("/api/holidays/{id:int}", UpdateAsync)
            .Accepts<UpdateHolidayRequest>("application/json")
            .Produces<HolidayResponse>()
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);
        return endpoints;
    }

    private static async Task<IResult> UpdateAsync(
        int id,
        UpdateHolidayRequest request,
        IHolidayService service,
        CancellationToken cancellationToken)
    {
        var holiday = await service.UpdateAsync(
            id,
            request.Name,
            request.Date,
            request.Description,
            request.Legislation,
            request.Type,
            cancellationToken);

        return Results.Ok(HolidayResponse.FromDomain(holiday));
    }
}
