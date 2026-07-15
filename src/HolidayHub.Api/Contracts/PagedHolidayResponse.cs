using HolidayHub.Application.Queries;
using HolidayHub.Domain;

namespace HolidayHub.Api.Contracts;

public sealed record PagedHolidayResponse(
    IReadOnlyList<HolidayResponse> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public static PagedHolidayResponse FromApplication(PagedResult<Holiday> result)
    {
        var items = new HolidayResponse[result.Items.Count];

        for (var index = 0; index < result.Items.Count; index++)
        {
            items[index] = HolidayResponse.FromDomain(result.Items[index]);
        }

        return new PagedHolidayResponse(
            items,
            result.TotalCount,
            result.Page,
            result.PageSize);
    }
}
