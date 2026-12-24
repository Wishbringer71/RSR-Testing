namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, B2 "Heilung und Schutz vor Schaden und TP" (A1238): the healing Trick before damage and TP.</summary>
public sealed partial class BST_Reborn
{
	// What a familiar on a horn does for you, in the order B3 keeps it out at equal value: the healing of a Trick lasts only
	// while it is out, the protection of a Release or Borrow runs on after it left.
	private enum HornKept : byte
	{
		Neither,
		WardsPartly,
		Protecting,
		Healing,
	}

	// Whether the familiar on `horn` heals or protects you, by what the player has: its Trick, or what the horn spends One
	// with Nature on - and that only when it comes with the call (the recast reset of Battlehorn Mastery II and III, or
	// the action not recasting), not up to 30 s later.
	private bool HornIsSafe(HornOrder horn)
	{
		if (FamiliarOf(PetOnHorn(horn)) is not { } familiar)
		{
			return false;
		}

		// C1 (concept 01, A491): a Release that stops every enemy of a pack attacking you protects like one that lowers
		// the damage you take.
		return SafeBy(familiar, EffectiveNature(horn), StopsAttackers(familiar, AttackTarget), TrickStopsAttackers(familiar, AttackTarget),
			BattlehornMasteryIiTrait.EnoughLevel || !TemperedReleasePvE.Cooldown.IsCoolingDown,
			BattlehornMasteryIiiTrait.EnoughLevel || !BorrowPvE.Cooldown.IsCoolingDown);
	}

	// Whether `familiar` heals or protects you on a horn that spends One with Nature on `nature`: its Trick heals or holds the
	// attackers off (`trickStops`), once the player has Trick, or the action the horn spends it on heals, protects, or holds the attackers off (`stops`), as far as that action comes with the call. One
	// judgement for B2 in a fight and B5 before it.
	private bool SafeBy(FamiliarProfile familiar, OneWithNatureOrder nature, bool stops, bool trickStops, bool releaseComes,
		bool borrowComes)
	{
		return ((familiar.TrickHeals || trickStops) && Presses(TrickPvE))
			|| (nature == OneWithNatureOrder.Tempered && releaseComes && Presses(TemperedReleasePvE)
				&& (familiar.ReleaseHeals || familiar.ReleaseProtects || stops))
			|| (nature == OneWithNatureOrder.Borrow && borrowComes && familiar.BorrowProtects);
	}

	private HornKept KeptOn(HornOrder horn)
	{
		return TrickHealsOnHorn(horn) ? HornKept.Healing
			: HornIsSafe(horn) ? HornKept.Protecting
			: WardsPartlyOnHorn(horn) ? HornKept.WardsPartly
			: HornKept.Neither;
	}

	// C4 (A644, A1239, A1242): the horn's Release comes with the call and keeps off a part of the damage no source puts a
	// figure on: it lowers the attackers' accuracy, where that lands, or on a board takes 15 % off an element one of them
	// strikes with. So it counts only where nothing that heals or protects does.
	private bool WardsPartlyOnHorn(HornOrder horn)
	{
		return FamiliarOf(PetOnHorn(horn)) is { } familiar && EffectiveNature(horn) == OneWithNatureOrder.Tempered
			&& Presses(TemperedReleasePvE) && (BattlehornMasteryIiTrait.EnoughLevel || !TemperedReleasePvE.Cooldown.IsCoolingDown)
			&& (LowersAttackersAccuracy(familiar) || WardsAttackersElement(familiar));
	}

	// C4 in danger: the first ready horn that keeps off a part of the damage, while none that heals or protects is ready or
	// back within a GCD.
	private HornOrder? FirstPartlyWardingHorn()
	{
		if (FirstSafeReadyHorn() != null || SafeHornReadyWithin(DataCenter.DefaultGCDTotal))
		{
			return null;
		}

		foreach (var horn in ConfiguredHornOrder())
		{
			if (HornReady(horn) && WardsPartlyOnHorn(horn))
			{
				return horn;
			}
		}

		return null;
	}

	private const string PartlyReason = "you are in danger, it keeps off a part of the damage and none that heals or protects is ready";

	// The familiar out heals you with its Trick, and you need it: you are in danger, or without it you would fall before
	// relief comes (A636).
	private bool HealingTrickOwed => HornBySituation && ActiveBattlehorn != 0
		&& ((InDanger && TrickHealsOnHorn((HornOrder)ActiveBattlehorn)) || HealerFamiliarHolds());

	// A1258: the familiar out stops the enemies attacking you with its Trick, and you are in danger.
	private bool StoppingTrickOwed => HornBySituation && ActiveBattlehorn != 0 && InDanger && TrickPvE.Info.EnoughLevelAndQuest()
		&& FamiliarOf(CurrentPet) is { TrickStops: true } familiar && TrickStopsAttackers(familiar, AttackTarget);

	// The healing or stopping Trick owed goes as soon as it is ready - not behind the axes, their wait for the finisher or your TP -,
	// and Rallying Cheer when its TP are what the Trick lacks.
	private bool HealingTrickNow(out IAction? act)
	{
		act = null;
		var stops = !HealingTrickOwed && StoppingTrickOwed;
		if (!stops && !HealingTrickOwed)
		{
			return false;
		}

		var kind = stops ? "stopping" : "healing";

		if (PetTPCount >= TrickTPNeed)
		{
			if (!IsLastAction(true, PartingBlowPvE) && TrickPvE.CanUse(out act, skipStatusNeed: true))
			{
				TraceHorn($"{kind} Trick of {CurrentPet} goes first: you need it, familiar TP {PetTPCount}");
				return true;
			}

			return false;
		}

		if (PetTPCount + RallyingCheerTPRestore >= TrickTPNeed && RallyingCheerPvE.CanUse(out act))
		{
			TraceHorn($"Rallying Cheer for the {kind} Trick of {CurrentPet}: familiar TP {PetTPCount} + {RallyingCheerTPRestore}");
			return true;
		}

		return false;
	}
}
