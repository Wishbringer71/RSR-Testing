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

	// Where the last Searing Light landed against the last big summon, from the actions the server
	// confirmed. "Before the first demi GCD" is what the rule is for; after it, the first Umbral
	// Impulse went out unbuffed - a buff too far behind for the summon to wait for.
	private static string SearingLightAgainstSummon()
	{
		// Newest first, so the first match of each is the latest.
		ActionRec? summon = null;
		ActionRec? searing = null;
		var records = DataCenter.RecordActions;
		foreach (var rec in records)
		{
			var id = (ActionID)rec.Action.RowId;
			if (summon == null
				&& id is ActionID.SummonSolarBahamutPvE or ActionID.SummonBahamutPvE or ActionID.SummonPhoenixPvE)
			{
				summon = rec;
			}
			else if (searing == null && id == ActionID.SearingLightPvE)
			{
				searing = rec;
			}
		}

		if (summon == null || searing == null)
		{
			return "not seen yet";
		}

		var offset = (searing.UsedTime - summon.UsedTime).TotalSeconds;
		if (offset < 0)
		{
			return $"{-offset:F1} s before the summon";
		}

		var gcdBetween = false;
		foreach (var rec in records)
		{
			if (rec.UsedTime > summon.UsedTime && rec.UsedTime < searing.UsedTime
				&& rec.Action.GetActionCate() is ActionCate.Spell or ActionCate.Weaponskill)
			{
				gcdBetween = true;
				break;
			}
		}

		return $"{offset:F1} s after the summon, "
			+ (gcdBetween ? "AFTER the first demi GCD" : "before the first demi GCD");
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

		// The tincture under the own Searing Light whenever it is usable and at hand (A500), here as in every
		// other rotation of the fork: after the heal and defence passes and the shield ahead of a raidwide (A497). Where
		// is "Tincture usage" alone; upstream's three potion switches (444388102) asked it again and are gone.
		if (HasSearingLight && InCombat && UseBurstMedicine(out act))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		var inBigInvocation = !SummonBahamutPvE.EnoughLevel || InBahamut || InPhoenix || InSolarBahamut;
		var inSolarUnique = SummonSolarBahamutPvE.EnoughLevel ? !InBahamut && !InPhoenix && InSolarBahamut : InBahamut && !InPhoenix;
		var burstInSolar = (SummonSolarBahamutPvE.EnoughLevel && InSolarBahamut) || (!SummonSolarBahamutPvE.EnoughLevel && InBahamut) || !SummonBahamutPvE.EnoughLevel;

		// Searing Light overwrites, it does not stack, and it comes back exactly as often as the
		// Solar Bahamut window it is tied to. With one Summoner that tie is right. With a second one
		// whose buff lands in the same window all but one charge is wasted, so once another Summoner's
		// Searing Light has stood in our Solar window the firing window widens - to any big summon, not
		// just Solar, because the minor windows carry 78% of a Solar window and are the natural place for
		// a second caster. Until then the charge stays with Solar (BurstPhaseHeldByAnother),
		// unless a faster GCD brings Solar round before the buff (SolarOutrunsSearingLight).
		//
		// Outside a summon the charge goes out only when every burst phase is held by somebody who
		// keeps coming back, and then into a primal block: one carries at best 632 potency per GCD
		// against 825 to 1083 inside a demi, so leaving a burst phase costs more than firing early
		// gains. Which primal block is the question below. Skipping a chance costs nothing by comparison - the charge stays up,
		// its recast only starts when it is spent, and the next burst phase is at most one minor
		// window away.
		//
		// The condition this replaces was `!HasAnySearingLight` - fire as soon as the buff is gone,
		// with no books at all. Measured, that is the blind version of the same move: it wins where
		// every phase happens to be taken and loses where they are not, including below today's
		// narrow rule with two Summoners on fully drifted rotations. The book decides the same thing
		// from the situation instead of from the buff timer.
		//
		// Which block to fall back into, and the answer is not fixed: it depends on where the player
		// is standing. Ifrit is the strongest on paper - 632 potency per GCD against Titan's 560 -
		// but that figure includes Crimson Cyclone, which is a gap closer into melee range. Run into
		// a burst phase for it and the block is bought with a position risk: the dash leaves a safe spot.
		// Without it Ifrit has two Ruby Rites in 6 s, and the rest of the 20 s belongs to what follows: with
		// another primal still to come this round the buff carries 4200 to 4480 potency against 3320 to 3420
		// from Titan's block on; with Ifrit last only fillers follow until the demi, 3360 against 3420 to 3880
		// (smn_phase_potency.py, question 5; concept 12).
		//
		// So Ifrit's block is open with another primal still to come, or where the full block is free - the
		// player stands at the target anyway, so there is nothing to run into. Standing at the
		// target means 0 yalms, hitbox to hitbox, the distance the game shows: a Summoner already
		// standing at the boss moves nowhere, so the gap closer is damage and no risk there. Crimson
		// Strike's reach (3 yalms) was used here before, and Crimson
		// Cyclone pulls the player across exactly that distance. The movement safety check reads the
		// same measure (ActionTargetInfo.StandsAtTarget), so both places answer "does the gap closer
		// move him" alike. CrimsonCycloneDistance stays the player's limit for the gap closer itself.
		// Otherwise Titan: the charge stays up while it waits, and its recast only starts when it is spent.
		//
		// Outside a demi only onto an expired buff, not into the last seconds of a running one. The
		// guard lets a charge refresh a buff that is about to end, which pays inside a burst phase and
		// wastes the rest of somebody else's buff outside one - the reason concept 12 gives for V7's
		// second condition. Measured with the plugin's own book: without it the fallback gives away
		// 1.3 points of damage under a buff at three Summoners (searing_light_coverage.py, "guard").
		var standingAtTheTarget = HostileTarget != null && ActionTargetInfo.StandsAtTarget(HostileTarget);
		var fallbackBlockIsWorthIt = TitanActive || (IfritActive && (standingAtTheTarget || AnyPrimalReady));

		// The phase is entered with the buff already up, not a weave slot later. `burstInSolar` only
		// turns true once the demi stands, so the earliest slot it can offer is the one AFTER the
		// summon GCD - and if that slot is taken, the charge falls somewhere inside the phase instead
		// of at its start. Reported from play twice. Searing Light runs 20s against a 15s demi, so
		// firing it in the slot BEFORE the summon covers the whole phase and keeps the overhang the
		// rotation already plans for; the summon itself is not delayed, because its condition accepts
		// a running buff as readiness.
		//
		// Read from the summon's own readiness, NOT from nextGCD. The summon waits for the buff (see
		// UseSummonsAndTrances), so asking "is the summon the next GCD" would be the chicken-and-egg
		// that kept raising broken for a year: the buff waits to be announced, the announcement waits
		// for the buff, and neither happens. Concept 11 has that case written out.
		//
		// No probe and no later analysis either: cooldown and burst flag are both readable here and
		// now, so the decision stays in the code where it falls.
		//
		// "Ready by the next GCD", not "ready now". Asking for a finished cooldown opened the window
		// only once the summon was already available - and its cooldown runs out ON the GCD grid,
		// because the previous summon was itself a GCD and 60 s is a whole number of GCDs. The weave
		// slot ahead of that GCD had passed by then, so the summon waited one GCD for the buff, then
		// fired late, and its next cooldown - and the buff's - started late with it. One GCD per
		// cycle, every cycle: reported from play as Searing Light slipping further back the longer
		// the fight ran, with no second Summoner in the party. Opening the window in the slot before
		// the summon's cooldown ends lets the buff go first and the summon land on time.
		//
		// If the buff cannot fire there - still cooling down itself, or no weave room because the GCD
		// before the summon is a cast - the summon may wait for it (searingSettled in
		// UseSummonsAndTrances), and this branch fires it in the first weave slot of the GCD spent
		// waiting. Further out, or with a second Summoner in the party, the summon goes without it and
		// the charge takes the next window that opens.
		var bigSummonReady = SummonSolarBahamutPvE.EnoughLevel
			? SummonSolarBahamutPvE.Cooldown.ReadyWithin(WeaponRemain)
			: SummonBahamutPvE.Cooldown.ReadyWithin(WeaponRemain);
		// Only ahead of the summon that opens the burst - Solar Bahamut, or Demi-Bahamut below its
		// level - unless another Summoner took that phase from us, which opens the minor summons as well
		// (concept 12: try the next burst phase when another Summoner got there first). Without the condition, a Summoner whose charge had come loose from Solar fired it
		// ahead of Bahamut or Phoenix and stayed off Solar for the rest of the fight.
		var minorSummonsOpen = AnotherSummonerInParty && BurstPhaseHeldByAnother;
		var burstAboutToStart = IsBurst && bigSummonReady && CarbuncleStands
			&& (NextBigSummonIsBurst || minorSummonsOpen);

		var demiAboutToStart = !inBigInvocation && CarbuncleStands
			&& (SummonBahamutPvE.Cooldown.ReadyWithin(WeaponRemain)
				|| (SummonSolarBahamutPvE.EnoughLevel
					&& SummonSolarBahamutPvE.Cooldown.ReadyWithin(WeaponRemain)));

		// Solar, Bahamut and Phoenix share one recast (cooldown group 10): "a big summon ready" holds before each of them, and
		// only the one that opens the burst leaves the decision to the burst rule (concept 12, "Läuft Solar dem Buff davon").
		var burstSummonReady = bigSummonReady && NextBigSummonIsBurst;
		var mayFireSearingLight = burstInSolar
			|| burstAboutToStart
			|| SearingLightOnCooldownAlone(burstSummonReady)
			|| SearingLightInAnyDemi(burstSummonReady, inBigInvocation || demiAboutToStart)
			|| (AnotherSummonerInParty
				&& ((inBigInvocation && BurstPhaseHeldByAnother)
					|| (AllSearingPhasesHeld && fallbackBlockIsWorthIt && !HasAnySearingLight)));

		// The shield first, in the slot ahead of the summon. The flag-driven shield already comes before
		// this branch in the dispatch; the one BMR announces sits in GeneralAbility, after it, so without
		// this Searing Light took the only slot before the demi and the shield was locked out for the
		// phase (RadiantAegisDueBeforeDemi). Any demi, not only the burst one, and with burst switched
		// off as well: every demi replaces Carbuncle.
		if (demiAboutToStart && RadiantAegisAheadOfRaidwide
			&& RadiantAegisPvE.CanUse(out act, usedUp: true, skipStatusProvideCheck: true))
		{
			DefenseTrace.Decision("BMR raidwide before a demi", act);
			return true;
		}

		// Not while the next GCD is a raise or a heal. Both come ahead of the summon in the dispatch, and
		// a hard-cast Resurrection takes eight seconds: the buff fired now would run while the summon
		// waits, and the last GCDs of the Solar phase would fall outside its 20 s. This asks what the
		// next GCD IS NOT, so it is not the chicken-and-egg above - the summon still does not have to be
		// announced first. The raise keeps its priority, as a living member deals more than the buff adds,
		// and the buff stays with Solar (concept 12) (A206).
		var higherGcdFirst = nextGCD.IsTheSameTo(false, ResurrectionPvE, PhysickPvE);

		if (mayFireSearingLight && !higherGcdFirst)
		{
			if (SearingLightPvE.CanUse(out act))
			{
				NoteSearingAhead(burstAboutToStart && !inBigInvocation);
				return true;
			}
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

			if (EnkindleBahamutPvE.CanUse(out act))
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

			if (EnkindleSolarBahamutPvE.CanUse(out act))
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

			if (EnkindlePhoenixPvE.CanUse(out act))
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

			if (DeathflarePvE.CanUse(out act))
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

			if (SunflarePvE.CanUse(out act))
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
		var burstSummon = SummonSolarBahamutPvE.EnoughLevel ? SummonSolarBahamutPvE : SummonBahamutPvE;
		// Asked every pass, outside the chain below, so the time the summon stands ready is never left over from an earlier
		// window: the wait ends when the summon stood ready for a GCD and the window did not open (A952).
		var burstSummonHeld = BurstSummonHeldElsewhere(burstSummon);
		if (EnergyDrainBetweenDemis(inBigInvocation, burstSummonHeld, out act))
		{
			return true;
		}

		var aetherflowWaitsForBurst = !inBigInvocation && IsBurst && NextBigSummonIsBurst && Presses(SearingLightPvE)
			&& burstSummon.Cooldown.WillHaveOneCharge(drainIn) && SearingLightPvE.Cooldown.WillHaveOneCharge(drainIn)
			&& !burstSummonHeld;

		if (PainflarePvE.CanUse(out act))
		{
			// HasAnySearingLight, not HasSearingLight: the question here is whether a buff window is
			// running, and a second Summoner's Searing Light raises this player's damage by the same
			// 5%. Asking only about the own buff held the Aetherflow spenders back while standing in
			// someone else's window.
			if ((inSolarUnique && HasAnySearingLight) || !SearingLightPvE.EnoughLevel)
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
			if ((inSolarUnique && HasAnySearingLight) || !SearingLightPvE.EnoughLevel)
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
			if ((inSolarUnique && HasAnySearingLight) || !SearingLightPvE.EnoughLevel)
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

	private bool UseSummonsAndTrances(out IAction? act)
	{
		if (SummonCarbunclePvE.CanUse(out act))
		{
			return true;
		}

		// The big summon waits for Searing Light, because the buff has to be up BEFORE the burst deals
		// its first damage. Read from the effect texts (ActionId.resx): the summon itself states no
		// potency at all - it enters Lightwyrm Trance and Solar Bahamut then "executes Luxwave
		// automatically on the targets attacked by you". So the first damage of the phase is the first
		// GCD after the summon, Umbral Impulse at 640 plus its automatic Luxwave at 160.
		//
		// That is why a short wait is the cheaper error. For a lone Summoner the wait moves Solar and
		// the buff together - he sets his own burst, so nothing is lost but the schedule of the later
		// demis, which only shows at the end of a fight. Going without the wait is dearer than it
		// looks: the weave slots behind the summon also lie before the first damage, but if both are
		// taken (Lux Solaris, Addle, a potion) the buff lands behind the first Umbral Impulse - and
		// since both cooldowns run from use, it then stays behind in every later Solar phase, the
		// first Umbral Impulse unbuffed each time: Searing Light's cooldown is not back when a later burst
		// phase runs. The wait pulls it back each cycle. The trance runs 15s inside a 20s buff, so the phase still fits whole.
		//
		// Three arms, and the last two are what keep the wait from costing the phase itself: a charge
		// that is already spent is not coming back inside this window, and below level 66 there is no
		// Searing Light at all. Waiting in either case would trade a 5% buff for the whole burst.
		//
		// The summon is asked once, with this condition: a second, unconditional call before it would make
		// the wait unreachable.
		//
		// Waiting is also the smaller risk here, and naming the branches of THIS job rather than the
		// generic categories is what shows it. Ahead of the summon the Summoner's own heal branches
		// cannot fire at all: Lux Solaris requires the Refulgent Lux status and Rekindle checks
		// InPhoenix, and both of those come FROM a demi phase that has not started yet. What is left
		// ahead of the summon is Radiant Aegis and Addle, and only while a defence flag stands.
		//
		// After the summon it reverses, and that is the more likely reason the buff kept landing inside
		// the phase rather than at its head: the summon's own effect text grants Refulgent Lux, so the
		// moment it resolves Lux Solaris becomes castable, and HealAreaAbility - which the dispatch asks
		// ahead of AttackAbility - can take the very weave slot Searing Light needed, as soon as the
		// heal-area flag stands. The summon creates its own competitor for the slot behind it; the slot
		// ahead of it has no such competitor. (Inference from the dispatch order and the effect text,
		// not observed in play.)
		//
		// The residual risk of waiting is therefore a defence flag standing while the charge is up.
		// Guarding against it with a CanUse probe would be the "CanUse as a question, with targeting as
		// a side effect" pattern - the probe chooses a target and leaves it standing - so it is not done.
		// Settled means: the summon has nothing left to wait for. Four ways to get there.
		//
		// The buff is up. Or it does not exist at this level. Or the player has switched it off -
		// without that arm a disabled Searing Light never goes on cooldown, never counts as settled,
		// and the summon waits for ever.
		//
		// Or it will not be back in time for a single waiting GCD to carry it. A buff a second or two
		// short of ready used to count as settled: the summon went without it, the buff followed inside
		// the phase, and its next cooldown ended later still.
		//
		// The bound: a delay of a second or two at the start moves the demi to when Searing Light is
		// ready, and the primal rotation need not be finished for it (concept 12). The summon waits only for a buff that can still be woven into the GCD spent waiting - back
		// before that GCD's weave window closes, which is one GCD from now less the action-ahead
		// margin that ends every weave window. A buff back any later would miss that window too and
		// cost a second waiting GCD. What the waiting GCD is, is not chosen here: the primal branches
		// decide, and a cast without weave room behind it (Ruby Rite) cannot carry the buff, so the
		// summon then waits one more GCD. Every GCD waited shifts every later demi with it.
		//
		// With another Summoner in the party the charge is
		// not tied to this summon: the firing window above widens to every big summon and, when all of
		// them are held, to the strongest primal block. So the summon does not wait for a cooling buff
		// there at all; the charge goes out in the first window that rule opens once it is back.
		//
		// Two arms close waits that never end, and both are the same question: will the buff this
		// summon waits for actually be cast ahead of it?
		// - Any Searing Light, not only our own. The buff does not stack and ours cannot be cast over a
		//   running one (StatusProvide with StatusFromSelf = false). With a second Summoner's buff up,
		//   ours was ready, could not go out, and the summon waited for his buff to run out - every
		//   demi of the fight.
		// - Burst switched off. The slot ahead of the summon is opened by burstAboutToStart, which reads
		//   IsBurst; with burst off the buff never goes there, and a ready buff held the summon for good.
		// - A summon that is not the burst one, unless another Summoner took the burst phase from us.
		//   burstAboutToStart does not open the slot ahead of it then, so the buff would never come.
		var searingBackSoon = AnotherSummonerInParty
			? SearingLightPvE.Cooldown.ReadyWithin(WeaponRemain)
			: SearingLightPvE.Cooldown.ReadyWithin(
				WeaponRemain + WeaponTotal - DataCenter.CalculatedActionAhead);
		var searingSettled = !SearingLightPvE.EnoughLevel
			|| !SearingLightPvE.IsEnabled
			|| !IsBurst
			|| (!NextBigSummonIsBurst && !(AnotherSummonerInParty && BurstPhaseHeldByAnother))
			|| HasAnySearingLight
			|| SearingLightPvE.HeldForTheNextFight(null)
			|| !searingBackSoon;

		// A due shield holds every demi, whatever Searing Light does: once the demi stands, Radiant
		// Aegis cannot be cast for 15 s (RadiantAegisDueBeforeDemi). This is the one wait that is not
		// about damage, and it ends as soon as the shield is out or no longer due. Dreadwyrm Trance
		// below keeps Carbuncle out and is not held.
		var aegisFirst = RadiantAegisDueBeforeDemi;
		TraceSearingAhead();
		NoteSummonHold(aegisFirst ? "Radiant Aegis" : !searingSettled ? "Searing Light" : string.Empty);

		if (!aegisFirst && searingSettled && SummonBahamutPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonBahamutPvE.Info.EnoughLevelAndQuest() && DreadwyrmTrancePvE.CanUse(out act))
		{
			return true;
		}

		if (!aegisFirst && IsBurst && searingSettled && SummonSolarBahamutPvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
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
