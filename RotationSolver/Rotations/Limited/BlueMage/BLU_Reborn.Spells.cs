namespace RotationSolver.Rotations.Limited.BlueMage;

public sealed partial class BLU_Reborn
{
	/// <summary>
	/// First group of the damage GCDs: Sharpened Knife after Perpetual Ray's stun, Divine Cataract as tank, Deep Clean,
	/// Peat Pelt where it opens a Deep Clean, Gobskin and Chirp, low-chance spells if allowed, debuffs on the enemy.
	/// When a planned Moon Flute is due, the spells that boost its first hit go before it. Ultravibration comes last.
	/// </summary>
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

		if (LowChance && UseLowChance(out act))
		{
			return true;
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

	/// <summary>
	/// Second group: spells with a recast or a short status. Conviction Marcato comes first because Winged Redemption
	/// lapses soonest; Triple Trident, Winged Reprobation and Matra Magic get their boosts a GCD or two ahead. Of the
	/// Rose and Ruby Dynamics the one that deals more goes. Spells worth more under a planned Moon Flute wait for it,
	/// and those sharing a recast with a defence go only where that may be spent.
	/// </summary>
	private bool SpendCooldowns(out IAction? act)
	{
		// The fourth Winged Reprobation grants Winged Redemption for 10 s, which lifts Conviction Marcato from 220 to 440;
		// RSR never cast Marcato (D11, A508). First of the cooldowns (concept 01, "Stufe 2, Synergien"): the others keep
		// their recast a GCD longer, Winged Redemption runs out within about four GCDs.
		if (StatusHelper.PlayerHasStatus(true, StatusID.WingedRedemption) && ConvictionMarcatoPvE.CanUse(out act))
		{
			return true;
		}

		// An enhancer cast for the throw goes to no other physical spell.
		if (StatusHelper.PlayerHasStatus(true, StatusID.Harmonized, StatusID.Tingling) && !TridentTakesEnhancers && UseWingedReprobation(out act))
		{
			return true;
		}

		// Whistle, then Tingle, then Triple Trident: each enhancer as many GCDs ahead as enhancers are still missing. The old
		// condition asked for Tingle as the last GCD, which Tingle's own status never let happen (D8, A507).
		// Only with an enemy in the Trident's reach: from afar both ran out unused, again and again (A1603).
		if (TripleTridentPvE.Info.IsOnSlot && Presses(TripleTridentPvE) && TridentReaches && !WaitsForFlute(TripleTridentPvE))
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
		if (MatraMagicPvE.Info.IsOnSlot && Presses(MatraMagicPvE) && MayTakeSharedRecast(MatraMagicPvE) && !WaitsForFlute(MatraMagicPvE))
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
		var roseGoes = !WaitsForFlute(TheRoseOfDestructionPvE) && TheRoseOfDestructionPvE.CanUse(out act)
			&& MayTakeSharedRecast(TheRoseOfDestructionPvE) && KnockbackHarmless(TheRoseOfDestructionPvE);

		// The shared recast goes to the one that deals more over its targets: the Rose on one, Ruby Dynamics' cone from two on
		// and where the Rose may not knock back; alone on one its 2 s cast loses to Sonic Boom (concept 01, "Rubin-Dynamo", A1751).
		if (!WaitsForFlute(RubyDynamicsPvE) && RubyDynamicsPvE.CanUse(out var ruby) && OverSonicBoom(RubyDynamicsPvE) && MayTakeSharedRecast(RubyDynamicsPvE)
			&& (!roseGoes || ActionTooltip.AreaOutdamagesSingle(RubyDynamicsPvE.ID, RubyDynamicsPvE.Target.AffectedTargets?.Length ?? 1, TheRoseOfDestructionPvE.ID)))
		{
			act = ruby;
			return true;
		}

		if (roseGoes)
		{
			return true;
		}

		if (UseWingedReprobation(out act))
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

		if (DevourPvE.CanUse(out act, skipStatusProvideCheck: IsTank))
		{
			return true;
		}

		act = null;
		return false;
	}

	// Whistle and Tingle up belong to Triple Trident while it is ready, or ready with the GCDs they were cast ahead of it.
	private bool TridentTakesEnhancers
		=> TripleTridentPvE.Info.IsOnSlot && Presses(TripleTridentPvE) && TridentReaches && !WaitsForFlute(TripleTridentPvE)
			&& TripleTridentPvE.Cooldown.WillHaveOneChargeGCD((WhistlePvE.Info.IsOnSlot ? 1u : 0u) + (TinglePvE.Info.IsOnSlot ? 1u : 0u));

	/// <summary>
	/// Gives the next throw of Winged Reprobation, Whistle and Tingle before each where both are in the set and the three GCDs
	/// bring more than the bare throw with two fillers. Bare in Waxing Nocturne and right before a flute, where the enhancers
	/// would push throws out of the window, and while Triple Trident takes them. A chain once begun runs on; only its first
	/// throw waits for a planned flute (concept 01, "Verstärker (D4, D8)", A1751).
	/// </summary>
	private bool UseWingedReprobation(out IAction? act)
	{
		if (!WingedReprobationPvE.CanUse(out act, skipStatusProvideCheck: true, usedUp: true)
			|| (WaitsForFlute(WingedReprobationPvE) && !StatusHelper.PlayerHasStatus(true, StatusID.WingedReprobation)))
		{
			act = null;
			return false;
		}

		if (HasWaxingNocturne || MoonFluteComing || TridentTakesEnhancers || !EnhancersPayForThrow)
		{
			return true;
		}

		// One of them alone does not pay: no Tingle where Bristle's boost keeps Whistle out.
		if (!StatusHelper.PlayerHasStatus(true, StatusID.Tingling) && TinglePvE.CanUse(out var tingle))
		{
			if (StatusHelper.PlayerHasStatus(true, StatusID.Harmonized))
			{
				act = tingle;
			}
			else if (WhistlePvE.CanUse(out var whistle))
			{
				act = whistle;
			}
		}

		return true;
	}

	/// <summary>
	/// Whether Whistle, Tingle and a throw of Winged Reprobation bring more potency on one enemy than the bare throw and two
	/// fillers, by their texts; false while either is not in the set.
	/// </summary>
	private bool EnhancersPayForThrow
		=> WhistlePvE.Info.IsOnSlot && Presses(WhistlePvE) && TinglePvE.Info.IsOnSlot && Presses(TinglePvE)
			&& TryFiller(out var filler, out _)
			&& ActionTooltip.TryPotencyOn(WingedReprobationPvE.ID, 1, out var bare) && ActionTooltip.TryPotencyOn(TinglePvE.ID, 1, out var tingle)
			&& ActionTooltip.TryNextSpellPotency(TinglePvE.ID, out var added) && ActionTooltip.TryNextSpellShare(WhistlePvE.ID, out var share)
			&& tingle + ((bare + added) * (1f + (share / 100f))) > bare + filler + filler;

	/// <summary>
	/// Whether Cold Fog turns into White Death and that pays for its GCD: a hit announced on the player lands within its effect,
	/// or an enemy attacks him, whose own attacks fall within it, and the target lives for enough White Deaths (concept 01,
	/// "Eisiger Nebel vor einem Treffer", A1751).
	/// </summary>
	private bool ColdFogPays
	{
		get
		{
			if (Player is not { } player || !TryFiller(out var filler, out _) || !ActionTooltip.TryStatedDuration(ColdFogPvE.ID, out var fog)
				|| !ActionTooltip.TrySecondStatedDuration(ColdFogPvE.ID, out var frost) || !ActionTooltip.TryPotencyOn(WhiteDeathPvE.ID, 1, out var death))
			{
				return false;
			}

			var ttk = AttackTarget?.GetCorrectedTTK() ?? float.NaN;
			var deaths = MathF.Floor((float.IsNaN(ttk) ? frost : Math.Min(frost, ttk - SpellTime(ColdFogPvE))) / WeaponTotal);
			if ((death - filler) * deaths <= filler)
			{
				return false;
			}

			var stands = WeaponRemain + ColdFogPvE.Info.CastTime;
			return EnemiesAttacking(player) > 0
				|| (RaiseProtection.FirstAfter(stands, fog, fog) is { } hit && hit.LandsIn <= stands + fog);
		}
	}

	/// <summary>
	/// Third group: spells that pay only in a given state. White Death and Cold Fog before a hit on the player,
	/// self-buffs with enemies near, fixed, percentage or raised damage where it beats the filler, combo and stun
	/// follow-ups, a stun only when Sharpened Knife can follow in place, Goblin Punch from the front, MP spells when MP
	/// runs short. Wild Rage needs its option and never goes as tank, healer or before a hit.
	/// </summary>
	private bool UseSituational(out IAction? act)
	{
		if (WhiteDeathPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (ColdFogPvE.CanUse(out act) && ColdFogPays)
		{
			return true;
		}

		if (NumberOfHostilesInMaxRange > 0 && IceSpikesPvE.CanUse(out act))
		{
			return true;
		}

		if (NumberOfHostilesInMaxRange > 0 && SchiltronPvE.CanUse(out act))
		{
			return true;
		}

		// Fixed and percentage damage only where it beats the filler in the same time, by the measured damage per potency
		// (concept 01, "Wert statt Reihenfolge", A507).
		if (_1000NeedlesPvE.CanUse(out act) && FixedDamageBeatsFiller(_1000NeedlesPvE))
		{
			return true;
		}

		if (LauncherPvE.CanUse(out act) && LeavesMpReserve(LauncherPvE) && HealthShareBeatsFiller(LauncherPvE))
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

		if (MpRunsShort)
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

	/// <summary>
	/// Last group: fillers. Devour, Magic Hammer, Candy Cane, Choco Meteor with a chocobo out, and the Ram's Voice
	/// where Ultravibration can kill the frozen come first, then the spell with the most potency over time, then Sonic
	/// Boom, Water Cannon, Goblin Punch without its condition and Flying Sardine.
	/// </summary>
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
		if (RamsVoiceOpensUltravibration && TheRamsVoicePvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (UseBestFiller(out act))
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
	/// Uses the filler with most potency per second over the enemies it reaches, among those that beat Sonic Boom,
	/// Saintly Beam on undead always; before it an opener of the Knight's Tour cycle where that pays, or Perpetual Ray
	/// where its chain with Sharpened Knife brings more. False when none of them goes, so Sonic Boom is left to the
	/// caller.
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

		// The Knight's Tour cycle: one tour at 200, then 400 each as long as Bind and Slow land. It begins only where that beats
		// the best filler, Sonic Boom included, and the target lives to pay for the opener (concept 01, D3 and D10, A1514).
		var rival = SonicBoomPvE.CanUse(out _) ? Math.Max(best, FillerRate(SonicBoomPvE)) : best;
		if ((BlackKnightsTourPvE.CanUse(out var tour, skipTargetStatusNeedCheck: true)
				&& KnightsTourCanBegin(BlackKnightsTourPvE, WhiteKnightsTourPvE, rival))
			|| (WhiteKnightsTourPvE.CanUse(out tour, skipTargetStatusNeedCheck: true)
				&& KnightsTourCanBegin(WhiteKnightsTourPvE, BlackKnightsTourPvE, rival)))
		{
			act = tour;
			return true;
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

	// Set once RSR put Mighty Guard on, until it is seen gone out of use: one the player put on stays.
	private bool _mightyGuardByRsr;

	/// <summary>
	/// Mighty Guard on as tank and under Basic Instinct, which lifts its 40% less damage, and off again once neither holds -
	/// by a second cast, "Effect ends upon reuse" -, where RSR put it on. While an enemy attacks the player and no tank of the
	/// party lives, it stays: then he is the tank (concept 01, "Blaumagier", A1849).
	/// </summary>
	private bool SwitchMightyGuard(out IAction? act)
	{
		act = null;
		if (IsTank || HasBasicInstinct)
		{
			if (!MightyGuardPvE.CanUse(out act))
			{
				return false;
			}

			_mightyGuardByRsr = true;
			return true;
		}

		if (!_mightyGuardByRsr)
		{
			return false;
		}

		if (!StatusHelper.PlayerHasStatus(true, StatusID.MightyGuard))
		{
			_mightyGuardByRsr = false;
			return false;
		}

		return Player is { } player && (PartyTank != null || !DataCenter.AnyEnemyAttacks(player.GameObjectId))
			&& !IsLastGCD(true, MightyGuardPvE) && MightyGuardPvE.CanUse(out act, skipStatusProvideCheck: true);
	}

	// These four ask for a state of the target that only raises their potency; the Dragon's Voice needs the freeze only
	// where the Ram's Voice can give it.
	private bool GoesWithoutItsBonus(IBaseAction filler)
		=> filler == HighVoltagePvE || filler == DrillCannonsPvE || filler == SharpenedKnifePvE
			|| (filler == TheDragonsVoicePvE && !TheRamsVoicePvE.Info.IsOnSlot);
}
