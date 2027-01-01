namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 21, K6 and K11: what a familiar brings on a horn before the next fight, and the only Soulkin familiar the
/// reserve keeps for a later fight with an interrupt (A643, A1215).
/// </summary>
public sealed partial class BST_Reborn
{
	// What `pet` brings on `horn` before the next fight: whether it heals or protects you there (a stopping Release only
	// before a pack, C1); whether it is the kind that covers that fight best - its Trick heals before a boss, its Tempered
	// Release stops a pack; the damage of its Trick and, on a horn that spends One with Nature on it, its Tempered Release,
	// each its potency times the enemies its area reaches.
	private HornOption Option(BeastmasterPet pet, HornOrder horn, bool boss, int pack, CrucibleBoard.Enemy[]? battle = null,
		uint battleRow = 0)
	{
		if (FamiliarOf(pet) is not { } familiar)
		{
			return new HornOption(pet, false, false, 0f, false);
		}

		var nature = EffectiveNature(horn);
		var stops = !boss && familiar.ReleaseStops && familiar.ReleaseRadius > 0f && OpenToStop(familiar, battle);
		// A1747: a stopping Trick counts only in the rank below what protects - it has landed on no kind of an enemy still to
		// come - and only with the familiar TP for it, which a board takes before each fight.
		var trickStops = !boss && familiar.TrickStops && familiar.TrickRadius > 0f && !IsInCrucible && Presses(TrickPvE) && TrickComesAtOnce;
		var safe = SafeBy(familiar, nature, stops, trickStops: false, releaseComes: true, borrowComes: true);
		// K5 stages 2 and 3 (A644, A1239, A1242): a Release that lowers the enemies' accuracy by a stated figure, where none
		// resists Blind, or that takes a share off an element one of them strikes with, fills a required place only where none
		// that heals or protects does.
		var partly = !safe && (trickStops || (nature == OneWithNatureOrder.Tempered
			&& ((familiar.ReleaseLowersAccuracy && OpenTo(battle, CrucibleBoard.Ailment.Blind)) || WardsElementOf(familiar, battle))));
		var trickHeals = familiar.TrickHeals && TrickPvE.Info.EnoughLevelAndQuest();
		var fitting = safe && (boss ? trickHeals : stops && nature == OneWithNatureOrder.Tempered);
		var damage = TrickPvE.Info.EnoughLevelAndQuest()
			? (familiar.TrickPotency > 0f ? familiar.TrickPotency : 1f) * Hits(familiar.TrickRadius, boss, pack)
			: 0f;
		if (nature == OneWithNatureOrder.Tempered)
		{
			damage += familiar.ReleasePotency * Hits(familiar.ReleaseRadius, boss, pack);
		}

		// K6: on a board, the weakness bonus on the share of the familiar's damage whose source strikes each enemy's weakness,
		// over the battle's enemies (K1 over every source, A586).
		if (battle is { Length: > 0 })
		{
			var weak = 0f;
			foreach (var enemy in battle)
			{
				weak += WeakShare(familiar, enemy.Weakness, nature == OneWithNatureOrder.Tempered);
			}

			damage *= 1f + (CrucibleBoard.WeaknessBonus * weak / battle.Length);
		}

		// K4 (A587, A1215): a Soulkin familiar on a horn that spends One with Nature on Borrow brings Soul Crush, which
		// interrupts - worth it before a battle with an interrupt, learned or named by BossModReborn.
		var interrupts = nature == OneWithNatureOrder.Borrow && KinOf(pet) == BeastmasterKinType.Soulkin
			&& CrucibleBoard.CastsInterruptibly(battleRow);
		return new HornOption(pet, safe, fitting, damage, trickHeals, Interrupts: interrupts, WardsPartly: partly);
	}

	// The enemies an action reaches in the next fight: one for a single target or a boss, else the target and the measured
	// share of the others (A1260).
	private static float Hits(float radius, bool boss, int pack)
	{
		return radius <= 0f || boss ? 1f : 1f + ((pack - 1) * FamiliarAreas.ShareOfOthers(radius));
	}

	// A681 (concept 01, B5 "Rückzug vor dem nächsten Kampf"): a familiar left out after a fight without One with Nature goes
	// by Away out of combat - a retreat there costs no recast - and the call out of combat brings the next one with it, so
	// the next pull opens with a Release or Borrow instead of a Parting Blow and B5 sets all three horns. Not for the
	// familiar of your Kinship (it stands still while that one is out, and a new call of its horn takes it); where a call
	// gives no One with Nature, only for a familiar that heals before a boss (GivesWayToHealer). RSR measures the command itself: a familiar still out a GCD after it ends it for the
	// session.
	private static bool _awayFailed;
	private byte _awayHorn;
	private DateTime _awaySentAt;

