using System;
using System.Text;

namespace Atin;

/// <summary>Provides extension methods for the <see cref="TimeSpan"/> struct.</summary>
public static class TimeSpanExtensions
{
    /// <summary>
    /// Converts a <see cref="TimeSpan"/> object to a custom formatted string in the "Atin" format.
    /// The format includes weeks (W), days (D), hours (H), minutes (M), and seconds (S); a fraction of a second is dropped.
    /// </summary>
    /// <param name="timeSpan">The <see cref="TimeSpan"/> instance to convert.</param>
    /// <returns>A string representing the time span in the "Atin" format (e.g., "W2D3H4M5S6").</returns>
    /// <exception cref="ArgumentOutOfRangeException">The time span is negative, which the format cannot express.</exception>
    public static string ToAtin(this TimeSpan timeSpan)
    {
        if (timeSpan < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(timeSpan), timeSpan, "A negative time span has no Atin format.");

        long totalSeconds = timeSpan.Ticks / TimeSpan.TicksPerSecond;

        // Calculate weeks, days, hours, minutes, and seconds from the total seconds.
        long weeks = totalSeconds / 604800; // 604800 seconds in a week
        totalSeconds %= 604800;

        long days = totalSeconds / 86400;   // 86400 seconds in a day
        totalSeconds %= 86400;

        long hours = totalSeconds / 3600;   // 3600 seconds in an hour
        totalSeconds %= 3600;

        long minutes = totalSeconds / 60;   // 60 seconds in a minute
        long seconds = totalSeconds % 60;   // remaining seconds

        // Use StringBuilder to construct the output string.
        var result = new StringBuilder();

        // Append weeks, if any.
        if (weeks > 0)
        {
            result.Append('W').Append(weeks);
        }

        // Append days, if any.
        if (days > 0)
        {
            result.Append('D').Append(days);
        }

        // Append hours, if any.
        if (hours > 0)
        {
            result.Append('H').Append(hours);
        }

        // Append minutes, if any.
        if (minutes > 0)
        {
            result.Append('M').Append(minutes);
        }

        // Append seconds or default to seconds if no other units were added.
        if (seconds > 0 || result.Length == 0) // Always include seconds if no other units were added.
        {
            result.Append('S').Append(seconds);
        }

        return result.ToString();
    }

    /// <summary>Rounds the <see cref="TimeSpan"/> value to the nearest interval.</summary>
    /// <param name="timeSpan">The original <see cref="TimeSpan"/> to round.</param>
    /// <param name="subInterval">The interval to which the value should be rounded.</param>
    /// <returns>The rounded <see cref="TimeSpan"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive.</exception>
    /// <exception cref="OverflowException">The result is out of the <see cref="TimeSpan"/> range.</exception>
    public static TimeSpan RoundTo(this TimeSpan timeSpan, TimeSpan subInterval)
    {
        long excess = Excess(timeSpan, subInterval);
        return excess < subInterval.Ticks - subInterval.Ticks / 2
            ? timeSpan - TimeSpan.FromTicks(excess)
            : timeSpan + TimeSpan.FromTicks(subInterval.Ticks - excess);
    }

    /// <summary>Rounds the <see cref="TimeSpan"/> value down to the nearest interval.</summary>
    /// <param name="timeSpan">The original <see cref="TimeSpan"/> to round.</param>
    /// <param name="subInterval">The interval to which the value should be rounded down.</param>
    /// <returns>The rounded-down <see cref="TimeSpan"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive.</exception>
    /// <exception cref="OverflowException">The result is out of the <see cref="TimeSpan"/> range.</exception>
    public static TimeSpan RoundDown(this TimeSpan timeSpan, TimeSpan subInterval)
    {
        return timeSpan - TimeSpan.FromTicks(Excess(timeSpan, subInterval));
    }

    /// <summary>Rounds the <see cref="TimeSpan"/> value up to the nearest interval.</summary>
    /// <param name="timeSpan">The original <see cref="TimeSpan"/> to round.</param>
    /// <param name="subInterval">The interval to which the value should be rounded up.</param>
    /// <returns>The rounded-up <see cref="TimeSpan"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is not positive.</exception>
    /// <exception cref="OverflowException">The result is out of the <see cref="TimeSpan"/> range.</exception>
    public static TimeSpan RoundUp(this TimeSpan timeSpan, TimeSpan subInterval)
    {
        long excess = Excess(timeSpan, subInterval);
        return excess == 0 ? timeSpan : timeSpan + TimeSpan.FromTicks(subInterval.Ticks - excess);
    }

    // Ticks above the closest lower multiple of the interval; the remainder operator alone gives a negative value for a negative time span.
    private static long Excess(TimeSpan timeSpan, TimeSpan subInterval)
    {
        long step = PositiveTicks(subInterval, nameof(subInterval));
        long remainder = timeSpan.Ticks % step;
        return remainder < 0 ? remainder + step : remainder;
    }

    internal static long PositiveTicks(TimeSpan interval, string paramName)
    {
        return interval > TimeSpan.Zero
            ? interval.Ticks
            : throw new ArgumentOutOfRangeException(paramName, interval, "The interval must be positive.");
    }
}
