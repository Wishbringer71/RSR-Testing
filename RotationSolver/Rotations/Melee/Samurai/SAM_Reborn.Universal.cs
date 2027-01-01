using System.ComponentModel;

namespace RotationSolver.Rotations.Melee.Samurai;

public sealed partial class SAM_Reborn : SamuraiRotation
{
	/// <summary>
	/// The game's Zanshin Ready, where RSR presses Zanshin. Switched off, the status stands its whole time and would keep
	/// Shoha, Kenki and the defence back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private new bool HasZanshinReady => SamuraiRotation.HasZanshinReady && Presses(ZanshinPvE);

	/// <summary>
	/// The follow-up of the last iaijutsu is ready and RSR presses it. Switched off, it stands its whole time and no new
	/// combo would begin (concept 14, A1858).
	/// </summary>
	private new bool TsubamegaeshiActionReady => (KaeshiSetsugekkaReady && Presses(KaeshiSetsugekkaPvE))
		|| (KaeshiGokenReady && Presses(KaeshiGokenPvE))
		|| (TendoKaeshiSetsugekkaReady && Presses(TendoKaeshiSetsugekkaPvE))
		|| (TendoKaeshiGokenReady && Presses(TendoKaeshiGokenPvE));

	protected override bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		// The threshold is Tengentsu's and Third Eye's, as its text says. Feint protects the party and goes on the
		// defence paths, for an announced or measured hit, as for every other job; spent here on the samurai's own low
		// health, it was gone for the next raidwide (A408).
		if (Player?.GetHealthRatio() <= TengentsuHealth && !HoldSingleDefenseForDamage(HasZanshinReady, ZanshinHoldRule))
		{
			if (TengentsuPvE.CanUse(out act))
			{
				return true;
			}
			if (ThirdEyePvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.ProtectiveAbility(nextGCD, out act);
	}

	protected override bool BurstMedicineWindow => HasOgiNamikiri || SamuraiRotation.HasZanshinReady || (!OgiNamikiriPvE.EnoughLevel && GroupBurstWindow);

	[RotationDesc(ActionID.HissatsuYatenPvE)]
	protected override bool MoveBackAbility(IAction nextGCD, out IAction? act)
	{
		if (HissatsuYatenPvE.CanUse(out act))
		{
			return true;
		}

		return base.MoveBackAbility(nextGCD, out act);
	}

	[RotationDesc]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (SecondWindPvE.CanUse(out act))
		{
			return true;
		}

		if (BloodbathPvE.CanUse(out act))
		{
			return true;
		}

		return base.HealSingleAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.FeintPvE, ActionID.TengentsuPvE, ActionID.ThirdEyePvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		// EnoughWeaveTime is a clip-safety check, not a preference gate, so it is kept here.
		if (EnoughWeaveTime
			&& SustainMitigationDebuff(FeintPvE, out act))
		{
			return true;
		}

		// A tankbuster cast at us is the one hit Third Eye / Tengentsu exist for. Zanshin's weave yields as above, here
		// when the samurai or a tank is in danger.
		if (!HoldSingleDefenseForDamage(HasZanshinReady, ZanshinHoldRule))
		{
			if (FeintPvE.CanUse(out act))
			{
				return true;
			}
			if (TengentsuPvE.CanUse(out act))
			{
				return true;
			}
			if (ThirdEyePvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	// A pause in the fight (no hostile within 25 yalms) is a GCD with nothing to strike. Meditate fills
	// it: "Gradually increases your Kenki Gauge", and only in battle. It ends on moving, and its base
	// setting already refuses it while moving, so it is asked only when the samurai stands.
	private bool UseMeditateInPause(out IAction? act)
	{
		act = null;
		return InCombatPause && MeditatePvE.CanUse(out act);
	}

	/// <summary>
	/// Whether the pack calls for the AoE path: as many enemies as the AoE combo asks for stand where it hits. Fuko hits a
	/// circle; before it is learned, Fuga hits a cone and Mangetsu and Oka a smaller circle, and an enemy counts only where
	/// both steps reach it (concept 01, "Zählung in der Gestalt der Kombo").
	/// </summary>
	private bool AoeComboReaches
	{
		get
		{
			if (FugaMasteryTrait.EnoughLevel)
			{
				return NumberOfHostilesInRangeOf(FukoPvE.Info.EffectRange) >= FukoPvE.Config.AoeCount;
			}

			if (FugaPvE.TargetInfo.FindTarget(false, true, true, default)?.AffectedTargets is not { } inCone)
			{
				return false;
			}

			if (!MangetsuPvE.EnoughLevel)
			{
				return true;
			}

			var both = 0;
			foreach (var enemy in inCone)
			{
				if (enemy.DistanceToPlayer() < MangetsuPvE.Info.EffectRange)
				{
					both++;
				}
			}

			return both >= FugaPvE.Config.AoeCount;
		}
	}

	/// <summary>
	/// Checks whether Higanbana may go on the enemy you attack: not on several enemies under that option, nor, outside
	/// high-end duties, on one that falls before it pays. High-end duties, where a phase change cuts the estimate
	/// short, bar only an enemy counted as dying. Otherwise Meikyo Shisui and Ogi Namikiri do not wait for it.
	/// </summary>
	private bool HiganbanaComes => HiganbanaPvE.IsEnabled && HiganbanaPvE.EnoughLevel
		&& (!HiganbanaTargets || NumberOfAllHostilesInRange < 2)
		&& (IsInHighEndDuty
			? !(AttackTarget?.IsDying() ?? false)
			: !HiganbanaPvE.HeldForTheNextFight(AttackTarget) && !(AttackTarget?.GetTTK() < HiganbanaPvE.Config.TimeToKill));
}
