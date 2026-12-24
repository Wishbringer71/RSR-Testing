namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	// "Low HP" in PvP: who falls soonest - HP and barrier over the share of a hit his statuses let through (concept 25, "PvP:
	// Wechselwirkungen und Synergien", A1489).
	private static readonly Comparison<IBattleChara> FallsFirstCompare = static (a, b) =>
		PvPDamageTaken.DamageToKill(a).CompareTo(PvPDamageTaken.DamageToKill(b));

	/// <summary>
	/// In PvP leaves out the enemies no hit kills before this action lands (<see cref="StatusHelper.OutlivesHit"/>) as long
	/// as another one stands within reach. At 1 HP such an enemy would draw every attack that goes for the lowest health
	/// (concept 25, "PvP: Ziele unter Guard und Unverwundbarkeit", A1344).
	/// </summary>
	private readonly void PreferMortalTargets(List<IBattleChara> targets)
	{
		if (!DataCenter.IsPvP || action.Setting.IsFriendly)
		{
			return;
		}

		var landsIn = action.Info.CastTime;
		var mortal = 0;
		foreach (var target in targets)
		{
			if (!target.OutlivesHit(landsIn))
			{
				mortal++;
			}
		}

		if (mortal == 0 || mortal == targets.Count)
		{
			return;
		}

		for (var i = targets.Count - 1; i >= 0; i--)
		{
			if (targets[i].OutlivesHit(landsIn))
			{
				targets.RemoveAt(i);
			}
		}
	}
}
