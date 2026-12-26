namespace Atin.Tests;

public class TimeSpanExtensionsTests
{
    [Fact]
    public void ToAtin_ForMixedTimeFrames()
    {
        TimeSpan timeSpan = new TimeSpan(7, 2, 3, 4);

        string result = timeSpan.ToAtin();

        Assert.Equal("W1H2M3S4", result);
    }

    [Fact]
    public void ToAtin_ForSingleDigit()
    {
        TimeSpan timeSpan = TimeSpan.FromDays(14);

        string result = timeSpan.ToAtin();

        Assert.Equal("W2", result);
    }

    [Fact]
    public void ToAtin_ForTwoDigits()
    {
        TimeSpan timeSpan = TimeSpan.FromMinutes(10);

        string result = timeSpan.ToAtin();

        Assert.Equal("M10", result);
    }

    [Fact]
    public void ToAtin_BeyondInt32Seconds()
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(2147483648);

        string result = timeSpan.ToAtin();

        Assert.Equal("W3550D5H3M14S8", result);
    }

    [Fact]
    public void ToAtin_OneTickBeforeFullSecond_NotRoundedUp()
    {
        TimeSpan timeSpan = TimeSpan.FromDays(14000) - TimeSpan.FromTicks(1);

        string result = timeSpan.ToAtin();

        Assert.Equal("W1999D6H23M59S59", result);
    }

    [Fact]
    public void RoundTo_ExceedsTimeSpanRange_Exception()
    {
        Assert.Throws<OverflowException>(() => TimeSpan.MaxValue.RoundTo(TimeSpan.FromMinutes(5)));
    }

    [Fact]
    public void RoundUp_ExceedsTimeSpanRange_Exception()
    {
        Assert.Throws<OverflowException>(() => TimeSpan.MaxValue.RoundUp(TimeSpan.FromMinutes(5)));
    }

    [Fact]
    public void RoundTo_M5()
    {
        var subInterval = TimeSpan.FromMinutes(5);
        var totalInterval = new TimeSpan(5, 12, 45);

        var result = totalInterval.RoundTo(subInterval);

        Assert.Equal(new TimeSpan(5, 15, 00), result);
    }

    [Fact]
    public void RoundDown_M5()
    {
        var subInterval = TimeSpan.FromMinutes(5);
        var totalInterval = new TimeSpan(5, 12, 45);

        var result = totalInterval.RoundDown(subInterval);

        Assert.Equal(new TimeSpan(5, 10, 00), result);
    }

    [Fact]
    public void RoundUp_M5()
    {
        var subInterval = TimeSpan.FromMinutes(5);
        var totalInterval = new TimeSpan(5, 12, 45);

        var result = totalInterval.RoundUp(subInterval);

        Assert.Equal(new TimeSpan(5, 15, 00), result);
    }

    [Theory]
    [InlineData(-7, -5, -10, -5)]
    [InlineData(-8, -10, -10, -5)]
    [InlineData(-10, -10, -10, -10)]
    [InlineData(-1, 0, -5, 0)]
    public void Round_NegativeInterval(int minutes, int nearest, int down, int up)
    {
        var interval = TimeSpan.FromMinutes(minutes);
        var subInterval = TimeSpan.FromMinutes(5);

        Assert.Equal(TimeSpan.FromMinutes(nearest), interval.RoundTo(subInterval));
        Assert.Equal(TimeSpan.FromMinutes(down), interval.RoundDown(subInterval));
        Assert.Equal(TimeSpan.FromMinutes(up), interval.RoundUp(subInterval));
    }

    [Fact]
    public void RoundTo_Midpoint_RoundsUp()
    {
        Assert.Equal(TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(5).RoundTo(TimeSpan.FromMinutes(10)));
        Assert.Equal(TimeSpan.FromTicks(0), TimeSpan.FromTicks(1).RoundTo(TimeSpan.FromTicks(3)));
        Assert.Equal(TimeSpan.FromTicks(3), TimeSpan.FromTicks(2).RoundTo(TimeSpan.FromTicks(3)));
    }

    [Fact]
    public void ToAtin_NegativeInterval_Exception()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TimeSpan.FromSeconds(-5).ToAtin());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Round_NotPositiveInterval_Exception(int minutes)
    {
        var timeSpan = new TimeSpan(5, 12, 45);
        var interval = TimeSpan.FromMinutes(minutes);

        Assert.Throws<ArgumentOutOfRangeException>(() => timeSpan.RoundTo(interval));
        Assert.Throws<ArgumentOutOfRangeException>(() => timeSpan.RoundDown(interval));
        Assert.Throws<ArgumentOutOfRangeException>(() => timeSpan.RoundUp(interval));
    }
}
