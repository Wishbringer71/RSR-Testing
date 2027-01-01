namespace RotationSolver.Rotations.Ranged.Bard;

public sealed partial class BRD_Reborn
{
	/// <summary>The area attack that fills a GCD on a pack at this level: what a damage over time there displaces.</summary>
	private IBaseAction FillerArea => LadonsbitePvE.EnoughLevel ? LadonsbitePvE : QuickNockPvE;

	/// <summary>
	/// Whether the burst has to wait for this bite no longer: it lies on the target, or RSR never lays it, switched off or
	/// not learned (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private bool BiteLiesOrNeverComes(IBaseAction bite, IBaseAction before, params StatusID[] marks)
		=> AttackTarget?.HasStatus(true, marks) == true || !Presses(bite.EnoughLevel ? bite : before);

	/// <summary>
	/// A bite that is not on its target yet, ahead of the area attack where it brings more until the enemy falls: behind it, no
	/// boss with adds ever got one (concept 03, "Fälliger DoT vor dem Flächenzauber", A1465). Measured against the filler
	/// area, not the proc: Hawk's Eye outlasts the one GCD. Barrage does not wait.
	/// </summary>
	private bool DotGoesBeforeArea(out IAction? act)
	{
		act = null;
		return !HasBarrage
			&& (BiteBeatsArea(StormbitePvE.EnoughLevel ? StormbitePvE : WindbitePvE, out act)
				|| BiteBeatsArea(CausticBitePvE.EnoughLevel ? CausticBitePvE : VenomousBitePvE, out act));
	}

	/// <summary>
	/// Gives the bite when its target does not carry it yet and it brings more than Ladonsbite or Quick Nock would on
	/// everything they hit. False on a target the boss-only option excludes, and when either action cannot be used.
	/// </summary>
	private bool BiteBeatsArea(IBaseAction bite, out IAction? act)
	{
		act = null;
		return DotPlanner.BeatsArea(bite, FillerArea)
			&& bite.CanUse(out act)
			&& (!DOTBoss || bite.Target.Target.IsBossFromIcon())
			&& !bite.Target.Target.HasStatus(true, bite.Setting.TargetStatusProvide ?? []);
	}
}
