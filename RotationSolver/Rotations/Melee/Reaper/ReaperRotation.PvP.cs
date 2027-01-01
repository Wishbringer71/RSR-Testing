namespace RotationSolver.Rotations.Melee.Reaper;

public partial class ReaperRotation
{
	private static readonly System.Text.RegularExpressions.Regex CompiledShare = new(@"plus (?<value>\d+)% of compiled damage",
		System.Text.RegularExpressions.RegexOptions.Compiled);

	/// <summary>
	/// Tenebrae Lemurum opens the job's densest damage: with Death Warrant back within its own duration, waiting for it
	/// covers more than the seconds cost (concept 25, "PvP: Jobs", A1501).
	/// </summary>
	private protected override bool HoldsLimitBreakPvP => !HasDeathWarrantPvP && DeathWarrantPvP.IsEnabled
		&& DeathWarrantPvP.Cooldown.IsCoolingDown
		&& ActionTooltip.TryStatedDuration((uint)ActionID.DeathWarrantPvP, out var lasts)
		&& DeathWarrantPvP.Cooldown.RecastTimeRemain <= lasts;

	/// <summary>
	/// Plentiful Harvest on the target that carries the player's Death Warrant, which deals a share of it again; else on any,
	/// unless the next Death Warrant is worth the wait: the share it adds to one target against the part of a use lost on
	/// every target struck (concept 25, "PvP: Jobs", A1501).
	/// </summary>
	private protected bool PlentifulHarvestPays(out IAction? act)
	{
		return (HasDeathWarrantPvP && PlentifulHarvestPvP.CanUse(out act, targetFilter: static t => t.HasStatus(true, StatusID.DeathWarrant)))
			|| (PlentifulHarvestPvP.CanUse(out act) && !WaitsForDeathWarrant());
	}

	/// <summary>
	/// Returns whether Plentiful Harvest should wait for the next Death Warrant: its added damage share outweighs the
	/// use time lost on all targets struck. False when Death Warrant is on the target already, disabled or states no
	/// share.
	/// </summary>
	private bool WaitsForDeathWarrant()
	{
		if (HasDeathWarrantPvP || !DeathWarrantPvP.IsEnabled
			|| !ActionTooltip.TryStated((uint)ActionID.DeathWarrantPvP, CompiledShare, out var share))
		{
			return false;
		}

		var struck = Math.Max(1, PlentifulHarvestPvP.Target.AffectedTargets?.Length ?? 0);
		return DeathWarrantPvP.Cooldown.IsCoolingDown
			? DeathWarrantPvP.Cooldown.RecastTimeRemain < PlentifulHarvestPvP.Cooldown.RecastTimeOneChargeRaw * share / 100f / struck
			: DeathWarrantPvP.CanUse(out _);
	}

	/// <summary>
	/// On the last stack of Enshrouded a moving player loses Communio and Perfectio to a reaping: Harvest Moon fills the GCD
	/// instead while Enshrouded outlasts one more (concept 25, "PvP: Jobs", A1501).
	/// </summary>
	private protected bool BridgesToCommunio(out IAction? act)
	{
		act = null;
		return IsMoving && StatusHelper.PlayerStatusStack(true, StatusID.Enshrouded_2863) == 1
			&& !StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.Enshrouded_2863)
			&& HarvestMoonPvP.CanUse(out act, usedUp: true);
	}

	/// <summary>
	/// Harvest Moon keeps its last charge for a target at its highest potency, or for a moment without anyone in melee reach.
	/// </summary>
	private protected bool HarvestMoonPays(out IAction? act)
	{
		return HarvestMoonPvP.CanUse(out act)
			|| (HarvestMoonPvP.CanUse(out act, usedUp: true) && HarvestMoonPvP.Target.Target is { } target
				&& (!HasHostilesInRange || PvPDamageTaken.AtItsPeak((uint)ActionID.HarvestMoonPvP, target)));
	}

	/// <summary>
	/// Perfectio waits for a target its text defeats, but not past its own time: its area damage would be lost with it.
	/// </summary>
	private protected static bool PerfectioRunsOut => StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.PerfectioParata_4309);

	static partial void ModifyTenebraeLemurumPvP(ref ActionSetting setting)
	{
		// One enemy is enough by default: the five stacks of Enshrouded come whatever stands around, and a full gauge
		// that waits for a third enemy charges no further (concept 25, "PvP: Limit Break", A1348).
		setting.CreateConfig = () => new ActionConfig()
		{
			AoeCount = 1,
		};
	}
}
