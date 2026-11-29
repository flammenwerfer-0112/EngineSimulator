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
        ArgumentNullException.ThrowIfNull(geometry);

        double bore = geometry.Unit.ToInches(geometry.Bore);
        double stroke = geometry.Unit.ToInches(geometry.Stroke);

        double perCylinder = Math.PI / 4.0 * bore * bore * stroke;
        double total = perCylinder * geometry.CylinderCount;

        if (!IsRepresentable(perCylinder) || !IsRepresentable(total))
        {
            throw new ArgumentOutOfRangeException(
                nameof(geometry),
                "Calculated displacement is outside the representable range; check the bore and stroke values.");
        }

        return new DisplacementResult(perCylinder, total);
    }

    private static bool IsRepresentable(double volume) => double.IsFinite(volume) && volume > 0;
}
