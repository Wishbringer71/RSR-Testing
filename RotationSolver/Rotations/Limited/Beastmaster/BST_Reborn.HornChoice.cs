namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, B2 and B3: which horn is called next, what its One with Nature goes on, and which horn heals or protects.</summary>
public sealed partial class BST_Reborn
{
	// The horns in the configured order (First/Second/Third Horn), each once, the rest after them.
	private List<HornOrder> ConfiguredHornOrder()
	{
		_hornOrder.Clear();
		AddHorn(FirstHorn);
		AddHorn(SecondHorn);
		AddHorn(ThirdHorn);
		foreach (var horn in AllHorns)
		{
			AddHorn(horn);
		}

		return _hornOrder;
	}

	/// <summary>Appends the horn to the horn order list unless it is None or already in it.</summary>
	private void AddHorn(HornOrder horn)
	{
		if (horn != HornOrder.None && !_hornOrder.Contains(horn))
		{
			_hornOrder.Add(horn);
		}
	}

	private readonly List<HornOrder> _hornOrder = [];
	private static readonly HornOrder[] AllHorns = Enum.GetValues<HornOrder>();

	/// <summary>
	/// Returns whether the familiar out still waits for the use its horn spends One with Nature on: true for Tempered
	/// Release, for Borrow unless this horn's own Kinship runs, false on Neither or without One with Nature. nature is
	/// EffectiveNature of its horn. (Concept 01, B0.)
	/// </summary>
	private static bool WaitsForNature(OneWithNatureOrder nature)
	{
		return HasOneWithNature && nature switch
		{
			OneWithNatureOrder.Tempered => true,
			// Borrow is refused while this horn's own Kinship runs, and that Kinship stands still while the familiar is out.
			OneWithNatureOrder.Borrow => KinshipBattlehorn != ActiveBattlehorn,
			_ => false,
		};
	}

	/// <summary>
	/// Uses Tempered Release through whichever of its two action ids the game currently offers. The second id is asked
	/// first, but only while Tempered Release is enabled in the settings, so that one switch governs both. (R1, B2; A624.)
	/// </summary>
	private bool TemperedReleaseNow(out IAction? act)
	{
		if (TemperedReleasePvE.IsEnabled && TemperedReleasePvE_47092.CanUse(out act))
		{
			return true;
		}

		return TemperedReleasePvE.CanUse(out act);
	}

	// B0: what `horn` spends One with Nature on, as far as the player has the action and RSR may use it: its setting;
	// Borrow that cannot come is Tempered Release, the only other use; neither when Tempered Release cannot come either.
	/// <summary>
	/// Returns what the given horn spends One with Nature on: its setting, with Borrow falling back to Tempered Release
	/// and that to Neither when the action is disabled or not learned. Neither for any other horn value.
	/// </summary>
	private OneWithNatureOrder EffectiveNature(HornOrder horn)
	{
		var nature = horn switch
		{
			HornOrder.FirstBattlehorn => HornNatureFirst,
			HornOrder.SecondBattlehorn => HornNatureSecond,
			HornOrder.ThirdBattlehorn => HornNatureThird,
			_ => OneWithNatureOrder.Neither,
		};
		if (nature == OneWithNatureOrder.Borrow && !(BorrowPvE.IsEnabled && BorrowPvE.Info.EnoughLevelAndQuest()))
		{
			nature = OneWithNatureOrder.Tempered;
		}

		return nature == OneWithNatureOrder.Tempered
			&& !(TemperedReleasePvE.IsEnabled && TemperedReleasePvE.Info.EnoughLevelAndQuest())
			? OneWithNatureOrder.Neither
			: nature;
	}

	// Whether the familiar on `horn` heals you with its Trick - the one way of healing that lasts only while it is out.
	private bool TrickHealsOnHorn(HornOrder horn)
	{
		return FamiliarOf(PetOnHorn(horn)) is { TrickHeals: true } && TrickPvE.Info.EnoughLevelAndQuest();
	}

	private bool _healerHoldTraced;

