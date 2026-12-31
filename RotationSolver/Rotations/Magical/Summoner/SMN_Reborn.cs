namespace RotationSolver.Rotations.Magical.Summoner;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Magical/Summoner/SMN_Reborn.cs")]

public sealed partial class SMN_Reborn : SummonerRotation
{
	#region Config Options

	public enum SummonOrderType : byte
	{
		[Description("Topaz-Emerald-Ruby")] TopazEmeraldRuby,

		[Description("Topaz-Ruby-Emerald")] TopazRubyEmerald,

		[Description("Emerald-Topaz-Ruby")] EmeraldTopazRuby,

		[Description("Ruby-Emerald-Topaz")] RubyEmeraldTopaz,
	}

	[RotationConfig(CombatType.PvE, Name = "Use GCDs to heal. (Ignored if there are no healers alive in party, or while a party member is about to fall)",
		Tooltip = "In a fight: on, your GCD heals follow the healing thresholds. Off, they go only when no "
			+ "healer is alive.\nA member about to fall still gets your heal either way.")]
	public bool GCDHeal { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Crimson Cyclone at any range, regardless of saftey use with caution (Enabling this ignores the below distance setting).")]
	public bool AddCrimsonCyclone { get; set; } = false;

	[Range(1, 20, ConfigUnitType.Yalms)]
	[RotationConfig(CombatType.PvE, Name = "Max distance you can be from the target for Crimson Cyclone use")]
	public float CrimsonCycloneDistance { get; set; } = 3.0f;

	[RotationConfig(CombatType.PvE, Name = "Use Crimson Cyclone when moving")]
	public bool AddCrimsonCycloneMoving { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Raise while in solar bahamut")]
	public bool SBRaise { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Swiftcast on Ruby Ruin when not enough level for Ruby Rite")]
	public bool AddSwiftcastOnLowST { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Swiftcast on Ruby Outburst when not enough level for Ruby Rite")]
	public bool AddSwiftcastOnLowAOE { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Swiftcast on Garuda")]
	public bool AddSwiftcastOnGaruda { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Swiftcast on Ruby Rite if you are not high enough level for Garuda")]
	public bool AddSwiftcastOnRuby { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Order")]
	public SummonOrderType SummonOrder { get; set; } = SummonOrderType.TopazEmeraldRuby;

	[RotationConfig(CombatType.PvE, Name = "Prefer Titan while moving",
		Tooltip = "In a fight: while you move, Titan is summoned first, since his casts are instant and Garuda's "
			+ "and Ifrit's need you standing.\nWhen Titan is not available, your summon order applies unchanged.")]
	public bool PreferTitanWhileMoving { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Summon Ifrit first while Crimson Cyclone can follow",
		Tooltip = "In a fight: within your Crimson Cyclone distance, Ifrit is summoned first, so Crimson Cyclone "
			+ "and Crimson Strike both go before the demi-summon.\nNot under Searing Light, nor while you move "
			+ "unless Cyclone may then.")]
	public bool PreferIfritWhileCycloneCanFollow { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Physick above level 30")]
	public bool Healbot { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Swiftcast for movement uptime: only use it on Ruby Rite/Slipstream while moving")]
	public bool SwiftcastMovementUptime { get; set; } = false;

	public enum SwiftcastMovementPriority : byte
	{
		[Description("Last resort (spend Ruin IV / instant attunements first)")]
		LastResort = 0,

		[Description("Highest priority (Swiftcast as soon as movement is sustained)")]
		First = 2,
	}

	[RotationConfig(CombatType.PvE, Name = "    > Swiftcast movement priority", Parent = nameof(SwiftcastMovementUptime))]
	public SwiftcastMovementPriority SwiftcastMovement { get; set; } = SwiftcastMovementPriority.LastResort;

	#endregion

	#region Tracking Properties
	// What the Searing Light rules decide from, and what they cost, to be read during a fight - not
	// for anybody to evaluate afterwards. The held time is the drift: every second the
	// big summon waits moves it, and every demi after it, out of the party's two-minute window.
	public override void DisplayRotationStatus()
	{
		ImGui.Text($"EnergyDrainPvE: Is Cooling Down: {EnergyDrainPvE.Cooldown.IsCoolingDown}");
		ImGui.Text($"Next big summon opens the burst: {NextBigSummonIsBurst}");
		ImGui.Text($"Lux Solaris now: {_luxWhy}");
		ImGui.Text($"  last chosen: {_luxLastChoice}");
		var luxHeal = DataCenter.GetObservedHealPerCast((uint)ActionID.LuxSolarisPvE);
		// The smallest full heal since the last zone change, from targets whose health rise confirmed
		// it - see DataCenter.RecordHealEffect. The landing line is the cast that actually went out.
		var landing = DataCenter.GetLastHealLanding((uint)ActionID.LuxSolarisPvE);
		ImGui.Text((luxHeal > 0 ? $"  heals {luxHeal:N0} per target" : "  heal not measured since the last zone change")
			+ $", radius {LuxSolarisPvE.TargetInfo.EffectRange:F1} y");
		if (landing is { } l)
		{
			ImGui.Text($"  last landed ({l.At:HH:mm:ss}): {l.Confirmed} target(s) confirmed by their health rise, {l.Unconfirmed} not"
				+ (l.Confirmed > 0
					? $"; {l.EffectiveShare:P0} met missing health, overheal {(l.GrossReported ? "is" : "not seen")} reported"
					: " - not measured"));
		}
		ImGui.Text($"Another Summoner in party: {AnotherSummonerInParty}");
		ImGui.Text(HostileTarget == null
			? "Fallback block: no hostile target - Titan only"
			: $"Fallback block: {HostileTarget.DistanceToPlayer():F1} y to the target - Ifrit at 0 y or with a primal still to come, else Titan");
		var pair = SummonSolarBahamutPvE.EnoughLevel ? " (Bahamut and Phoenix booked as one)" : string.Empty;
		ImGui.Text($"Searing Light phases taken by others: Solar {PhaseBookText(SearingPhase.Solar)}"
			+ $" / Bahamut {PhaseBookText(SearingPhase.Bahamut)} / Phoenix {PhaseBookText(SearingPhase.Phoenix)}{pair}"
			+ $" - all held: {AllSearingPhasesHeld}");
		ImGui.Text("Searing Light vs big summon: " + SearingLightAgainstSummon());
		ImGui.Text($"Big summon held for: {(_summonHeldFor.Length == 0 ? "nothing" : _summonHeldFor)}"
			+ $" - {SummonHeldSecondsNow:F1} s this fight");
	}

	private string _summonHeldFor = string.Empty;
	private DateTime _summonHeldSince = DateTime.MinValue;

	// Counted only while the summon is actually due, so a hold reason that stands between demis does
	// not add up. Counted per hold, from its first moment to its last, so no step between two calls
	// has to be judged - a pause in the GCD evaluation neither adds nor loses time.
	private void NoteSummonHold(string reason)
	{
		var now = DateTime.Now;
		var summonDue = SummonBahamutPvE.EnoughLevel
			&& !InBahamut && !InPhoenix && !InSolarBahamut
			&& SummonTime <= WeaponRemain
			&& SummonBahamutPvE.Cooldown.ReadyWithin(WeaponRemain);
		_summonHeldFor = summonDue ? reason : string.Empty;

		if (!InCombat)
		{
			_summonHeldSeconds = 0;
			_summonHeldSince = DateTime.MinValue;
			return;
		}

		if (_summonHeldFor.Length > 0 && _summonHeldSince == DateTime.MinValue)
		{
			_summonHeldSince = now;
		}
		else if (_summonHeldFor.Length == 0 && _summonHeldSince != DateTime.MinValue)
		{
			_summonHeldSeconds += (now - _summonHeldSince).TotalSeconds;
			_summonHeldSince = DateTime.MinValue;
		}
	}

	#endregion

	#region Countdown Logic
	protected override IAction? CountDownAction(float remainTime)
	{
		if (SummonCarbunclePvE.CanUse(out var act))
		{
			return act;
		}
		if (HasSummon && remainTime <= RuinPvE.Info.CastTime + CountDownAhead
			&& RuinPvE.CanUse(out act))
		{
			return act;
		}

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region Additional oGCD Logic
	[RotationDesc(ActionID.LuxSolarisPvE)]
	protected override bool HealAreaAbility(IAction nextGCD, out IAction? act)
	{
		// The heal flag's path asks the same decision as the other two (LuxSolarisDecision); a manual
		// heal command is his explicit wish and is held back only by the prohibitions.
		if (TryLuxSolaris(DataCenter.CommandStatus.HasFlag(AutoStatus.HealAreaAbility), out act))
		{
			return true;
		}
		return base.HealAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.RekindlePvE)]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (TryRekindle(out act))
		{
			return true;
		}
		return base.HealSingleAbility(nextGCD, out act);
	}

	// Lowest percentage first, and the caster himself when there is nobody else.
	//
	// It used to be TargetType.LowHP, which sorts by CURRENT health points, not by share. Those are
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

	// What the Lux Solaris decision says right now, and why and when it last chose to cast - kept
	// apart, because casting spends Refulgent Lux and the current line turns to "no Refulgent Lux"
	// in the next frame. A choice is not yet a cast (the dispatch can still pick another action in
	// the slot); whether it went out is the landing line, from the effect itself.
	private string _luxWhy = "not asked yet";
	private string _luxLastChoice = "none yet";

	private bool TryLuxSolaris(bool manual, out IAction? act)
	{
		act = null;
		if (!LuxSolarisDecision(manual, out _luxWhy))
		{
			return false;
		}

		// Aimed at the caster: Lux Solaris is point-blank, and the decision has already measured the
		// need in its radius. Aimed as a heal, the targeting would ask its own heal ratio again and
		// turn down the small heal the expiry rule allows.
		if (!LuxSolarisPvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			_luxWhy += " - but the action itself is not usable (disabled, level, cooldown)";
			return false;
		}

		_luxLastChoice = $"{_luxWhy} ({DateTime.Now:HH:mm:ss})";
		return true;
	}

	/// <summary>
	/// Whether Lux Solaris should go out now - concept 01, "Wann Lux Solaris zündet", asked in
	/// its order: prohibitions, the radius, the heal landing in full, a member in
	/// danger, and the expiry of Refulgent Lux.
	/// </summary>
	private bool LuxSolarisDecision(bool manual, out string why)
	{
		if (!StatusHelper.PlayerHasStatus(true, StatusID.RefulgentLux))
		{
			why = "no Refulgent Lux";
			return false;
		}

		// 1. Prohibitions. A heal that punishes the people around, or cannot heal at all.
		if (StatusHelper.PlayerHealingPunished())
		{
			why = "held: Scalebound, or Shackled Healing with others nearby";
			return false;
		}

		// 2. The radius. Point-blank around the caster; the game gives the radius.
		var radius = LuxSolarisPvE.TargetInfo.EffectRange;
		List<IBattleChara> inRadius = [];
		foreach (var member in PartyMembers)
		{
			if (member != null && !member.IsDead && member.DistanceToPlayer() <= radius
				&& !member.HealingDoesNothing())
			{
				inRadius.Add(member);
			}
		}

		// Living Dead waiting for its trigger comes before everything, even a member in danger and
		// the expiry: in Savage and Extreme it answers a tankbuster, and a dead tank is the wipe.
		// Lux Solaris waits for Walking Dead and then heals several at once, the tank among them.
		foreach (var member in inRadius)
		{
			if (member.IsHeldForDeathTrigger())
			{
				why = $"held: {member.Name} waits for Living Dead to trigger";
				return false;
			}
		}

		// The action's own AoE count, "Number of targets needed to use this action". The setting text
		// binds, and for a heal a target is a hurt member: the self-centred heal path in
		// ActionTargetInfo counts them so (GetCanAffects drops the full ones), for every use, the heal
		// command included. By default it is 1 - "somebody in the radius is hurt".
		var hurt = 0;
		foreach (var member in inRadius)
		{
			if (member.CurrentHp < member.MaxHp)
			{
				hurt++;
			}
		}

		var asked = Math.Max(1, (int)LuxSolarisPvE.Config.AoeCount);
		if (hurt < asked)
		{
			why = hurt == 0
				? "nobody in the radius is hurt"
				: $"waiting: {hurt} hurt in the radius, its AoE count asks for {asked}";
			return false;
		}

		if (manual)
		{
			why = "manual heal command";
			return true;
		}

		// 3. The heal lands in full: on the caster, or on everyone else in the radius. The amount is
		// measured, not derived from the potency; 0 means not measured since the last zone change.
		var heal = DataCenter.GetObservedHealPerCast((uint)ActionID.LuxSolarisPvE);
		if (heal > 0)
		{
			if (Player != null && Missing(Player) >= heal)
			{
				why = "your own missing health takes a full heal";
				return true;
			}

			// "Bei allen anderen gruppenmitgliedern im radius": the others, not the caster - the
			// caster's own case is the line above, and counting him here made this test a copy of it. With nobody
			// else in the radius there is nobody to measure, and the test does not hold.
			var others = 0;
			var everyoneTakesItAll = true;
			foreach (var member in inRadius)
			{
				if (member.GameObjectId == Player?.GameObjectId)
				{
					continue;
				}

				others++;
				if (Missing(member) < heal)
				{
					everyoneTakesItAll = false;
					break;
				}
			}

			if (others > 0 && everyoneTakesItAll)
			{
				why = "everyone else in the radius takes a full heal";
				return true;
			}
		}

		// 4. A member in danger: the heal chain's own critical class (concept 07), unprotected and at
		// or below HealthForDyingTanks in effective health. A Walking Dead bearer at 1 HP counts.
		foreach (var member in inRadius)
		{
			if (member.IsInCriticalClass())
			{
				why = $"{member.Name} is in danger";
				return true;
			}
		}

		// 5. Refulgent Lux about to run out: any heal beats none. It gives way only to a damage
		// ability whose enabling status ends before the next weave window - that one loses its value
		// by waiting, a small heal does not lose much. In this window (after the demi phase) that is
		// Mountain Buster under Titan's Favor, and Searing Flash in its last window before Ruby's Glimmer
		// ends (concept 01, "Searing Flash vor dem Ende von Ruby's Glimmer") - only while there is an
		// enemy to hit and the action is enabled and learnt, otherwise nothing would take the slot. Not
		// CanUse: that would also write the action's target into the target state.
		if (StatusHelper.PlayerWillStatusEndGCD(3, 0, true, StatusID.RefulgentLux))
		{
			var nextWindow = DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal;
			if (HasHostilesInRange && MountainBusterPvE.IsEnabled && MountainBusterPvE.EnoughLevel
				&& StatusEndsBefore(StatusID.TitansFavor, nextWindow))
			{
				why = "Refulgent Lux runs out - one slot for Mountain Buster first, its Titan's Favor ends sooner";
				return false;
			}

			if (HasHostilesInRange && SearingFlashPvE.IsEnabled && SearingFlashPvE.EnoughLevel
				&& StatusEndsBefore(StatusID.RubysGlimmer, nextWindow))
			{
				why = "Refulgent Lux runs out - one slot for Searing Flash first, its Ruby's Glimmer ends sooner";
				return false;
			}

			why = "Refulgent Lux runs out and someone in the radius is hurt";
			return true;
		}

		why = heal > 0
			? "waiting: a full heal would still overheal someone in the radius"
			: "waiting: heal not measured since the last zone change";
		return false;
	}

	#endregion

	#region oGCD Logic
	[RotationDesc(ActionID.LuxSolarisPvE)]
	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		// The same decision as in AttackAbility. It is reached here only where AttackAbility is not
		// - with no enemy in reach, for instance - and a heal does not need one.
		if (TryLuxSolaris(false, out act))
		{
			return true;
		}

		// One branch, not two. There were two: three GCDs before Firebird Trance ends with a target
		// choice, and two GCDs before it without one - but the shorter window is contained in the
		// longer and stood FIRST, so from two GCDs onwards the unaimed call always answered first.
		// The intent was plainly the other way round, an aimed cast with a last-resort behind it, and
		// that is what TryRekindle does: lowest share, else the caster himself.
		//
		// The phase is read from the job gauge, not from Firebird Trance (3229). That status makes
		// Fountain of Fire and Brand of Purgatory castable - PvP actions - and in the basic rotations
		// only ModifyBrandOfPurgatoryPvP reads it (ChurinSMN reads it the way this branch did). Whether
		// PvE sets it is not established: Summon Phoenix's text says "Enters Firebird Trance". A status
		// that is missing counts as "ending now", so if PvE does not set it this branch fired in the
		// first free weave slot of the Phoenix phase instead of near its end. InPhoenix and the summon
		// timer answer the same question in either case.
		if (InPhoenix && SummonTimeEndAfterGCD(3))
		{
			if (TryRekindle(out act))
			{
				return true;
			}
		}

		if (RadiantAegisAheadOfRaidwide
			&& RadiantAegisPvE.CanUse(out act, usedUp: true, skipStatusProvideCheck: true))
		{
			DefenseTrace.Decision("BMR raidwide", act);
			return true;
		}

		// The tincture in the burst demi, whoever's Searing Light stands there, and behind an own one still to come in it
		// (concept 12, "Aetherflow, Abschlüsse und Tinktur unter dem Buff"): 30 s on the strongest phase. Where is "Tincture
		// usage" alone.
		if (IsBurst && InBurstDemi && InCombat && !SearingLightComesInThisDemi && UseBurstMedicine(out act))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		var inBigInvocation = !SummonBahamutPvE.EnoughLevel || InBahamut || InPhoenix || InSolarBahamut;

		// The shield first, in the slot ahead of the summon. The flag-driven shield already comes before
		// this branch in the dispatch; the one BMR announces sits in GeneralAbility, after it, so without
		// this another ability took the only slot before the demi and the shield was locked out for the
		// phase (RadiantAegisDueBeforeDemi). Any demi, not only the burst one, and with burst switched
		// off as well: every demi replaces Carbuncle.
		if (DemiComesNext && SummonBahamutPvE.EnoughLevel && RadiantAegisAheadOfRaidwide
			&& RadiantAegisPvE.CanUse(out act, usedUp: true, skipStatusProvideCheck: true))
		{
			DefenseTrace.Decision("BMR raidwide before a demi", act);
			return true;
		}

		// Not while the next GCD is a raise or a heal. Both come ahead of the summon in the dispatch, and
		// a hard-cast Resurrection takes eight seconds the buff would run without damage. The raise keeps its
		// priority, as a living member deals more than the buff adds (concept 12, A206).
		var higherGcdFirst = nextGCD.IsTheSameTo(false, ResurrectionPvE, PhysickPvE);

		if (!higherGcdFirst && SearingLightWindowOpen && SearingLightPvE.CanUse(out act))
		{
			return true;
		}

		// Lux Solaris is asked here, after Searing Light and ahead of the damage abilities: the heal
		// flag's path alone would miss it whenever the flag stays down - it wants the party's spread
		// low as well as its average, so one hurt member keeps it off - and GeneralAbility comes
		// after this branch. What decides is LuxSolarisDecision, the same on every path.
		if (TryLuxSolaris(false, out act))
		{
			return true;
		}

		// Under the own Searing Light as well (upstream 33cd2a99b). Outside a demi the checks below still ask for a running
		// summon, so there it lets only a dying boss take Energy Drain or Siphon before the buff runs out (concept 14,
		// "Beschwörer").
		var waitsForSearing = SearingLightComesInThisDemi;
		if (inBigInvocation || HasSearingLight)
		{
			if (EnergySiphonPvE.CanUse(out act))
			{
				if ((EnergySiphonPvE.Target.Target.IsBossFromTTK() || EnergySiphonPvE.Target.Target.IsBossFromIcon()) && EnergySiphonPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (EnergyDrainPvE.CanUse(out act))
			{
				if ((EnergyDrainPvE.Target.Target.IsBossFromTTK() || EnergyDrainPvE.Target.Target.IsBossFromIcon()) && EnergyDrainPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (!waitsForSearing && EnkindleBahamutPvE.CanUse(out act))
			{
				if ((EnkindleBahamutPvE.Target.Target.IsBossFromTTK() || EnkindleBahamutPvE.Target.Target.IsBossFromIcon()) && EnkindleBahamutPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (!waitsForSearing && EnkindleSolarBahamutPvE.CanUse(out act))
			{
				if ((EnkindleSolarBahamutPvE.Target.Target.IsBossFromTTK() || EnkindleSolarBahamutPvE.Target.Target.IsBossFromIcon()) && EnkindleSolarBahamutPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (!waitsForSearing && EnkindlePhoenixPvE.CanUse(out act))
			{
				if ((EnkindlePhoenixPvE.Target.Target.IsBossFromTTK() || EnkindlePhoenixPvE.Target.Target.IsBossFromIcon()) && EnkindlePhoenixPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (!waitsForSearing && DeathflarePvE.CanUse(out act))
			{
				if ((DeathflarePvE.Target.Target.IsBossFromTTK() || DeathflarePvE.Target.Target.IsBossFromIcon()) && DeathflarePvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (!waitsForSearing && SunflarePvE.CanUse(out act))
			{
				if ((SunflarePvE.Target.Target.IsBossFromTTK() || SunflarePvE.Target.Target.IsBossFromIcon()) && SunflarePvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (SearingFlashPvE.CanUse(out act))
			{
				if ((SearingFlashPvE.Target.Target.IsBossFromTTK() || SearingFlashPvE.Target.Target.IsBossFromIcon()) && SearingFlashPvE.Target.Target.IsDying())
				{
					return true;
				}

				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}
		}

		if (MountainBusterPvE.CanUse(out act))
		{
			return true;
		}

		// The Necrotizes of the odd-minute Energy Drain are saved for the two-minute window "as long as they are used
		// before the next Energy Drain" (The Balance, Summoner Basic Guide, patch 7.55). They were spent once Energy
		// Drain was two GCDs off - a few seconds before Solar Bahamut and Searing Light, so outside the window every
		// time. With the burst summon and Searing Light both back no later than Energy Drain, the gauge now waits: the
		// window branch spends it there, and Energy Drain, which needs it empty, follows a weave later. Its time to spend
		// the gauge otherwise is one GCD a stack, a weave slot each (A375).
		var drainIn = EnergyDrainPvE.Cooldown.RecastTimeRemainOneCharge;
		var burstSummon = BurstSummon;
		// Asked every pass, outside the chain below, so the time the summon stands ready is never left over from an earlier
		// window: the wait ends when the summon stood ready for a GCD and the window did not open (A952).
		var burstSummonHeld = BurstSummonHeldElsewhere(burstSummon);
		if (EnergyDrainBetweenDemis(inBigInvocation, burstSummonHeld, out act))
		{
			return true;
		}

		// In Bahamut or Phoenix as well, under a buff of another: Solar brings the same 5% and the raid buffs of the rest.
		var aetherflowWaitsForBurst = !InBurstDemi && IsBurst && NextBigSummonIsBurst && Presses(SearingLightPvE)
			&& burstSummon.Cooldown.WillHaveOneCharge(drainIn) && SearingLightPvE.Cooldown.WillHaveOneCharge(drainIn)
			&& !burstSummonHeld;

		if (PainflarePvE.CanUse(out act))
		{
			// HasAnySearingLight, not HasSearingLight: the question here is whether a buff window is
			// running, and a second Summoner's Searing Light raises this player's damage by the same
			// 5%. Asking only about the own buff held the Aetherflow spenders back while standing in
			// someone else's window.
			if ((HasAnySearingLight && !aetherflowWaitsForBurst) || !SearingLightPvE.EnoughLevel)
			{
				return true;
			}
			if ((PainflarePvE.Target.Target.IsBossFromTTK() || PainflarePvE.Target.Target.IsBossFromIcon()) && PainflarePvE.Target.Target.IsDying())
			{
				return true;
			}

			// Before Energy Siphon (Energy Drain's recast) comes back, as for Necrotize: without this the gauge stayed full
			// before a pack outside the window, and Energy Siphon and Energy Drain with it (A952).
			if (EnergyDrainPvE.Cooldown.WillHaveOneChargeGCD(AetherflowStacks) && !aetherflowWaitsForBurst)
			{
				return true;
			}
		}

		if (NecrotizePvE.CanUse(out act))
		{
			if ((HasAnySearingLight && !aetherflowWaitsForBurst) || !SearingLightPvE.EnoughLevel)
			{
				return true;
			}
			if ((NecrotizePvE.Target.Target.IsBossFromTTK() || NecrotizePvE.Target.Target.IsBossFromIcon()) && NecrotizePvE.Target.Target.IsDying())
			{
				return true;
			}
			if (EnergyDrainPvE.Cooldown.WillHaveOneChargeGCD(AetherflowStacks) && !aetherflowWaitsForBurst)
			{
				return true;
			}
		}

		if (FesterPvE.CanUse(out act))
		{
			if ((HasAnySearingLight && !aetherflowWaitsForBurst) || !SearingLightPvE.EnoughLevel)
			{
				return true;
			}
			if ((FesterPvE.Target.Target.IsBossFromTTK() || FesterPvE.Target.Target.IsBossFromIcon()) && FesterPvE.Target.Target.IsDying())
			{
				return true;
			}
			if (EnergyDrainPvE.Cooldown.WillHaveOneChargeGCD(AetherflowStacks) && !aetherflowWaitsForBurst)
			{
				return true;
			}
		}

		if (SearingFlashPvE.CanUse(out act))
		{
			if ((SearingFlashPvE.Target.Target.IsBossFromTTK() || SearingFlashPvE.Target.Target.IsBossFromIcon()) && SearingFlashPvE.Target.Target.IsDying())
			{
				return true;
			}

			// Upstream's rule outside a demi asks for a dying boss only. A charge that falls into a Titan or Ifrit block has
			// the next demi further off than Ruby's Glimmer lasts, and the action would be lost with the status
			// (xivanalysis: one Searing Flash per Searing Light). It goes under the buff where no demi comes in time,
			// otherwise in the last window of its status (concept 01, SMN, "Searing Flash vor dem Ende von Ruby's Glimmer").
			if (SearingFlashBelongsToThisBuff || IsLastChanceBeforeStatusEnds(SearingFlashPvE, StatusID.RubysGlimmer))
			{
				return true;
			}
		}
		return base.AttackAbility(nextGCD, out act);
	}

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{   
		// Swiftcast on Resurrection is the job setting "Raise with Swiftcast or Dualcast" in CustomRotation's emergency
		// pass, for every raiser alike (A402). Upstream reads the same setting here again (df7215872); a second path
		// for one job would go past the central path's weave condition, and a gap there is a gap for every raiser.
		// The potion is in GeneralAbility, after the defence passes (A497).
		if (SwiftcastPvE.CanUse(out act))
		{
			if (SwiftcastMovementUptime && !HasSwift && !ShouldHoldRaiseSwift)
			{
				if (ShouldSwiftcastForMovement())
				{
					return true;
				}
				if (!MovingPastGrace && nextGCD.IsTheSameTo(false, RubyRitePvE, SlipstreamPvE) && !IsGarudaReady && !IsIfritReady)
				{
					return true;
				}
			}
			if (AddSwiftcastOnLowST && !RubyRitePvE.EnoughLevel && nextGCD.IsTheSameTo(false, RubyRuinPvE, RubyRuinIiPvE, RubyRuinIiiPvE))
			{
				return true;
			}
			if (AddSwiftcastOnLowAOE && !RubyRitePvE.EnoughLevel && nextGCD.IsTheSameTo(false, RubyOutburstPvE))
			{
				return true;
			}
			if (!SwiftcastMovementUptime && AddSwiftcastOnRuby && nextGCD.IsTheSameTo(false, RubyRitePvE) && !ElementalMasteryTrait.EnoughLevel)
			{
				return true;
			}
			if (!SwiftcastMovementUptime && AddSwiftcastOnGaruda && nextGCD.IsTheSameTo(false, SlipstreamPvE) && ElementalMasteryTrait.EnoughLevel && !InBahamut && !InPhoenix && !InSolarBahamut)
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	#endregion

	#region GCD Logic
	[RotationDesc(ActionID.CrimsonCyclonePvE)]
	protected override bool MoveForwardGCD(out IAction? act)
	{
		if (CrimsonCyclonePvE.CanUse(out act))
		{
			return true;
		}
		return base.MoveForwardGCD(out act);
	}

	[RotationDesc(ActionID.PhysickPvE)]
	protected override bool HealSingleGCD(out IAction? act)
	{
		if ((Healbot || DataCenter.PlayerSyncedLevel() <= 30) && PhysickPvE.CanUse(out act))
		{
			return true;
		}

		// A figure only healing defeats, when the healers fall behind its deadline (concept 07, A516): the figure alone.
		if (HealToDefeat.CallsForNonHealer && PhysickPvE.CanUse(out act) && HealToDefeat.IsFigure(PhysickPvE.Target.Target))
		{
			return true;
		}

		return base.HealSingleGCD(out act);
	}

	[RotationDesc(ActionID.ResurrectionPvE)]
	protected override bool RaiseGCD(out IAction? act)
	{
		if ((InSolarBahamut && SBRaise) || !InSolarBahamut)
		{
			if (ResurrectionPvE.CanUse(out act))
			{
				return true;
			}
		}
		return base.RaiseGCD(out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		return UseSummonsAndTrances(out act)
			|| UsePrimalFollowUps(out act)
			|| (DemiWaitsForCombat && UseFillers(out act))
			|| SummonPrimals(out act)
			|| UseFillers(out act)
			|| base.GeneralGCD(out act);
	}

	private bool UsePrimalFollowUps(out IAction? act)
	{
		if (SlipstreamMissesSearingLight && (PreciousBrillianceTime(out act) || GemshineTime(out act)))
		{
			return true;
		}

		// Slipstream's windstorm stays where it is laid; until the enemies around its target have stayed there for a GCD
		// it waits for the Emerald Rites left, and goes once they are spent - the hit outweighs the area (A350).
		if (SlipstreamPvE.CanUse(out act, skipCastingCheck: !SwiftcastMovementUptime && AddSwiftcastOnGaruda && ((WaitsFor(SwiftcastPvE) && MovingPastGrace) || HasSwift))
			&& (!Service.Config.DamageAreasWhereEnemiesStay || !EmeraldAttunement
				|| DamageAreaSettled(SlipstreamPvE, SlipstreamPvE.Target.Target)))
		{
			return true;
		}

		// Crimson Cyclone stays on IsMoving, not upstream's 0.3 s grace: in the first steps of a dodge it would dash to the
		// target (A900).
		if ((!IsMoving || AddCrimsonCycloneMoving) && CrimsonCyclonePvE.CanUse(out act) && (AddCrimsonCyclone || GapCloserAllowed(CrimsonCyclonePvE.Target.Target, CrimsonCycloneDistance)))
		{
			return true;
		}

		if (CrimsonStrikePvE.CanUse(out act))
		{
			return true;
		}

		if (PreciousBrillianceTime(out act))
		{
			return true;
		}

		if (GemshineTime(out act))
		{
			return true;
		}

		if (!DreadwyrmTrancePvE.Info.EnoughLevelAndQuest() && HasHostilesInRange && AetherchargePvE.CanUse(out act))
		{
			return true;
		}

		// Ruby Rite needs a still player; moving, the Further Ruin goes in its place, after Crimson Strike, so the melee
		// combo stays whole - The Balance: "any time between demi-primal phases (except during the 1-2 melee combo during
		// Ifrit phase)" (upstream 33cd2a99b; concept 14, "Beschwörer").
		if (RubyAttunement && AttunementCount != 0 && HasFurtherRuin && RuinIvPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool SummonPrimals(out IAction? act)
	{
		// Upstream's block for an open Favor and its dynamic order (444388102) are gone (A500): the follow-ups go ahead of
		// a summon in the GCD order already, the block only lost where one is held back (smn_phase_potency.py, question
		// 3), and the order's useful part is the Ifrit rule below.
		if (!InBahamut && !InPhoenix && !InSolarBahamut)
		{
			// Topaz GCDs are instant-cast; Garuda/Ifrit's follow-ups need a stationary summoner.
			// Falls through to the configured order below if Titan isn't available right now.
			if (PreferTitanWhileMoving && IsMoving && TitanTime(out act))
			{
				return true;
			}

			// Ifrit while the Crimson Cyclone may follow at once, by the same gate the Cyclone itself uses (A499): its Favor
			// ends with the next summon, and as the last primal Ifrit lost the Cyclone and Strike to the demi in most
			// rounds. Not under Searing Light, where Titan's instant casts keep the weaves free, and not when the Cyclone
			// may go at any range anyway - then no order loses it.
			if (PreferIfritWhileCycloneCanFollow && !AddCrimsonCyclone && !HasSearingLight
				&& (!IsMoving || AddCrimsonCycloneMoving)
				&& GapCloserAllowed(HostileTarget, CrimsonCycloneDistance) && IfritTime(out act))
			{
				return true;
			}

			switch (SummonOrder)
			{
				case SummonOrderType.TopazEmeraldRuby:
				default:
				if (TitanTime(out act))
				{
					return true;
				}

				if (GarudaTime(out act))
				{
					return true;
				}

				if (IfritTime(out act))
				{
					return true;
				}

				break;

				case SummonOrderType.TopazRubyEmerald:
				if (TitanTime(out act))
				{
					return true;
				}

				if (IfritTime(out act))
				{
					return true;
				}

				if (GarudaTime(out act))
				{
					return true;
				}

				break;

				case SummonOrderType.EmeraldTopazRuby:
				if (GarudaTime(out act))
				{
					return true;
				}

				if (TitanTime(out act))
				{
					return true;
				}

				if (IfritTime(out act))
				{
					return true;
				}

				break;

				case SummonOrderType.RubyEmeraldTopaz:
				if (IfritTime(out act))
				{
					return true;
				}

				if (GarudaTime(out act))
				{
					return true;
				}

				if (TitanTime(out act))
				{
					return true;
				}

				break;
			}
		}

		act = null;
		return false;
	}

	private bool UseFillers(out IAction? act)
	{
		if (SummonTimeEndAfterGCD() && AttunmentTimeEndAfterGCD() && !InBahamut && !InPhoenix && !InSolarBahamut &&
			RuinIvPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (BrandOfPurgatoryPvE.CanUse(out act))
		{
			return true;
		}
		if (UmbralFlarePvE.CanUse(out act))
		{
			return true;
		}
		if (AstralFlarePvE.CanUse(out act))
		{
			return true;
		}
		if (OutburstPvE.CanUse(out act))
		{
			return true;
		}

		if (FountainOfFirePvE.CanUse(out act))
		{
			return true;
		}
		if (UmbralImpulsePvE.CanUse(out act))
		{
			return true;
		}
		if (AstralImpulsePvE.CanUse(out act))
		{
			return true;
		}
		if (RuinIiiPvE.EnoughLevel && RuinIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (!RuinIiiPvE.Info.EnoughLevelAndQuest() && RuinIiPvE.EnoughLevel && RuinIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!RuinIiPvE.Info.EnoughLevelAndQuest() && RuinPvE.CanUse(out act))
		{
			return true;
		}
		act = null;
		return false;
	}
	#endregion

	#region Extra Methods
	private bool TitanTime(out IAction? act)
	{
		if (SummonTitanIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonTitanIiPvE.EnoughLevel && SummonTitanPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonTitanPvE.Info.EnoughLevelAndQuest() && SummonTopazPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool GarudaTime(out IAction? act)
	{
		if (SummonGarudaIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonGarudaIiPvE.EnoughLevel && SummonGarudaPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonGarudaPvE.Info.EnoughLevelAndQuest() && SummonEmeraldPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool IfritTime(out IAction? act)
	{
		if (SummonIfritIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonIfritIiPvE.EnoughLevel && SummonIfritPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonIfritPvE.Info.EnoughLevelAndQuest() && SummonRubyPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool GemshineTime(out IAction? act)
	{
		if (RubyRitePvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldRitePvE.CanUse(out act))
		{
			return true;
		}
		if (TopazRitePvE.CanUse(out act))
		{
			return true;
		}

		if (RubyRuinIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldRuinIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazRuinIiiPvE.CanUse(out act))
		{
			return true;
		}

		if (RubyRuinIiPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldRuinIiPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazRuinIiPvE.CanUse(out act))
		{
			return true;
		}

		if (!SummonIfritPvE.Info.EnoughLevelAndQuest() && RubyRuinPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonGarudaPvE.Info.EnoughLevelAndQuest() && EmeraldRuinPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonTitanPvE.Info.EnoughLevelAndQuest() && TopazRuinPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool PreciousBrillianceTime(out IAction? act)
	{
		if (RubyCatastrophePvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldCatastrophePvE.CanUse(out act))
		{
			return true;
		}
		if (TopazCatastrophePvE.CanUse(out act))
		{
			return true;
		}

		if (RubyDisasterPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldDisasterPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazDisasterPvE.CanUse(out act))
		{
			return true;
		}

		if (RubyOutburstPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldOutburstPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazOutburstPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	#region Movement

	private const float MovementGraceSeconds = 0.3f;
	private const float MovementTimeThreshold = 1.0f;
	private const float MovementLeadSeconds = 0.5f;

	// Ignore stutter-steps / slidecast adjustments.
	private bool MovingPastGrace =>
		InCombat &&
		IsMoving &&
		MovingTime > MovementGraceSeconds;

	// Movement long enough to justify spending a resource.
	private bool HasSufficientMovement =>
		InCombat &&
		IsMoving &&
		MovingTime > MovementTimeThreshold;

	private bool ShouldHoldRaiseSwift =>
		(HasSwift || IsLastAction(ActionID.SwiftcastPvE)) &&
		MergedStatus.HasFlag(AutoStatus.Raise);

	private bool SwiftcastReadyForMovement =>
		SwiftcastMovementUptime &&
		HasSufficientMovement &&
		MovingTime > MovementTimeThreshold + MovementLeadSeconds &&
		!HasSwift &&
		SwiftcastPvE.EnoughLevel &&
		SwiftcastPvE.IsEnabled &&
		!SwiftcastPvE.Cooldown.IsCoolingDown &&
		!ShouldHoldRaiseSwift;

	// Instants that cover movement without burning Swiftcast.
	private bool HasCheaperMovementOption =>
		HasFurtherRuin ||
		HasCrimsonStrike ||
		TopazAttunement ||
		EmeraldAttunement ||
		InBahamut || InPhoenix || InSolarBahamut ||
		(AddCrimsonCycloneMoving && HasIfritFavor);

	private bool HasSwiftcastMovementTarget =>
		(AttunementCount == 0 && SlipstreamPvE.CanUse(out _, skipCastingCheck: true)) ||
		RubyRitePvE.CanUse(out _, skipCastingCheck: true);

	private bool ShouldSwiftcastForMovement()
	{
		if (!SwiftcastReadyForMovement ||
			IsLastAction(ActionID.SwiftcastPvE) ||
			!HasSwiftcastMovementTarget)
		{
			return false;
		}

		return SwiftcastMovement == SwiftcastMovementPriority.First || !HasCheaperMovementOption;
	}

	#endregion

	#endregion
}
