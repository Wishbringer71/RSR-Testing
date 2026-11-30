namespace RotationSolver.Configuration;

// Concept 08, "Andere schädliche Wirkungen" (A995): the store of enemy actions seen to harm beyond the hit.
internal partial class OtherConfiguration
{
	internal static Task SaveHarmfulEnemyCasts() => SaveList(nameof(HarmfulEnemyCasts));

	private static Dictionary<uint, int> CopyHarmfulCasts()
	{
		lock (HarmfulCastsGate)
		{
			return new Dictionary<uint, int>(HarmfulEnemyCasts);
		}
	}
}
