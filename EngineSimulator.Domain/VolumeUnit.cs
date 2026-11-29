namespace EngineSimulator.Domain;

public enum VolumeUnit
{
    CubicInch,
    CubicCentimeter,
}

public static class VolumeUnits
{
    /// <summary>Exact number of cubic centimeters in one cubic inch (2.54³).</summary>
    public const double CubicCentimetersPerCubicInch = 16.387064;

    public static bool TryParse(string? symbol, out VolumeUnit unit)
    {
        switch (symbol?.Trim().ToLowerInvariant())
        {
            case "in3":
                unit = VolumeUnit.CubicInch;
                return true;
            case "cc":
                unit = VolumeUnit.CubicCentimeter;
                return true;
            default:
                unit = default;
                return false;
        }
    }
}
