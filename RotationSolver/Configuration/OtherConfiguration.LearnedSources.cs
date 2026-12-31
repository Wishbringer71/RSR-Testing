namespace RotationSolver.Configuration;

internal partial class OtherConfiguration
{
	internal static Task SaveLearnedActionSources() => SaveList(nameof(LearnedActionSources));

	/// <summary>
	/// Returns a copy of the enemy and area recorded for each learned action, taken under its lock, for a save off the
	/// game thread.
	/// </summary>
	private static Dictionary<uint, LearnedSource> CopyLearnedActionSources()
	{
		lock (LearnedSourcesGate)
		{
			return new Dictionary<uint, LearnedSource>(LearnedActionSources);
		}
	}

	/// <summary>Whether one of the stores whose key is an enemy action holds <paramref name="action"/>.</summary>
	internal static bool IsLearnedAction(uint action)
	{
		return HostileCastingAreaPotential.ContainsKey(action) || AreaSeriesSpan.ContainsKey(action)
			|| Holds(TankbusterPotentialGate, TankbusterPotential, action)
			|| Holds(AimedHitPotentialGate, AimedHitPotential, action)
			|| Holds(HitSeriesGate, HitSeriesOnPlayer, action)
			|| Holds(HitSeriesGate, HitSeriesGapOnPlayer, action)
			|| Holds(SleepStoreGate, SleepOutcomes, action)
			|| Holds(HarmfulCastsGate, HarmfulEnemyCasts, action)
			|| Holds(ActionPenaltyGate, ActionPenaltyCasts, action);

		static bool Holds<T>(object gate, Dictionary<uint, T> store, uint action)
		{
			lock (gate)
			{
				return store.ContainsKey(action);
			}
		}
	}
}
