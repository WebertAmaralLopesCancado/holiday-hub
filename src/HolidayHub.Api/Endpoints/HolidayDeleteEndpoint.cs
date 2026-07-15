using HolidayHub.Application.Exceptions;
using HolidayHub.Application.Services;

namespace HolidayHub.Api.Endpoints;

public static class HolidayDeleteEndpoint
{
    public static IEndpointRouteBuilder MapHolidayDelete(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapDelete("/api/holidays/{id:int}", DeleteAsync)
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);
        return endpoints;
    }

    private static async Task<IResult> DeleteAsync(
        int id,
        IHolidayService service,
        CancellationToken cancellationToken)
    {
        try
        {
            await service.DeleteAsync(id, cancellationToken);
            return Results.NoContent();
        }
        catch (HolidayNotFoundException)
        {
            return Results.NotFound();
        }
    }
}
