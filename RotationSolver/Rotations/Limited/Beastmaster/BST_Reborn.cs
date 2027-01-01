using System.ComponentModel;

namespace RotationSolver.Rotations.Limited.Beastmaster;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58")]
[SourceCode(Path = "main/Rotations/Limited/Beastmaster/BST_Reborn.cs")]
public sealed partial class BST_Reborn : BeastmasterRotation
{
	[RotationConfig(CombatType.PvE, Name = "First Horn")]
	private HornOrder FirstHorn { get; set; } = HornOrder.FirstBattlehorn;

	[RotationConfig(CombatType.PvE, Name = "Second Horn")]
	private HornOrder SecondHorn { get; set; } = HornOrder.SecondBattlehorn;

	[RotationConfig(CombatType.PvE, Name = "Third Horn")]
	private HornOrder ThirdHorn { get; set; } = HornOrder.ThirdBattlehorn;

	[RotationConfig(CombatType.PvE, Name = "What to use One with Nature on for the First Horn")]
	private OneWithNatureOrder HornNatureFirst { get; set; } = OneWithNatureOrder.Tempered;

	[RotationConfig(CombatType.PvE, Name = "What to use One with Nature on for the Second Horn")]
	private OneWithNatureOrder HornNatureSecond { get; set; } = OneWithNatureOrder.Tempered;

	[RotationConfig(CombatType.PvE, Name = "What to use One with Nature on for the Third Horn")]
	private OneWithNatureOrder HornNatureThird { get; set; } = OneWithNatureOrder.Borrow;

	// Concept 01, "Begleiter nach Lage" (A485): which ready horn to call is the one lever over the familiars; what each
	// horn spends One with Nature on stays the setting above. On by default: a new rule is to be tested.
	[RotationConfig(CombatType.PvE, Name = "Choose the battlehorn by the situation",
		Tooltip = "In a fight: the familiar that brings least now is called first, so an area Trick on a pack "
			+ "stays longest.\nWhile you lose health, a healing familiar comes at once.\nOff: the horn order above.")]
	private bool HornBySituation { get; set; } = true;

