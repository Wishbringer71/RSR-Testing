namespace RotationSolver.Rotations.Tank.Gunbreaker;

public partial class GunbreakerRotation
{
	/// <summary>
	/// The count from which the reference (The Balance, Gunbreaker Basic Guide) puts the area ahead of the single-target chain
	/// and of Sonic Break (A471).
	/// </summary>
	private protected const int ReferencePack = 3;

	private protected sealed override bool AreaCombo(out IAction? act)
	{
		return DemonSlaughterPvE.CanUse(out act) || DemonSlicePvE.CanUse(out act);
	}

	private protected sealed override bool AreaComboPays => HoldsForOthersOrOutdamages(DemonSlicePvE, DemonSlaughterPvE,
		KeenEdgePvE, BrutalShellPvE, SolidBarrelPvE);

	// A combo step in between ends the cartridge chain; Sonic Break, where the pack leaves it a GCD, and Reign of
	// Beasts end with their readiness.
	private protected sealed override bool NoRoomForAreaCombo => InGnashingFang || InReignCombo
		|| (HasReadyToBreak && IsLastChanceBeforeStatusEnds(SonicBreakPvE, StatusID.ReadyToBreak)
			&& SonicBreakPvE.CanUse(out _) && SonicBreakWorthIn(EnemiesAroundMe()))
		|| (HasReadyToReign && IsLastChanceBeforeStatusEnds(ReignOfBeastsPvE, StatusID.ReadyToReign));

	/// <summary>
	/// Returns the enemies around the gunbreaker, where Fated Circle and the Demon Slice combo strike, counted by Demon
	/// Slice's own target selection, so an empty gauge does not matter. 0 when Demon Slice cannot be used, for example
	/// while it is switched off or not learned.
	/// </summary>
	private protected int EnemiesAroundMe()
	{
		return DemonSlicePvE.CanUse(out _, skipComboCheck: true, skipAoeCheck: true) ? DemonSlicePvE.Target.AffectedTargets.Length : 0;
	}

	/// <summary>
	/// Whether Sonic Break pays in a pack of this size, by the reference's counts: up to 5 enemies; at 4 and 5 only where the
	/// target it was just chosen for lives its whole stated duration by its measured time to kill, at 3 half of it; while that
	/// time is unknown, yes. Its damage over time sits on one enemy, so in a large pack the GCD gives the others nothing.
	/// Asked after CanUse, which picks that target.
	/// </summary>
	private protected bool SonicBreakWorthIn(int pack)
	{
		if (pack < ReferencePack)
		{
			return true;
		}

		if (pack > 5)
		{
			return false;
		}

		var ttk = SonicBreakPvE.Target.Target?.GetCorrectedTTK() ?? float.NaN;
		if (float.IsNaN(ttk) || !ActionTooltip.TryStatedDuration(SonicBreakPvE.ID, out var duration))
		{
			return true;
		}

		return ttk >= (pack == ReferencePack ? duration / 2f : duration);
	}
}
