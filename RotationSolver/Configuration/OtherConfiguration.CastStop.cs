namespace RotationSolver.Configuration;

// Concept 08, "Andere schädliche Wirkungen" (A995): the store of enemy actions seen to harm beyond the hit.
internal partial class OtherConfiguration
{
	internal static Task SaveHarmfulEnemyCasts() => SaveList(nameof(HarmfulEnemyCasts));

	// A1001: entries learned before only shown statuses counted - a hidden mechanic status may have marked them - go on load;
	// the next landing teaches them again.
	/// <summary>
	/// Removes the entries learned before only shown statuses counted from the passed table and returns how many went.
	/// </summary>
	private static int DropHarmfulCastsLearnedHidden(Dictionary<uint, int> table)
	{
		var dropped = 0;
		foreach (var id in new List<uint>(table.Keys))
		{
			if (!Engine.Helpers.HarmfulCasts.LearnedShown(table[id]) && table.Remove(id))
			{
				dropped++;
			}
		}

		return dropped;
	}

	internal static Task SaveHarmfulCastSightings() => SaveList(nameof(HarmfulCastSightings));

	/// <summary>
	/// Returns a deep copy of the sightings of harmful enemy casts, taken under their lock, for a save off the game
	/// thread.
	/// </summary>
	private static Dictionary<uint, Sighting> CopyHarmfulCastSightings()
	{
		lock (HarmfulCastsGate)
		{
			return SightingRules.Copy(HarmfulCastSightings);
		}
	}

	/// <summary>
	/// Returns a copy of the learned harmful enemy casts, taken under their lock, for a save off the game thread.
	/// </summary>
	private static Dictionary<uint, int> CopyHarmfulCasts()
	{
		lock (HarmfulCastsGate)
		{
			return new Dictionary<uint, int>(HarmfulEnemyCasts);
		}
	}
}
