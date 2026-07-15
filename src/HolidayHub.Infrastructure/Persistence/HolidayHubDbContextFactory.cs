using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HolidayHub.Infrastructure.Persistence;

public sealed class HolidayHubDbContextFactory : IDesignTimeDbContextFactory<HolidayHubDbContext>
{
    public HolidayHubDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<HolidayHubDbContext>()
            .UseSqlite("Data Source=holidayhub-design.db")
            .Options;

        return new HolidayHubDbContext(options);
    }
}
