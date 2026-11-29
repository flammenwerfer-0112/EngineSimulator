using EngineSimulator.Domain;
using EngineSimulator.Simulation;

namespace EngineSimulator.Tests;

public class CompressionRatioCalculatorTests
{
    private const double RelativeTolerance = 1e-12;

    [Theory]
    [InlineData(4.000, 3.500, LengthUnit.Inch, 4.000, VolumeUnit.CubicInch)]
    [InlineData(101.6, 88.9, LengthUnit.Millimeter, 65.548256, VolumeUnit.CubicCentimeter)]
    [InlineData(4.000, 3.500, LengthUnit.Inch, 65.548256, VolumeUnit.CubicCentimeter)]
    public void Calculate_ReturnsUnroundedRatio(
        double bore, double stroke, LengthUnit lengthUnit, double clearance, VolumeUnit volumeUnit)
    {
        var geometry = new ShortBlockGeometry(bore, stroke, 8, lengthUnit);
        var clearanceVolume = new ClearanceVolume(clearance, volumeUnit);

        double ratio = CompressionRatioCalculator.Calculate(geometry, clearanceVolume);

        AssertClose(11.995574287564276, ratio);
    }

    [Theory]
    [InlineData(1e200, 1e-200, 1e200)]
    [InlineData(1e-200, 1e200, 1e-200)]
    public void Calculate_HandlesOppositeMagnitudeDimensions(double bore, double stroke, double clearance)
    {
        var geometry = new ShortBlockGeometry(bore, stroke, 1, LengthUnit.Inch);
        var clearanceVolume = new ClearanceVolume(clearance, VolumeUnit.CubicInch);

        double ratio = CompressionRatioCalculator.Calculate(geometry, clearanceVolume);

        AssertClose(1.0 + Math.PI / 4.0, ratio);
    }

    [Fact]
    public void Calculate_UsesPerCylinderVolumeWhenTotalDisplacementWouldOverflow()
    {
        var geometry = new ShortBlockGeometry(1e100, 1e100, 2_000_000_000, LengthUnit.Inch);
        var clearanceVolume = new ClearanceVolume(1e300, VolumeUnit.CubicInch);

        double ratio = CompressionRatioCalculator.Calculate(geometry, clearanceVolume);

        AssertClose(1.0 + Math.PI / 4.0, ratio);
    }

    [Fact]
    public void Calculate_HandlesSweptVolumeThatFitsOnlyInCubicInches()
    {
        var geometry = new ShortBlockGeometry(1e100, 1e108, 1, LengthUnit.Inch);
        var clearanceVolume = new ClearanceVolume(1e308, VolumeUnit.CubicCentimeter);

        double ratio = CompressionRatioCalculator.Calculate(geometry, clearanceVolume);

        AssertClose(1.0 + Math.PI / 4.0 * 16.387064, ratio);
    }

    private static void AssertClose(double expected, double actual)
    {
        double tolerance = Math.Abs(expected) * RelativeTolerance;
        Assert.InRange(actual, expected - tolerance, expected + tolerance);
    }
}
