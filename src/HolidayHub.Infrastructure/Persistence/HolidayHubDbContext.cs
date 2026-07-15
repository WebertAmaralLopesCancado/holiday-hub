using HolidayHub.Domain;
using Microsoft.EntityFrameworkCore;

namespace HolidayHub.Infrastructure.Persistence;

public sealed class HolidayHubDbContext(DbContextOptions<HolidayHubDbContext> options)
    : DbContext(options)
{
    public DbSet<Holiday> Holidays => Set<Holiday>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HolidayHubDbContext).Assembly);
    }
}
