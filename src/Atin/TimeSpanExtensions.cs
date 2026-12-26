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

        int weeks = timeSpan.Days / 7;
        int days = timeSpan.Days % 7;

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
        if (timeSpan.Hours > 0)
        {
            result.Append('H').Append(timeSpan.Hours);
        }

        // Append minutes, if any.
        if (timeSpan.Minutes > 0)
        {
            result.Append('M').Append(timeSpan.Minutes);
        }

        // Append seconds or default to seconds if no other units were added.
        if (timeSpan.Seconds > 0 || result.Length == 0) // Always include seconds if no other units were added.
        {
            result.Append('S').Append(timeSpan.Seconds);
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
