namespace RotationSolver.Rotations.Tank.DarkKnight;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Tank/DarkKnight/DRK_Reborn.cs")]

public sealed partial class DRK_Reborn : DarkKnightRotation
{
	#region Config Options
	[RotationConfig(CombatType.PvE, Name = "Use provoke in opening if tank stance is on")]
	public bool UseProvokeInOpening { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Keep at least 3000 MP")]
	public bool TheBlackestNight { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use The Blackest Night on lowest HP party member during AOE scenarios")]
	public bool BlackLantern { get; set; } = false;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Target health threshold needed to use Blackest Night with above option", Parent = nameof(BlackLantern))]
	private float BlackLanternRatio { get; set; } = 0.5f;

	[RotationConfig(CombatType.PvE, Name = "Use The Blackest Night on another party member a tankbuster is aimed at",
		Tooltip = "In a fight: The Blackest Night goes on the member a tankbuster is aimed at, mostly the other "
			+ "tank; the hit breaks it and returns its MP.\nYour own barrier goes first.")]
	public bool BlackestNightOnTankbusterTarget { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Oblation on another party member a tankbuster is aimed at",
		Tooltip = "In a fight: Oblation goes on the member a tankbuster is aimed at once The Blackest Night cannot, "
			+ "or beside it.\nOnly with both charges up; the last one stays yours.")]
	public bool OblationOnTankbusterTarget { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Use Oblation on lowest HP party member during AOE scenarios")]
	public bool OblationLantern { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "Use Oblation last stack of Oblation for party members", Parent = nameof(OblationLantern))]
	public bool OblationLanternStack { get; set; } = false;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Target health threshold needed to use Oblation with above option", Parent = nameof(OblationLantern))]
	private float OblationLanternRatio { get; set; } = 0.5f;

	[RotationConfig(CombatType.PvE, Name = "When to use The Blackest Night on yourself",
		Tooltip = "In a fight: the narrower options keep The Blackest Night for tankbusters and big unmitigated "
			+ "pulls that break it, so its 3000 MP return as Dark Arts.\nThe first option puts it up on every "
			+ "defensive opening.")]
	public BlackestNightStrategy BlackestNightUsage { get; set; } = BlackestNightStrategy.TankbusterHeavyPullOrLowHealth;

	[Range(1, 8, ConfigUnitType.None, 1)]
	[RotationConfig(CombatType.PvE, Name = "Hostiles that make a pull big enough for The Blackest Night",
		Tooltip = "In a fight: with the narrower Blackest Night options, a pull counts as big enough for the "
			+ "barrier from this many enemies in range.\nLower: small groups get it without breaking it. Higher: "
			+ "mid-sized packs go without it.")]
	private int BlackestNightMinHostiles { get; set; } = 4;

	[RotationConfig(CombatType.PvE, Name = "Use Arm's Length on a pull for its Slow",
		Tooltip = "In a fight: on a pack attacking you, bosses not counted, Arm's Length goes for its Slow, "
			+ "delaying every attacker's swings and casts for fifteen seconds.\nNot when BossModReborn announces "
			+ "a knockback it must be kept for.\nIt waits while \"Hold mitigation in a pull until your health needs it\" "
			+ "keeps it back.")]
	private bool UseArmsLengthOnPull { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "In a pull, use The Blackest Night only once the damage you take would break it",
		Tooltip = "In a fight: in a pull, The Blackest Night waits until the damage you take would break it "
			+ "within its duration, keeping the MP against soft packs.\nTankbusters and low health are not "
			+ "affected.")]
	private bool BlackestNightWaitsForStream { get; set; } = true;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Health threshold for The Blackest Night",
		Tooltip = "In a fight: with the last Blackest Night option, the barrier goes up as an emergency below "
			+ "this share of your health, whatever the pull.\nLower: only in real emergencies. Higher: earlier "
			+ "and more often, rarely paying back its MP.")]
	private float BlackestNightHealthRatio { get; set; } = 0.6f;

	[RotationConfig(CombatType.PvE, Name = "Opener action")]
	public OpenerActionStrategy OpenerActionUsage { get; set; } = OpenerActionStrategy.Unmend;

	public enum OpenerActionStrategy : byte
	{
		[Description("Use Unmend")]
		Unmend,

		[Description("Use Shadowstride")]
		Shadowstride,
	}
	#endregion

	#region Countdown Logic
	// Countdown logic to prepare for combat.
	// Includes logic for using Provoke, tank stances, and burst medicines.
	protected override IAction? CountDownAction(float remainTime)
	{
		//Provoke when has Shield.
		if (UseProvokeInOpening && remainTime <= CountDownAhead)
		{
			if (HasTankStance)
			{
				if (ProvokePvE.CanUse(out _))
				{
					return ProvokePvE;
				}
			}
		}

		if (remainTime < 1f && UseBurstMedicine(out var act))
		{
			return act;
		}

		if (remainTime <= BarrierBeforePull && BarrierPaysInOpener && TheBlackestNightPvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			return act;
		}

		if (OpenerActionUsage == OpenerActionStrategy.Unmend)
		{
			if (remainTime <= 1f && UnmendPvE.CanUse(out act))
			{
				return act;
			}
		}

		if (OpenerActionUsage == OpenerActionStrategy.Shadowstride)
		{
			if (PullDash(remainTime, ShadowstridePvE, HardSlashPvE, out act))
			{
				return act;
			}
		}

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region oGCD Logic
	// Decision-making for emergency abilities, focusing on Blood Weapon usage.
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (CombatElapsedLessGCD(3) && (IsLastAction(false, UnmendPvE) || IsLastAction(false, HardSlashPvE)))
		{
			if (EdgeOrFlood(out act))
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.ShadowstridePvE)]
	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{
		if (ShadowstridePvE.CanUse(out act))
		{
			return true;
		}
		return base.MoveForwardAbility(nextGCD, out act);
	}

	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{

		return base.HealSingleAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.DarkMissionaryPvE, ActionID.ReprisalPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		// BlackLantern was declared and named as the threshold's parent but never read, so this
		// branch ran regardless of the switch - and the UI hides the threshold while the switch is
		// off, leaving the only adjustment invisible. The Oblation line below checks its own option,
		// and ChurinDRK checks this one on the same branch.
		// No burst hold on this line or the Oblation one below: their setting text ("Use ... on lowest
		// HP party member", with its own health threshold) names no exception for the burst, and the
		// setting text binds (A157).
		if (BlackLantern && CanUseOnLowestBelow(TheBlackestNightPvE, BlackLanternRatio, false, out act))
		{
			return true;
		}

		if (!IsLastAction(false, OblationPvE))
		{
			if (OblationLantern && CanUseOnLowestBelow(OblationPvE, OblationLanternRatio, OblationLanternStack, out act))
			{
				return true;
			}
		}

		// Dark knight special rule: the burst window keeps its weave slots for damage while a later weave is free before the
		// hit; it yields when the party is in danger (concept 08, "Rückhaltung für Schaden: der letzte Einschub gehört der
		// Abwehr").
		var burstHold = HoldAreaDefenseForDamage(InTwoMIsBurst, "Dark Knight: burst window");

		// Tanks' stage: Reprisal and the party tool take turns over a run of area attacks (concept 09, rule 9); Oblation
		// and The Blackest Night are no party tools and stay out of it.
		var stretched = TankAreaDefenseStretched(DarkMissionaryPvE);

		// Held while a barrier waits to be spent on any member: the party mitigation thins the stream on whoever
		// carries it (concept 10, "Umfang der Sperre").
		if (!burstHold && !stretched && !HoldMitigationForBarrier(true, false) && DarkMissionaryPvE.CanUse(out act))
		{
			return true;
		}

		// Held while a barrier waits to be spent - see HoldMitigationForBarrier. Reprisal takes 10%
		// off the stream that has to break The Blackest Night within its seven seconds.
		if (!burstHold && !stretched && !HoldMitigationForBarrier(true, false)
			&& ShouldSustainMitigationDebuff(StatusHelper.ReprisalStatus)
			&& ReprisalPvE.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (!burstHold && !stretched && !HoldMitigationForBarrier(true, false) && ReprisalPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (!IsLastAction(false, OblationPvE))
		{
			// On the player it thins only the player's stream, so only the player's own barrier holds it.
			if (!burstHold && !HoldMitigationForBarrier(false, true)
				&& OblationPvE.CanUse(out act, skipStatusProvideCheck: false, targetOverride: TargetType.Self))
			{
				return true;
			}
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	/// <summary>
	/// Whether the self-cast of The Blackest Night is wanted in the current situation. See
	/// docs/rotation-flow/10-drk-blackest-night.md: the barrier repays its 3000 MP as Dark Arts only
	/// when it is absorbed in full, which takes 25% of maximum HP in 7 seconds - roughly 3.6% per
	/// second, and more than that once another mitigation has cut the incoming damage.
	/// <para>
	/// Two situations reach that rate, and they want opposite handling. Against a tankbuster the
	/// hit clears the threshold even under Shadow Wall, so mitigating alongside costs nothing and
	/// stacking is right. In a wall-to-wall pull the damage is a stream, and stacking wastes
	/// coverage that should be staggered - so there the barrier goes up only while no big
	/// mitigation is running, the same stagger Shadow Wall and Shadowed Vigil already keep against
	/// each other through StatusProvide.
	/// </para>
	/// </summary>
	private static DateTime _lastGroupStunSeen = DateTime.MinValue;

	/// <summary>
	/// Whether an <b>area</b> stun is currently keeping the damage stream down, or the next one of a
	/// chain is visibly on its way.
	/// <para>
	/// Neither "any enemy is stunned" nor "every enemy is stunned" answers that. The first counts
	/// Low Blow - which this job carries itself and the interrupt path uses - where one enemy stops
	/// and the rest of the pull keeps hitting. The second fails as soon as a single straggler joins
	/// the pack unstunned, although the stream is plainly interrupted. What separates the two cases
	/// is the share: an area stun catches the pack, a single-target stun catches one of it. The rule
	/// therefore asks for at least two stunned enemies and at least half of those in range.
	/// </para>
	/// <para>
	/// The radius is the job's own reach, the same set of enemies the hostile count is measured
	/// over. Both conditions answer one question - is damage still arriving on me - so they have to
	/// look at the same enemies; a wider radius would count enemies that are not hitting anyone.
	/// </para>
	/// <para>
	/// A stun counts from its hit: it lands 2 to 3 s later, and a barrier put up in between would stand
	/// in a stopped pack for most of its 7 s. Between two casts of Holy the stun lapses for a moment. The hold carries across that gap
	/// only while the next stun can be seen coming (concept 10, A215): for one global cooldown after
	/// the stun ended - the time the white mage needs to begin the next Holy with his next GCD - and
	/// for as long as a party member is casting Holy or Holy III with this pack in its radius. A gap
	/// estimated from earlier gaps (A195, A212) held the barrier after a chain had ended, as long as
	/// the longest or the last pause - a raise, say - while the tank took the stream. Once the fight has
	/// shown the enemies immune (StunWatch) there is no headroom left and the hold ends by itself.
	/// </para>
	/// </summary>
	private static bool GroupStunRunning()
	{
		var inRange = SurveyStuns(DataCenter.JobRange, out var stunned, out _, out var headroom);
		if (inRange == 0)
		{
			return false;
		}

		var now = DateTime.Now;
		if (IsGroupStun(stunned, inRange))
		{
			_lastGroupStunSeen = now;
			return true;
		}

		if (!headroom)
		{
			return false;
		}

		return (now - _lastGroupStunSeen).TotalSeconds < DataCenter.DefaultGCDTotal
			|| AreaStunBeingCastOnPack(inRange);
	}

	// A party member casting an action that stuns in a radius around them (A560: a cast time, an effect radius, not aimed at
	// a spot, and "Stun Duration" in its text - today Holy and Holy III; Occult Falcon is instant and aimed at a spot, so its
	// stun is seen only on the enemies), whose radius holds this pack by the same share the stun itself is counted with. The
	// radius is the action's own, from the game data.
	private static bool AreaStunBeingCastOnPack(int inRange)
	{
		var sheet = Service.GetSheet<Lumina.Excel.Sheets.Action>();
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || !member.IsCasting || sheet.GetRowOrDefault(member.CastActionId) is not { } action
				|| !StunsAroundCaster(action))
			{
				continue;
			}

			var radius = action.EffectRange;
			var reached = 0;
			foreach (var hostile in DataCenter.AllHostileTargets)
			{
				if (hostile != null && hostile.DistanceToPlayer() <= DataCenter.JobRange
					&& System.Numerics.Vector3.Distance(member.Position, hostile.Position) - hostile.HitboxRadius <= radius)
				{
					reached++;
				}
			}

			if (reached >= 2 && reached * 2 >= inRange)
			{
				return true;
			}
		}

		return false;
	}

	private static readonly System.Text.RegularExpressions.Regex StunDuration = new(@"Stun Duration: (?<value>\d+)s",
		System.Text.RegularExpressions.RegexOptions.CultureInvariant);
	private static readonly Dictionary<uint, bool> _stunsAroundCaster = [];

	private static bool StunsAroundCaster(Lumina.Excel.Sheets.Action action)
	{
		if (!_stunsAroundCaster.TryGetValue(action.RowId, out var stuns))
		{
			stuns = action.Cast100ms > 0 && action.EffectRange > 0 && !action.TargetArea
				&& ActionTooltip.TryStated(action.RowId, StunDuration, out _);
			_stunsAroundCaster[action.RowId] = stuns;
		}

		return stuns;
	}

	[RotationDesc(ActionID.OblationPvE, ActionID.ArmsLengthPvE, ActionID.TheBlackestNightPvE, ActionID.DarkMindPvE, ActionID.ShadowWallPvE, ActionID.ShadowedVigilPvE, ActionID.RampartPvE, ActionID.ReprisalPvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		// A predicted tankbuster on the player gets its big mitigation first - or Rampart while that one is
		// spent - ahead of the short ones: the window opens a few seconds before the hit, and with the cheap ones
		// ahead the big one landed last (trace of 01.10.2026: Damnation 0.7 s before the hit, A241, A243).
		if (BMRShouldRefreshBefore(BMRTankbusterIn, DefensiveValues.DurationOf(ShadowedVigilPvE.EnoughLevel ? ShadowedVigilPvE.ID : ShadowWallPvE.ID), true, null, ShadowedVigilPvE.EnoughLevel ? StatusID.ShadowedVigil : StatusID.ShadowWall)
			&& (ShadowedVigilPvE.EnoughLevel ? ShadowedVigilPvE.CanUse(out act, skipStatusProvideCheck: true) : ShadowWallPvE.CanUse(out act, skipStatusProvideCheck: true)))
		{
			return true;
		}

		if (BMRShouldRefreshBefore(BMRTankbusterIn, DefensiveValues.DurationOf((uint)ActionID.RampartPvE), true, null, StatusID.Rampart)
			&& RampartTakesPredictedTankbuster(ShadowedVigilPvE.EnoughLevel ? ShadowedVigilPvE : ShadowWallPvE, ShadowedVigilPvE.EnoughLevel ? StatusID.ShadowedVigil : StatusID.ShadowWall)
			&& RampartPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		// The trigger that opens this path says "defending is warranted", not "damage worth 25% of
		// maximum HP is coming" - it fires on two enemies in melee range, or on any uninterruptible
		// cast aimed at its own target. Rampart and Reprisal cost nothing but their cooldown; this
		// costs 3000 MP and only repays it as Dark Arts when the barrier is absorbed in full.
		// On a pull that breaks it the barrier costs nothing, and it takes more than any other short action, so it goes first.
		if ((BarrierBreaksInPull || BarrierAnswersDanger()) && TheBlackestNightPvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			return true;
		}

		//10
		if (!IsLastAction(false, OblationPvE))
		{
			if (!HoldMitigationForBarrier(false, true) && !BigMitigationHeldInPull(OblationPvE)
				&& OblationPvE.CanUse(out act, usedUp: true, skipStatusProvideCheck: false, targetOverride: TargetType.Self))
			{
				return true;
			}
		}

		// Arm's Length costs nothing but its cooldown. Its Slow +20% lands on every enemy that strikes, and the slow
		// delays auto-attacks as well as casts, so in a standing pack it throttles the whole stream
		// for 15s. In a pull it waits for the measured fall (ArmsLengthSlowsPull).
		if (ShouldUseArmsLengthOnPull() && ArmsLengthPvE.CanUse(out act))
		{
			return true;
		}

		// Chosen without a condition, the barrier keeps its place behind the two above.
		if (BlackestNightUsage == BlackestNightStrategy.WheneverDefensesOpen && TheBlackestNightPvE.CanUse(out act, targetOverride: TargetType.Self))
		{
			return true;
		}
		//20
		// Self mitigation like Oblation: held only for the player's own barrier, and in a pull until the measured fall
		// needs it (A1331).
		if (!HoldMitigationForBarrier(false, true) && !BigMitigationHeldInPull(DarkMindPvE) && DarkMindPvE.CanUse(out act))
		{
			return true;
		}

		// The big mitigation and Rampart, spaced, or in a pull held until the measured fall needs them (A359).
		// With that hold off nothing asks whether survival needs them, and the barrier holds them like the rest.
		if ((Service.Config.HoldBigTankMitigationInPull || !HoldMitigationForBarrier(false, true))
			&& StaggeredBigMitigation(ShadowWallPvE, ShadowedVigilPvE, out act))
		{
			return true;
		}

		// Same hold as in the area path, and for the same reason: on a group pull the barrier's
		// reward depends on the stream that Reprisal would thin. In a boss fight the condition is
		// false by the hostile count, so a tankbuster keeps its mitigation.
		if (!HoldMitigationForBarrier(false, false)
			&& ShouldSustainMitigationDebuff(StatusHelper.ReprisalStatus)
			&& ReprisalPvE.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (!HoldMitigationForBarrier(false, false) && ReprisalPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		// On another member a tankbuster is aimed at, after his own defence and the barrier on himself (concept 09,
		// "Hilfe für das Ziel eines Tankbusters"). The Balance: a tankbuster in a raid or trial almost never fails to
		// break it, and the break refunds the MP as Dark Arts.
		if (BlackestNightOnTankbusterTarget && HelpTankbusterTarget(TheBlackestNightPvE, out act))
		{
			return true;
		}

		// Behind the barrier, or where it cannot go. Without usedUp it waits for both charges: the last one is his own (A1636).
		if (OblationOnTankbusterTarget && HelpTankbusterTarget(OblationPvE, out act))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		if (IsBurst)
		{
			if (InCombat && (IsLastGCD(false, SouleaterPvE) || !CombatElapsedLessGCD(4)))
			{
				if (DeliriumPvE.CanUse(out act))
				{
					return true;
				}
			}

			if (!DeliriumPvE.EnoughLevel)
			{
				if (BloodWeaponPvE.CanUse(out act))
				{
					return true;
				}
			}
			if (InCombat && (IsLastGCD(false, HardSlashPvE) || !CombatElapsedLessGCD(3)))
			{
				if (LivingShadowPvE.CanUse(out act, skipAoeCheck: true))
				{
					return true;
				}
			}
		}

		if (CombatElapsedLessGCD(4))
		{
			return (DarksideOrMpRunsOut && EdgeOrFlood(out act)) || base.AttackAbility(nextGCD, out act);
		}

		if (CheckDarkSide && EdgeOrFlood(out act))
		{
			return true;
		}

		if (!IsMoving && SaltedEarthPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (ShadowbringerPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		// Abyssal Drain shares its recast with Carve and Spit: it goes where it out-damages it on the enemies it reaches,
		// by their tooltips (A391), its AoE count the lower bound.
		// Before Carve and Spit is learned it goes on one enemy too (A1603).
		var carve = CarveAndSpitPvE.Info.EnoughLevelAndQuest();
		if (AbyssalDrainPvE.CanUse(out act, skipAoeCheck: !carve)
			&& (!carve || ActionTooltip.AreaOutdamagesSingle(AbyssalDrainPvE.ID, AbyssalDrainPvE.Target.AffectedTargets.Length, CarveAndSpitPvE.ID)))
		{
			return true;
		}

		if (CarveAndSpitPvE.CanUse(out act))
		{
			return true;
		}

		if (InTwoMIsBurst)
		{
			if (ShadowbringerPvE.CanUse(out act, usedUp: true, skipAoeCheck: true))
			{
				return true;
			}
		}

		if (SaltAndDarknessPvE.CanUse(out act))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}
	#endregion

	#region GCD Logic
	protected override bool GeneralGCD(out IAction? act)
	{
		if (CombatElapsedLessGCD(4) && !IsLastGCD(false, SouleaterPvE) && NumberOfHostilesInRange < 2)
		{
			if (!HasDelirium && SouleaterPvE.CanUse(out act))
			{
				return true;
			}

			if (!HasDelirium && SyphonStrikePvE.CanUse(out act))
			{
				return true;
			}

			if (!HasDelirium && HardSlashPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (DisesteemPvE.CanUse(out act, skipComboCheck: true, skipAoeCheck: true))
		{
			return true;
		}

		// AOE Delirium and the area blood spender, each where it deals at least the single one on the enemies it reaches:
		// Impalement against Torcleaver, the strongest step of the Delirium combo, and Quietus against Bloodspiller - both
		// from 3 at patch 7.5 (A473).
		if (ImpalementPvE.CanUse(out act) && AreaWorthOver(ImpalementPvE, TorcleaverPvE))
		{
			return true;
		}

		if (UseBlood && QuietusPvE.CanUse(out act) && AreaWorthOver(QuietusPvE, BloodspillerPvE))
		{
			return true;
		}

		// Single Target Delirium
		if (TorcleaverPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (ComeuppancePvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (ScarletDeliriumPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (UseBlood && BloodspillerPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		//AOE
		if (StalwartSoulPvE.CanUse(out act, skipAoeCheck: true) && NumberOfHostilesInRange > 0)
		{
			return true;
		}

		// Under Delirium the single-target combo rests, so the area one stays the filler (A1619).
		if (UnleashPvE.CanUse(out act) && (HasDelirium || AreaComboPays))
		{
			return true;
		}

		//Single Target
		if (!HasDelirium && SouleaterPvE.CanUse(out act))
		{
			return true;
		}

		if (!HasDelirium && SyphonStrikePvE.CanUse(out act))
		{
			return true;
		}

		if (!HasDelirium && HardSlashPvE.CanUse(out act))
		{
			return true;
		}

		if (UnmendPvE.CanUse(out act))
		{
			return true;
		}

		return base.GeneralGCD(out act);
	}
	#endregion

	#region Extra Methods
	// Indicates whether the Dark Knight can heal using a single ability.
	public override bool CanHealSingleAbility => false;

	// How much Blood to carry into Delirium. The Balance (7.5): "entering buffs (when Delirium is
	// pressed) with 70 or less Blood Gauge will ensure that you do not overcap ... it is best to have
	// the Blood Gauge as high as possible (up to 70) when entering Delirium". The job guide gives the
	// reason: Delirium grants three stacks of Blood Weapon, each adding 10 Blood (A197).
	private const byte BloodPoolLimit = 70;

	// Determines if currently in a burst phase based on cooldowns of key abilities.
	private bool InTwoMIsBurst => BloodWeaponPvE.Cooldown.IsCoolingDown && DeliriumPvE.Cooldown.IsCoolingDown
		&& (LivingShadowPvE.EnoughLevel
			? LivingShadowPvE.Cooldown.IsCoolingDown && !LivingShadowPvE.Cooldown.ElapsedAfter(15)
			: !DeliriumPvE.Cooldown.ElapsedAfter(15));

	// Manages DarkSide ability based on several conditions.
	private bool CheckDarkSide
	{
		get
		{
			if (DarkSideEndAfterGCD(3))
			{
				return EdgeKeepsBlackestNightMp;
			}

			if ((InTwoMIsBurst && HasDarkArts) || (HasDarkArts && StatusHelper.PlayerHasStatus(true, StatusID.BlackestNight)) || (HasDarkArts && DarkSideEndAfterGCD(3)))
			{
				return true;
			}

			if (InTwoMIsBurst && SaltedEarthPvE.Cooldown.IsCoolingDown && (!ShadowbringerPvE.EnoughLevel || ShadowbringerPvE.Cooldown.CurrentCharges == 0) && CarveAndSpitPvE.Cooldown.IsCoolingDown
				&& EdgeKeepsBlackestNightMp)
			{
				return true;
			}

			return MpOverflowsNextGcd;
		}
	}
	#endregion

}