	// Concept 01, B5 (A522): out of combat, the familiars for the next fight. On by default, so the next pull starts with
	// horns that suit it.
	[RotationConfig(CombatType.PvE, Name = "Set the battlehorns between fights for the next one",
		Tooltip = "In a fight: out of combat, RSR puts familiars suiting the next fight on your horns: most "
			+ "damage before a pack, healers and protectors before a boss.\nOn a board's horn screen it clicks "
			+ "them in.\nOff: RSR never changes your horns.")]
	private bool HornsBetweenFights { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Capture familiars you do not have yet",
		Tooltip = "In a fight: an enemy you can befriend and do not have yet gets Capture with the last "
			+ "weaponskill whose mark lands before it falls.\nIt costs one weaponskill per attempt.\nOff: Capture "
			+ "is never used.")]
	private bool CaptureFamiliars { get; set; } = true;

	// K8 of the Crucible (concept 21, A551 to A555): the board's items that keep you and your familiar alive, and its damage
	// items.
	[RotationConfig(CombatType.PvE, Name = "Use the board's items that keep you and your familiar alive (Crucible only)",
		Tooltip = "In a fight: on a board, RSR uses the potions, cures, reraisers and protective items that keep "
			+ "you and your familiar alive, when needed.\nYour last healing item stays for you.\nOff: RSR uses "
			+ "none of these.")]
	private bool UseCrucibleSafetyItems { get; set; } = true;

	// K8 of the Crucible (concept 21, "Schaden dorthin, wo er am meisten bringt", A664).
	[RotationConfig(CombatType.PvE, Name = "Use the board's damage items and buffs: each in the fight where it does the most, all of them in the final fight (Crucible only)",
		Tooltip = "In a fight: a fang or Celestial Sand goes on a pack doing at least as much as in any fight still to "
			+ "come.\nEvery damage item and buff goes in the final fight.\nOff: RSR uses none of these.")]
	private bool UseCrucibleDamageItems { get; set; } = true;

	// K10 of the Crucible (concept 21, Campsite, A564, A661): who rests with you; resting stays your click.
	[RotationConfig(CombatType.PvE, Name = "Pick who rests with you at a Crucible campsite (Crucible only)",
		Tooltip = "In a fight: at a campsite, RSR selects who rests with you, the most wounded first; resting stays your "
			+ "click.\nIt selects only while your HP after the rest still carry the heaviest way to the next campsite; an "
			+ "unmeasured fight needs full HP.\nOff: RSR selects nobody.")]
	private bool PickCampsiteRest { get; set; } = true;

	// K10 of the Crucible (concept 21, Laden, A569): what to buy in a shop; buying stays your click.
	[RotationConfig(CombatType.PvE, Name = "Recommend what to buy in a Crucible shop (Crucible only)",
		Tooltip = "In a fight: nothing. In a board's shop, a window lists what to buy for safety first, as far "
			+ "as your tokens go; \"Buy\" buys it.\nOff: no window, RSR buys nothing.")]
	private bool RecommendCrucibleShop { get; set; } = true;

	// K13 (concept 21, "K13 – Schatz", A578): a recommendation at a treasure, where there was none.
	[RotationConfig(CombatType.PvE, Name = "Recommend what to take from a Crucible treasure or spoils",
		Tooltip = "In a fight: nothing. At a treasure, a window names the offer that adds the most safety, else "
			+ "damage; \"Take\" takes it.\nAfter a fight, it names the spoils worth taking and why.\nOff: no window, "
			+ "RSR takes nothing.")]
	private bool RecommendCrucibleTreasure { get; set; } = true;

	// K10 "Weg" (concept 21, A632): route hints for the next step, from the run's progress.
	[RotationConfig(CombatType.PvE, Name = "Recommend which way to take on a Crucible board",
		Tooltip = "In a fight: nothing. Between fights, at each fork, a window shows where every way leaves you "
			+ "and recommends the safe one that scores most.\nOff: no window.")]
	private bool RecommendCrucibleRoute { get; set; } = true;

	// K7, "Ziel des Laufs" (concept 21, A804, A806; Safe win Z28, A1060, A1062; Score Z29, A1062): three goals, chosen in
	// the team window; the team follows them. It replaces "Prefer familiars that lag
	// behind in rank" (A579, A796), whose "off" carries over as Score.
	[RotationConfig(CombatType.PvE, Name = "Goal of a Crucible run (also the three buttons of the team window)",
		Tooltip = "In a fight: nothing. Level gives the team's places to familiars below the board's cap.\nSafe win: the "
			+ "highest-scoring team at a size measured to carry on this board, with familiars below the cap only while safe."
			+ "\nScore: the size with the most points that would have won over half the board's counted runs; a risk Level and "
			+ "Safe win avoid.")]
	private CrucibleGoal CrucibleGoal { get; set; } = CrucibleGoal.Level;

	// A804: "Prefer familiars that lag behind in rank" set off carries over as the goal Score, once.
	private const string LaggingSettingBefore = "PreferLaggingFamiliars";

	// K9 of the Crucible (concept 21, A550): on by default. Without a tank the enemies attack only you, and your fall ends the
	// run; the familiar's HP are a second store, and a fallen familiar costs that familiar, not the run.
	[RotationConfig(CombatType.PvE, Name = "Use Snarl and Challenge based on your HP and your familiar's HP (Crucible only)",
		Tooltip = "Off: Snarl is never used.\nOn: Snarl gives your damage to the familiar and Challenge takes it back, based on the settings below, "
			+ "and also as soon as the familiar would fall before Challenge is ready again. If one of you has to die, it will be the familiar.\n"
			+ "The enemy walks to whoever holds it: a Snarl by the settings below waits while your target comes to you after a "
			+ "Challenge, and does not turn the enemy away out of your reach; when the familiar holds your target out of your reach "
			+ "and you come no closer, Challenge brings it to you.")]
	private bool FamiliarTankSwap { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "Only use Snarl and Challenge on Last Horn", Parent = nameof(FamiliarTankSwap),
		Tooltip = "On: Snarl by the settings below only on the last horn. On every horn Snarl comes when your HP are at the floor or "
			+ "would fall to it before Snarl is ready again, and when an enemy is about to blow up; Challenge as soon as the familiar "
			+ "would fall and you would not - a fallen familiar misses every fight left on the board -, and to bring your target to "
			+ "you when the familiar holds it out of your reach. On the other horns you then hold that target until it dies, so it "
			+ "is brought only while your HP carry that.")]
	private bool LasthornOnly { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "How to decide who takes damage", Parent = nameof(FamiliarTankSwap))]
	private TankSwapMode TankSwap { get; set; } = TankSwapMode.Thresholds;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Snarl when familiar HP is at or above", Parent = nameof(TankSwap), ParentValue = ThresholdsDescription)]
	private float SnarlFamiliarHp { get; set; } = 0.7f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Challenge when familiar HP is at or below", Parent = nameof(TankSwap), ParentValue = ThresholdsDescription)]
	private float ChallengeFamiliarHp { get; set; } = 0.3f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Challenge when your HP is this much higher than the familiar's", Parent = nameof(TankSwap), ParentValue = DynamicDescription,
		Tooltip = "The familiar takes damage while its HP is at or above yours. Once your HP is higher than the familiar's by this much, Challenge takes the damage back. Higher values mean fewer swaps.")]
	private float DynamicSwapMargin { get; set; } = 0.2f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Your HP floor: at or below this the familiar takes all damage, even if it dies", Parent = nameof(FamiliarTankSwap))]
	private float PlayerHpFloor { get; set; } = 0.3f;

	private const string ThresholdsDescription = "Familiar HP thresholds";
	private const string DynamicDescription = "Dynamic (compare your HP and the familiar's HP)";

	public enum TankSwapMode : byte
	{
		[Description(ThresholdsDescription)]
		Thresholds,

		[Description(DynamicDescription)]
		Dynamic,
	}

	#region Countdown logic
	// Defines logic for actions to take during the countdown before combat starts.
	protected override IAction? CountDownAction(float remainTime)
	{

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region Emergency Logic
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		// B2: in danger the barrier Borrow left you goes up at once, not only for an announced hit.
		if (HornBySituation && InCombat && InDanger && ScaleskinReaches && ScaleskinPvE.CanUse(out act))
		{
			TraceHorn("Scaleskin: you are in danger, magic hits you");
			return true;
		}

		// B2: in danger, a familiar that neither heals nor protects you leaves for a ready one that does; with no healer alive
		// also while without healing you would fall before the enemies, for one whose Trick heals (A642) - the danger in
		// its course, not only once your forecast health is under the line.
		// Not while Snarl has the familiar taking your damage (Crucible): then it is the one sparing you.
		HornOrder? swapTo = null;
		var why = "you are in danger";
		var brings = "heals, protects or stops your attackers";
		if (HornBySituation && InCombat && ActiveBattlehorn != 0 && !StillSafe((HornOrder)ActiveBattlehorn)
			&& !StatusHelper.PlayerHasStatus(false, StatusID.Covered_2413))
		{
			if (InDanger && FirstSafeReadyHorn() is { } ready)
			{
				swapTo = ready;
			}
			else if (InDanger && KeptOn((HornOrder)ActiveBattlehorn) == HornKept.Neither && FirstPartlyWardingHorn() is { } weaker)
			{
				swapTo = weaker;
				brings = "keeps off a part of the damage";
			}
			// Not in danger yet, so the familiar out first spends its One with Nature - unless its Release is the retreat -, and
			// stays until the healing one can follow (B6): sent off while the player runs, he would stand without either.
			else if ((!WaitsForNature(NatureNow)
					|| (ReleaseRetreatsFamiliar && EffectiveNature((HornOrder)ActiveBattlehorn) == OneWithNatureOrder.Tempered))
				&& HealingHornWhileFalling(out var fallsIn) is { } healing && ReliefCanFollow())
			{
				swapTo = healing;
				why = $"without healing you fall in {fallsIn:F1} s, before the enemies";
			}
		}

		if (swapTo is { } safe)
		{
			// A624: a familiar that retreats with its own Release (Final Sting) leaves with it - the same retreat, twice the
			// potency of Parting Blow, and Lingering Vantage for the next one.
			if (ReleaseRetreatsFamiliar && HasOneWithNature
				&& EffectiveNature((HornOrder)ActiveBattlehorn) == OneWithNatureOrder.Tempered && TemperedReleaseNow(out act))
			{
				TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) leaves by its Release: {why}, {safe}"
					+ $" ({PetOnHorn(safe)}) {brings}");
				return true;
			}

			if (PartingBlowPvE.CanUse(out act))
			{
				TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) leaves by Parting Blow: {why}, {safe}"
					+ $" ({PetOnHorn(safe)}) {brings}");
				return true;
			}
		}

		// A1238: a healing Trick owed in danger goes before the axes, and before the call below what the enemy sets the time of.
		if (InCombat && (HealingTrickNow(out act) || LeaveBeforePoison(out act) || BeforeTheCall(out act)))
		{
			return true;
		}

		// A800 (concept 01, B6 "Vorrang des Rufs"): with no familiar out, the next horn's call goes before the abilities for
		// damage and TP - Rally and Gale Axe took its window, and the next familiar came a GCD later (3.4 s against 0.9 s).
		if (InCombat && CallNextHornNow(out act))
		{
			return true;
		}

		if (InCombat && FamiliarTankSwap)
		{
			// A1021, A1236 (concept 21, K9): on an earlier horn only what has to be - Snarl when you would fall or an enemy
			// blows up, Challenge when the familiar would, the pull of your target; the swap by the settings on the last horn.
			if (FamiliarTankSwapAbility(LasthornOnly && !OnLastHorn, out act))
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	#endregion

	#region oGCD Logic
	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		// Concept 01, "Die Rotation als Ganzes: Wohin die TP gehen" (A1533): first, because a heart stands only for seconds -
		// behind what protects you or stops your attackers, which the axes and the wait for a heart would delay (A1747).
		if (ProtectBeforeTP(out act)
			|| (FrozenTrickOwed && TrickFirst("freezing", "enemies in Deep Freeze take more from it", out act))
			|| SpendTP(out act))
		{
			return true;
		}

		// W5 (concept 01, A524, A525): Shield Charge on a pack before the actions that come back within seconds - 300 on
		// every enemy within 6 y of the target, on a 60 s recast; within 3 y, on the enemy in
		// the middle of the pack, so it reaches the most. One charge stays for the way to the next pack (A1529). On one
		// enemy it stays last.
		if (ShieldChargeFree
			&& ShieldChargePvE.CanUse(out act, usedUp: true)
			&& ShieldChargePvE.Target.AffectedTargets is { Length: > 1 } hit)
		{
			TraceHorn($"Shield Charge on {ShieldChargePvE.Target.Target?.Name}: {hit.Length} enemies in its reach, {ShieldChargePvE.Cooldown.CurrentCharges} of {ShieldChargePvE.Cooldown.MaxCharges} charges{(ShieldChargeWayFollows ? string.Empty : ", no way follows")}");
			return true;
		}

		WatchChargeHeld();

		// B0: what the active horn spends One with Nature on, as far as the player has it.
		var nature = NatureNow;
		// R1 (concept 01, A488): a Release after which the familiar leaves (Wespe's Final Sting) waits for a familiar to
		// take its place; the horn of the familiar out starts its 90 s only with the retreat.
		// C3 (A491, A1747): a Release that deals damage over time to the party (Hypodermic Hustle) waits while you or a member
		// it reaches are in danger.
		// A530: and one after which the familiar leaves waits while it covers you after Snarl, as Parting Blow does below.
		// A624: in a board's final fight it goes before the pack falls when no other familiar could follow before then -
		// held, it was lost, and after the final fight no horn is needed. A1261: as late as the longest Release of this
		// session took to come, plus a GCD - the familiar fights until then; at once while none has been measured.
		var releaseBeforeFall = ReleaseRetreatsFamiliar && RetreatBeforeFall(atOnceUnmeasured: true);
		if (nature == OneWithNatureOrder.Tempered
			&& (!ReleaseRetreatsFamiliar
				|| (((ReplacementHornReady && ReliefCanFollow()) || releaseBeforeFall) && !IsCoveredByFamiliar))
			&& !(HornBySituation && ReleaseHurtsPartyFamiliar && AnyoneInReleaseInDanger) && TemperedReleaseNow(out act))
		{
			if (releaseBeforeFall && !ReplacementHornReady)
			{
				TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) releases before the pack falls in "
					+ $"{DataCenter.PackTimeToKill:F1} s: no other horn is back before then, and the board ends with this fight");
			}

			return true;
		}

		if (nature == OneWithNatureOrder.Borrow)
		{
			if (BorrowPvE.CanUse(out act))
			{
				return true;
			}
		}

		// B0: Parting Blow waits only for the use the horn spends One with Nature on - none on "Neither", none for an
		// action the player has not got. B2: a familiar whose Trick heals you is not sent off while the danger lasts.
		var waitsForNature = WaitsForNature(nature);
		// A1748: nor one whose Trick hits enemies in Deep Freeze harder while they stand in it.
		var keepForDanger = HealingTrickOwed || StoppingTrickOwed || FrozenTrickOwed;

		// A530: a familiar that covers you after Snarl (Crucible) is not sent off for the cycle - it is taking the damage
		// meant for you, and there the enemy attacks only you. The cover ends with its time, Challenge, or its fall.
		var keepForCover = ActiveBattlehorn != 0 && IsCoveredByFamiliar;
		if (!keepForCover)
		{
			_coverHoldTraced = false;
		}
		else if (!_coverHoldTraced && ReplacementHornReady && !waitsForNature && !keepForDanger)
		{
			_coverHoldTraced = true;
			TraceHorn($"{(HornOrder)ActiveBattlehorn} ({CurrentPet}) stays: it covers you after Snarl, Parting Blow waits");
		}

		if (!waitsForNature && !keepForDanger && !keepForCover)
		{
			// R1: only with another horn's familiar ready to follow - not the horn of the familiar out.
			// B6 (A708): only when the familiar to follow can be called as soon as this one is gone.
			// A1749: in a board's final fight also without one, in the last seconds before the pack falls.
			if ((ReplacementHornReady && ((!IsLastAction(true, TrickPvE) && TrickPvE.Cooldown.HasOneCharge) || !TrickPvE.EnoughLevel)
				&& ReliefCanFollow()) || (!IsLastAction(true, TrickPvE) && RetreatBeforeFall(atOnceUnmeasured: false)))
			{
				if (PartingBlowPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (ShieldChargeFree && ShieldChargePvE.CanUse(out act, usedUp: CurrentPet != BeastmasterPet.None))
		{
			return true;
		}

		if (!SoulCrushKept && SoulCrushPvE.CanUse(out act))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		// The Beast Mode actions that protect (concept 01, "Bestienkönnen nach Borgen"): Beastskin once it meets a hit
		// (A1232), and Seedsower once the enemies are there, which lowers the damage of the enemies it reaches and poisons
		// them. Seedsower stood last among the attacks and rarely found a slot; B2 and B5 count a Seedkin familiar on a
		// Borrow horn as protection (A524).
		if (InCombat)
		{
			if (BeastskinReaches && BeastskinPvE.CanUse(out act))
			{
				return true;
			}

			if (SeedsowerReaches && SeedsowerPvE.CanUse(out act))
			{
				return true;
			}
		}

		// Status 2552 rides with the Bone Knight's Directional Parry in the first fight of the first board: attacks from
		// its front deal 0 (A734), and Snarl turns it to the familiar (concept 21, K9 rule 3). Bound like every Snarl: the
		// switch and its text ("Off: Snarl is never used"), the limit to the last horn, and K11's spare for the
		// final fight unless your HP are at the floor. A582: not on a familiar that is leaving.
		if (InCombat && !FamiliarLeaving && FamiliarTankSwap && (!LasthornOnly || OnLastHorn) && Familiar is { } snarlFamiliar
			&& Player != null && !SparedForFinal(snarlFamiliar, Player.GetHealthRatio() <= PlayerHpFloor))
		{
			if (SnarlPvE.CanUse(out act))
			{
				if (EnmityNoteDue(EnmityNote.Status, SnarlPvE.Target.Target?.GameObjectId ?? 0))
				{
					DefenseTrace.Line($"Snarl: {SnarlPvE.Target.Target?.Name} carries status 2552 (first fight of the first board)");
				}

				SnarlChosen(SnarlPvE.Target.Target);
				return true;
			}
		}

		if (CallNextHornNow(out act))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat && ScaleskinReaches)
		{
			if (ScaleskinPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat && ScaleskinReaches)
		{
			if (ScaleskinPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	protected override bool DispelAbility(IAction nextGCD, out IAction? act)
	{
		if (ScouringAshPvE.CanUse(out act))
		{
			return true;
		}

		return base.DispelAbility(nextGCD, out act);
	}

	protected override bool AntiKnockbackAbility(IAction nextGCD, out IAction? act)
	{
		if (VileskinPvE.CanUse(out act))
		{
			return true;
		}

		return base.AntiKnockbackAbility(nextGCD, out act);
	}

	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{

		return base.MoveForwardAbility(nextGCD, out act);
	}
	#endregion


	#region GCD Logic
	protected override bool MoveForwardGCD(out IAction? act)
	{

		return base.MoveForwardGCD(out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		TraceState();

		// A1, A2 (concept 01, A487, A525, A527): Capture first, on the last weaponskill whose mark is sure to arrive before
		// a familiar you lack falls. Out of combat only on the enemy RSR attacks anyway, so it pulls no other: trash that
		// falls within a weaponskill is marked with the pull.
		if (CaptureFamiliars && CaptureOwed(out act)
			&& (InCombat || (CurrentTarget is { } attacked && CapturePvE.Target.Target?.GameObjectId == attacked.GameObjectId)))
		{
			var why = string.Empty;
			if (CapturePvE.Target.Target is { } marked)
			{
				CaptureAimed(marked);
				why = marked.HasStatus(true, StatusID.InterestCaptured)
					? $"second Capture on the marked, it holds {marked.GetHealthRatio():P1}"
					: CaptureNow(marked, out var due) ? due : string.Empty;
			}

			// A530: the choice repeats every frame until the weaponskill goes and its figures move with it; one line per
			// enemy and weaponskill, not one per frame.
			var chosen = CapturePvE.Target.Target?.GameObjectId ?? 0;
			var now = DateTime.UtcNow;
			if (chosen != _captureTracedId || (now - _captureTracedAt).TotalSeconds >= DataCenter.DefaultGCDTotal)
			{
				_captureTracedId = chosen;
				_captureTracedAt = now;
				TraceHorn($"Capture on {CapturePvE.Target.Target?.Name} ({CapturableFamiliar(CapturePvE.Target.Target)}): "
					+ $"a familiar you do not have; waiting a weaponskill could let it fall before that mark arrives - {why} "
					+ $"(landing {CaptureLanding:F2} s)");
			}

			return true;
		}

		if (QuellingWavePvE.CanUse(out act))
		{
			return true;
		}

		// A558: on a board, before the axes when the target's water weakness makes it worth more than the combo's mean step.
		if (QuellingWavePvE.CanUse(out act, skipTargetStatusNeedCheck: true) && WaveBeatsCombo(QuellingWavePvE.Target.Target))
		{
			return true;
		}

		if (ShieldsplitterPvE.CanUse(out act))
		{
			return true;
		}
		if (AxebladeBitePvE.CanUse(out act))
		{
			return true;
		}
		if (SmashAxePvE.CanUse(out act))
		{
			return true;
		}

		// A558: as damage when no axe reaches the target - Quelling Wave reaches 30 yalms, the axes are melee; in melee it
		// would cost about 70 potency against the combo's mean step.
		if (QuellingWavePvE.CanUse(out act, skipTargetStatusNeedCheck: true))
		{
			return true;
		}
		return base.GeneralGCD(out act);
	}
	#endregion
}