	/// <summary>
	/// Sends the active familiar away with the Away pet command out of combat, so a horn can call one with One with
	/// Nature or, before Battlehorn Mastery, a healing one before a boss. Checks within a GCD that it left and stops
	/// for the session if not.
	/// </summary>
	private void RetreatBeforeNextFight()
	{
		if (InCombat)
		{
			_awayForHealer = false;
		}

		if (_awayHorn != 0)
		{
			if (ActiveBattlehorn != _awayHorn)
			{
				TraceHorn($"beastmaster: Away retreated the familiar of {(HornOrder)_awayHorn} after {(DateTime.UtcNow - _awaySentAt).TotalSeconds:F2} s");
				_awayHorn = 0;
			}
			else if (InCombat)
			{
				// A pull right after the command: the fight, not the command, may have kept the familiar; no verdict.
				_awayHorn = 0;
			}
			else if ((DateTime.UtcNow - _awaySentAt).TotalSeconds >= DataCenter.DefaultGCDTotal)
			{
				_awayFailed = true;
				DefenseTrace.Line($"beastmaster: Away did not retreat {CurrentPet} ({(HornOrder)_awayHorn}) within a GCD - RSR does not send it again this session; it leaves by Parting Blow at the next pull");
				_awayHorn = 0;
			}

			return;
		}

		// A683: not on a board - its horn screen sets the horns before every fight and the familiar out goes with it.
		if (_awayFailed || !DataCenter.State || InCombat || IsInCrucible || ActiveBattlehorn == 0 || HasOneWithNature
			|| ActiveBattlehorn == KinshipBattlehorn || BattlehornAssignmentPending
			|| Player is not { IsDead: false } player || player.IsCasting)
		{
			return;
		}

		var forHealer = !BattlehornMasteryTrait.EnoughLevel;
		if (forHealer && !GivesWayToHealer())
		{
			return;
		}

		var status = AwayStatus;
		if (status != 0)
		{
			if (_awayRefusals.Add(status))
			{
				DefenseTrace.Line($"beastmaster: the game refuses Away (status {status}) - {CurrentPet} stays out until Parting Blow at the next pull");
			}

			return;
		}

		if (SendAway())
		{
			_awayHorn = ActiveBattlehorn;
			_awaySentAt = DateTime.UtcNow;
			_awayForHealer = forHealer;
			TraceHorn($"{(HornOrder)_awayHorn} ({CurrentPet}) retreats before the next fight (Away): "
				+ (forHealer ? "a boss comes and a familiar whose Trick heals takes its place"
					: "it has no One with Nature, a call out of combat brings it and costs no recast"));
		}
	}

	// W1 (concept 01, A1261): a horn's 1 s cast may run into the next GCD. The familiar out deals more per second than the
	// player's GCDs, so the GCD pushed back by up to half a second costs less than a familiar up to 1.6 s later.
	private bool CallNextHornNow(out IAction? act)
	{
		var clipping = IBaseAction.IgnoreClipping;
		IBaseAction.IgnoreClipping = true;
		try
		{
			return CallNextHorn(out act);
		}
		finally
		{
			IBaseAction.IgnoreClipping = clipping;
		}
	}

	// The call of the next horn while no familiar is out - by the situation (B1 to B5), else in horn order.
	private bool CallNextHorn(out IAction? act)
	{
		act = null;
		// B5: while an assignment waits for the server, no horn is called, so a call never brings the familiar it replaces.
		var assigning = BattlehornAssignmentPending;
		var waits = false;
		if (ActiveBattlehorn == 0 && !assigning && HornBySituation && SituationalHorn(out act, out waits))
		{
			return true;
		}

		if (ActiveBattlehorn == 0 && !assigning && !waits)
		{
			act = null;

			if (FirstHorn switch
			{
				HornOrder.FirstBattlehorn => FirstBattlehornPvE.CanUse(out act),
				HornOrder.SecondBattlehorn => SecondBattlehornPvE.CanUse(out act),
				HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.CanUse(out act),
				_ => false,
			})
			{
				return true;
			}

			if (SecondHorn switch
			{
				HornOrder.FirstBattlehorn => FirstBattlehornPvE.CanUse(out act),
				HornOrder.SecondBattlehorn => SecondBattlehornPvE.CanUse(out act),
				HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.CanUse(out act),
				_ => false,
			})
			{
				return true;
			}

			if (ThirdHorn switch
			{
				HornOrder.FirstBattlehorn => FirstBattlehornPvE.CanUse(out act),
				HornOrder.SecondBattlehorn => SecondBattlehornPvE.CanUse(out act),
				HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.CanUse(out act),
				_ => false,
			})
			{
				return true;
			}

			// Horn order fallback if the above fails for some reason
			if (FirstBattlehornPvE.CanUse(out act))
			{
				return true;
			}

			if (SecondBattlehornPvE.CanUse(out act))
			{
				return true;
			}

			if (ThirdBattlehornPvE.CanUse(out act))
			{
				return true;
			}
		}

		return false;
	}

