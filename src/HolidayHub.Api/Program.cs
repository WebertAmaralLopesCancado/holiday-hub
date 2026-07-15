using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Services;
using HolidayHub.Api.Endpoints;
using HolidayHub.Api.ErrorHandling;
using HolidayHub.Infrastructure.Persistence;
using HolidayHub.Infrastructure.Repositories;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddFilter("Microsoft.AspNetCore.Diagnostics.ExceptionHandlerMiddleware", LogLevel.None);

var connectionString = builder.Configuration.GetConnectionString("HolidayHubDatabase")
    ?? throw new InvalidOperationException("ConnectionStrings:HolidayHubDatabase is required.");

builder.Services.AddDbContext<HolidayHubDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IHolidayRepository, HolidayRepository>();
builder.Services.AddScoped<IHolidayService, HolidayService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<HolidayHubDbContext>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<HolidayHubDbContext>();
    await dbContext.Database.MigrateAsync();
}

app.MapGet("/", () => Results.Ok(new { status = "HolidayHub API" }));
app.MapHolidayCreation();
app.MapHolidayGetById();
app.MapHolidayList();
app.MapHolidayUpdate();
app.MapHolidayDelete();
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        await JsonSerializer.SerializeAsync(
            context.Response.Body,
            new { status = report.Status.ToString() },
            cancellationToken: context.RequestAborted);
    }
});

app.Run();

public partial class Program;
