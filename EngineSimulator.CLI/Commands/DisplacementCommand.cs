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
        if (!TryParseOptions(args, out var options, out var parseError))
        {
            return Fail(stderr, parseError);
        }

        if (!double.TryParse(options["--bore"], NumberStyles.Float, CultureInfo.InvariantCulture, out double bore))
        {
            return Fail(stderr, $"--bore must be a number, but got '{options["--bore"]}'.");
        }

        if (!double.TryParse(options["--stroke"], NumberStyles.Float, CultureInfo.InvariantCulture, out double stroke))
        {
            return Fail(stderr, $"--stroke must be a number, but got '{options["--stroke"]}'.");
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
            return Fail(stderr, FirstLine(ex.Message));
        }

        stdout.WriteLine($"Per-cylinder displacement: {FormatCubicInches(result.PerCylinderCubicInches)}");
        stdout.WriteLine($"Total displacement: {FormatCubicInches(result.TotalCubicInches)}");
        return ExitCodes.Success;
    }

    private static string FormatCubicInches(double value) =>
        value.ToString("F2", CultureInfo.InvariantCulture) + " in³";

    private static bool TryParseOptions(
        IReadOnlyList<string> args, out Dictionary<string, string> options, out string error)
    {
        var parsed = new Dictionary<string, string>(StringComparer.Ordinal);
        options = parsed;
        error = string.Empty;

        for (int i = 0; i < args.Count; i++)
        {
            string name = args[i];
            if (Array.IndexOf(RequiredOptions, name) < 0)
            {
                error = $"Unknown argument '{name}'.";
                return false;
            }

            if (options.ContainsKey(name))
            {
                error = $"Option '{name}' was specified more than once.";
                return false;
            }

            if (i + 1 >= args.Count || args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                error = $"Option '{name}' requires a value.";
                return false;
            }

            options[name] = args[++i];
        }

        var missing = RequiredOptions.Where(o => !parsed.ContainsKey(o)).ToArray();
        if (missing.Length > 0)
        {
            error = $"Missing required option(s): {string.Join(", ", missing)}.";
            return false;
        }

        return true;
    }

    // ArgumentException.Message appends " (Parameter 'x')" and the actual value on extra lines.
    private static string FirstLine(string message)
    {
        int newline = message.IndexOfAny(['\r', '\n']);
        string line = newline >= 0 ? message[..newline] : message;
        int paramSuffix = line.IndexOf(" (Parameter '", StringComparison.Ordinal);
        return paramSuffix >= 0 ? line[..paramSuffix] : line;
    }

    private static int Fail(TextWriter stderr, string message)
    {
        stderr.WriteLine($"Error: {message}");
        stderr.WriteLine(Usage);
        return ExitCodes.InvalidInput;
    }
}
