using HolidayHub.Domain;

namespace HolidayHub.Domain.Tests;

public class HolidayTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ConstructorRejectsMissingName(string? name)
    {
        var action = () => new Holiday(name!, new DateOnly(2026, 1, 1));

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void ConstructorRejectsMissingDate()
    {
        var action = () => new Holiday("Confraternização Universal", default);

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void ConstructorCreatesHolidayWithExpectedDefaults()
    {
        var date = new DateOnly(2026, 1, 1);

        var holiday = new Holiday("Confraternização Universal", date);

        Assert.Equal(0, holiday.Id);
        Assert.Equal(date, holiday.Date);
        Assert.Equal("Confraternização Universal", holiday.Name);
        Assert.Null(holiday.Description);
        Assert.Null(holiday.Legislation);
        Assert.Null(holiday.Type);
        Assert.False(holiday.IsManuallyModified);
    }

    [Fact]
    public void UpdateRejectsMissingName()
    {
        var holiday = new Holiday("Confraternização Universal", new DateOnly(2026, 1, 1));

        var action = () => holiday.Update("", new DateOnly(2026, 4, 21));

        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void UpdateRejectsMissingDate()
    {
        var holiday = new Holiday("Confraternização Universal", new DateOnly(2026, 1, 1));

        var action = () => holiday.Update("Tiradentes", default);

        Assert.Throws<ArgumentException>(action);
    }
}
