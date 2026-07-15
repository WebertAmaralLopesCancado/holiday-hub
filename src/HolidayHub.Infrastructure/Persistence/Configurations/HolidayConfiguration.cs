using HolidayHub.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HolidayHub.Infrastructure.Persistence.Configurations;

public sealed class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
{
    public void Configure(EntityTypeBuilder<Holiday> builder)
    {
        builder.ToTable("Holidays");

        builder.HasKey(holiday => holiday.Id);

        builder.Property(holiday => holiday.Id)
            .ValueGeneratedOnAdd();

        builder.Property(holiday => holiday.Date)
            .HasColumnType("TEXT")
            .IsRequired();

        builder.Property(holiday => holiday.Name)
            .IsRequired();

        builder.Property(holiday => holiday.Description);
        builder.Property(holiday => holiday.Legislation);
        builder.Property(holiday => holiday.Type);

        builder.Property(holiday => holiday.IsManuallyModified)
            .HasDefaultValue(false)
            .IsRequired();

        builder.HasIndex(holiday => new { holiday.Date, holiday.Name })
            .IsUnique()
            .HasDatabaseName("UX_Holidays_Date_Name");
    }
}
