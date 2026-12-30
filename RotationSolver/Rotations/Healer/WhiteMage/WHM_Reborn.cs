namespace RotationSolver.Rotations.Healer.WhiteMage;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Healer/WhiteMage/WHM_Reborn.cs")]

public sealed partial class WHM_Reborn : WhiteMageRotation
{
	#region Config Options
	[RotationConfig(CombatType.PvE, Name = "Use the balance Opener in High-End Duties")]
	public bool UseOpenerHighEnd { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Limit Liturgy Of The Bell to multihit party stacks")]
	public bool MultiHitRestrict { get; set; } = false;

	// Concept 08, "Glockenspiel": beside the stacks, the limited bell also goes before a hit
	// the measured size says would put a member in danger. Into an attack that hits in a series without a marker it goes
	// with or without the limit: no area defence is called for most series (A1606).
	[RotationConfig(CombatType.PvE, Name = "Also before a hit that would put a party member in danger", Parent = nameof(MultiHitRestrict),
		Tooltip = "In a fight: the bell also goes before an announced area hit that would leave an unprotected "
			+ "member in danger, after the abilities that lessen the hit.\nThe next multihit stack in three "
			+ "minutes then goes without it.")]
	public bool LiturgyBeforeDanger { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Liturgy of the Bell into an enemy attack that hits in a series",
		Tooltip = "In a fight: the bell also goes at the first hit of an attack learned to hit the party several "
			+ "times in a row, healing after each hit.\nWith \"Keep the party heal tools out of a light hit series\", "
			+ "only if its remaining damage drops the party below the area ability threshold.")]
	public bool LiturgyOnSeries { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Press Liturgy of the Bell a second time when the party needs an area heal",
		Tooltip = "In a fight: once the party is below your area-heal thresholds, Liturgy of the Bell is pressed "
			+ "again, healing with every stack left at once, before Asylum.\nOff: the stacks heal only when the "
			+ "bell runs out.")]
	public bool LiturgySecondPress { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Enable Swiftcast Restriction Logic to attempt to prevent actions other than Raise when you have swiftcast")]
	public bool SwiftLogic { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use GCDs to heal. (Ignored if you are the only healer in party, or while a party member is about to fall)",
		Tooltip = "In a fight: on, your GCD heals follow the healing thresholds. Off, they are left to a living "
			+ "second healer while you deal damage.\nA member about to fall still gets your GCD heal either way.")]
	public bool GCDHeal { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use DOT while moving even if it does not need refresh (disabling is a damage down)")]
	public bool DOTUpkeep { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use a lily instead of an early Dia while moving",
		Tooltip = "In a fight: while you move and no spell can start, a lily goes before Dia refreshed early; one "
			+ "lily stays.\nNot before an announced raidwide.\nOff: Dia first, lilies only near the cap.")]
	public bool LilyWhileMoving { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Lily at max stacks/about to overcap.")]
	public bool UseLilyWhenFull { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Lily if about to overcap and no valid target nearby.")]
	public bool UseLilyDowntime { get; set; } = true;

	[Range(1, 13, ConfigUnitType.None, 1)]
	[RotationConfig(CombatType.PvE, Name = "Number of GCDs before you cap on blue lillies that overcap protection will consider 'near full'.")]
	public int LilyOvercapTime { get; set; } = 3;

	[RotationConfig(CombatType.PvE, Name = "Keep Regen on the tank through a pull",
		Tooltip = "In a fight: in dungeons, Regen goes on the tank five seconds before a pull and stays up "
			+ "through it, so the first hits meet a ticking heal.\nNot at or below the Regen health threshold.")]
	public bool UsePreRegen { get; set; } = true;

	[Range(1, 8, ConfigUnitType.None, 1)]
	[RotationConfig(CombatType.PvE, Name = "Enemies near the tank before the pull", Parent = nameof(UsePreRegen),
		Tooltip = "In a fight: Regen goes on the tank before the pull only when at least this many enemies stand "
			+ "within gap-closer range of him.\nLower: Regen for a single stray. Higher: small pulls start "
			+ "without it.")]
	public int PreRegenMinHostiles { get; set; } = 2;

	[Range(1, 12, ConfigUnitType.None, 1)]
	[RotationConfig(CombatType.PvE, Name = "Enemies still around the tank during the pull", Parent = nameof(UsePreRegen),
		Tooltip = "In a fight: Regen on the tank is refreshed during a pull only while at least this many "
			+ "enemies remain around him.\nLower: upkeep to the end of the pull. Higher: it stops early, freeing "
			+ "GCDs for damage.")]
	public int PreRegenMinWallToWallHostiles { get; set; } = 3;

	[RotationConfig(CombatType.PvE, Name = "Use Divine Caress as soon as its available")]
	public bool UseDivine { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Asylum as soon as a single player heal (i.e. tankbusters) while moving, in addition to normal logic")]
	public bool AsylumSingle { get; set; } = false;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Minimum health threshold party member needs to be to use Benediction")]
	public float BenedictionHeal { get; set; } = 0.3f;

	// Benediction went out on a player the moment he was raised. A resurrected
	// player holds a few percent, carries no aggro and is taking no damage, so the health threshold
	// above reads him as the most urgent member in the party while nothing is happening to him - and
	// the once-per-90s full heal is gone when the tank next needs it.
	//
	// The condition, not the case: the emergency heal is right when danger is coming, a big heavy
	// area attack for one, and where there is no aggro, no announced area cast and no damage
	// arriving, a HoT or smaller heals or both are enough. That is what ChooseLastResort asks, and it holds for anyone - a damage dealer who just ran out of an
	// area effect is the same situation.
	//
	// Nothing else is needed to get the smaller heals: with Benediction held, this same method falls
	// through to Asylum, Divine Benison and Tetragrammaton, and the GCD path still has Regen and
	// Cure II. The target is not being passed over, only the most expensive answer to it.
	//
	// Sharper (concept 07, "Der letzte Ausweg", A1040): Benediction is the last resort, for when other
	// heals and HoTs do not keep the member alive in the time left; the size of the coming hit counts,
	// a freshly raised member counts only hits after his protection, and it is not the first choice
	// there - Tetragrammaton goes first where it covers what is missing.
	//
	// On by default: a Benediction spent on a member the heals would have kept alive is missing for the next hit
	// that would kill. Whoever wants the upstream behaviour back turns it off.
	[RotationConfig(CombatType.PvE, Name = "Benediction only as the last resort",
		Tooltip = "In a fight: Benediction only for a member the next hit would leave near death; Tetragrammaton first where it covers.\n"
			+ "Adds up the measured hits a heal spell can no longer answer; an attacking enemy counts unmeasured; after a raise, only after the protection.\nOff: the health threshold alone decides.")]
	public bool BenedictionNeedsThreat { get; set; } = true;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "If a party member's health drops below this percentage, the Regen healing ability will not be used on them while Cure II or Cure can be cast",
		Tooltip = "In a fight: below this health a member gets Cure II or Cure instead of Regen, which heal more "
			+ "at once.\nWhile you move, or when they are out of reach or MP, Regen still goes below it.\nLower: "
			+ "Regen more often. Higher: Cure more often.")]
	public float RegenHeal { get; set; } = 0.3f;

	[Range(0, 10000, ConfigUnitType.None, 100)]
	[RotationConfig(CombatType.PvE, Name = "Casting cost requirement for Thin Air to be used")]

	public float ThinAirNeed { get; set; } = 1000;

	[RotationConfig(CombatType.PvE, Name = "How to manage the last thin air charge")]
	public ThinAirUsageStrategy ThinAirLastChargeUsage { get; set; } = ThinAirUsageStrategy.ReserveLastChargeForRaise;

	[RotationConfig(CombatType.PvE, Name = "Thin Air only under MP pressure",
		Tooltip = "In a fight: Thin Air is spent on an expensive spell only once MP is as low as Lucid "
			+ "Dreaming's threshold and Lucid cannot answer.\nA raise still takes a charge.\nOff: a charge goes to "
			+ "the next expensive spell.")]
	public bool ThinAirOnMpPressureOnly { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Stretch the Holy stun",
		Tooltip = "In a fight: right after Holy, the next GCD goes to another spell while Holy's stun is still "
			+ "running, so the second stun starts when the first ends.\nCosts one GCD of Holy damage per "
			+ "pull.\nOff: Holy follows Holy.")]
	public bool StretchHolyStun { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Hold Holy while a tank carries The Blackest Night",
		Tooltip = "In a fight: on a group pull, Holy waits while a tank carries The Blackest Night, so the hits "
			+ "break it and he gets his mana back.\nOnly while stun headroom is left.")]
	public bool HoldHolyForBlackestNight { get; set; } = true;

	[Range(2, 8, ConfigUnitType.None, 1)]
	[RotationConfig(CombatType.PvE, Name = "Enemies in Holy's radius before holding", Parent = nameof(HoldHolyForBlackestNight),
		Tooltip = "In a fight: Holy waits for The Blackest Night only when at least this many enemies are in its "
			+ "radius.\nLower: it waits for thin packs too. Higher: only big packs make it wait.")]
	public int StretchHolyMinHostiles { get; set; } = 3;

	// The third timing of the rule in concept 08, for Holy cast into a slow that had just landed. Held for as long as the slow carries, with no
	// replacement guarantee: the held GCDs go to DoTs and then Glare (A178).
	[RotationConfig(CombatType.PvE, Name = "Hold Holy while the pack is slowed",
		Tooltip = "In a fight: Holy waits while the pack is already slowed, typically by the tank's Arm's "
			+ "Length, so its stun is there once the Slow runs out.\nIt goes as soon as anyone would die in the "
			+ "GCD it costs.\nOff: Holy goes into the slowed pack.")]
	public bool HoldHolyWhilePackSlowed { get; set; } = true;

	[Range(2, 8, ConfigUnitType.None, 1)]
	[RotationConfig(CombatType.PvE, Name = "Slowed enemies before holding", Parent = nameof(HoldHolyWhilePackSlowed),
		Tooltip = "In a fight: Holy waits for a slowed pack only when at least this many enemies in its radius, "
			+ "and more than half of them, carry the Slow.\nLower: it waits for a partly slowed pack. Higher: "
			+ "Holy goes into a well-slowed pack.")]
	public int HoldHolyMinSlowedHostiles { get; set; } = 3;

	// Holding the stun only pays while the incoming stream is still manageable - the bound on
	// this rule. That bound is measured rather than set: ObjectHelper.AnyPartyMemberFalling-
	// WithinHealWindow asks whether anyone actually goes down inside the GCD the hold costs, which
	// is what "manageable" means. A head count of enemies never was: a nine-enemy pull the healing
	// keeps up with is where stretching the throttle pays most, and three enemies killing the tank
	// is where it pays least.
	//
	// This sum stays as an optional ceiling on top, and defaults to 0 = off: a set figure of enemy
	// output measures the pack, not whether the party holds (A95). Removing the setting
	// outright would discard a value already stored in user configuration.
	[Range(0, 1200, ConfigUnitType.None, 100)]
	[RotationConfig(CombatType.PvE, Name = "Extra cap on total enemy output", Parent = nameof(HoldHolyWhilePackSlowed),
		Tooltip = "In a fight: the hold on Holy applies only while the enemies in its radius deal at most this "
			+ "much, 100 being one enemy at full strength.\nLower: Holy goes into slowed packs sooner. Higher: it "
			+ "waits for larger packs too.\n0: no cap (default).")]
	public int HoldHolyMaxHostileOutput { get; set; } = 0;

	public enum ThinAirUsageStrategy : byte
	{
		[Description("Use all thin air charges on expensive spells")]
		UseAllCharges,

		[Description("Reserve the last charge for raise")]
		ReserveLastChargeForRaise,

		[Description("Reserve the last charge for manual use")]
		ReserveLastCharge,
	}
	#endregion

	#region Countdown Logic
	protected override IAction? CountDownAction(float remainTime)
	{
		if (remainTime < StonePvE.Info.CastTime + CountDownAhead
			&& StonePvE.CanUse(out var act))
		{
			return act;
		}

		if (remainTime < 3 && UseBurstMedicine(out act))
		{
			return act;
		}

		if (UsePreRegen && remainTime <= 5 && remainTime > 3)
		{
			if (RegenPvE.CanUse(out act, targetOverride: TargetType.Tank))
			{
				return act;
			}

			if (DivineBenisonPvE.CanUse(out act))
			{
				return act;
			}
		}

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region oGCD Logic

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		// For a raise only where one follows: a charge at every death went into the next attack while Swiftcast recast (A1603).
		var raiseNext = nextGCD == RaisePvE || (MergedStatus.HasFlag(AutoStatus.Raise) && RaiseFollows);
		var useLastThinAirCharge = ThinAirLastChargeUsage == ThinAirUsageStrategy.UseAllCharges || (ThinAirLastChargeUsage == ThinAirUsageStrategy.ReserveLastChargeForRaise && raiseNext);
		var forRaise = raiseNext && ThinAirAheadOfRaise(nextGCD);
		if (((nextGCD is IBaseAction action && action != RaisePvE && action.Info.MPNeed >= ThinAirNeed && (!ThinAirOnMpPressureOnly || UnderMpPressure) && IActionHelper.IsLastActionGCD()) || forRaise) &&
			ThinAirPvE.CanUse(out act, usedUp: useLastThinAirCharge))
		{
			if (forRaise)
			{
				DefenseTrace.Decision($"ahead of the raise, {CurrentMp} MP", act);
			}

			return true;
		}

		if (StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.DivineGrace) && DivineCaressPvE.CanUse(out act))
		{
			return true;
		}

		// The tincture when Presence of Mind is about to go, whenever it is usable and at hand; where is "Tincture usage"
		// alone (A500) - the rotation's own switch asked it a second time.
		if (InCombat && ((IsBurst && !PresenceOfMindPvE.Cooldown.IsCoolingDown) || HasPresenceOfMind) && UseBurstMedicine(out act))
		{
			return true;
		}

		if (nextGCD.IsTheSameTo(true, AfflatusRapturePvE, MedicaPvE, MedicaIiPvE, CureIiiPvE)
			&& (MergedStatus.HasFlag(AutoStatus.HealAreaSpell) || MergedStatus.HasFlag(AutoStatus.HealSingleSpell)))
		{
			if (PlenaryIndulgencePvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		// The bell into a series already hitting, or just before its first hit when a cast announces it: every further
		// hit of it triggers the bell (A349, A365).
		// Only into a series heavy enough to take the party under the area threshold (concept 08, "Die Menge der Serie").
		if (LiturgyOnSeries && LiturgyTriggersLeft > 0
			&& LiturgyOfTheBellPvE.CanUse(out act, skipAoeCheck: true) && HitSeries.CallsForPartyHeal(out var why))
		{
			DefenseTrace.Decision($"bell into a hit series, {why}", act);
			return true;
		}

		if (UseDivine && DivineCaressPvE.CanUse(out act))
		{
			return true;
		}

		if (TryChargedBarrierAtCap(DivineBenisonPvE, out act))
		{
			return true;
		}
		return base.GeneralAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.TemperancePvE, ActionID.LiturgyOfTheBellPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		// White mage special rule on the universal stretch (concept 08, "Die Abwehrsperren"): after
		// Temperance or Liturgy of the Bell the rest waits until that effect runs out, unless the
		// party is in danger. Formerly the recast less a written-in 20 s; the duration now comes from
		// the effect texts.
		if (AreaDefenseStretched("White Mage: Temperance or Liturgy still in effect", TemperancePvE, LiturgyOfTheBellPvE))
		{
			return base.DefenseAreaAbility(nextGCD, out act);
		}

		if (MultiHitRestrict && IsCastingMultiHit)
		{
			if (LiturgyOfTheBellPvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}
		}

		if (PlenaryIndulgencePvE.CanUse(out act))
		{
			return true;
		}

		if (TemperancePvE.CanUse(out act))
		{
			return true;
		}

		if (DivineCaressPvE.CanUse(out act))
		{
			return true;
		}

		// Last of the four: the bell heals after the hit, the three before it lessen the hit itself.
		if (!MultiHitRestrict || IsCastingMultiHit
			|| (LiturgyBeforeDanger && AreaHitOnMe && AreaDefenseDanger(out _)))
		{
			if (LiturgyOfTheBellPvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.DivineBenisonPvE, ActionID.AquaveilPvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		// The same stretch for the single-target defence: Divine Benison and Aquaveil, each held while the other's effect
		// stands on the target chosen, unless the player or a tank is in the critical class. The other tank of a
		// tankbuster on both carries neither and gets the second at once (A440).
		const string stretch = "White Mage: Divine Benison or Aquaveil still in effect";

		// The charge left once the cap rule has spent one (TryChargedBarrierAtCap) is the one kept for danger: without
		// usedUp the check passed only with every charge back, so after each cap spend Divine Benison stood refused for a
		// tankbuster for up to a whole recharge - three of four tankbusters against Zoraal Ja on 26.10.2026 (A419).
		if (DivineBenisonPvE.CanUse(out act, usedUp: true)
			&& !SingleDefenseStretched(DivineBenisonPvE, stretch, DivineBenisonPvE, AquaveilPvE))
		{
			return true;
		}

		if (AquaveilPvE.CanUse(out act) && !SingleDefenseStretched(AquaveilPvE, stretch, DivineBenisonPvE, AquaveilPvE))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.LiturgyOfTheBellPvE_28509, ActionID.AsylumPvE)]
	protected override bool HealAreaAbility(IAction nextGCD, out IAction? act)
	{
		// Concept 08: the rest of the bell's stacks pays only while the party lacks that much - read here by the area-heal
		// path opening at the player's thresholds -, and after a hit that drops the
		// party it heals at once instead of when the bell runs out. A free oGCD heal ahead of the ones that cost.
		if (LiturgySecondPress && LiturgyOfTheBellPvE_28509.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (AsylumPvE.CanUse(out act))
		{
			return true;
		}
		return base.HealAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.BenedictionPvE, ActionID.AsylumPvE, ActionID.DivineBenisonPvE, ActionID.TetragrammatonPvE)]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (BenedictionPvE.CanUse(out act) &&
			BenedictionPvE.Target.Target.GetForecastHealthRatio(true) < BenedictionHeal)
		{
			if (!BenedictionNeedsThreat)
			{
				return true;
			}

			// Concept 07, "Der letzte Ausweg": Benediction only for what nothing cheaper answers; Tetragrammaton covering
			// it goes now, ahead of Asylum and Divine Benison.
			switch (ChooseLastResort(BenedictionPvE, BenedictionPvE.Target.Target, TetragrammatonPvE, true))
			{
				case LastResortChoice.LastResort:
					return true;
				case LastResortChoice.Cheaper when TetragrammatonPvE.CanUse(out act, usedUp: true):
					return true;
			}
		}

		if (IsLastAction(ActionID.BenedictionPvE))
		{
			return base.HealSingleAbility(nextGCD, out act);
		}

		if (AsylumSingle && IsMoving && CanUseWhileMoving(AsylumPvE, out act)
			&& DamageAreaSettled(AsylumPvE.Target.Position, AsylumPvE.Info.EffectRange))
		{
			return true;
		}

		if (DivineBenisonPvE.CanUse(out act))
		{
			return true;
		}

		if (TetragrammatonPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		return base.HealSingleAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat)
		{
			if (!IsInHighEndDuty || !UseOpenerHighEnd || (IsInHighEndDuty && UseOpenerHighEnd && !CombatElapsedLessGCD(3)))
			{
				if (IsBurst && PresenceOfMindPvE.CanUse(out act, skipTTKCheck: IsInHighEndDuty))
				{
					return true;
				}
			}

			if (!IsInHighEndDuty || !UseOpenerHighEnd || (IsInHighEndDuty && UseOpenerHighEnd && !CombatElapsedLessGCD(4)))
			{
				if (AssizePvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
		}

		return base.AttackAbility(nextGCD, out act);
	}
	#endregion

	#region GCD Logic

	[RotationDesc(ActionID.AfflatusRapturePvE, ActionID.MedicaIiPvE, ActionID.CureIiiPvE, ActionID.MedicaPvE)]
	protected override bool HealAreaGCD(out IAction? act)
	{
		if (SwiftRaisePending)
		{
			return base.HealAreaGCD(out act);
		}

		if (AfflatusRapturePvE.CanUse(out act))
		{
			return true;
		}

		var hasMedica2 = 0;
		foreach (var n in PartyMembers)
		{
			if (n.HasStatus(true, StatusID.MedicaIi, StatusID.MedicaIii))
			{
				hasMedica2++;
			}
		}

		var partyCount = 0;
		foreach (var _ in PartyMembers)
		{
			partyCount++;
		}
		if (MedicaIiPvE.EnoughLevel)
		{
			if (MedicaIiiPvE.EnoughLevel && MedicaIiiPvE.CanUse(out act) && hasMedica2 < (partyCount + 1) / 2 && !IsLastAction(true, MedicaIiPvE))
			{
				return true;
			}

			if (!MedicaIiiPvE.EnoughLevel && MedicaIiPvE.CanUse(out act) && hasMedica2 < (partyCount + 1) / 2 && !IsLastAction(true, MedicaIiPvE))
			{
				return true;
			}
		}

		if (CureIiiPvE.CanUse(out act))
		{
			return true;
		}

		if (MedicaPvE.CanUse(out act))
		{
			return true;
		}

		// Last, so it never displaces one of the reactive AoE heals above it.
		if (TrySustainRegenOnTank(out act))
		{
			return true;
		}

		return base.HealAreaGCD(out act);
	}

	[RotationDesc(ActionID.AfflatusSolacePvE, ActionID.RegenPvE, ActionID.CureIiPvE, ActionID.CurePvE)]
	protected override bool HealSingleGCD(out IAction? act)
	{
		if (SwiftRaisePending)
		{
			return base.HealSingleGCD(out act);
		}

		if (AfflatusSolacePvE.CanUse(out act))
		{
			return true;
		}

		// Below RegenHeal the emergency belongs to Cure II and Benediction - except under Walking
		// Dead, where the dark knight heals himself by attacking and a HoT is the light support he
		// needs (concept 09), and where neither Cure II nor Cure can be cast (moving,
		// out of their reach, short of MP): a HoT heals, the damage GCD that comes otherwise does not
		// (concept 07, A694).
		if (RegenPvE.CanUse(out act)
			&& (RegenPvE.Target.Target.GetForecastHealthRatio() > RegenHeal
				|| RegenPvE.Target.Target.HasStatus(false, StatusID.WalkingDead)
				|| (!CureIiPvE.CanUse(out _) && !CurePvE.CanUse(out _))))
		{
			return true;
		}

		// Ahead of Cure II / Cure, which would otherwise claim every GCD under continuous damage.
		if (TrySustainRegenOnTank(out act))
		{
			return true;
		}

		if (CureIiPvE.CanUse(out act))
		{
			return true;
		}

		if (CurePvE.CanUse(out act))
		{
			return true;
		}

		return base.HealSingleGCD(out act);
	}

	[RotationDesc(ActionID.RaisePvE)]
	protected override bool RaiseGCD(out IAction? act)
	{
		if (RaisePvE.CanUse(out act))
		{
			return true;
		}

		return base.RaiseGCD(out act);
	}

	private string _lastStretchTrace = string.Empty;
	private DateTime _lastStretchTraceAt = DateTime.MinValue;

	// The figures in a stretch line (the stun left, the landing time) change every frame.
	private static readonly System.Text.RegularExpressions.Regex StretchFigures = new(@"\d+(?:[.,]\d+)?");

	// What the slowed-pack hold last decided, for the diagnostics window. Holding and not holding
	// look alike from outside - the Holy that does not go out is invisible - so the reason is kept
	// where the decision falls.
	private string _holySlowHold = "no decision yet";

	protected override bool GeneralGCD(out IAction? act)
	{
		// Thin Air up for a raise is no reason of its own to hard cast it: whether to is "Hard-cast raise"'s question,
		// answered by the central raise path before this one. Returning RaiseGCD here hard cast past "Do not hard cast
		// Raise" and the healer modes, and chose no GCD at all while the raise could not be cast, moving (A401).
		if (SwiftRaisePending)
		{
			return base.GeneralGCD(out act);
		}

		// Ahead of the damage filler: as bottom-of-list it only ever fired on the first pull.
		if (TrySustainRegenOnTank(out act))
		{
			return true;
		}

		//if (NotInCombatDelay && RegenDefense.CanUse(out act)) return true;

		var liliesNearlyFull = Lily == 2 && LilyAfterGCD((uint)LilyOvercapTime);
		var liliesFullNoBlood = Lily == 3;

		if (NoBurstWindowLeft && AfflatusMiseryPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (!IsInHighEndDuty || !UseOpenerHighEnd || (IsInHighEndDuty && UseOpenerHighEnd && (DamageWindowOpen || HasPresenceOfMind || ((liliesNearlyFull || liliesFullNoBlood) && !CombatElapsedLessGCD(3)))))
		{
			if (AfflatusMiseryPvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}
		}

		if (AfflatusMiseryPvE.EnoughLevel && UseLilyWhenFull && (!IsInHighEndDuty || !UseOpenerHighEnd || (IsInHighEndDuty && UseOpenerHighEnd && !CombatElapsedLessGCD(13))) && (liliesNearlyFull || liliesFullNoBlood) && AfflatusMiseryPvE.EnoughLevel && BloodLily < 3)
		{
			// After an announced raidwide, not before it, unless a lily would be lost first (A292).
			if (!HealForResourceWaitsForAreaHit(liliesFullNoBlood && LilyAfterGCD(1)))
			{
				if (AfflatusRapturePvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}

				if (AfflatusSolacePvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (GlareIvPvE.CanUse(out act))
		{
			return true;
		}

		if (StatusHelper.PlayerHasStatus(true, StatusID.Confession) && StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.Confession))
		{
			if (AfflatusRapturePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (HolyPvE.EnoughLevel && !ShouldStretchHolyStun() && !ShouldHoldHolyForBarrier()
			&& !ShouldHoldHolyWhilePackSlowed())
		{
			if (DotGoesBeforeHoly(out act))
			{
				return true;
			}

			if (HolyIiiPvE.EnoughLevel && HolyIiiPvE.CanUse(out act))
			{
				return true;
			}
			if (HolyPvE.EnoughLevel && !HolyIiiPvE.EnoughLevel && HolyPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (AeroPvE.EnoughLevel)
		{
			if (DiaPvE.EnoughLevel && DiaPvE.CanUse(out act))
			{
				return true;
			}
			if (AeroIiPvE.EnoughLevel && !DiaPvE.EnoughLevel && AeroIiPvE.CanUse(out act))
			{
				return true;
			}
			if (AeroPvE.EnoughLevel && !AeroIiPvE.EnoughLevel && AeroPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (GlareIiiPvE.EnoughLevel && GlareIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (GlarePvE.EnoughLevel && !GlareIiiPvE.EnoughLevel && GlarePvE.CanUse(out act))
		{
			return true;
		}
		if (StoneIvPvE.EnoughLevel && !GlarePvE.EnoughLevel && StoneIvPvE.CanUse(out act))
		{
			return true;
		}
		if (StoneIiiPvE.EnoughLevel && !StoneIvPvE.EnoughLevel && StoneIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (StoneIiPvE.EnoughLevel && !StoneIiiPvE.Info.EnoughLevelAndQuest() && StoneIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!StoneIiPvE.EnoughLevel && StonePvE.CanUse(out act))
		{
			return true;
		}

		if (AfflatusMiseryPvE.EnoughLevel && UseLilyDowntime && (liliesNearlyFull || liliesFullNoBlood))
		{
			if (AfflatusRapturePvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}

			if (AfflatusSolacePvE.CanUse(out act))
			{
				return true;
			}
		}

		// Concept 03, C6 (A933): lilies grow back on time and are thrown off at the cap, so one spent while no spell can
		// start costs no heal over the fight - it replaces Dia refreshed early (about 230 potency) and spares the dump at
		// the cap a Glare III (350). One lily stays (more than one lily's cost), the blood lilies have room (fewer than
		// Misery costs); an announced raidwide keeps them for the heal after it.
		if (LilyWhileMoving && CastStartBlocked && AfflatusMiseryPvE.EnoughLevel
			&& Lily > AfflatusSolacePvE.Action.PrimaryCostValue && BloodLily < AfflatusMiseryPvE.Action.PrimaryCostValue
			&& !HealForResourceWaitsForAreaHit(false))
		{
			if (AfflatusRapturePvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}

			if (AfflatusSolacePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (AeroPvE.EnoughLevel)
		{
			// Put on again before it is due only while the filler heal would not heal (concept 03, "Ein DoT vor seiner Zeit").
			var upkeep = DOTUpkeep && !FillerHealDue;
			if (DiaPvE.EnoughLevel && DiaPvE.CanUse(out act, skipStatusProvideCheck: upkeep))
			{
				return true;
			}
			if (AeroIiPvE.EnoughLevel && !DiaPvE.EnoughLevel && AeroIiPvE.CanUse(out act, skipStatusProvideCheck: upkeep))
			{
				return true;
			}
			if (AeroPvE.EnoughLevel && !AeroIiPvE.EnoughLevel && AeroPvE.CanUse(out act, skipStatusProvideCheck: upkeep))
			{
				return true;
			}
		}

		return base.GeneralGCD(out act);
	}
	#endregion

	#region Extra Methods
	#endregion
}