	// `waits`: no horn at all for now, unlike a false without it, which leaves the call to the configured order (A1536).
	/// <summary>
	/// Calls the horn the situation asks for: in danger one that heals or protects, then one whose Release stops a pack
	/// coming at you, one that heals while you would fall first, one that hits the weakness of enemies that came; else
	/// the familiar whose Trick brings least, so the best stays last - with the familiar TP for a Trick in the gauge
	/// the one whose Trick brings most. `waits`: no horn at all for now, unlike a false without it, which leaves the
	/// call to the configured order (A1536).
	/// </summary>
	private bool SituationalHorn(out IAction? act, out bool waits)
	{
		act = null;
		waits = false;
		HornOrder? chosen = null;
		var why = string.Empty;
		// B2 (A636): the danger counts before the pull too - on a board your HP does not return between fights.
		if (InDanger && FirstSafeReadyHorn() is { } safe)
		{
			chosen = safe;
			why = DangerReason;
		}
		else if (InDanger && SafeHornReadyWithin(DataCenter.DefaultGCDTotal))
		{
			// A636: one that heals or protects is back within a GCD - another called now would be sent off for it at once,
			// its horn spent for a second.
			waits = true;
			return false;
		}
		else if (InDanger && FirstPartlyWardingHorn() is { } weaker)
		{
			chosen = weaker;
			why = PartlyReason;
		}
		else if (InCombat && FirstPackStopperReadyHorn() is { } stopper)
		{
			// C1 at the pull (A542): a pack comes at you and nobody holds it; the familiar whose Release stops it comes
			// first, before any danger, while its Release still finds the pack fresh and no other Release has taken the
			// shared recast. On 04.11.2026 the Raptor came first by the configured order, its Release went for damage, and
			// War Cry lay in the recast when the danger came 1.5 s later.
			chosen = stopper;
			why = "a pack comes at you and nobody holds it, its Release stops it";
		}
		else if (InCombat && HealingHornWhileFalling(out var fallsIn) is { } healing)
		{
			// B2 (A639): one healing familiar follows another - B3 below would put it last at equal value, after a short
			// stint of another familiar without healing.
			chosen = healing;
			why = $"without healing you fall in {fallsIn:F1} s, before the enemies; its Trick heals";
		}
		else if (InCombat && FirstHornForEnemiesThatCame() is { } came)
		{
			// K2 (concept 21, A548): enemies that came later are here, and a ready familiar hits their weakness.
			chosen = came;
			why = "enemies that came later are weak to it";
		}
		else
		{
			var ready = 0;
			var hasTrick = TrickPvE.Info.EnoughLevelAndQuest();

			// A1748: with the TP for a Trick in the gauge, which all familiars share, the strongest Trick comes first - a short
			// fight holds one Trick, and it belongs to the familiar out.
			var strongestFirst = hasTrick && PetTPCount >= TrickTPNeed;
			var bestValue = strongestFirst ? float.MinValue : float.MaxValue;
			var bestKept = HornKept.Healing;

			// K2 (A548): a familiar that hits only enemies still to come waits for them, while another horn is ready.
			var anotherReady = false;
			foreach (var horn in ConfiguredHornOrder())
			{
				if (HornReady(horn) && FamiliarOf(PetOnHorn(horn)) is { } candidate && !HitsOnlyEnemiesToCome(candidate))
				{
					anotherReady = true;
					break;
				}
			}

			foreach (var horn in ConfiguredHornOrder())
			{
				if (!HornReady(horn) || PetOnHorn(horn) == BeastmasterPet.None)
				{
					continue;
				}

				if (FamiliarOf(PetOnHorn(horn)) is not { } familiar)
				{
					return false;
				}

				if (anotherReady && HitsOnlyEnemiesToCome(familiar))
				{
					continue;
				}

				ready++;
				// Before the player has Trick no familiar brings one: all alike, the configured order decides.
				var value = hasTrick ? TrickValue(familiar, AttackTarget, EffectiveNature(horn) == OneWithNatureOrder.Tempered) : 0f;
				var kept = KeptOn(horn);
				if ((strongestFirst ? value > bestValue : value < bestValue) || (value == bestValue && kept < bestKept))
				{
					bestValue = value;
					bestKept = kept;
					chosen = horn;
				}
			}

			why = ready <= 1 ? "the only horn ready"
				: strongestFirst ? $"familiar TP {PetTPCount} are ready and its Trick brings most here ({bestValue:F0})"
				: $"its Trick brings least here ({bestValue:F0}), the best stays last";
		}

		if (chosen is not { } call)
		{
			return false;
		}

		var pressed = call switch
		{
			HornOrder.FirstBattlehorn => FirstBattlehornPvE.CanUse(out act),
			HornOrder.SecondBattlehorn => SecondBattlehornPvE.CanUse(out act),
			HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.CanUse(out act),
			_ => false,
		};
		if (pressed)
		{
			TraceHorn($"{call} ({PetOnHorn(call)}) called: {why}");
		}

		return pressed;
	}

