# Working on EngineSimulator

Use the .NET 11 SDK and run commands from the repository root. The solution file is `EngineSimulator.slnx`. The desktop app targets Windows and uses WPF.

## Where changes belong

- Keep geometry validation and length units in `EngineSimulator.Domain`. Put displacement calculations in `EngineSimulator.Simulation`. The calculator converts dimensions to inches and returns unrounded cubic-inch volumes.
- Keep command parsing, output formatting and exit codes in `EngineSimulator.CLI`. Follow the existing `Program.Run` pattern with separate output and error writers so tests can exercise commands in process.
- Use `EngineSimulator.Desktop` for the WPF interface and `EngineSimulator.Persistence` for storage code. The persistence project currently contains a placeholder.
- Keep tests in `EngineSimulator.Tests`. When changing displacement behavior, check the calculator tests for numeric behavior and the command tests for user-visible behavior.

## Build and test

On Windows, reproduce CI with the following commands. The Release build includes the desktop project. The test suite uses xUnit v3 with Microsoft.Testing.Platform, selected in `global.json`.

```sh
dotnet restore EngineSimulator.slnx
dotnet build EngineSimulator.slnx --configuration Release --no-restore
dotnet test --solution EngineSimulator.slnx --configuration Release --no-build
```

For cross-platform work on the CLI, domain or simulation, run the test project directly. This restores and builds its dependencies without requiring WPF.

```sh
dotnet test --project EngineSimulator.Tests/EngineSimulator.Tests.csproj
```

## Code Review Rules

- Lead with the highest-impact regression. For each finding, cite the affected line, describe an input or caller that reaches it, and explain the observable consequence.
- For displacement changes, check that equivalent inch and millimeter inputs yield the same volume, rounding happens only for display, and overflow or underflow produces an error.
- For CLI changes, check valid and malformed arguments through `Program.Run`. Verify the exit code and the contents of both stdout and stderr.
- When flagging a test gap, name the behavior at risk and a case that would expose it. Check the existing xUnit tests first.
