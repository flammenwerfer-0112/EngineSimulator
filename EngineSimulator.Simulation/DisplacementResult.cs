namespace EngineSimulator.Simulation;

/// <summary>
/// Unrounded swept volumes, in cubic inches.
/// </summary>
public readonly record struct DisplacementResult(double PerCylinderCubicInches, double TotalCubicInches);
