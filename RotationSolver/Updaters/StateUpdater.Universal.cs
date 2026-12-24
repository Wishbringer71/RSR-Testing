using ECommons.GameFunctions;
using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Updaters;

internal static partial class StateUpdater
{
	/// <summary>
	/// Whether a healer's single-target defence has a hit to cover (concept 09, "Wann die Einzelabwehr der Heiler öffnet"):
	/// a known tankbuster aimed at a member who needs help, however many enemies attack him; or an unlisted cast at whom the
	/// caster attacks, a member of the party, when the caster is his only attacker or a boss. In a pack such a cast is
	/// ordinary trash, and a defence spent on it is missing for the next large hit.
	/// </summary>
	private static bool HealersTankHelpIsDue()
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (TankbusterHelp.IsTargetToProtect(member))
			{
				return true;
			}
		}

		foreach (var caster in DataCenter.AreaCasters)
		{
			if (caster == null || !DataCenter.IsCastingTankbuster(caster) || DataCenter.IsHostileCastingListedTank(caster))
			{
				continue;
			}

			var target = caster.CastTargetObjectId;
			if (DataCenter.PartyMembers.Exists(member => member.GameObjectId == target)
				&& (caster.IsBossFromIcon() || !DataCenter.AllHostileTargets.Exists(
					other => other.TargetObjectId == target && other.GameObjectId != caster.GameObjectId)))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether every member a tankbuster is now being cast at stands under Hallowed Ground or
	/// Superbolide past the hit. False when no target is known, and whenever a tankbuster marker
	/// stands: a marker states no landing time, so whether the invulnerability outlasts it is unknown.
	/// </summary>
	private static bool TankbusterTargetsAllImpervious()
	{
		if (DataCenter.IsCastingTankVfx())
		{
			return false;
		}

		// Over the same casters as the tankbuster flag, helpers included: a helper's tankbuster at a member who is not
		// covered must keep the mitigation (concept 09, A750).
		var any = false;
		foreach (var hostile in DataCenter.AreaCasters)
		{
			if (hostile == null || !hostile.IsCasting || !DataCenter.IsCastingTankbuster(hostile))
			{
				continue;
			}

			// One GCD on top of the cast for the hit to arrive, as everywhere a cast's hit is timed.
			var hitIn = hostile.TotalCastTime - hostile.CurrentCastTime + DataCenter.DefaultGCDTotal;
			if (Svc.Objects.SearchById(hostile.CastTargetObjectId) is not IBattleChara target
				|| !target.ImperviousThrough(hitIn))
			{
				return false;
			}

			any = true;
		}

		return any;
	}
}
