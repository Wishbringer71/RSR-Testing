namespace RotationSolver.Rotations.Ranged.Bard;

public partial class BardRotation
{
	/// <summary>
	/// What a bite brings, by its effect text: with it the planner keeps the bite off an enemy that falls before it beats the
	/// shot in its place (concept 14, "DoTs des Barden", A1294). Null when the text states no damage over time; the refresh
	/// window of the action decides then.
	/// </summary>
	private static DotEffect? BiteDot(ActionID bite)
	{
		return ActionTooltip.TryStatedDamageOverTime((uint)bite, out var tick, out var seconds)
			? Dot(bite, seconds, () => tick)
			: null;
	}

	/// <summary>
	/// Iron Jaws sets both timers back: its own hit and the ticks of the pair the level gives.
	/// </summary>
	private static DotEffect? IronJawsDot()
	{
		return ActionTooltip.TryStatedDamageOverTime((uint)ActionID.WindbitePvE, out _, out var seconds)
			? Dot(ActionID.IronJawsPvE, seconds, () => (Player?.Level ?? 0) >= DataCenter.LevelOf(ActionID.StormbitePvE)
				? Tick(ActionID.StormbitePvE) + Tick(ActionID.CausticBitePvE)
				: Tick(ActionID.WindbitePvE) + Tick(ActionID.VenomousBitePvE))
			: null;

		static float Tick(ActionID bite)
		{
			return ActionTooltip.TryStatedDamageOverTime((uint)bite, out var tick, out _) ? tick : 0f;
		}
	}

	/// <summary>
	/// Builds the effect the DoT planner weighs a Bard DoT by: its duration in seconds, its hit and tick potency, and
	/// as filler the potency of Burst Shot, or Heavy Shot below its level.
	/// </summary>
	private static DotEffect Dot(ActionID action, float seconds, Func<float> tick)
	{
		return new DotEffect()
		{
			Duration = seconds,
			HitPotency = () => Stated(action),
			TickPotency = tick,
			FillerPotency = () => Stated((Player?.Level ?? 0) >= DataCenter.LevelOf(ActionID.BurstShotPvE)
				? ActionID.BurstShotPvE
				: ActionID.HeavyShotPvE),
		};
	}

	private static float Stated(ActionID action)
	{
		return ActionTooltip.TryStatedPotency((uint)action, out var potency) ? potency : 0f;
	}
}
