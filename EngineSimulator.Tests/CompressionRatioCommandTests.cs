using EngineSimulator.CLI;

namespace EngineSimulator.Tests;

public class CompressionRatioCommandTests
{
    [Theory]
    [InlineData("4.000", "3.500", "in", "4.000", "in3")]
    [InlineData("101.6", "88.9", "mm", "65.548256", "cc")]
    [InlineData("4.000", "3.500", "in", "65.548256", "cc")]
    public void ValidInput_PrintsRoundedCompressionRatioAndSucceeds(
        string bore, string stroke, string lengthUnit, string clearance, string volumeUnit)
    {
        var (exitCode, stdout, stderr) = Run(
            "compression-ratio", "--bore", bore, "--stroke", stroke, "--unit", lengthUnit,
            "--clearance-volume", clearance, "--clearance-unit", volumeUnit);

        Assert.Equal(0, exitCode);
        Assert.Equal("Static compression ratio: 12.00:1\n", stdout.ReplaceLineEndings("\n"));
        Assert.Empty(stderr);
    }

    [Theory]
    [InlineData("0", "in3", "Clearance volume must be greater than zero")]
    [InlineData("-4", "in3", "Clearance volume must be greater than zero")]
    [InlineData("NaN", "cc", "Clearance volume must be a finite number")]
    [InlineData("Infinity", "cc", "Clearance volume must be a finite number")]
    [InlineData("-Infinity", "cc", "Clearance volume must be a finite number")]
    [InlineData("abc", "in3", "--clearance-volume must be a number")]
    [InlineData("4", "mm", "Unsupported clearance unit 'mm'. Supported units: in3, cc.")]
    [InlineData("1e-320", "in3", "Calculated compression ratio is outside the representable range")]
    public void InvalidClearance_WriteErrorToStderrAndFail(string clearance, string volumeUnit, string expectedError)
    {
        var (exitCode, stdout, stderr) = Run(
            "compression-ratio", "--bore", "4", "--stroke", "3.5", "--unit", "in",
            "--clearance-volume", clearance, "--clearance-unit", volumeUnit);

        Assert.NotEqual(0, exitCode);
        Assert.Empty(stdout);
        Assert.StartsWith("Error: ", stderr);
        Assert.Contains(expectedError, stderr);
    }

    [Fact]
    public void MissingClearanceVolume_WritesErrorToStderrAndFails()
    {
        var (exitCode, stdout, stderr) = Run(
            "compression-ratio", "--bore", "4", "--stroke", "3.5", "--unit", "in", "--clearance-unit", "in3");

        Assert.NotEqual(0, exitCode);
        Assert.Empty(stdout);
        Assert.Contains("Error: Missing required option(s): --clearance-volume.", stderr);
        Assert.Contains("Usage: compression-ratio", stderr);
    }

    private static (int ExitCode, string Stdout, string Stderr) Run(params string[] args)
    {
        using var stdout = new StringWriter();
        using var stderr = new StringWriter();
        int exitCode = Program.Run(args, stdout, stderr);
        return (exitCode, stdout.ToString(), stderr.ToString());
    }
}
