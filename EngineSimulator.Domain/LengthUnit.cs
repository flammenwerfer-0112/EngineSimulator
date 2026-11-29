namespace EngineSimulator.Domain;

/// <summary>
/// Linear unit used for engine dimensions such as bore and stroke.
/// </summary>
public enum LengthUnit
{
    Inch,
    Millimeter,
}

public static class LengthUnits
{
    /// <summary>Exact number of millimeters in one inch.</summary>
    public const double MillimetersPerInch = 25.4;

    /// <summary>
    /// Parses a unit symbol: "in" for inches or "mm" for millimeters (case-insensitive).
    /// </summary>
    public static bool TryParse(string? symbol, out LengthUnit unit)
    {
        switch (symbol?.Trim().ToLowerInvariant())
        {
            case "in":
                unit = LengthUnit.Inch;
                return true;
            case "mm":
                unit = LengthUnit.Millimeter;
                return true;
            default:
                unit = default;
                return false;
        }
    }

    /// <summary>
    /// Parses a unit symbol, throwing <see cref="ArgumentException"/> if it is not supported.
    /// </summary>
    public static LengthUnit Parse(string? symbol) =>
        TryParse(symbol, out var unit)
            ? unit
            : throw new ArgumentException(
                $"Unsupported length unit '{symbol}'. Supported units: in, mm.", nameof(symbol));

    /// <summary>The short symbol for a unit ("in" or "mm").</summary>
    public static string Symbol(this LengthUnit unit) => unit switch
    {
        LengthUnit.Inch => "in",
        LengthUnit.Millimeter => "mm",
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported length unit."),
    };

    /// <summary>Converts a length expressed in <paramref name="unit"/> to inches.</summary>
    public static double ToInches(this LengthUnit unit, double value) => unit switch
    {
        LengthUnit.Inch => value,
        LengthUnit.Millimeter => value / MillimetersPerInch,
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported length unit."),
    };
}
