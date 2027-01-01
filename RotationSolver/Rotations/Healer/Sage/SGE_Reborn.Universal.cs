using System.ComponentModel;

namespace RotationSolver.Rotations.Healer.Sage;

public sealed partial class SGE_Reborn : SageRotation
{
	protected override bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		// Into a learned series also outside the area-defence flag, where Kerachole is not asked either: most series are
		// instant attacks without a cast, and the barrier forms anew after each hit (concept 08, A468).
		if (PanhaimaOnSeries && HitSeriesHitsLeft > 0 && PanhaimaPvE.CanUse(out act)
			&& HitSeries.CallsForPartyHeal(out var why))
		{
			DefenseTrace.Decision($"Panhaima into a hit series, {why}", act);
			return true;
		}

		return base.ProtectiveAbility(nextGCD, out act);
	}

	protected override bool BurstMedicineWindow => GroupBurstWindow;

	/// <summary>Panhaima in the area defence, where its limit to several hits allows it.</summary>
	private bool PanhaimaForParty(out IAction? act)
	{
		act = null;
		return (!MultiHitRestrict || MultiHitAhead(PanhaimaOnSeries, PanhaimaBeforeDanger)) && PanhaimaPvE.CanUse(out act);
	}

	/// <summary>
	/// Whether Diagnosis and Prognosis wait for the action Eukrasia is meant for: only for a barrier, which takes as long
	/// together with Eukrasia as one of them and keeps more, and not while a member of the critical class is healed - the
	/// barrier goes to somebody else. A damage over time that is due waits for the heal, as with every healer (concept 01,
	/// "Eine Heilung wartet nicht auf einen fälligen DoT", A1781).
	/// </summary>
	private bool HealWaitsForEukrasia => IBaseAction.CriticalHealTargets == null
		&& (_EukrasiaActionAim == EukrasianDiagnosisPvE || _EukrasiaActionAim == EukrasianPrognosisPvE
			|| _EukrasiaActionAim == EukrasianPrognosisIiPvE);

	/// <summary>No GCD method spends the Swiftcast kept for a raise, while the option for it is on.</summary>
	private bool SwiftRaisePending => SwiftLogic && RunningSwiftKeptForRaise;

	// Whom the barrier goes on while the aim is the pull upkeep or a pause in the fight; default leaves it to the
	// action's own targeting.
	private TargetType _eukrasiaDiagnosisOn;

	// Set while the aim is Eukrasian Dosis before it is due because no spell with a cast time can start (concept 03, "C6"):
	// the dosis then skips its refresh window.
	private bool _eukrasiaDotWhileCastBlocked;

	// The Eukrasian Dosis and Dosis of the current level, and whether putting the dosis on again now pays (A603).
	/// <summary>
	/// Returns the Eukrasian Dosis of the current level: Eukrasian Dosis III, II or the first one, whichever is the
	/// highest learned.
	/// </summary>
	private IBaseAction EukrasianDosisAtLevel => EukrasianDosisIiiPvE.EnoughLevel ? EukrasianDosisIiiPvE
		: EukrasianDosisIiPvE.EnoughLevel ? EukrasianDosisIiPvE : EukrasianDosisPvE;

	/// <summary>
	/// Returns whether renewing the level's Eukrasian Dosis before it is due pays now, because no spell with a cast
	/// time can start.
	/// </summary>
	private bool DosisWhileCastBlocked()
	{
		var dosis = EukrasianDosisAtLevel;
		return CastStartBlocked && dosis.EnoughLevel && dosis.IsEnabled
			&& dosis.CanUse(out _, skipStatusProvideCheck: true) && DotWorthWhileCastBlocked(dosis, dosis.Target.Target);
	}

	/// <summary>
	/// Puts Krasis on the tank ahead of the ability that heals them, in <paramref name="act"/>'s place; always true, the
	/// heal follows in the next weave. Not in the critical class, where the heal cannot wait (concept 01, "Krasis vor
	/// der Sofortheilung am Tank", A1298).
	/// </summary>
	private bool KrasisAhead(IBaseAction heal, ref IAction? act)
	{
		var target = heal.Target.Target;
		if (target != null && target.IsJobCategory(JobRole.Tank) && target.GetForecastHealthRatio() < KrasisTankHeal
			&& !target.IsInCriticalClass() && KrasisPvE.CanUse(out var krasis, targetOverride: TargetType.Heal)
			&& KrasisPvE.Target.Target?.GameObjectId == target.GameObjectId)
		{
			act = krasis;
		}

		return true;
	}

	// Out of combat ClearEukrasia takes Eukrasia off again while no enemy is in reach of the sage, so the
	// pre-pull barrier waits until one is - otherwise Eukrasia would be pressed and removed in turn.
	private bool PullBarrierDue() =>
		UsePreEukrasianDiagnosis && (InCombat || HasHostilesInMaxRange)
		&& TryPullUpkeepOnTank(EukrasianDiagnosisPvE, PreEukrasianDiagnosisMinHostiles, PreEukrasianDiagnosisMinWallToWallHostiles,
			0f, EgeiroPvE, TankBarrierHeld, out _);

	/// <summary>
	/// In a pause of the fight a barrier costs no damage, and once it breaks it grants the Toxikon that fills a GCD in a
	/// later move (concept 03, "K6 – Aufbauende Abläufe je Job", A1472): the tank first, whose barrier breaks on the first
	/// hits after the return, then the sage. Not beyond the three the gauge holds, and not below the MP from which
	/// one Lucid Dreaming fills the bar again. Where BossModReborn names the end of the pause, only while both GCDs still fit.
	/// </summary>
	private bool PauseBarrierDue(out TargetType on)
	{
		on = TargetType.Tank;
		if (!InCombatPause || !AdderstingTrait.EnoughLevel || !EukrasianDiagnosisPvE.IsEnabled
			|| CurrentMp < LucidRefillsFrom(Player!.MaxMp) || Addersting + OwnBarriers() >= AdderstingMax
			|| (PauseEndIn is { } end && end < WeaponRemain + WeaponTotal))
		{
			return false;
		}

		if (EukrasianDiagnosisPvE.CanUse(out _, targetOverride: TargetType.Tank))
		{
			return true;
		}

		on = TargetType.Self;
		return EukrasianDiagnosisPvE.CanUse(out _, targetOverride: TargetType.Self);
	}

	public override bool CanHealSingleSpell => base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal);

	public override bool CanHealAreaSpell => base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal);
}
