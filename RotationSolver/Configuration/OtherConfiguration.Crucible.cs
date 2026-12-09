namespace RotationSolver.Configuration;

internal partial class OtherConfiguration
{
	/// <summary>K7 of the Crucible (concept 21, "Leveln", A799): writes the familiars' true ranks.</summary>
	internal static Task SaveCrucibleFamiliarRank() => SaveList(nameof(CrucibleFamiliarRank));

	/// <summary>K13 of the Crucible (concept 21, "Plätze über das Brett", A1009): writes what the spoils of a fight brought.</summary>
	internal static Task SaveCrucibleSpoilsYield() => SaveList(nameof(CrucibleSpoilsYield));

	/// <summary>A1011 of the Crucible (concept 21, P7): writes what a board's result gave for the HP at the end.</summary>
	internal static Task SaveCrucibleHpPoints() => SaveList(nameof(CrucibleHpPoints));
}
