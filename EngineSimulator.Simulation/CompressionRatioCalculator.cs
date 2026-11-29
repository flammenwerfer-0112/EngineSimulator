using EngineSimulator.Domain;

namespace EngineSimulator.Simulation;

public static class CompressionRatioCalculator
{
    /// <summary>Calculates the unrounded static compression ratio for one cylinder.</summary>
    public static double Calculate(ShortBlockGeometry geometry, ClearanceVolume clearanceVolume)
    {
        ArgumentNullException.ThrowIfNull(clearanceVolume);

        double swept = DisplacementCalculator.CalculatePerCylinderCubicInches(geometry);
        double clearance = clearanceVolume.Value;

        if (clearanceVolume.Unit == VolumeUnit.CubicCentimeter)
        {
            double sweptCubicCentimeters = swept * VolumeUnits.CubicCentimetersPerCubicInch;
            if (double.IsFinite(sweptCubicCentimeters))
            {
                swept = sweptCubicCentimeters;
            }
            else
            {
                clearance /= VolumeUnits.CubicCentimetersPerCubicInch;
            }
        }

        // Dividing first avoids overflowing the sum when both volumes are large.
        double ratio = 1.0 + swept / clearance;
        if (!double.IsFinite(ratio))
        {
            throw new ArgumentOutOfRangeException(
                nameof(clearanceVolume),
                "Calculated compression ratio is outside the representable range; check the bore, stroke, and clearance volume.");
        }

        return ratio;
    }
}
