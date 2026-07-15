using HolidayHub.Api.Contracts;
using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Exceptions;
using HolidayHub.Application.Services;

namespace HolidayHub.Api.Endpoints;

public static class HolidayCreationEndpoint
{
    public static IEndpointRouteBuilder MapHolidayCreation(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/holidays", CreateAsync)
            .Accepts<CreateHolidayRequest>("application/json")
            .Produces<HolidayResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);
        return endpoints;
    }

    private static async Task<IResult> CreateAsync(
        CreateHolidayRequest request,
        IHolidayService service,
        CancellationToken cancellationToken)
    {
        try
        {
            var holiday = await service.CreateAsync(
                request.Name,
                request.Date,
                request.Description,
                request.Legislation,
                request.Type,
                cancellationToken);

            var response = HolidayResponse.FromDomain(holiday);
            return Results.Created($"/api/holidays/{holiday.Id}", response);
        }
        catch (HolidayNaturalKeyConflictException)
        {
            return Results.Conflict();
        }
        catch (ArgumentException exception)
        {
            var field = string.IsNullOrWhiteSpace(exception.ParamName)
                ? "request"
                : exception.ParamName;

            return Results.ValidationProblem(
                new Dictionary<string, string[]> { [field] = [exception.Message] });
        }
    }
}
