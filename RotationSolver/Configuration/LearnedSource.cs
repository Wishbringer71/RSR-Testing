namespace RotationSolver.Configuration;

/// <summary>Who used an enemy action last, and where (concept 13, "Stufe 5: Anzeige", A1350). For the display only; no rule reads it.</summary>
/// <param name="Enemy">Its row in the game's enemy name sheet, 0 for a figure without a name.</param>
/// <param name="Area">The TerritoryType row.</param>
internal readonly record struct LearnedSource(uint Enemy, uint Area);
