using EngineSimulator.Domain;

namespace EngineSimulator.Tests;

public class LengthUnitTests
{
    [Theory]
    [InlineData("in", LengthUnit.Inch)]
    [InlineData("IN", LengthUnit.Inch)]
    [InlineData("mm", LengthUnit.Millimeter)]
    [InlineData(" mm ", LengthUnit.Millimeter)]
    public void TryParse_AcceptsSupportedSymbols(string symbol, LengthUnit expected)
    {
        Assert.True(LengthUnits.TryParse(symbol, out var unit));
        Assert.Equal(expected, unit);
        Assert.Equal(expected, LengthUnits.Parse(symbol));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("cm")]
    [InlineData("m")]
    [InlineData("inch")]
    [InlineData("ft")]
    public void TryParse_RejectsUnsupportedSymbols(string? symbol)
    {
        Assert.False(LengthUnits.TryParse(symbol, out _));
        var ex = Assert.Throws<ArgumentException>(() => LengthUnits.Parse(symbol));
        Assert.Contains("Unsupported length unit", ex.Message);
    }

    [Fact]
    public void ToInches_ConvertsMillimetersExactlyFor25Point4()
    {
        Assert.Equal(1.0, LengthUnit.Millimeter.ToInches(25.4));
        Assert.Equal(4.0, LengthUnit.Inch.ToInches(4.0));
    }
}
