using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
namespace RotationSolver.Updaters;

internal static partial class TargetUpdater
{
	/// <summary>
	/// A healer's cleanse (concept 07, "Reinigung oder Heilung", A565): one that saves a life - a status that kills when it
	/// runs out - goes before every heal, except that it yields to a member of the critical class while every such cleanse
	/// still fits in after that heal (A1365); one that turns into something worse when it runs out (A574) before every heal
	/// while no member stands in the critical class, and so does one that keeps an attacked tank from his actions (A1366). Anything else only while no heal or defence is asked for, the listed (dangerous)
	/// first; and a damage over time borne by more than one member, while an enemy is in reach and the job's heal over time
	/// for the party comes before the cleanses would be through, not at all - that heal answers it (A1371). The MP a raise needs is kept in the
	/// action's own check (ActionBasicInfo.LeavesMpForRaise).
	/// </summary>
	private static IBattleChara? HealerDispelTarget(List<IBattleChara> candidates, bool nothingAsked)
	{
		var rotation = DataCenter.HasHostilesInRange ? DataCenter.CurrentRotation as RotationSolver.Rotations.CustomRotation : null;
		_dotBearers.Clear();
		var minRemaining = 1 + DataCenter.DefaultGCDRemain;
		if (rotation != null)
		{
			foreach (var member in DataCenter.PartyMembers)
			{
				if (member == null)
				{
					continue;
				}

				foreach (ref readonly var status in member.GetStatuses())
				{
					if (StatusHelper.CanDispel(status, minRemaining) && StatusHelper.IsDamageOverTime([(StatusID)status.StatusId]))
					{
						_dotBearers[status.StatusId] = _dotBearers.GetValueOrDefault(status.StatusId) + 1;
					}
				}
			}
		}

		IBattleChara? lethal = null, worse = null, listed = null, other = null;
		float lethalDist = float.MaxValue, lethalLeft = float.MaxValue, worseDist = float.MaxValue, listedDist = float.MaxValue, otherDist = float.MaxValue;
		var lethalCount = 0;
		foreach (var person in candidates)
		{
			bool kills = false, turnsWorse = false, isListed = false, any = false;
			var killsIn = float.MaxValue;
			var attackedTank = person.IsJobCategory(JobRole.Tank) && TankSwapWatch.AnyAttacking(person);
			foreach (ref readonly var status in person.GetStatuses())
			{
				if (!StatusHelper.CanDispel(status, minRemaining))
				{
					continue;
				}

				if (StatusHelper.EndsInDeath((StatusID)status.StatusId))
				{
					// A status that shows no time left may end at any moment.
					kills = true;
					killsIn = Math.Min(killsIn, Math.Max(0f, status.RemainingTime));
					continue;
				}

				// One GCD per bearer is what the cleanses would take; a status that shows no time left has no end.
				var bearers = _dotBearers.GetValueOrDefault(status.StatusId);
				if (bearers > 1 && rotation!.GroupHealOverTimeAnswers(Math.Min(bearers * DataCenter.DefaultGCDTotal,
					status.RemainingTime > 0f ? status.RemainingTime : float.MaxValue)))
				{
					continue;
				}

				any = true;
				isListed |= StatusHelper.IsDangerous(status, minRemaining);
				// Worth the GCD only where at least one GCD of the status is left once the cleanse has landed.
				turnsWorse |= StatusHelper.TurnsWorseOnExpiry((StatusID)status.StatusId)
					|| (attackedTank && status.RemainingTime >= minRemaining + DataCenter.DefaultGCDTotal
						&& StatusHelper.HoldsActionsUntilCleansed((StatusID)status.StatusId));
			}

			var dist = ObjectHelper.DistanceToPlayer(person);
			if (kills)
			{
				lethalCount++;
				if (killsIn < lethalLeft || (killsIn == lethalLeft && dist < lethalDist))
				{
					lethal = person;
					lethalLeft = killsIn;
					lethalDist = dist;
				}
			}
			else if (!kills && turnsWorse && dist < worseDist)
			{
				worse = person;
				worseDist = dist;
			}
			else if (!kills && isListed && dist < listedDist)
			{
				listed = person;
				listedDist = dist;
			}
			else if (!kills && any && dist < otherDist)
			{
				other = person;
				otherDist = dist;
			}
		}

		// A574, A1365: the heal of a member about to die saves a life now, the cleanse only when the status runs out. One
		// GCD per bearer and one in reserve have to be left for the cleanses that save a life.
		if (lethal != null && (nothingAsked || !AnyMemberCritical()
			|| lethalLeft - DataCenter.DefaultGCDRemain <= (lethalCount + 1) * DataCenter.DefaultGCDTotal))
		{
			return lethal;
		}

		if (lethal != null)
		{
			return null;
		}

		if (worse != null && !AnyMemberCritical())
		{
			return worse;
		}

		return nothingAsked ? listed ?? worse ?? other : null;
	}

	private static bool AnyMemberCritical()
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && !member.IsDead && member.IsInCriticalClass())
			{
				return true;
			}
		}

		return false;
	}

	private static void TraceParried(List<IBattleChara> parried)
	{
		_parriedNow.Clear();
		foreach (var enemy in parried)
		{
			_ = _parriedNow.Add(enemy.GameObjectId);
			if (_parriedTraced.Add(enemy.GameObjectId))
			{
				DefenseTrace.Line($"target: {enemy.Name} passed over - its Directional Parry guards the side you stand on, "
					+ "another enemy takes your attacks");
			}
		}

		_ = _parriedTraced.RemoveWhere(id => !_parriedNow.Contains(id));
	}

	private static void TraceSpiked(IBattleChara enemy)
	{
		if (!_spikedTraced.Add(enemy.GameObjectId))
		{
			return;
		}

		if (ObjectHelper.SpikeOf(enemy) is { } status)
		{
			DefenseTrace.Line($"target: {enemy.Name} left alone - {StatusHelper.StatusNameOf(status.StatusId)} ({status.StatusId}) "
				+ $"turns {StatusHelper.CounteredAttacks(status.StatusId)} attacks on its attackers, yours are {ObjectHelper.PlayerAttackKinds}, "
				+ $"{status.RemainingTime:F0} s left");
		}
	}

	// A1335: Provoke and an interrupt deal no damage, so they also take the enemies spikes keep out of the hostile list.
	private static void CollectTargets(List<IBattleChara>? from, List<IBattleChara> into, Func<IBattleChara, bool> predicate)
	{
		if (from == null)
		{
			return;
		}

		foreach (var target in from)
		{
			try
			{
				if (predicate(target))
				{
					into.Add(target);
				}
			}
			catch (Exception ex)
			{
				PluginLog.Error($"Error in CollectHostileTargets: {ex.Message}");
			}
		}
	}
}
