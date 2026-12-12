namespace RotationSolver.Configuration;

// Concept 08, "Andere schädliche Wirkungen" (A995): the store of enemy actions seen to harm beyond the hit.
internal partial class OtherConfiguration
{
	internal static Task SaveHarmfulEnemyCasts() => SaveList(nameof(HarmfulEnemyCasts));

	// A1001: entries learned before only shown statuses counted - a hidden mechanic status may have marked them - go on load;
	// the next landing teaches them again.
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

	private static Dictionary<uint, Sighting> CopyHarmfulCastSightings()
	{
		lock (HarmfulCastsGate)
		{
			return SightingRules.Copy(HarmfulCastSightings);
		}
	}

	private static Dictionary<uint, int> CopyHarmfulCasts()
	{
		lock (HarmfulCastsGate)
		{
			return new Dictionary<uint, int>(HarmfulEnemyCasts);
		}
	}
}
