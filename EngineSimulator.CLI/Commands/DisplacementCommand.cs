using System.Globalization;
using EngineSimulator.Domain;
using EngineSimulator.Simulation;

namespace EngineSimulator.CLI.Commands;

/// <summary>
/// <c>displacement --bore &lt;n&gt; --stroke &lt;n&gt; --cylinders &lt;n&gt; --unit &lt;in|mm&gt;</c>
/// </summary>
internal static class DisplacementCommand
{
    public const string Name = "displacement";

    public const string Usage =
        "Usage: displacement --bore <number> --stroke <number> --cylinders <integer> --unit <in|mm>";

    private static readonly string[] RequiredOptions = ["--bore", "--stroke", "--cylinders", "--unit"];

    /// <param name="args">Arguments following the command name.</param>
    /// <returns>Process exit code: 0 on success, nonzero on invalid input.</returns>
    public static int Run(IReadOnlyList<string> args, TextWriter stdout, TextWriter stderr)
    {
        if (!CommandArguments.TryParseOptions(args, RequiredOptions, out var options, out var parseError) ||
            !CommandArguments.TryParseNumber(options, "--bore", out double bore, out parseError) ||
            !CommandArguments.TryParseNumber(options, "--stroke", out double stroke, out parseError))
        {
            return Fail(stderr, parseError);
        }

        if (!int.TryParse(options["--cylinders"], NumberStyles.Integer, CultureInfo.InvariantCulture, out int cylinders))
        {
            return Fail(stderr, $"--cylinders must be a positive integer, but got '{options["--cylinders"]}'.");
        }

        if (!LengthUnits.TryParse(options["--unit"], out var unit))
        {
            return Fail(stderr, $"Unsupported unit '{options["--unit"]}'. Supported units: in, mm.");
        }

        DisplacementResult result;
        try
        {
            var geometry = new ShortBlockGeometry(bore, stroke, cylinders, unit);
            result = DisplacementCalculator.Calculate(geometry);
        }
        catch (ArgumentException ex)
        {
            return Fail(stderr, CommandArguments.FirstLine(ex.Message));
        }

        stdout.WriteLine($"Per-cylinder displacement: {FormatCubicInches(result.PerCylinderCubicInches)}");
        stdout.WriteLine($"Total displacement: {FormatCubicInches(result.TotalCubicInches)}");
        return ExitCodes.Success;
    }

    private static string FormatCubicInches(double value) =>
        value.ToString("F2", CultureInfo.InvariantCulture) + " in³";

    private static int Fail(TextWriter stderr, string message) => CommandArguments.Fail(stderr, Usage, message);
}
