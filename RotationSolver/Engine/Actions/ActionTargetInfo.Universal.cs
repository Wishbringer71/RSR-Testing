using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	// "High HP in packs": a boss by his rank in the game's sheet after all others, then the most HP (concept 03,
	// "Einzelangriffe nach der Größe des Rudels", A1746). His adds fall first: on the boss first they stand and deal damage for the longer.
	private static readonly Comparison<IBattleChara> AddsFirstHighHpCompare = static (a, b) =>
	{
		var bosses = a.IsBossFromIcon().CompareTo(b.IsBossFromIcon());
		return bosses != 0 ? bosses : HighHpCompare(a, b);
	};

	/// <summary>
	/// Whether the action goes to the player - its own target type, or the caller's <paramref name="targetOverride"/> - and
	/// the status it gives its target still stands there. The choice by type answers with the player unasked, so a second
	/// charge went over the first (concept 03, "Eine Aktion auf dich selbst wartet auf ihren stehenden Status", A1556). Only
	/// the granted status: what a target needs is the caller's matter once he names the player.
	/// </summary>
	private readonly bool SelfStillCarriesGrant(TargetType targetOverride, bool skipStatusProvideCheck)
		=> (targetOverride == TargetType.Self || action.Setting.TargetType == TargetType.Self)
			&& Player.Object is { } player && !CheckStatus(player, skipStatusProvideCheck, true);

	/// <summary>
	/// Whether the caller names the player as the target and the player fails the caller's own condition. Asked before the
	/// choice by type, which answers with the player whatever the list of candidates holds (A1872).
	/// </summary>
	private static bool SelfFailsFilter(TargetType targetOverride, Func<IBattleChara, bool>? targetFilter)
		=> targetOverride == TargetType.Self && targetFilter != null && Player.Object is { } player && !targetFilter(player);

	/// <summary>
	/// True while hitting this enemy with this action turns back on the player from where he stands: a status of the
	/// enemy counters the action's kind of attack and the action does not remove it (Quelling Wave on Blaze Spikes
	/// does). False for an action without damage, and in PvP where the hit is worth what the counter costs.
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

		var removes = action.Setting.RemovesBenefit;
		foreach (ref readonly var status in tar.GetStatuses())
		{
			if (status.StatusId != 0 && (tar.CountersPlayer(status.StatusId) & kinds) != AttackKinds.None
				&& !(removes && StatusHelper.IsRemovableBenefit(status.StatusId)))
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

		// Asked for its damage alone, it is an attack like any other: it only gets here when there was nothing to remove.
		var removes = action.Setting.RemovesBenefit && !skipTargetStatusNeedCheck;
		var free = removes || !ActionTooltip.StatesDamage(action.ID);
		if (!free && validTargets.Count > 0)
		{
			return;
		}

		var range = Range;
		var config = action.Config;
		foreach (var spiked in DataCenter.SpikedHostiles.GetObjectInRadius(range))
		{
			if ((!free || DataCenter.IsManual) && spiked.GameObjectId != Svc.Targets.Target?.GameObjectId)
			{
				continue;
			}

			if (!removes)
			{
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
	/// Whether this enemy's energy field turns the action's damage away (concept 03, "Gegner hinter einem Energiefeld", A1681):
	/// it does until the player stands in melee range and carries Energy Field Down, for spells as well. An action without
	/// damage is no attack, and a leap brings the player to where the field falls.
	/// </summary>
	private readonly bool EnergyFieldDeflects(IBattleChara battleChara)
		=> battleChara.HasStatus(false, StatusID.EnergyField)
			&& !StatusHelper.PlayerHasStatus(false, StatusID.EnergyFieldDown)
			&& ActionTooltip.StatesDamage(action.ID)
			&& !IsMovingSpecialType(action.Setting.SpecialType);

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

	/// <summary>Whether this action grants its target a heal over time (<see cref="StatusHelper.IsAnyHealOverTime"/>).</summary>
	internal readonly bool GrantsSingleHot()
	{
		var provides = action.Setting.TargetStatusProvide;
		if (provides == null)
		{
			return false;
		}

		foreach (var status in provides)
		{
			if (StatusHelper.IsAnyHealOverTime(status))
			{
				return true;
			}
		}

		return false;
	}
}
