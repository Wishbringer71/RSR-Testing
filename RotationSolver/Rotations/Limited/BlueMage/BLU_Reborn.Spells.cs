namespace RotationSolver.Rotations.Limited.BlueMage;

public sealed partial class BLU_Reborn
{
	private bool UseUtilityAndDebuffs(out IAction? act)
	{
		// Perpetual Ray's stun lasts 1 s: the Knife goes before anything else (concept 01, "Perpetueller Strahl", A1511).
		if (IsLastGCD(true, PerpetualRayPvE) && SharpenedKnifePvE.CanUse(out act, skipTargetStatusNeedCheck: true))
		{
			return true;
		}

		if (IsTank && DivineCataractPvE.CanUse(out act))
		{
			return true;
		}

		// Deep Clean turns each enemy under the own Begrimed into a stack of Regen; Peat Pelt lays Begrimed on a pack for the
		// tank (concept 01, "Mjam Mjam Matschkuchen und Großes Reinemachen", A942).
		if (DeepCleanPvE.CanUse(out act))
		{
			return true;
		}

		if (PeatPeltPvE.CanUse(out act) && PeatPeltOpensDeepClean(PeatPeltPvE))
		{
			return true;
		}

		if (GobskinSpam && GobskinPvE.CanUse(out act))
		{
			return true;
		}

		if (ChirpPvE.CanUse(out act))
		{
			return true;
		}

		if (LowChance)
		{
			if (DoomPvE.CanUse(out act))
			{
				return true;
			}

			if (Level5DeathPvE.CanUse(out act))
			{
				return true;
			}

			if (TailScrewPvE.CanUse(out act))
			{
				return true;
			}

			// Petrification opens Drill Cannons at 600 and Ultravibration; the effect text names a low chance and a level
			// that must be a multiple of five, which the target check reads (concept 01, Synergien, A508).
			if (Level5PetrifyPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (CondensedLibraPvE.CanUse(out act))
		{
			return true;
		}

		if (OffguardPvE.CanUse(out act))
		{
			return true;
		}

		if (PeculiarLightPvE.CanUse(out act))
		{
			return true;
		}

		// The Moon Flute window by value and safety; Whistle and Tingle go before it when Triple Trident falls into Waxing, so
		// they take no Waxing GCD (concept 01, "Mondflöte", A507).
		if (MoonFluteComing)
		{
			if (TridentInWaxing && WhistlePvE.CanUse(out act))
			{
				return true;
			}

			if (TridentInWaxing && TinglePvE.CanUse(out act))
			{
				return true;
			}

			// Without the Trident Bristle goes there: the flute does not take its boost (concept 01, "Der Burst wartet").
			if (!TridentInWaxing && BoostedSpellInWaxing && BristlePvE.CanUse(out act))
			{
				return true;
			}

			if (MoonFlutePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (UltravibrationPvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool SpendCooldowns(out IAction? act)
	{
		// The fourth Winged Reprobation grants Winged Redemption for 10 s, which lifts Conviction Marcato from 220 to 440;
		// RSR never cast Marcato (D11, A508). First of the cooldowns (concept 01, "Stufe 2, Synergien"): the others keep
		// their recast a GCD longer, Winged Redemption runs out within about four GCDs.
		if (StatusHelper.PlayerHasStatus(true, StatusID.WingedRedemption) && ConvictionMarcatoPvE.CanUse(out act))
		{
			return true;
		}

		// Whistle, then Tingle, then Triple Trident: each enhancer as many GCDs ahead as enhancers are still missing. The old
		// condition asked for Tingle as the last GCD, which Tingle's own status never let happen (D8, A507).
		if (TripleTridentPvE.Info.IsOnSlot && !WaitsForFlute(TripleTridentPvE))
		{
			var tingleMissing = TinglePvE.Info.IsOnSlot && !StatusHelper.PlayerHasStatus(true, StatusID.Tingling);
			if (TripleTridentPvE.Cooldown.WillHaveOneChargeGCD((uint)((tingleMissing ? 1 : 0) + 1)) && WhistlePvE.CanUse(out act))
			{
				return true;
			}

			if (TripleTridentPvE.Cooldown.WillHaveOneChargeGCD(1) && TinglePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (!WaitsForFlute(TripleTridentPvE) && TripleTridentPvE.CanUse(out act))
		{
			return true;
		}

		if (DivineCataractPvE.CanUse(out act))
		{
			return true;
		}

		// Bristle lifts Matra Magic's eight hits by half where that beats the filler in its GCD - under damage mimicry; as
		// tank or healer the recast stays with Dragon Force or Angel's Snack (concept 01, A1511).
		if (MatraMagicPvE.Info.IsOnSlot && MayTakeSharedRecast(MatraMagicPvE) && !WaitsForFlute(MatraMagicPvE))
		{
			if (MatraMagicPvE.Cooldown.WillHaveOneChargeGCD(1) && !MoonFluteComing && BristlePays(MatraPotency)
				&& BristlePvE.CanUse(out act))
			{
				return true;
			}

			if (MatraMagicPvE.CanUse(out act))
			{
				return true;
			}
		}

		// The Rose and Ruby Dynamics take Chelonian Gate's recast: under tank mimicry not while a buster on the player is
		// announced within it (A946). The Rose knocks back: not out of a pack (concept 01, A1511).
		if (!WaitsForFlute(TheRoseOfDestructionPvE) && TheRoseOfDestructionPvE.CanUse(out act)
			&& MayTakeSharedRecast(TheRoseOfDestructionPvE) && KnockbackHarmless(TheRoseOfDestructionPvE))
		{
			return true;
		}

		// Shares its recast with the Rose, which takes it first where it is in the set; a cone for a pack only, its 2 s cast
		// loses to Sonic Boom on one target (concept 01, "Angriffs- und Kontrollzauber", A944).
		if (RubyDynamicsPvE.CanUse(out act) && OverSonicBoom(RubyDynamicsPvE) && MayTakeSharedRecast(RubyDynamicsPvE))
		{
			return true;
		}

		// A chain once begun runs on; only its first throw waits for a planned flute.
		if ((StatusHelper.PlayerHasStatus(true, StatusID.WingedReprobation) || !WaitsForFlute(WingedReprobationPvE))
			&& WingedReprobationPvE.CanUse(out act, skipStatusProvideCheck: true, usedUp: true))
		{
			return true;
		}

		if (!WaitsForFlute(BeingMortalPvE) && BeingMortalPvE.CanUse(out act))
		{
			return true;
		}

		// Peripheral Synthesis deals 400 instead of 220 when it puts Lightheaded on its target, and Mustard Bomb burns a
		// Lightheaded target for 15 s. Repeated use wears Lightheaded off until the target is immune for a while: it goes only
		// on a target without Lightheaded on which its last hit landed it (concept 01, Synergien, A508). Unconditioned it
		// went before every filler, at 220 in a 2 s cast.
		if (PeripheralSynthesisPvE.CanUse(out act) && PeripheralSynthesisPvE.Target.Target is { } synthesised
			&& !synthesised.HasStatus(true, StatusID.Lightheaded_2501)
			&& OwnHitWatch.LastLanded(synthesised, PeripheralSynthesisPvE.ID) != false)
		{
			return true;
		}

		if (MustardBombPvE.CanUse(out act) && MustardBombPvE.Target.Target is { } burnt
			&& burnt.HasStatus(true, StatusID.Lightheaded_2501) && !IsLastGCD(true, MustardBombPvE))
		{
			return true;
		}

		if (DevourPvE.CanUse(out act, skipStatusProvideCheck: Player?.GetEffectiveHpPercent() <= DevourHealThreshold * 100f || IsTank))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool UseSituational(out IAction? act)
	{
		if (NumberOfHostilesInMaxRange > 0 && IceSpikesPvE.CanUse(out act))
		{
			return true;
		}

		if (NumberOfHostilesInMaxRange > 0 && SchiltronPvE.CanUse(out act))
		{
			return true;
		}

		// Missile's effect text says its chance is low: it goes under "Use Low Chance abilities" only (D1, A507).
		if (LowChance && MissilePvE.CanUse(out act))
		{
			if (MissilePvE.Target.Target != null && MissilePvE.Target.Target.GetEffectiveHpPercent() >= TheMissileKnowsWhereItIs * 100f)
			{
				return true;
			}
		}

		// Fixed and percentage damage only where it beats the filler in the same time, by the measured damage per potency
		// (concept 01, "Wert statt Reihenfolge", A507).
		if (_1000NeedlesPvE.CanUse(out act) && FixedDamageBeatsFiller(_1000NeedlesPvE))
		{
			return true;
		}

		if (LauncherPvE.CanUse(out act) && HealthShareBeatsFiller(LauncherPvE))
		{
			return true;
		}

		if (DimensionalShiftPvE.CanUse(out act) && HealthShareBeatsFiller(DimensionalShiftPvE))
		{
			return true;
		}

		if (DrillCannonsPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		// The HP cost its text states for its damage: only for a player who chose damage over safety, never as tank or healer,
		// never while a hit on a member is announced (concept 01, "Bewusst nicht", A941, A946). Its check holds HP above the cost.
		if (UseWildRage && !IsTank && !IsHealer && !AreaDefenseDanger(out _) && WildRagePvE.CanUse(out act) && OverSonicBoom(WildRagePvE))
		{
			return true;
		}

		// Raised potency below the stated HP share, without a price: the heal GCDs ran before this (concept 01, "Rachestoß").
		if (RevengeBlastPvE.CanUse(out act) && RaisedPotencyBeatsFiller(RevengeBlastPvE))
		{
			return true;
		}

		if (WhiteDeathPvE.CanUse(out act))
		{
			return true;
		}

		if (BlackKnightsTourPvE.CanUse(out act))
		{
			return true;
		}

		if (WhiteKnightsTourPvE.CanUse(out act))
		{
			return true;
		}

		if (StotramPvE.CanUse(out act))
		{
			return true;
		}

		if (SharpenedKnifePvE.CanUse(out act))
		{
			return true;
		}

		// A stun opens Sharpened Knife at 450 (3 y): Faze stuns for 6 s, two Knives follow (900 against three fillers' 630);
		// Tatami-gaeshi (220) and Bomb Toss (200) stun for 3 s, one Knife follows. Only where the player already stands in
		// Knife's reach, the target can still be stunned and lives that long (concept 01, Synergien, A508).
		if (KnifeCanFollow(FazePvE, SharpenedKnifePvE) && FazePvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (KnifeCanFollow(TatamigaeshiPvE, SharpenedKnifePvE) && TatamigaeshiPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (KnifeCanFollow(BombTossPvE, SharpenedKnifePvE) && BombTossPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (GoblinPunchPvE.CanUse(out act))
		{
			if (GoblinPunchPvE.Target.Target != null && CanHitPositional(EnemyPositional.Front, GoblinPunchPvE.Target.Target))
			{
				return true;
			}
		}

		if (Player?.CurrentMp <= MPGainNeed)
		{
			if (DivinationRunePvE.CanUse(out act))
			{
				return true;
			}

			if (BloodDrainPvE.CanUse(out act))
			{
				return true;
			}
		}

		act = null;
		return false;
	}

	private bool UseFiller(out IAction? act)
	{
		if (DevourPvE.CanUse(out act))
		{
			return true;
		}

		if (MagicHammerPvE.CanUse(out act))
		{
			return true;
		}

		if (CandyCanePvE.CanUse(out act))
		{
			return true;
		}

		if (HasChocobo && ChocoMeteorPvE.CanUse(out act))
		{
			return true;
		}

		// Ram's Voice freezes for Ultravibration only where Ultravibration can kill: not against a higher level, a kind it was
		// seen to do nothing to, or a kind Deep Freeze does not land on (A508). Before the fillers: two GCDs clear the pack.
		if (UltravibrationPvE.Info.IsOnSlot && UltravibrationPvE.Cooldown.HasOneCharge
			&& AttackTarget is { } frozen && frozen.Level <= DataCenter.PlayerSyncedLevel()
			&& !OwnHitWatch.FlatOrLethalDoesNothing(frozen) && !OwnHitWatch.Resists(frozen, StatusID.DeepFreeze_1731)
			&& TheRamsVoicePvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (UseBestFiller(out act))
		{
			return true;
		}

		// The Knight's Tour cycle begins with one tour at 200 against Sonic Boom's 210 and pays 400 for every one after it, as
		// long as Bind and Slow land. It begins only against a kind not seen to resist them, and where the target lives for the
		// opener and one payoff (concept 01, "D3, die beiden Rösselsprünge", A507). The opener skipped the player's own status need before,
		// not the target's, and never went (D10).
		if (KnightsTourCanBegin(BlackKnightsTourPvE, WhiteKnightsTourPvE)
			&& BlackKnightsTourPvE.CanUse(out act, skipTargetStatusNeedCheck: true))
		{
			return true;
		}

		if (KnightsTourCanBegin(WhiteKnightsTourPvE, BlackKnightsTourPvE)
			&& WhiteKnightsTourPvE.CanUse(out act, skipTargetStatusNeedCheck: true))
		{
			return true;
		}

		if (SonicBoomPvE.CanUse(out act))
		{
			return true;
		}

		if (WaterCannonPvE.CanUse(out act))
		{
			return true;
		}

		if (GoblinPunchPvE.CanUse(out act, skipStatusNeed: true))
		{
			return true;
		}

		if (FlyingSardinePvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private IBaseAction[]? _fillers;

	// The spells without a recast of their own that deal plain damage, in the order that decides a tie.
	private IBaseAction[] Fillers => _fillers ??=
	[
		SaintlyBeamPvE, PeripheralSynthesisPvE, HydroPullPvE, BlazePvE, MustardBombPvE, FlameThrowerPvE, GlowerPvE, TheLookPvE,
		PlaincrackerPvE, MindBlastPvE, HighVoltagePvE, FeculentFloodPvE, KaltstrahlPvE, ElectrogenesisPvE, NortherliesPvE,
		ProteanWavePvE, AlpineDraftPvE, TatamigaeshiPvE, RefluxPvE, GoblinPunchPvE, TheRamsVoicePvE, TheDragonsVoicePvE,
		ChocoMeteorPvE, MaledictionOfWaterPvE, FireAngonPvE, _4TonzeWeightPvE, InkJetPvE, BombTossPvE, DrillCannonsPvE,
		FlyingFrenzyPvE, AquaBreathPvE, AbyssalTransfixionPvE, SharpenedKnifePvE,
	];

	/// <summary>
	/// The filler that brings most potency per second over the enemies it reaches, among those that beat Sonic Boom
	/// (<see cref="BlueMageRotation.OverSonicBoom"/>), or Perpetual Ray where its chain with Sharpened Knife brings more
	/// (concept 01, "Füllreihenfolge", A1511).
	/// </summary>
	private bool UseBestFiller(out IAction? act)
	{
		act = null;
		var best = 0f;
		foreach (var filler in Fillers)
		{
			// Ram's Voice is Ultravibration's while that is in the set.
			if (!filler.Info.IsOnSlot || (filler == TheRamsVoicePvE && UltravibrationPvE.Info.IsOnSlot)
				|| !(filler.CanUse(out var candidate) || (GoesWithoutItsBonus(filler) && filler.CanUse(out candidate, skipTargetStatusNeedCheck: true)))
				|| !KnockbackHarmless(filler))
			{
				continue;
			}

			var rate = FillerRate(filler);
			var undead = filler == SaintlyBeamPvE && OwnHitWatch.IsUndead(filler.Target.Target);
			if ((undead || OverSonicBoom(filler)) && (act == null || rate > best))
			{
				act = candidate;
				best = rate;
			}
		}

		if (!OwnHitWatch.StunChainFails && KnifeCanFollow(PerpetualRayPvE, SharpenedKnifePvE)
			&& ActionTooltip.TryPotencyOn(PerpetualRayPvE.ID, 1, out var ray) && ActionTooltip.TryStunnedPotency(SharpenedKnifePvE.ID, out var knife)
			&& (ray + knife) / (SpellTime(PerpetualRayPvE) + SpellTime(SharpenedKnifePvE)) > best
			&& PerpetualRayPvE.CanUse(out var chain))
		{
			act = chain;
		}

		return act != null;
	}

	// These four ask for a state of the target that only raises their potency; the Dragon's Voice needs the freeze only
	// where the Ram's Voice can give it.
	private bool GoesWithoutItsBonus(IBaseAction filler)
		=> filler == HighVoltagePvE || filler == DrillCannonsPvE || filler == SharpenedKnifePvE
			|| (filler == TheDragonsVoicePvE && !TheRamsVoicePvE.Info.IsOnSlot);
}
