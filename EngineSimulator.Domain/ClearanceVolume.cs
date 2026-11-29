namespace EngineSimulator.Domain;

/// <summary>Clearance volume of one cylinder at top dead center.</summary>
public sealed record ClearanceVolume
{
    public ClearanceVolume(double value, VolumeUnit unit)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Clearance volume must be a finite number.");
        }

        if (value <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Clearance volume must be greater than zero.");
        }

        if (!Enum.IsDefined(unit))
        {
            throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported clearance volume unit.");
        }

        Value = value;
        Unit = unit;
    }

    public double Value { get; }

    public VolumeUnit Unit { get; }
}