	// B2 (concept 01, A636): with no healer alive in the party, a familiar whose Trick heals stays out of the cycle while,
	// without its healing, you would fall before relief comes - the enemies in combat falling, or another horn with a
	// familiar whose Trick heals being ready. Without its healing: your HP and barrier over the damage per second the
	// enemies in combat dealt and announce (EnemyDanger, measured before any heal). Its own horn is no relief: its recast
	// starts only when it leaves.
	private bool HealerFamiliarHolds()
	{
		var active = (HornOrder)ActiveBattlehorn;
		var fallsIn = SecondsToFallUnhealed(out var rate);
		if (ActiveBattlehorn == 0 || !TrickHealsOnHorn(active) || float.IsPositiveInfinity(fallsIn))
		{
			_healerHoldTraced = false;
			return false;
		}

		var relief = DataCenter.IsPackTimeToKillKnown ? DataCenter.PackTimeToKill : float.PositiveInfinity;
		foreach (var horn in ThreeHorns)
		{
			if (horn != active && PetOnHorn(horn) != BeastmasterPet.None && TrickHealsOnHorn(horn))
			{
				relief = Math.Min(relief, HornReady(horn) ? 0f : HornRecastRemaining(horn));
			}
		}

		var holds = fallsIn < relief;
		if (holds && !_healerHoldTraced)
		{
			TraceHorn($"{active} ({CurrentPet}) stays: without its healing you fall in {fallsIn:F1} s at {rate:F0} HP per "
				+ $"second, relief in {(float.IsInfinity(relief) ? "no measured time" : $"{relief:F1} s")}");
		}

		_healerHoldTraced = holds;
		return holds;
	}

	// B2 (A636): in combat with no healer alive in the party, the seconds until you fall without healing - your HP and
	// barrier over the damage per second the enemies in combat dealt and announce (EnemyDanger, measured before any heal).
	// Infinity with a healer alive, out of combat, or before any enemy has hit or announced.
	private static float SecondsToFallUnhealed(out float rate)
	{
		rate = 0f;
		if (!InCombat || DataCenter.AnyLivingHealer(false) || Player is not { IsDead: false } player)
		{
			return float.PositiveInfinity;
		}

		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy != null && enemy.CurrentHp > 0 && enemy.InCombat())
			{
				rate += EnemyDanger.Rate(enemy, out _, out _);
			}
		}

		return rate > 0f ? player.GetEffectiveHp() / rate : float.PositiveInfinity;
	}

	// B2 (concept 01, "Danach wieder einer, der heilt", A639): while without healing you would fall before the enemies in
	// combat do, the first ready horn, in the configured order, whose familiar's Trick heals - so one healing familiar
	// follows another that left for it, instead of a short stint of another familiar in between.
	private HornOrder? HealingHornWhileFalling(out float fallsIn)
	{
		fallsIn = SecondsToFallUnhealed(out _);
		var enemiesFall = DataCenter.IsPackTimeToKillKnown ? DataCenter.PackTimeToKill : float.PositiveInfinity;
		if (!(fallsIn < enemiesFall))
		{
			return null;
		}

		foreach (var horn in ConfiguredHornOrder())
		{
			if (HornReady(horn) && PetOnHorn(horn) != BeastmasterPet.None && TrickHealsOnHorn(horn))
			{
				return horn;
			}
		}

		return null;
	}

	// Whether a horn with a familiar that heals or protects you comes back within `seconds` (B2, concept 01, A636).
	private bool SafeHornReadyWithin(float seconds)
	{
		foreach (var horn in ThreeHorns)
		{
			if (!HornReady(horn) && PetOnHorn(horn) != BeastmasterPet.None && HornRecastRemaining(horn) <= seconds
				&& HornIsSafe(horn))
			{
				return true;
			}
		}

		return false;
	}

	// The first ready horn whose familiar's Tempered Release stops the pack coming at you, on a horn that spends One with
	// Nature on it and with the Release coming with the call (C1 at the pull, concept 01, A542).
	private HornOrder? FirstPackStopperReadyHorn()
	{
		foreach (var horn in ConfiguredHornOrder())
		{
			if (HornReady(horn) && FamiliarOf(PetOnHorn(horn)) is { } familiar
				&& EffectiveNature(horn) == OneWithNatureOrder.Tempered
				&& (BattlehornMasteryIiTrait.EnoughLevel || !TemperedReleasePvE.Cooldown.IsCoolingDown)
				&& StopsPackComingAtYou(familiar, AttackTarget))
			{
				return horn;
			}
		}

		return null;
	}

	/// <summary>
	/// Returns the first horn in the configured order that is ready, has a familiar and counts as safe (heals or
	/// protects); null when none does.
	/// </summary>
	private HornOrder? FirstSafeReadyHorn()
	{
		foreach (var horn in ConfiguredHornOrder())
		{
			if (HornReady(horn) && PetOnHorn(horn) != BeastmasterPet.None && HornIsSafe(horn))
			{
				return horn;
			}
		}

		return null;
	}

	/// <summary>
	/// Returns the first ready horn, in the configured order, whose familiar hits the weakness of an enemy that came
	/// after the fight began (concept 21); null when there is none. (K2, A548.)
	/// </summary>
	private HornOrder? FirstHornForEnemiesThatCame()
	{
		foreach (var horn in ConfiguredHornOrder())
		{
			if (HornReady(horn) && FamiliarOf(PetOnHorn(horn)) is { } familiar && HitsEnemyThatCame(familiar))
			{
				return horn;
			}
		}

		return null;
	}

	private const string DangerReason = "you are in danger, it heals, protects or stops your attackers";
}
