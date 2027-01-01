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
	/// <summary>
	/// Whether the familiar on `horn` heals or protects you, by what the player has: its Trick - one that stops your
	/// attackers only when it can fall at once and a Nightmare has landed on the kind of each in this session -, or
	/// what the horn spends One with Nature on, and that only when it comes with the call (the recast reset of
	/// Battlehorn Mastery II and III, or the action not recasting), not up to 30 s later.
	/// </summary>
	private bool HornIsSafe(HornOrder horn)
	{
		if (FamiliarOf(PetOnHorn(horn)) is not { } familiar)
		{
			return false;
		}

		// C1 (concept 01, A491): a Release that stops every enemy of a pack attacking you protects like one that lowers
		// the damage you take. A Trick that stops them counts like it only where it can fall at once and a Nightmare has
		// landed on the kind of each (A1258, A1747).
		return SafeBy(familiar, EffectiveNature(horn), StopsAttackers(familiar, AttackTarget),
			TrickComesAtOnce && TrickStopsAttackers(familiar, AttackTarget, proven: true),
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

	/// <summary>
	/// Whether the familiar out on `horn` has healing or protection left to give: its Trick, as often as the gauge allows,
	/// or One with Nature not yet spent. What a spent Release or Borrow brought runs on without it (concept 01, B2, A1835).
	/// </summary>
	private bool StillSafe(HornOrder horn)
	{
		return HornIsSafe(horn) && (WaitsForNature(NatureNow) || TrickHealsOnHorn(horn)
			|| (TrickComesAtOnce && FamiliarOf(PetOnHorn(horn)) is { } familiar && TrickStopsAttackers(familiar, AttackTarget, proven: true)));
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
	// strikes with. So it counts only where nothing that heals or protects does. The same rank for a Trick that would stop
	// your attackers at once, while no Nightmare has landed on the kind of each (A1747).
	private bool WardsPartlyOnHorn(HornOrder horn)
	{
		if (FamiliarOf(PetOnHorn(horn)) is not { } familiar)
		{
			return false;
		}

		return (EffectiveNature(horn) == OneWithNatureOrder.Tempered
				&& Presses(TemperedReleasePvE) && (BattlehornMasteryIiTrait.EnoughLevel || !TemperedReleasePvE.Cooldown.IsCoolingDown)
				&& (LowersAttackersAccuracy(familiar) || WardsAttackersElement(familiar)))
			|| (Presses(TrickPvE) && TrickComesAtOnce && TrickStopsAttackers(familiar, AttackTarget));
	}

	// A1258: a Trick falls at once: the gauge of the familiars, one for all three, holds what it costs, or Rallying Cheer
	// brings it there.
	private bool TrickComesAtOnce => PetTPCount >= TrickTPNeed
		|| (Presses(RallyingCheerPvE) && !RallyingCheerPvE.Cooldown.IsCoolingDown && PetTPCount + RallyingCheerTPRestore >= TrickTPNeed);

	// B2: you are in danger as the ability self-heal reads it (Second Wind: forecast to an instant heal under the line at
	// which RSR heals you with abilities), or in the critical class. The judgement of this rotation, not of the base class.
	private static bool InDanger => Player is { } player && IsInDanger(player);

	// B2: `member` is in danger as the ability heals read it: its forecast HP to an instant heal stand under their line, or
	// it is in the critical class.
	private static bool IsInDanger(IBattleChara member)
	{
		return !member.IsDead && (member.GetForecastHealthRatio(true) < HealthSingleAbility || member.IsInCriticalClass());
	}

	// C3 (A1747): you, or a living member within the reach of the Release of the familiar out - a circle around the
	// familiar -, are in danger.
	private static bool AnyoneInReleaseInDanger
	{
		get
		{
			if (InDanger)
			{
				return true;
			}

			if ((Familiar ?? Player) is not { } center || FamiliarOf(CurrentPet) is not { } profile)
			{
				return false;
			}

			foreach (var member in DataCenter.PartyMembers)
			{
				if (Vector3.Distance(member.Position, center.Position) - member.HitboxRadius <= profile.ReleaseRadius && IsInDanger(member))
				{
					return true;
				}
			}

			return false;
		}
	}

	// Concept 01, "Rang unter den übrigen Aktionen" (A1747): before the TP go, in danger the Release that heals or protects
	// you or stops your attackers and the Beast Mode action that lowers their damage, at the pull the Release that stops the
	// pack coming at you - behind an axe, Trick and the wait for its heart it came one to two GCDs later.
	private bool ProtectBeforeTP(out IAction? act)
	{
		act = null;
		if (!InCombat)
		{
			return false;
		}

		var danger = InDanger;
		if (HasOneWithNature && NatureNow == OneWithNatureOrder.Tempered && FamiliarOf(CurrentPet) is { ReleaseRetreats: false } familiar)
		{
			var stops = danger ? StopsAttackers(familiar, AttackTarget) : StopsPackComingAtYou(familiar, AttackTarget);
			if ((stops || (danger && (familiar.ReleaseHeals || familiar.ReleaseProtects))) && TemperedReleaseNow(out act))
			{
				TraceHorn($"Release of {CurrentPet} before the TP: {(stops ? "it stops your attackers" : "you are in danger, it heals or protects")}");
				return true;
			}
		}

		return danger && ((BeastskinReaches && BeastskinPvE.CanUse(out act)) || (SeedsowerReaches && SeedsowerPvE.CanUse(out act)));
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

		return TrickFirst(stops ? "stopping" : "healing", "you need it", out act);
	}

	// B3 "Tiefkühlung hebt die Dressur der Chimäre" (A1748): the Trick of the familiar out adds potency on enemies in Deep
	// Freeze, and one that fights within its reach of your target stands in it.
	private bool FrozenTrickOwed
	{
		get
		{
			if (ActiveBattlehorn == 0 || !Presses(TrickPvE) || AttackTarget is not { } target
				|| FamiliarOf(CurrentPet) is not { TrickFrozenPotency: > 0f } familiar)
			{
				return false;
			}

			foreach (var hostile in DataCenter.AllHostileTargets)
			{
				if (hostile is { IsDead: false } && hostile.InCombat() && IsDeepFrozen(hostile)
					&& Vector3.Distance(hostile.Position, target.Position) - hostile.HitboxRadius <= familiar.TrickRadius)
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>
	/// Trick as soon as the familiar TP reach its cost, or Rallying Cheer when its TP are all that is missing; with a trace
	/// line naming what the Trick brings and why it goes ahead of the plan.
	/// </summary>
	private bool TrickFirst(string kind, string why, out IAction? act)
	{
		act = null;
		if (PetTPCount >= TrickTPNeed)
		{
			if (!IsLastAction(true, PartingBlowPvE) && TrickPvE.CanUse(out act, skipStatusNeed: true))
			{
				TraceHorn($"{kind} Trick of {CurrentPet} goes first: {why}, familiar TP {PetTPCount}");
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
