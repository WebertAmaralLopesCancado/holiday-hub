using HolidayHub.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace HolidayHub.Api.ErrorHandling;

public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problemDetails = CreateProblemDetails(httpContext, exception);

        if (problemDetails.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(
                exception,
                "Unhandled API exception. Trace id {TraceId}.",
                httpContext.TraceIdentifier);
        }

        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });

        return true;
    }

    private static ProblemDetails CreateProblemDetails(HttpContext context, Exception exception)
    {
        ProblemDetails problem = exception switch
        {
            BadHttpRequestException badRequest => Create(
                StatusCodes.Status400BadRequest,
                "Invalid Request",
                badRequest.Message),
            HolidayNotFoundException => Create(
                StatusCodes.Status404NotFound,
                "Resource Not Found",
                exception.Message),
            HolidayNaturalKeyConflictException => Create(
                StatusCodes.Status409Conflict,
                "Holiday Already Exists",
                exception.Message),
            ArgumentException argument => new HttpValidationProblemDetails(
                new Dictionary<string, string[]>
                {
                    [string.IsNullOrWhiteSpace(argument.ParamName) ? "request" : argument.ParamName] =
                        [argument.Message]
                })
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Failed",
                Detail = argument.Message
            },
            _ => Create(
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred.")
        };

        problem.Instance = context.Request.Path;
        problem.Extensions["traceId"] = context.TraceIdentifier;
        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        return problem;
    }

    private static ProblemDetails Create(int status, string title, string detail) => new()
    {
        Type = status switch
        {
            StatusCodes.Status400BadRequest => "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            StatusCodes.Status404NotFound => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
            StatusCodes.Status409Conflict => "https://tools.ietf.org/html/rfc9110#section-15.5.10",
            _ => "https://tools.ietf.org/html/rfc9110#section-15.6.1"
        },
        Status = status,
        Title = title,
        Detail = detail
    };
}
