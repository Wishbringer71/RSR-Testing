namespace RotationSolver.Rotations;

public partial class CustomRotation
{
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
		if (ProvokePvE.CanUse(out act))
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
