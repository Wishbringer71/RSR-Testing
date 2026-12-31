namespace RotationSolver.Configuration;

/// <summary>
/// Holds who used an enemy action last and in which area. Shown in the learned tables' tabs, and read by the tank swap
/// rule, which finds a boss's measured tankbusters by it.
/// </summary>
internal readonly record struct LearnedSource(uint Enemy, uint Area);
