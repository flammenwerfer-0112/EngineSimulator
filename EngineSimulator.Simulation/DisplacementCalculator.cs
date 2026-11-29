using EngineSimulator.Domain;

namespace EngineSimulator.Simulation;

/// <summary>
/// Computes swept (displacement) volume for a short block.
/// </summary>
public static class DisplacementCalculator
{
    /// <summary>
    /// Per-cylinder swept volume = (π / 4) × bore² × stroke; total = per-cylinder × cylinder count.
    /// Dimensions are converted to inches first, so results are in cubic inches. No rounding is applied.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The dimensions are valid individually but produce a volume that overflows to infinity or
    /// underflows to zero in double precision.
    /// </exception>
    public static DisplacementResult Calculate(ShortBlockGeometry geometry)
    {
        double perCylinder = CalculatePerCylinderCubicInches(geometry);
        double total = perCylinder * geometry.CylinderCount;
        RequireRepresentable(total, nameof(geometry));

        return new DisplacementResult(perCylinder, total);
    }

    internal static double CalculatePerCylinderCubicInches(ShortBlockGeometry geometry)
    {
        ArgumentNullException.ThrowIfNull(geometry);

        // Keep unit conversion and multiplication in range by deferring the powers of two.
        int boreExponent = Math.ILogB(geometry.Bore);
        int strokeExponent = Math.ILogB(geometry.Stroke);
        double scaledBore = geometry.Unit.ToInches(Math.ScaleB(geometry.Bore, -boreExponent));
        double scaledStroke = geometry.Unit.ToInches(Math.ScaleB(geometry.Stroke, -strokeExponent));
        double scaledVolume = Math.PI / 4.0 * scaledBore * scaledBore * scaledStroke;
        double perCylinder = Math.ScaleB(scaledVolume, 2 * boreExponent + strokeExponent);
        RequireRepresentable(perCylinder, nameof(geometry));

        return perCylinder;
    }

    private static void RequireRepresentable(double volume, string paramName)
    {
        if (!double.IsFinite(volume) || volume <= 0)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                "Calculated displacement is outside the representable range; check the bore and stroke values.");
        }
    }
}
