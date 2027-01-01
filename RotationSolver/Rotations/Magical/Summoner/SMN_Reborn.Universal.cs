using System.ComponentModel;

namespace RotationSolver.Rotations.Magical.Summoner;

public sealed partial class SMN_Reborn : SummonerRotation
{
	protected override bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		if (RadiantAegisAheadOfRaidwide
			&& RadiantAegisPvE.CanUse(out act, usedUp: true, skipStatusProvideCheck: true))
		{
			DefenseTrace.Decision("BMR raidwide", act);
			return true;
		}

		return base.ProtectiveAbility(nextGCD, out act);
	}

	// The burst demi, whoever's Searing Light stands there, and behind an own one still to come in it (concept 12,
	// "Aetherflow, Abschlüsse und Tinktur unter dem Buff"): 30 s on the strongest phase.
	protected override bool BurstMedicineWindow => IsBurst && InBurstDemi && !SearingLightComesInThisDemi;

	private string PhaseBookText(SearingPhase phase) =>
		SearingPhaseHeld(phase) ? "held" : SearingPhaseSeen(phase) ? "seen once" : "free";

	private double _summonHeldSeconds;

	// The time held this fight, including a hold that is still running.
	private double SummonHeldSecondsNow => _summonHeldSeconds
		+ (_summonHeldSince == DateTime.MinValue ? 0 : (DateTime.UtcNow - _summonHeldSince).TotalSeconds);

	private static uint Missing(IBattleChara member) =>
		member.MaxHp > member.CurrentHp ? member.MaxHp - member.CurrentHp : 0;

	/// <summary>
	/// True when the player has the status from himself and it ends in less than the given seconds; false when he does
	/// not have it.
	/// </summary>
	private static bool StatusEndsBefore(StatusID status, float seconds)
	{
		var left = StatusHelper.PlayerStatusTime(true, status);
		return left > 0 && left < seconds;
	}

	// Lowest percentage first, and the caster himself when there is nobody else.
	//
	// Not TargetType.LowHP, which sorts by CURRENT health points, not by share. Those are
	// different questions and the difference decides who gets the heal: a caster at full health can
	// hold fewer points than a tank at half, because the pools differ by that much. The sort then
	// hands back somebody who needs nothing while the tank keeps falling - and the cast is spent.
	//
	// The game itself measures this action in shares, which settles which of the two is meant: the
	// Rekindle effect text arms its heal-over-time "when HP falls below 75%". A target picked by
	// points can therefore be one the follow-up effect will never trigger on.
	//
	// The self fallback is not a formality. Rekindle only exists during the Phoenix phase, so a
	// cast that finds no target is lost with the phase, and 400 potency on oneself beats nothing.
	private bool TryRekindle(out IAction? act)
	{
		// Asked from GeneralAbility, outside the heal dispatch that checks Scalebound and Shackled
		// Healing - so it checks them itself.
		if (StatusHelper.PlayerHealingPunished())
		{
			act = null;
			return false;
		}

		if (RekindlePvE.CanUse(out act, targetOverride: TargetType.LowHPPercent))
		{
			return true;
		}

		return RekindlePvE.CanUse(out act, targetOverride: TargetType.Self);
	}
}
