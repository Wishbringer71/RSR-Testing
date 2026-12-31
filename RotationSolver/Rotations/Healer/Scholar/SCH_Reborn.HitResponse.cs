using System.ComponentModel;

namespace RotationSolver.Rotations.Healer.Scholar;

public sealed partial class SCH_Reborn : ScholarRotation
{
	protected override bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		// Into a learned series also outside the area-defence flag: most series are instant attacks without a cast
		// (concept 08, A468). The alternation with Summon Seraph stays as in the area-defence path.
		if (SeraphismOnSeries && HitSeriesHitsLeft > 0
			&& (!WaitsFor(SummonSeraphPvE) || CurrentMp <= EmergencyHealingMPThreshold) && SeraphismPvE.CanUse(out act)
			&& HitSeries.CallsForPartyHeal(out var why))
		{
			DefenseTrace.Decision($"Seraphism into a hit series, {why}", act);
			return true;
		}

		return base.ProtectiveAbility(nextGCD, out act);
	}

	// The ballpark estimate stands in only while no time to kill is measured for the target; a measured one the targeting
	// already weighs against the action's own time to kill (A387).
	private static bool BallparkAllows(IBattleChara? target, float expectedHp)
	{
		return target != null && (IsTimeToKillMeasured(target) || target.CurrentHp >= expectedHp);
	}

	public override bool CanHealSingleSpell => base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal);

	public override bool CanHealAreaSpell => base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal);

	/// <summary>No GCD method spends the Swiftcast kept for a raise, while the option for it is on.</summary>
	private bool SwiftRaisePending => SwiftLogic && RunningSwiftKeptForRaise;
}
