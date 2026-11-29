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
    public static DisplacementResult Calculate(ShortBlockGeometry geometry)
    {
        ArgumentNullException.ThrowIfNull(geometry);

        double bore = geometry.Unit.ToInches(geometry.Bore);
        double stroke = geometry.Unit.ToInches(geometry.Stroke);

        double perCylinder = Math.PI / 4.0 * bore * bore * stroke;
        double total = perCylinder * geometry.CylinderCount;

        return new DisplacementResult(perCylinder, total);
    }
}
