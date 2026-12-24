using ECommons.DalamudServices;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// Concept 03, "Gegner mit Stacheln" (A571, A1335): whether hitting this enemy with this action turns back on the player -
	/// a status of the enemy counters the action's own kind of attack and the action does not remove it (Quelling Wave on
	/// Blaze Spikes and Needles Out does). Never for an action without damage.
	/// </summary>
	private readonly bool TurnedBackBy(IBattleChara tar)
	{
		if (DataCenter.CounteringHostiles.Count == 0 || !DataCenter.CounteringHostiles.Contains(tar))
		{
			return false;
		}

		var kinds = action.Info.AttackKinds;
		if (kinds == AttackKinds.None)
		{
			return false;
		}

		// In PvP the texts state what a counter costs, and the action weighs it (concept 25, "PvP: Einschränkungen", A1491).
		if (DataCenter.IsPvP && (!ActionTooltip.StatesDamage(action.ID) || PvPDamageTaken.CounterPays(action.ID, Range, tar)))
		{
			return false;
		}

		var removes = action.Setting.TargetStatusNeed ?? [];
		foreach (ref readonly var status in tar.GetStatuses())
		{
			if (status.StatusId != 0 && (StatusHelper.CounteredAttacks(status.StatusId) & kinds) != AttackKinds.None
				&& Array.IndexOf(removes, (StatusID)status.StatusId) < 0)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// The enemies spikes keep out of the hostile list that this action may take (concept 03, "Gegner mit Stacheln", A571,
	/// A1335): one that removes the spikes, or that deals no damage, as any other enemy; an attack of a kind they do not turn
	/// back only on the enemy already targeted, with no other in reach - the auto-attack follows the target and would be
	/// turned back.
	/// </summary>
	private readonly void AddSpikedTargets(List<IBattleChara> validTargets, bool skipStatusProvideCheck, bool skipTargetStatusNeedCheck, Func<IBattleChara, bool>? targetFilter)
	{
		if (action.Setting.IsFriendly || DataCenter.SpikedHostiles.Count == 0)
		{
			return;
		}

		var removes = action.Setting.TargetStatusNeed is { Length: > 0 };
		var free = removes || !ActionTooltip.StatesDamage(action.ID);
		if (!free && validTargets.Count > 0)
		{
			return;
		}

		var range = Range;
		var config = action.Config;
		foreach (var spiked in DataCenter.SpikedHostiles.GetObjectInRadius(range))
		{
			if (!removes)
			{
				if ((!free || DataCenter.IsManual) && spiked.GameObjectId != Svc.Targets.Target?.GameObjectId)
				{
					continue;
				}

				if (!CheckTimeToKill(spiked, action.TimeToKillAsked) || !CheckResistance(spiked, range) || !TargetOnScreen(spiked)
					|| (config.IsRestrictedDOT && DataCenter.RestrictedDotNameIds.Contains(spiked.NameId))
					|| (config.MinHPFeature && spiked.GetHealthRatio() <= config.MinHPPercent))
				{
					continue;
				}
			}

			if (CheckStatus(spiked, skipStatusProvideCheck, skipTargetStatusNeedCheck) && CanUseTo(spiked)
				&& action.Setting.CanTarget(spiked) && (targetFilter?.Invoke(spiked) ?? true))
			{
				validTargets.Add(spiked);
			}
		}
	}

	/// <summary>
	/// A1335: whether the enemy carries one of these resistances. The lists hold spikes and reflections beside immunities (Ice
	/// Spikes, Repelling Spray, Magitek Field); those answer to the spikes setting, so with it off they bar no attack.
	/// </summary>
	private static bool Resists(IBattleChara battleChara, StatusID[] resistances)
	{
		foreach (ref readonly var status in battleChara.GetStatuses())
		{
			if (Array.IndexOf(resistances, (StatusID)status.StatusId) >= 0
				&& (Service.Config.AvoidSpikedEnemies || StatusHelper.CounteredAttacks(status.StatusId) == AttackKinds.None))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>A1335: an area without damage (Reprisal) reaches the enemies spikes keep out of the hostile list as well.</summary>
	private readonly void AddSpikedAffects(List<IBattleChara> validTargets, float radius, bool skipStatusProvideCheck, bool skipTargetStatusNeedCheck)
	{
		if (action.Setting.IsFriendly || DataCenter.SpikedHostiles.Count == 0 || ActionTooltip.StatesDamage(action.ID))
		{
			return;
		}

		foreach (var spiked in DataCenter.SpikedHostiles.GetObjectInRadius(radius))
		{
			if (CheckStatus(spiked, skipStatusProvideCheck, skipTargetStatusNeedCheck))
			{
				validTargets.Add(spiked);
			}
		}
	}
}
