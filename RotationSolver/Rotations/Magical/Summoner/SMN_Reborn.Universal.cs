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
}
