using System;

namespace Atin;

/// <summary>Parses alphanumeric time interval notation (e.g. "W1D2H3M4S5") into <see cref="TimeSpan"/>.</summary>
public static class AtinParser
{
    private static readonly long s_maxSeconds = TimeSpan.MaxValue.Ticks / TimeSpan.TicksPerSecond;

    /// <summary>Parses a time string and returns the equivalent <see cref="TimeSpan"/>.</summary>
    /// <param name="input">A string representing time intervals (e.g. "W2D3H4" or "W2 D3 H4").</param>
    /// <returns>A <see cref="TimeSpan"/> representing the total time.</returns>
    /// <exception cref="ArgumentNullException">The input is null.</exception>
    /// <exception cref="ArgumentException">The input format is invalid.</exception>
    public static TimeSpan Parse(string input)
    {
        if (input is null)
            throw new ArgumentNullException(nameof(input));

        if (TryParse(input, out var result))
            return result;

        // An empty input is valid, so an invalid one has a last character.
        throw new ArgumentException(
            char.IsDigit(input[input.Length - 1])
                ? "Input format is invalid."
                : "The last character of the input must be a digit.",
            nameof(input));
    }

    /// <summary>Tries to parse the time string.</summary>
    /// <param name="input">A string representing time intervals (e.g. "W2D3H4").</param>
    /// <param name="result">The output <see cref="TimeSpan"/> if parsing succeeds; otherwise <see cref="TimeSpan.Zero"/>.</param>
    /// <returns><c>true</c> if the input string was successfully parsed; otherwise <c>false</c>.</returns>
    public static bool TryParse(string? input, out TimeSpan result)
    {
        result = TimeSpan.Zero;

        if (input is null)
            return false;

        if (input.Length == 0)
            return true;

        if (!char.IsDigit(input[input.Length - 1]))
            return false;

        // The input ends with a digit, so neither the spaces nor a unit letter can be its last character.
        long totalSeconds = 0;
        int index = 0;
        while (index < input.Length)
        {
            // Spaces are allowed only between the units, not at the start.
            while (index > 0 && input[index] == ' ')
                index++;

            var unitSeconds = input[index++] switch
            {
                'W' or 'w' => 604800L,
                'D' or 'd' => 86400L,
                'H' or 'h' => 3600L,
                'M' or 'm' => 60L,
                'S' or 's' => 1L,
                _ => -1L,
            };

            if (unitSeconds < 0 || input[index] is < '0' or > '9')
                return false;

            long quantity = 0;
            for (; index < input.Length && input[index] is >= '0' and <= '9'; index++)
            {
                quantity = quantity * 10 + (input[index] - '0');
                if (quantity > s_maxSeconds)
                    return false;
            }

            if (quantity > (s_maxSeconds - totalSeconds) / unitSeconds)
                return false;

            totalSeconds += quantity * unitSeconds;
        }

        result = TimeSpan.FromTicks(totalSeconds * TimeSpan.TicksPerSecond);
        return true;
    }
}
