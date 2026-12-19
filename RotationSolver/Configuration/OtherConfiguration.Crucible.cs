namespace RotationSolver.Configuration;

internal partial class OtherConfiguration
{
	/// <summary>K7 of the Crucible (concept 21, "Leveln", A799): writes the familiars' true ranks.</summary>
	internal static Task SaveCrucibleFamiliarRank() => SaveList(nameof(CrucibleFamiliarRank));

	/// <summary>K13 of the Crucible (concept 21, "Plätze über das Brett", A1009): writes what the spoils of a fight brought.</summary>
	internal static Task SaveCrucibleSpoilsYield() => SaveList(nameof(CrucibleSpoilsYield));

	/// <summary>
	/// A1011 of the Crucible (concept 21, "Gerade der LP-Punkte"): writes what a board's result gave for the HP at the end.
	/// </summary>
	internal static Task SaveCrucibleHpPoints() => SaveList(nameof(CrucibleHpPoints));

	/// <summary>Z29 of the Crucible (concept 21, "Score mit Risiko", A1062): writes the runs kept per board.</summary>
	internal static Task SaveCrucibleFamiliarRuns() => SaveList(nameof(CrucibleFamiliarRuns));

	/// <summary>The Crucible's stores by rank whose values revise over game versions (concept 13, "Stufe 7", A1050).</summary>
	internal enum CrucibleRankStore
	{
		/// <summary><see cref="CrucibleFightLoadsByRank"/>.</summary>
		Load,

		/// <summary><see cref="CrucibleFightNetByRank"/>.</summary>
		Net,

		/// <summary><see cref="CrucibleFamiliarLossByRank"/>.</summary>
		FamiliarLoss,
	}

	/// <summary>
	/// One reading of a value at a rank (its key from <c>CrucibleBoard.RankKey</c>, slot Value) into the revision of its store
	/// (concept 13, "Stufe 7", A1050); the store sets the table and saves it. <paramref name="clean"/> for a value that is
	/// whole - a fight at its end, a run once the next one began -; a rise before that goes in unclean and counts for no
	/// refutation. Under the store's gate or not: the revision takes it itself.
	/// </summary>
	internal static void MeasureCrucibleByRank(CrucibleRankStore store, uint code, int value, bool clean)
	{
		var revision = store switch
		{
			CrucibleRankStore.Load => CrucibleFightLoadsRankRevision,
			CrucibleRankStore.Net => CrucibleFightNetRankRevision,
			_ => CrucibleFamiliarLossRankRevision,
		};
		revision.Measure(code, value, clean);
	}

	/// <summary>What the revisions of the Crucible's values by rank hold now, for the trace's head line.</summary>
	internal static string CrucibleRevisionState
		=> $"loads {CrucibleFightLoadsRankRevision.Summary()}; net losses {CrucibleFightNetRankRevision.Summary()};"
			+ $" familiar losses {CrucibleFamiliarLossRankRevision.Summary()}";
}
