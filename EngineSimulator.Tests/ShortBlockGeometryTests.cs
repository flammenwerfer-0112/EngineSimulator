using EngineSimulator.Domain;

namespace EngineSimulator.Tests;

public class ShortBlockGeometryTests
{
    [Fact]
    public void Constructor_StoresValidInputs()
    {
        var geometry = new ShortBlockGeometry(4.0, 3.5, 8, LengthUnit.Inch);

        Assert.Equal(4.0, geometry.Bore);
        Assert.Equal(3.5, geometry.Stroke);
        Assert.Equal(8, geometry.CylinderCount);
        Assert.Equal(LengthUnit.Inch, geometry.Unit);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-4.0)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NaN)]
    public void Constructor_RejectsInvalidBore(double bore)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ShortBlockGeometry(bore, 3.5, 8, LengthUnit.Inch));
        Assert.Equal("bore", ex.ParamName);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(-3.5)]
    [InlineData(double.NegativeInfinity)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NaN)]
    public void Constructor_RejectsInvalidStroke(double stroke)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ShortBlockGeometry(4.0, stroke, 8, LengthUnit.Inch));
        Assert.Equal("stroke", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Constructor_RejectsInvalidCylinderCount(int cylinders)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ShortBlockGeometry(4.0, 3.5, cylinders, LengthUnit.Inch));
        Assert.Equal("cylinderCount", ex.ParamName);
    }

    [Fact]
    public void Constructor_RejectsUndefinedUnit()
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ShortBlockGeometry(4.0, 3.5, 8, (LengthUnit)99));
        Assert.Equal("unit", ex.ParamName);
    }

    [Fact]
    public void Constructor_ReportsNonfiniteSeparatelyFromNonPositive()
    {
        var nan = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ShortBlockGeometry(double.NaN, 3.5, 8, LengthUnit.Inch));
        var negative = Assert.Throws<ArgumentOutOfRangeException>(
            () => new ShortBlockGeometry(-1.0, 3.5, 8, LengthUnit.Inch));

        Assert.Contains("finite", nan.Message);
        Assert.Contains("greater than zero", negative.Message);
    }
}
