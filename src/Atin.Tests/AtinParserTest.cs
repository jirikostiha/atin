namespace Atin.Tests;

public class AtinParserTests
{
    [Fact]
    public void Parse_CombinedTimeFrames()
    {
        string input = "W1D2H3M4S5";

        var result = AtinParser.Parse(input);

        TimeSpan expected = new TimeSpan(9, 3, 4, 5);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parse_ForSingleDigit()
    {
        string input = "W2";

        TimeSpan result = AtinParser.Parse(input);

        TimeSpan expected = TimeSpan.FromDays(14);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parse_ForTwoDigits()
    {
        string input = "M10";

        TimeSpan result = AtinParser.Parse(input);

        TimeSpan expected = TimeSpan.FromMinutes(10);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parse_EmptyString_ZeroTimeSpan()
    {
        string input = "";

        TimeSpan result = AtinParser.Parse(input);

        TimeSpan expected = TimeSpan.Zero;
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parse_InvalidTimeFrame_Exception()
    {
        string input = "X1";

        Assert.Throws<ArgumentException>(() => AtinParser.Parse(input));
    }

    [Fact]
    public void Parse_InvalidFormat_Exception()
    {
        string input = "W2H";

        Assert.Throws<ArgumentException>(() => AtinParser.Parse(input));
    }

    [Fact]
    public void TryParse_CombinedTimeFrames()
    {
        string input = "W1D2H3M4S5";

        var ok = AtinParser.TryParse(input, out TimeSpan result);

        TimeSpan expected = new(9, 3, 4, 5);
        Assert.True(ok);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TryParse_ForSingleDigit()
    {
        string input = "W2";

        var ok = AtinParser.TryParse(input, out TimeSpan result);

        TimeSpan expected = TimeSpan.FromDays(14);
        Assert.True(ok);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TryParse_ForTwoDigits()
    {
        string input = "M10";

        var ok = AtinParser.TryParse(input, out TimeSpan result);

        TimeSpan expected = TimeSpan.FromMinutes(10);
        Assert.True(ok);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TryParse_EmptyString_ZeroTimeSpan()
    {
        string input = "";

        var ok = AtinParser.TryParse(input, out TimeSpan result);

        TimeSpan expected = TimeSpan.Zero;
        Assert.True(ok);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void TryParse_InvalidTimeFrame_False()
    {
        string input = "X1";

        Assert.False(AtinParser.TryParse(input, out _));
    }

    [Fact]
    public void TryParse_InvalidFormat_False()
    {
        string input = "W2H";

        Assert.False(AtinParser.TryParse(input, out _));
    }

    [Theory]
    [InlineData("1H2")]
    [InlineData("H2X3")]
    public void TryParse_UnknownCharacterBetweenUnits_False(string input)
    {
        Assert.False(AtinParser.TryParse(input, out _));
    }

    [Fact]
    public void Parse_UnknownCharacterBetweenUnits_Exception()
    {
        Assert.Throws<ArgumentException>(() => AtinParser.Parse("H2X3"));
    }

    [Fact]
    public void TryParse_ExceedsTimeSpanRange_False()
    {
        Assert.False(AtinParser.TryParse("W9999999", out _));
    }

    [Fact]
    public void Parse_ExceedsTimeSpanRange_Exception()
    {
        Assert.Throws<ArgumentException>(() => AtinParser.Parse("W9999999"));
    }

    [Fact]
    public void Parse_LargestWholeSeconds_Exact()
    {
        TimeSpan result = AtinParser.Parse("W1525028D3H2M48S5");

        TimeSpan expected = new(10675199, 2, 48, 5);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Parse_QuantityBeyondInt32_FitsTheTimeSpan()
    {
        Assert.Equal(TimeSpan.FromSeconds(3_000_000_000), AtinParser.Parse("S3000000000"));
        Assert.False(AtinParser.TryParse("W9223372036854775807", out _));
        Assert.False(AtinParser.TryParse("S922337203685S1", out _));
    }

    [Theory]
    [InlineData("H00000000000000000000001", 3600)]
    [InlineData("s1W1S2", 604803)]
    public void Parse_LeadingZerosAndRepeatedUnits(string input, int expectedSeconds)
    {
        Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), AtinParser.Parse(input));
    }

    [Theory]
    [InlineData("H\u0663")]
    [InlineData("H2\u0663")]
    [InlineData("H1HM2")]
    [InlineData("H1\tM2")]
    [InlineData("S99999999999999999999999")]
    public void TryParse_MalformedQuantityOrSeparator_False(string input)
    {
        Assert.False(AtinParser.TryParse(input, out var result));
        Assert.Equal(TimeSpan.Zero, result);
    }

    [Theory]
    [InlineData("H2 M3", true)]
    [InlineData("H2  M3", true)]
    [InlineData(" H2M3", false)]
    [InlineData("H2M3 ", false)]
    [InlineData("H 2M3", false)]
    public void TryParse_SpacesOnlyBetweenUnits(string input, bool expected)
    {
        Assert.Equal(expected, AtinParser.TryParse(input, out var result));
        Assert.Equal(expected ? new TimeSpan(2, 3, 0) : TimeSpan.Zero, result);
    }
}
