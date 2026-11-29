using System.Globalization;
using EngineSimulator.Domain;
using EngineSimulator.Simulation;

namespace EngineSimulator.CLI.Commands;

internal static class CompressionRatioCommand
{
    public const string Name = "compression-ratio";

    public const string Usage =
        "Usage: compression-ratio --bore <number> --stroke <number> --unit <in|mm> --clearance-volume <number> --clearance-unit <in3|cc>";

    private static readonly string[] RequiredOptions = ["--bore", "--stroke", "--unit", "--clearance-volume", "--clearance-unit"];

    public static int Run(IReadOnlyList<string> args, TextWriter stdout, TextWriter stderr)
    {
        if (!CommandArguments.TryParseOptions(args, RequiredOptions, out var options, out var parseError) ||
            !CommandArguments.TryParseNumber(options, "--bore", out double bore, out parseError) ||
            !CommandArguments.TryParseNumber(options, "--stroke", out double stroke, out parseError) ||
            !CommandArguments.TryParseNumber(options, "--clearance-volume", out double clearance, out parseError))
        {
            return Fail(stderr, parseError);
        }

        if (!LengthUnits.TryParse(options["--unit"], out var unit))
        {
            return Fail(stderr, $"Unsupported unit '{options["--unit"]}'. Supported units: in, mm.");
        }

        if (!VolumeUnits.TryParse(options["--clearance-unit"], out var clearanceUnit))
        {
            return Fail(stderr, $"Unsupported clearance unit '{options["--clearance-unit"]}'. Supported units: in3, cc.");
        }

        double ratio;
        try
        {
            var geometry = new ShortBlockGeometry(bore, stroke, cylinderCount: 1, unit);
            var clearanceVolume = new ClearanceVolume(clearance, clearanceUnit);
            ratio = CompressionRatioCalculator.Calculate(geometry, clearanceVolume);
        }
        catch (ArgumentException ex)
        {
            return Fail(stderr, CommandArguments.FirstLine(ex.Message));
        }

        stdout.WriteLine($"Static compression ratio: {ratio.ToString("F2", CultureInfo.InvariantCulture)}:1");
        return ExitCodes.Success;
    }

    private static int Fail(TextWriter stderr, string message) => CommandArguments.Fail(stderr, Usage, message);
}
