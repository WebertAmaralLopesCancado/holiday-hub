using System.Globalization;
using HolidayHub.Application.Models;

namespace HolidayHub.Infrastructure.ExternalApi;

public sealed class HolidayDateResolver
{
    public bool TryResolve(
        ExternalHolidayDto source,
        int syncYear,
        out ResolvedHoliday resolvedHoliday,
        out string failureReason)
    {
        var dateText = source.Date;

        if (string.IsNullOrWhiteSpace(dateText))
        {
            var yearKey = syncYear.ToString(CultureInfo.InvariantCulture);

            if (source.VariableDates is null ||
                !source.VariableDates.TryGetValue(yearKey, out dateText) ||
                string.IsNullOrWhiteSpace(dateText))
            {
                resolvedHoliday = null!;
                failureReason = $"ano {yearKey} ausente em variableDates";
                return false;
            }
        }

        if (!DateOnly.TryParseExact(
                $"{dateText}/{syncYear}",
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var date))
        {
            resolvedHoliday = null!;
            failureReason = $"data inválida: {dateText}";
            return false;
        }

        resolvedHoliday = new ResolvedHoliday(
            source.Title.Trim(),
            date,
            source.Description,
            source.Legislation,
            source.Type);
        failureReason = string.Empty;
        return true;
    }
}
