using HolidayHub.Application.Abstractions;
using HolidayHub.Application.Services;
using HolidayHub.Infrastructure.ExternalApi;
using HolidayHub.Infrastructure.Persistence;
using HolidayHub.Infrastructure.Repositories;
using HolidayHub.Worker;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("HolidayHubDatabase")
    ?? throw new InvalidOperationException("ConnectionStrings:HolidayHubDatabase is required.");
var workerOptions = new WorkerOptions
{
    SyncIntervalHours = builder.Configuration.GetValue<double?>("Worker:SyncIntervalHours") ?? 24
};

builder.Services.AddSingleton(workerOptions);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDbContext<HolidayHubDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IHolidayRepository, HolidayRepository>();
builder.Services.AddScoped<IHolidaySynchronizationService, HolidaySynchronizationService>();
builder.Services.AddScoped<SynchronizationTransaction>();
builder.Services.AddExternalHolidayApi(builder.Configuration);
builder.Services.AddHostedService<HolidaySyncWorker>();

var host = builder.Build();

await using (var scope = host.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<HolidayHubDbContext>().Database.MigrateAsync();
}

await host.RunAsync();
