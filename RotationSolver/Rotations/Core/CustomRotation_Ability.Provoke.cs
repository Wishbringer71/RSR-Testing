using ECommons.DalamudServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// The GCD ahead of this weave, for the target question below.
	private static IBaseAction? _gcdAheadOfProvoke;

	/// <summary>
	/// Concept 02, "Ein Gegner auf einem Nicht-Tank, während Herausforderung abklingt" (A1775): whether Provoke is what turns
	/// this enemy. Not on a member's attacker the next area beside the tank fetches, twice at most and in his stance - the GCD
	/// falls anyway, and the cooldown stays for an enemy out of its reach -, nor on one whose enmity he leads already.
	/// Kept as one delegate: CanUse runs every frame.
	/// </summary>
	private static readonly Func<IBattleChara, bool> ProvokeTurnsIt = static enemy =>
		Svc.Objects.SearchById(enemy.TargetObjectId) is not IBattleChara victim || victim.IsJobCategory(JobRole.Tank)
		|| !(LoosePack.IsLedInVain(enemy) || (HasTankStance && LoosePack.IsLoose(enemy) && AreaBesideFetches(_gcdAheadOfProvoke, enemy)));

	/// <summary>Whether this action strikes the enemy with an area whose radius spans from the player to the enemy's centre.</summary>
	private static bool AreaBesideFetches(IBaseAction? gcd, IBattleChara enemy)
	{
		return gcd is { TargetInfo.IsSingleTarget: false } && Player is { } player
			&& Vector3.Distance(enemy.Position, player.Position) <= gcd.TargetInfo.EffectRange && Strikes(gcd, enemy);
	}

	// Takes an enemy off a party member who is no tank, or off a co-tank in danger: the stance first, then Provoke, then what a
	// duty or the job has for it. Ahead of the ordinary healing: each hit there costs the member a multiple of what it costs
	// the tank, while the tank's own heal waits one weave (concept 03, "B · Die Slot-Kette (identisch für jeden Job)", A1731).
	private bool ProvokeForParty(IAction nextGCD, out IAction? act)
	{
		act = null;
		if (!DataCenter.MergedStatus.HasFlag(AutoStatus.Provoke))
		{
			return false;
		}

		IBaseAction.ShouldEndSpecial = DataCenter.CommandStatus.HasFlag(AutoStatus.Provoke);
		IBaseAction.TargetOverride = null;
		if (!HasTankStance && (TankStance?.CanUse(out act) ?? false))
		{
			return true;
		}

		IBaseAction.TargetOverride = TargetType.Provoke;
		_gcdAheadOfProvoke = nextGCD as IBaseAction;
		if (ProvokePvE.CanUse(out act, targetFilter: IBaseAction.ShouldEndSpecial ? null : ProvokeTurnsIt))
		{
			// A take-over from a co-tank in danger (TankSwapWatch) goes into the trace with its reason, and its
			// outcome is settled by the enemy's next tankbuster.
			if (TankSwapWatch.TakeOverSourceId != 0 && ProvokePvE.Target.Target?.GameObjectId == TankSwapWatch.TakeOverSourceId)
			{
				TankSwapWatch.TakeOverChosen();
				DefenseTrace.Decision($"take over {ProvokePvE.Target.Target?.Name.TextValue} ({TankSwapWatch.TakeOverReason})", act);
			}

			return true;
		}

		if (ActiveDutyRotation?.ProvokeAbility(nextGCD, out act) == true || ProvokeAbility(nextGCD, out act))
		{
			return true;
		}

		IBaseAction.ShouldEndSpecial = false;
		return false;
	}
}
