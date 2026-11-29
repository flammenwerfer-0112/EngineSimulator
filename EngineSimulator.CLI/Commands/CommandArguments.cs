using System.Globalization;

namespace EngineSimulator.CLI.Commands;

internal static class CommandArguments
{
    public static bool TryParseOptions(
        IReadOnlyList<string> args, string[] requiredOptions,
        out Dictionary<string, string> options, out string error)
    {
        var parsed = new Dictionary<string, string>(StringComparer.Ordinal);
        options = parsed;
        error = string.Empty;

        for (int i = 0; i < args.Count; i++)
        {
            string name = args[i];
            if (Array.IndexOf(requiredOptions, name) < 0)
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

        var missing = requiredOptions.Where(o => !parsed.ContainsKey(o)).ToArray();
        if (missing.Length > 0)
        {
            error = $"Missing required option(s): {string.Join(", ", missing)}.";
            return false;
        }

        return true;
    }

    public static bool TryParseNumber(
        IReadOnlyDictionary<string, string> options, string name, out double value, out string error)
    {
        if (double.TryParse(options[name], NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            error = string.Empty;
            return true;
        }

        error = $"{name} must be a number, but got '{options[name]}'.";
        return false;
    }

    // ArgumentException.Message appends " (Parameter 'x')" and the actual value on extra lines.
    public static string FirstLine(string message)
    {
        int newline = message.IndexOfAny(['\r', '\n']);
        string line = newline >= 0 ? message[..newline] : message;
        int paramSuffix = line.IndexOf(" (Parameter '", StringComparison.Ordinal);
        return paramSuffix >= 0 ? line[..paramSuffix] : line;
    }

    public static int Fail(TextWriter stderr, string usage, string message)
    {
        stderr.WriteLine($"Error: {message}");
        stderr.WriteLine(usage);
        return ExitCodes.InvalidInput;
    }
}
