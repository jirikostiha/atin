using System;

namespace Atin;

/// <summary>Provides extension methods for the <see cref="DateTimeOffset"/> struct.</summary>
public static class DateTimeOffsetExtensions
{
    /// <summary>Round dateTime value to begin or end of interval.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive, or the result is out of range.</exception>
    public static DateTimeOffset RoundTo(this DateTimeOffset dateTime, TimeSpan interval)
    {
        long step = TimeSpanExtensions.PositiveTicks(interval, nameof(interval));
        long ticks = (dateTime.Ticks + step / 2) / step * step;
        return new DateTimeOffset(ticks, dateTime.Offset);
    }

    /// <summary>Round dateTime value to begin of the interval.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive, or the result is out of range.</exception>
    public static DateTimeOffset RoundDown(this DateTimeOffset dateTime, TimeSpan interval)
    {
        long step = TimeSpanExtensions.PositiveTicks(interval, nameof(interval));
        long ticks = dateTime.Ticks / step * step;
        return new DateTimeOffset(ticks, dateTime.Offset);
    }

    /// <summary>Round dateTime value to end of the interval.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive, or the result is out of range.</exception>
    public static DateTimeOffset RoundUp(this DateTimeOffset dateTime, TimeSpan interval)
    {
        long step = TimeSpanExtensions.PositiveTicks(interval, nameof(interval));
        long ticks = dateTime.Ticks / step * step;
        if (ticks != dateTime.Ticks)
            ticks += step;

        return new DateTimeOffset(ticks, dateTime.Offset);
    }
}
