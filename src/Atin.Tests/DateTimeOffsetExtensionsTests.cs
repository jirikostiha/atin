namespace Atin.Tests;

public class DateTimeOffsetExtensionsTests
{
    [Fact]
    public void RoundTo_M5()
    {
        var timeSpan = TimeSpan.FromMinutes(5);
        var dateTime = new DateTimeOffset(2024, 01, 14, 5, 12, 45, default);

        var result = dateTime.RoundTo(timeSpan);

        Assert.Equal(new DateTimeOffset(2024, 01, 14, 5, 15, 00, default), result);
    }

    [Fact]
    public void RoundDown_M5()
    {
        var timeSpan = TimeSpan.FromMinutes(5);
        var dateTime = new DateTimeOffset(2024, 01, 14, 5, 12, 45, default);

        var result = dateTime.RoundDown(timeSpan);

        Assert.Equal(new DateTimeOffset(2024, 01, 14, 5, 10, 00, default), result);
    }

    [Fact]
    public void RoundUp_M5()
    {
        var timeSpan = TimeSpan.FromMinutes(5);
        var dateTime = new DateTimeOffset(2024, 01, 14, 5, 12, 45, default);

        var result = dateTime.RoundUp(timeSpan);

        Assert.Equal(new DateTimeOffset(2024, 01, 14, 5, 15, 00, default), result);
    }

    [Fact]
    public void RoundUp_IntervalBeyondDateRange_Exception()
    {
        var dateTime = new DateTimeOffset(2024, 01, 14, 5, 12, 45, default);

        Assert.Throws<ArgumentOutOfRangeException>(() => dateTime.RoundUp(TimeSpan.MaxValue));
    }

    [Fact]
    public void RoundUp_DateOnBoundary_Unchanged()
    {
        var dateTime = new DateTimeOffset(2024, 01, 14, 5, 10, 00, TimeSpan.FromHours(2));

        var result = dateTime.RoundUp(TimeSpan.FromMinutes(5));

        Assert.Equal(dateTime, result);
        Assert.Equal(dateTime.Offset, result.Offset);
        Assert.Equal(DateTimeOffset.MinValue, DateTimeOffset.MinValue.RoundUp(TimeSpan.MaxValue));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Round_NotPositiveInterval_Exception(int minutes)
    {
        var dateTime = new DateTimeOffset(2024, 01, 14, 5, 12, 45, default);
        var interval = TimeSpan.FromMinutes(minutes);

        Assert.Throws<ArgumentOutOfRangeException>(() => dateTime.RoundTo(interval));
        Assert.Throws<ArgumentOutOfRangeException>(() => dateTime.RoundDown(interval));
        Assert.Throws<ArgumentOutOfRangeException>(() => dateTime.RoundUp(interval));
    }
}