	// A1260: below the level at which a call gives One with Nature, a familiar out goes only for its horn: a boss comes, its
	// Trick does not heal, and another of yours has one that does. Once between two fights.
	private bool _awayForHealer;

	/// <summary>
	/// True when the next enemy is a boss, the current familiar's Trick does not heal and an unlocked familiar has one
	/// that does. Needs horn changes between fights to be on and Trick learned; false after such a retreat until combat
	/// starts.
	/// </summary>
	private bool GivesWayToHealer()
	{
		if (_awayForHealer || !HornsBetweenFights || NextEnemy() is not { } next || !next.IsBossFromIcon()
			|| !TrickPvE.Info.EnoughLevelAndQuest() || FamiliarOf(CurrentPet) is not { TrickHeals: false })
		{
			return false;
		}

		foreach (var pet in Pets)
		{
			if (pet != BeastmasterPet.None && FamiliarUnlocked(pet) == true && FamiliarOf(pet) is { TrickHeals: true })
			{
				return true;
			}
		}

		return false;
	}

	// K11 (concept 21, "Der einzige Unterbrecher für einen späteren Kampf", A643, A1215): the only Soulkin familiar of the
	// living team and its HP, when a horn spends One with Nature on Borrow, the battle about to start has no interrupt
	// and a battle still reachable on the board has one (all the board's battles while its ways are unread) - with what a
	// use costs in the dearest of those: its learned loss, unmeasured `unmeasured`; else null.
	private (BeastmasterPet Pet, uint Hp, uint Need)? SoleInterrupterAhead(uint board,
		List<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)> candidates, uint battle, uint unmeasured)
	{
		if (CrucibleBoard.CastsInterruptibly(battle))
		{
			return null;
		}

		var borrowHorn = false;
		foreach (var horn in Horns)
		{
			borrowHorn |= EffectiveNature(horn) == OneWithNatureOrder.Borrow;
		}

		(BeastmasterPet Pet, uint Hp)? soul = null;
		foreach (var candidate in candidates)
		{
			if (KinOf(candidate.Pet) == BeastmasterKinType.Soulkin)
			{
				if (soul != null)
				{
					return null;
				}

				soul = (candidate.Pet, candidate.Hp);
			}
		}

		if (soul == null || !borrowHorn)
		{
			return null;
		}

		IEnumerable<uint> ahead = CrucibleRoute.BattlesAhead() is { } reachable ? reachable : CrucibleBoard.FightsOfBoard(board);
		var need = 0u;
		var found = false;
		foreach (var later in ahead)
		{
			if (later != battle && CrucibleBoard.CastsInterruptibly(later))
			{
				found = true;
				need = Math.Max(need, CrucibleBoard.UseLossIn(later) ?? unmeasured);
			}
		}

		return found ? (soul.Value.Pet, soul.Value.Hp, need) : null;
	}

	// K6, K14 (A662): a familiar as the horn choice weighs it on a board - its share of HP, synced rank, whether its HP
	// outlast the largest loss of a use on this board, and its feed: damage times its feed's pace (damage dealt, haste,
	// critical hit rate; A830), the loss times (1 - its Damage Taken). The same for the battle about to start and for the
	// final fight's plan.
	private HornOption BoardOption(BeastmasterPet pet, HornOrder horn, bool boss, int pack, CrucibleBoard.Enemy[] enemies,
		uint hp, uint full, int rank, uint battle = 0)
	{
		var (dealt, taken) = FeedFactors(pet);
		var option = Option(pet, horn, boss, pack, enemies, battle);
		return option with
		{
			// K16 (A711, A1225): the part of the estimate its Trick and Release carry corrected by the familiar's measured
			// damage per potency in this fight against what the estimate expects of those two, over the same ratio of the
			// others measured there; its auto-attack and Parting Blow keep the estimate.
			Damage = option.Damage * dealt * Corrected(MeasuredPart(pet, horn, enemies),
				CrucibleBoard.FamiliarHitFactor(battle, pet, familiar => ExpectedPerPotency(familiar, enemies))),
			Health = hp / (float)full,
			Rank = rank,
			Lasts = LossPerUse(battle) is var loss && (loss == 0u || hp > loss * taken),
		};
	}

	// K16 (A711, A1225): the factor the estimate lays on the potency of a familiar's measured sources, Trick and Release,
	// against these enemies - the weakness bonus on the share of those two that strikes each enemy's weakness; the
	// auto-attack is not measured per potency and stays out of it.
	private static float ExpectedPerPotency(BeastmasterPet pet, CrucibleBoard.Enemy[] enemies)
	{
		if (FamiliarOf(pet) is not { } familiar || enemies.Length == 0)
		{
			return 1f;
		}

		var weak = 0f;
		foreach (var enemy in enemies)
		{
			weak += WeakShare(familiar, enemy.Weakness, true, measured: true);
		}

		return 1f + (CrucibleBoard.WeaknessBonus * weak / enemies.Length);
	}

	// K16 (A1225): the share of a familiar's estimated damage on this horn that its Trick and Release carry - their shares
	// of familiar damage with the bonus of the weakness they strike, over all its sources with theirs (K1); 1 while the
	// shares are unknown or there are no enemies to weigh.
	private float MeasuredPart(BeastmasterPet pet, HornOrder horn, CrucibleBoard.Enemy[] enemies)
	{
		var shares = CrucibleBoard.FamiliarDamageShares;
		var release = EffectiveNature(horn) == OneWithNatureOrder.Tempered;
		var measured = shares.Trick + (release ? shares.Release : 0f);
		var all = measured + shares.Auto + shares.Parting;
		if (FamiliarOf(pet) is not { } familiar || enemies.Length == 0 || measured <= 0f || all <= 0f)
		{
			return 1f;
		}

		float weakMeasured = 0f, weakAll = 0f;
		foreach (var enemy in enemies)
		{
			weakMeasured += WeakShare(familiar, enemy.Weakness, release, measured: true);
			weakAll += WeakShare(familiar, enemy.Weakness, release);
		}

		var bonus = CrucibleBoard.WeaknessBonus;
		return measured * (1f + (bonus * weakMeasured / enemies.Length)) / (all * (1f + (bonus * weakAll / enemies.Length)));
	}

	// K16 (A1225): the estimate with the measured factor on the part its measured sources carry, the rest as estimated.
	/// <summary>
	/// Returns the factor on a familiar's estimated damage: the measured factor on the part its measured sources carry,
	/// 1 on the rest.
	/// </summary>
	private static float Corrected(float part, float factor) => (part * factor) + 1f - part;

	/// <summary>
	/// B5 "Wie viel Sicherheit" (A1749): how many of the three horns hold a familiar that heals or protects before the next
	/// fight - two before a boss, one while a healer of the party lives, as a healing Trick heals only you and the healer
	/// does so already; one more after a danger in this area.
	/// </summary>
	private int SafeFamiliarsWanted(bool boss)
	{
		var wanted = boss ? BossSafeFamiliars : 0;
		if (wanted > 0 && DataCenter.AnyLivingHealer(excludeSelf: true))
		{
			wanted--;
		}

		return _dangerInArea ? wanted + 1 : wanted;
	}

	/// <summary>
	/// Whether the familiar out may leave without a successor (A624, A1749): in a board's final fight, where no other horn is
	/// back before the pack falls and no later fight needs this one, as late as the longest Release of this session took to
	/// come, plus a GCD. <paramref name="atOnceUnmeasured"/>: at once while none has been measured.
	/// </summary>
	private bool RetreatBeforeFall(bool atOnceUnmeasured)
	{
		if (!InCombat || !IsInCrucible || !CrucibleBoard.IsFinalFight || !DataCenter.IsPackTimeToKillKnown
			|| ReplacementHornReadyWithin(DataCenter.PackTimeToKill))
		{
			return false;
		}

		var delay = Math.Max(0f, FamiliarAreas.LongestReleaseDelay);
		return (atOnceUnmeasured && delay <= 0f) || DataCenter.PackTimeToKill <= delay + DataCenter.DefaultGCDTotal;
	}
}
