using System.Text;
using EngineSimulator.CLI.Commands;

namespace EngineSimulator.CLI;

internal class Program
{
    static int Main(string[] args)
    {
        // Output contains "in³"; make sure it is not mangled by a legacy console code page.
        Console.OutputEncoding = Encoding.UTF8;
        return Run(args, Console.Out, Console.Error);
    }

    internal static int Run(string[] args, TextWriter stdout, TextWriter stderr)
    {
        if (args.Length == 0)
        {
            stderr.WriteLine("Error: No command specified.");
            WriteUsage(stderr);
            return ExitCodes.InvalidInput;
        }

        return args[0] switch
        {
            DisplacementCommand.Name => DisplacementCommand.Run(args[1..], stdout, stderr),
            CompressionRatioCommand.Name => CompressionRatioCommand.Run(args[1..], stdout, stderr),
            _ => UnknownCommand(args[0], stderr),
        };
    }

    private static int UnknownCommand(string command, TextWriter stderr)
    {
        stderr.WriteLine($"Error: Unknown command '{command}'. Available commands: {DisplacementCommand.Name}, {CompressionRatioCommand.Name}.");
        WriteUsage(stderr);
        return ExitCodes.InvalidInput;
    }

    private static void WriteUsage(TextWriter stderr)
    {
        stderr.WriteLine(DisplacementCommand.Usage);
        stderr.WriteLine(CompressionRatioCommand.Usage);
    }
}
