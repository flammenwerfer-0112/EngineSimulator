using EngineSimulator.Domain;
using EngineSimulator.Simulation;

namespace EngineSimulator.Tests;

public class DisplacementCalculatorTests
{
    // Relative tolerance for comparing doubles that went through different arithmetic paths.
    private const double RelativeTolerance = 1e-12;

    // Expected values were computed independently (Python, IEEE-754 double):
    //   4.000 in x 3.500 in: (pi/4) * 4^2 * 3.5 = 14*pi; x 8 = 112*pi.
    //   3.000 in x 2.000 in: (pi/4) * 3^2 * 2   = 4.5*pi; x 4 = 18*pi.
    //   86 mm x 86 mm:       (pi/4) * 86^3 / 25.4^3 in^3;    x 4.
    [Theory]
    [InlineData(4.0, 3.5, 8, LengthUnit.Inch, 43.982297150257104, 351.85837720205683)]
    [InlineData(3.0, 2.0, 4, LengthUnit.Inch, 14.137166941154069, 56.548667764616276)]
    [InlineData(86.0, 86.0, 4, LengthUnit.Millimeter, 30.484851601112158, 121.93940640444863)]
    public void Calculate_ReturnsUnroundedVolumes(
        double bore, double stroke, int cylinders, LengthUnit unit,
        double expectedPerCylinder, double expectedTotal)
    {
        var result = DisplacementCalculator.Calculate(new ShortBlockGeometry(bore, stroke, cylinders, unit));

        AssertClose(expectedPerCylinder, result.PerCylinderCubicInches);
        AssertClose(expectedTotal, result.TotalCubicInches);
    }

    [Fact]
    public void Calculate_InchCase_IsNotRounded()
    {
        var result = DisplacementCalculator.Calculate(new ShortBlockGeometry(4.0, 3.5, 8, LengthUnit.Inch));

        // The displayed values are 43.98 and 351.86; the stored values must keep full precision.
        Assert.NotEqual(43.98, result.PerCylinderCubicInches);
        Assert.NotEqual(351.86, result.TotalCubicInches);
        AssertClose(14 * Math.PI, result.PerCylinderCubicInches);
        AssertClose(112 * Math.PI, result.TotalCubicInches);
    }

    [Fact]
    public void Calculate_TotalIsUnroundedPerCylinderTimesCount()
    {
        var result = DisplacementCalculator.Calculate(new ShortBlockGeometry(4.0, 3.5, 8, LengthUnit.Inch));

        Assert.Equal(result.PerCylinderCubicInches * 8, result.TotalCubicInches);
    }

    [Fact]
    public void Calculate_InchAndMillimeterInputsAreEquivalent()
    {
        var inches = DisplacementCalculator.Calculate(new ShortBlockGeometry(4.000, 3.500, 8, LengthUnit.Inch));
        var millimeters = DisplacementCalculator.Calculate(new ShortBlockGeometry(101.6, 88.9, 8, LengthUnit.Millimeter));

        AssertClose(inches.PerCylinderCubicInches, millimeters.PerCylinderCubicInches);
        AssertClose(inches.TotalCubicInches, millimeters.TotalCubicInches);
    }

    [Fact]
    public void Calculate_HandlesSubnormalMetricStrokeWhenTheVolumeIsRepresentable()
    {
        var geometry = new ShortBlockGeometry(25.4e100, double.Epsilon, 8, LengthUnit.Millimeter);
        double expectedPerCylinder = Math.PI / 4.0 * (double.Epsilon * 1e100) * 1e100 / 25.4;

        var result = DisplacementCalculator.Calculate(geometry);

        AssertClose(expectedPerCylinder, result.PerCylinderCubicInches);
        AssertClose(expectedPerCylinder * 8, result.TotalCubicInches);
    }

    [Theory]
    [InlineData(1e103, 1e103, 8, LengthUnit.Inch)]        // per-cylinder overflows
    [InlineData(1e100, 1e100, 2_000_000_000, LengthUnit.Inch)] // per-cylinder fits, total overflows
    [InlineData(1e-200, 1e-200, 8, LengthUnit.Inch)]     // underflows to zero
    [InlineData(1.0, double.Epsilon, 8, LengthUnit.Millimeter)] // per-cylinder underflows after unit conversion
    public void Calculate_RejectsUnrepresentableVolumes(double bore, double stroke, int cylinders, LengthUnit unit)
    {
        var geometry = new ShortBlockGeometry(bore, stroke, cylinders, unit);

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => DisplacementCalculator.Calculate(geometry));
        Assert.Equal("geometry", ex.ParamName);
    }

    [Fact]
    public void Calculate_RejectsNullGeometry()
    {
        Assert.Throws<ArgumentNullException>(() => DisplacementCalculator.Calculate(null!));
    }

    private static void AssertClose(double expected, double actual)
    {
        double tolerance = Math.Abs(expected) * RelativeTolerance;
        Assert.InRange(actual, expected - tolerance, expected + tolerance);
    }
}
