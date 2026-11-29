using EngineSimulator.Domain;

namespace EngineSimulator.Tests;

public class ClearanceVolumeTests
{
    [Theory]
    [InlineData(4.0, VolumeUnit.CubicInch)]
    [InlineData(65.548256, VolumeUnit.CubicCentimeter)]
    public void Constructor_StoresValueAndUnit(double value, VolumeUnit unit)
    {
        var clearance = new ClearanceVolume(value, unit);

        Assert.Equal(value, clearance.Value);
        Assert.Equal(unit, clearance.Unit);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-4.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Constructor_RejectsInvalidClearanceVolume(double value)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new ClearanceVolume(value, VolumeUnit.CubicInch));

        Assert.Equal("value", ex.ParamName);
    }

    [Fact]
    public void Constructor_RejectsUndefinedVolumeUnit()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => new ClearanceVolume(4.0, (VolumeUnit)99));

        Assert.Equal("unit", ex.ParamName);
    }
}
