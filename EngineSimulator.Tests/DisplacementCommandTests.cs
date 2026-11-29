using EngineSimulator.CLI;

namespace EngineSimulator.Tests;

public class DisplacementCommandTests
{
    private const string ExpectedOutput =
        "Per-cylinder displacement: 43.98 in³\nTotal displacement: 351.86 in³\n";

    [Theory]
    [InlineData("4.000", "3.500", "in")]
    [InlineData("101.6", "88.9", "mm")]
    public void ValidInput_PrintsRoundedDisplacementAndSucceeds(string bore, string stroke, string unit)
    {
        var (exitCode, stdout, stderr) = Run(
            "displacement", "--bore", bore, "--stroke", stroke, "--cylinders", "8", "--unit", unit);

        Assert.Equal(0, exitCode);
        Assert.Equal(ExpectedOutput, stdout.ReplaceLineEndings("\n"));
        Assert.Empty(stderr);
    }

    [Fact]
    public void OptionsMayAppearInAnyOrder()
    {
        var (exitCode, stdout, _) = Run(
            "displacement", "--unit", "in", "--cylinders", "8", "--stroke", "3.5", "--bore", "4");

        Assert.Equal(0, exitCode);
        Assert.Equal(ExpectedOutput, stdout.ReplaceLineEndings("\n"));
    }

    [Theory]
    [InlineData("0", "3.5", "8", "in", "Bore must be greater than zero")]
    [InlineData("-4", "3.5", "8", "in", "Bore must be greater than zero")]
    [InlineData("NaN", "3.5", "8", "in", "Bore must be a finite number")]
    [InlineData("Infinity", "3.5", "8", "in", "Bore must be a finite number")]
    [InlineData("1e400", "3.5", "8", "in", "Bore must be a finite number")]
    [InlineData("4", "0", "8", "in", "Stroke must be greater than zero")]
    [InlineData("4", "-3.5", "8", "in", "Stroke must be greater than zero")]
    [InlineData("4", "-Infinity", "8", "in", "Stroke must be a finite number")]
    [InlineData("abc", "3.5", "8", "in", "--bore must be a number")]
    [InlineData("4", "3.5", "0", "in", "Cylinder count must be a positive integer")]
    [InlineData("4", "3.5", "-8", "in", "Cylinder count must be a positive integer")]
    [InlineData("4", "3.5", "8.5", "in", "--cylinders must be a positive integer")]
    [InlineData("4", "3.5", "eight", "in", "--cylinders must be a positive integer")]
    [InlineData("4", "3.5", "99999999999", "in", "--cylinders must be a positive integer")]
    [InlineData("1e103", "1e103", "8", "in", "Calculated displacement is outside the representable range")]
    [InlineData("1e-200", "1e-200", "8", "in", "Calculated displacement is outside the representable range")]
    [InlineData("4", "3.5", "8", "cm", "Unsupported unit 'cm'")]
    [InlineData("4", "3.5", "8", "inches", "Unsupported unit 'inches'")]
    public void InvalidValues_WriteErrorToStderrAndFail(
        string bore, string stroke, string cylinders, string unit, string expectedError)
    {
        var (exitCode, stdout, stderr) = Run(
            "displacement", "--bore", bore, "--stroke", stroke, "--cylinders", cylinders, "--unit", unit);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(stdout);
        Assert.StartsWith("Error: ", stderr);
        Assert.Contains(expectedError, stderr);
    }

    [Theory]
    [InlineData(new[] { "displacement", "--bore", "4", "--stroke", "3.5", "--cylinders", "8" }, "Missing required option(s): --unit")]
    [InlineData(new[] { "displacement", "--bore", "--stroke", "3.5", "--cylinders", "8", "--unit", "in" }, "Option '--bore' requires a value")]
    [InlineData(new[] { "displacement", "--bore", "4", "--bore", "4", "--stroke", "3.5", "--cylinders", "8", "--unit", "in" }, "specified more than once")]
    [InlineData(new[] { "displacement", "--bore", "4", "--stroke", "3.5", "--cylinders", "8", "--unit", "in", "--extra" }, "Unknown argument '--extra'")]
    [InlineData(new[] { "nope" }, "Unknown command 'nope'")]
    [InlineData(new string[0], "No command specified")]
    public void MalformedArguments_WriteErrorToStderrAndFail(string[] args, string expectedError)
    {
        var (exitCode, stdout, stderr) = Run(args);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(stdout);
        Assert.Contains(expectedError, stderr);
        Assert.Contains("Usage: displacement", stderr);
    }

    private static (int ExitCode, string Stdout, string Stderr) Run(params string[] args)
    {
        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        int exitCode = Program.Run(args, stdout, stderr);
        return (exitCode, stdout.ToString(), stderr.ToString());
    }
}
