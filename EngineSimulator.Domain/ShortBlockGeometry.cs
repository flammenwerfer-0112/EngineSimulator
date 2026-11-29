namespace EngineSimulator.Domain;

/// <summary>
/// Short-block dimensions needed to compute swept volume. Bore and stroke share a single
/// <see cref="Unit"/>.
/// </summary>
public sealed record ShortBlockGeometry
{
    public ShortBlockGeometry(double bore, double stroke, int cylinderCount, LengthUnit unit)
    {
        Bore = RequirePositiveFinite(bore, nameof(bore), "Bore");
        Stroke = RequirePositiveFinite(stroke, nameof(stroke), "Stroke");

        if (cylinderCount <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(cylinderCount), cylinderCount, "Cylinder count must be a positive integer.");
        }

        if (!Enum.IsDefined(unit))
        {
            throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported length unit.");
        }

        CylinderCount = cylinderCount;
        Unit = unit;
    }

    /// <summary>Cylinder bore diameter, in <see cref="Unit"/>.</summary>
    public double Bore { get; }

    /// <summary>Crankshaft stroke, in <see cref="Unit"/>.</summary>
    public double Stroke { get; }

    public int CylinderCount { get; }

    /// <summary>Unit that applies to both <see cref="Bore"/> and <see cref="Stroke"/>.</summary>
    public LengthUnit Unit { get; }

    private static double RequirePositiveFinite(double value, string paramName, string label)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{label} must be a finite number.");
        }

        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, $"{label} must be greater than zero.");
        }

        return value;
    }
}
