using ECommons.GameHelpers;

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
		if (!DataCenter.IsPvP)
		{
			return;
		}

		if (action.Setting.IsFriendly)
		{
			KeepBraveryTarget(targets);
			return;
		}

		KeepVulnerabilityTarget(targets);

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

	/// <summary>
	/// Whom a protection goes to in PvP: the member the most enemies have as their target, equal ones by who falls first; no
	/// one under Guard or whom no hit kills. Null while nobody is attacked (concept 25, "PvP: Wechselwirkungen und
	/// Synergien", A1498).
	/// </summary>
	private static IBattleChara? MostAttacked(IEnumerable<IBattleChara> members)
	{
		IBattleChara? best = null;
		var most = 0;
		foreach (var member in members)
		{
			if (member.IsDead || member.OutlivesHit(0f) || member.HasStatus(false, StatusHelper.PvPGuardStatuses))
			{
				continue;
			}

			var attackers = member.EnemiesOn();
			if (attackers > most || (attackers > 0 && attackers == most && best != null && FallsFirstCompare(member, best) < 0))
			{
				most = attackers;
				best = member;
			}
		}

		return best;
	}

	/// <summary>
	/// Bravery adds a quarter to what its bearer deals and takes a quarter off what each attacker deals to him: it goes on
	/// whom the most enemies have as their target, equal ones by who falls first, and on the player while nobody is attacked.
	/// Not on a member under Guard (concept 25, "PvP: Wechselwirkungen und Synergien", A1494).
	/// </summary>
	private readonly void KeepBraveryTarget(List<IBattleChara> targets)
	{
		if ((ActionID)action.ID is not ActionID.BraveryPvP)
		{
			return;
		}

		var self = Player.Object?.GameObjectId ?? 0;
		IBattleChara? best = null;
		var most = 0;
		foreach (var target in targets)
		{
			var isSelf = target.GameObjectId == self;
			if (target.IsDead || (!isSelf && target.HasStatus(false, StatusHelper.PvPGuardStatuses)))
			{
				continue;
			}

			var attackers = target.EnemiesOn();
			if (attackers == 0 ? best == null && isSelf
				: attackers > most || (attackers == most && best != null && FallsFirstCompare(target, best) < 0))
			{
				most = attackers;
				best = target;
			}
		}

		targets.Clear();
		if (best != null)
		{
			targets.Add(best);
		}
	}

	/// <summary>
	/// Chain Stratagem and Phantom Dart raise what everyone deals to their target: only the one where the most of it lands
	/// stays, by the members that attack it, equal ones by who falls first; none where nothing is added, so the action waits
	/// (concept 25, "PvP: Ziele unter Guard und Unverwundbarkeit", A1490). The others that do so are a leap (Onslaught), a
	/// crowd control (Miracle of Nature) or an area, and choose by that.
	/// </summary>
	private readonly void KeepVulnerabilityTarget(List<IBattleChara> targets)
	{
		if ((ActionID)action.ID is not (ActionID.ChainStratagemPvP or ActionID.PhantomDartPvP))
		{
			return;
		}

		IBattleChara? best = null;
		var most = 0f;
		foreach (var target in targets)
		{
			var worth = PvPDamageTaken.VulnerabilityWorth(action.ID, target);
			if (float.IsNaN(worth))
			{
				return;
			}

			if (worth > most || (worth > 0f && worth >= most && best != null && FallsFirstCompare(target, best) < 0))
			{
				most = worth;
				best = target;
			}
		}

		targets.Clear();
		if (best != null)
		{
			targets.Add(best);
		}
	}
}
