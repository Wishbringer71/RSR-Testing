namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, A2 and B5, and concept 21, K11: the familiars set on the horns between fights, from what the fights showed.</summary>
public sealed partial class BST_Reborn
{
	// B5 (concept 01, "Belegung der Hörner in der Rotation", A522): in a dungeon the area
	// familiars for the trash, before the boss a combination for one enemy, protection or healing where the fights showed
	// a need for it, set while out of combat.

	// BossSafeFamiliars (B5, A522): in BeastmasterRotation, read by B5, K6 and K7.

	private static readonly HornOrder[] Horns = ThreeHorns;
	private static readonly int I = HornSlot(HornOrder.FirstBattlehorn);
	private static readonly int II = HornSlot(HornOrder.SecondBattlehorn);
	private static readonly int III = HornSlot(HornOrder.ThirdBattlehorn);
	private static readonly BeastmasterPet[] Pets = Enum.GetValues<BeastmasterPet>();

	private uint _area;
	private bool _fighting;
	private int _fightPeak;
	private int _lastPeak;
	private int _waitingPeak;
	private bool _dangerInArea;
	private bool _dangerRecorded;
	private bool _dangerKnownChecked;
	private bool _heldByHand;
	private byte[] _slotsSeen = [];

	// A730: the horns before the board he is on or last left, until the first change after it; and whether he was on one.
	private byte[]? _hornsBeforeBoard;
	private bool _wasInCrucible;
	private HornPlanKey? _planKey;
	private string _planTraced = string.Empty;
	private readonly List<BeastmasterPet> _candidates = [];

	// What the choice reads; a new plan only when one of these changes.
	private readonly record struct HornPlanKey(uint Area, int Level, bool Boss, int Required, int Pack,
		byte First, byte Second, byte Third, int Out, int Candidates, OneWithNatureOrder NatureFirst,
		OneWithNatureOrder NatureSecond, OneWithNatureOrder NatureThird);

	// A familiar on a horn, as the choice weighs it; on a Crucible board with the share of its HP left (1 elsewhere).
	// A637: `Lasts` - its HP stand above the largest loss of one use measured on this board (always outside the Crucible).
	private readonly record struct HornOption(BeastmasterPet Pet, bool Safe, bool Fitting, float Damage, bool TrickHeals,
		float Health = 1f, int Rank = 0, bool Interrupts = false, bool Lasts = true, bool WardsPartly = false);

	/// <summary>
	/// Holds a horn plan's score, compared in this order: required familiars that heal or protect; places filled by one
	/// that wards part of the damage; the kind fitting the fight; an interrupter; more that outlast a use; damage;
	/// after a danger more that heal or protect; familiars kept; more that heal or protect; healing Tricks; HP; rank.
	/// (Concept 01, B5; A637.)
	/// </summary>
	private readonly record struct HornPlanScore(int Required, int Fitting, float Damage, int SafeAfterDanger, int Kept,
		int Safe, int TrickHeals, float Health, int Rank = 0, int Interrupt = 0, int Lasting = 0,
		int Partly = 0) : IComparable<HornPlanScore>
	{
		/// <summary>
		/// Orders two horn plans by criteria in fixed priority: required healers or protectors, partial protection, kin
		/// that fits, interrupt, familiars that outlast a use, damage, then safety, kept horns, healing, HP and rank.
		/// </summary>
		public int CompareTo(HornPlanScore other)
		{
			var order = Required.CompareTo(other.Required);
			// C4 (A1239): a required place none that heals or protects fills goes to one that keeps off a part of the damage.
			order = order != 0 ? order : Partly.CompareTo(other.Partly);
			order = order != 0 ? order : Fitting.CompareTo(other.Fitting);
			// K4 (A587): before a fight with an enemy kind seen casting interruptibly, a Soul Crush ready to stop it.
			order = order != 0 ? order : Interrupt.CompareTo(other.Interrupt);
			// A637 (concept 21, K6 "Übersteht den Einsatz"): a familiar that could fall in this fight only after those that last.
			order = order != 0 ? order : Lasting.CompareTo(other.Lasting);
			order = order != 0 ? order : Damage.CompareTo(other.Damage);
			order = order != 0 ? order : SafeAfterDanger.CompareTo(other.SafeAfterDanger);
			order = order != 0 ? order : Kept.CompareTo(other.Kept);
			order = order != 0 ? order : Safe.CompareTo(other.Safe);
			order = order != 0 ? order : TrickHeals.CompareTo(other.TrickHeals);
			order = order != 0 ? order : Health.CompareTo(other.Health);
			// A579: on a board, at an otherwise equal choice the stronger by synced rank; elsewhere always equal.
			return order != 0 ? order : Rank.CompareTo(other.Rank);
		}
	}

	/// <summary>
	/// Records what the fights in this area showed: the most enemies fighting at once in the last one, and whether you
	/// were in danger in any or dead. Another area starts both anew, but a danger is stored with your level and counts
	/// there again in later sessions. A fight's end also releases horns held by hand. (Concept 01, B2 and B5.)
	/// </summary>
	private void RecordFight()
	{
		var area = DataCenter.TerritoryID;
		if (area != _area)
		{
			_area = area;
			_fighting = false;
			_fightPeak = 0;
			_lastPeak = 0;
			_waitingPeak = 0;
			_dangerInArea = false;
			_dangerRecorded = false;
			_dangerKnownChecked = false;
			_heldByHand = false;
			_planKey = null;
		}

		// A638 (concept 01, B5): a danger seen in this area before, at this level or above, counts from the first pull. Read
		// once the player is there - at the change of area itself the player may still be loading.
		if (!_dangerKnownChecked && Player is { } entering)
		{
			_dangerKnownChecked = true;
			int known;
			lock (OtherConfiguration.DangerousAreasGate)
			{
				known = OtherConfiguration.DangerousAreas.GetValueOrDefault(area);
			}

			if (!_dangerInArea && known > 0 && entering.Level <= known)
			{
				_dangerInArea = true;
				DefenseTrace.Line($"beastmaster: danger seen in this area before, up to level {known} - one more familiar that "
					+ "heals or protects goes on the horns from the first fight here");
			}
		}

		if ((InCombat && InDanger) || Player is { IsDead: true })
		{
			if (!_dangerInArea)
			{
				_dangerInArea = true;
				DefenseTrace.Line("beastmaster: danger seen in this area - one more familiar that heals or protects goes on the "
					+ "horns before each fight here");
			}

			// A638: remembered for this area over every session, with the highest level it came at.
			if (!_dangerRecorded && Player is { } player)
			{
				_dangerRecorded = true;
				var changed = false;
				lock (OtherConfiguration.DangerousAreasGate)
				{
					if (OtherConfiguration.DangerousAreas.GetValueOrDefault(area) < player.Level)
					{
						OtherConfiguration.DangerousAreas[area] = player.Level;
						changed = true;
					}
				}

				if (changed)
				{
					_ = OtherConfiguration.SaveDangerousAreas();
				}
			}
		}

		if (InCombat)
		{
			_fighting = true;
			_fightPeak = Math.Max(_fightPeak, EnemiesFighting());
		}
		else if (_fighting)
		{
			_fighting = false;
			_lastPeak = _fightPeak;
			_fightPeak = 0;
			_waitingPeak = 0;
			_heldByHand = false;
			_planKey = null;
		}
	}

	// A524: what the familiars' actions came to in a fight - Shield Charge, Borrow and the Beast Mode actions, by RSR or
	// by hand - and how long Shield Charge stood ready with more than one enemy in range. One line when the fight ends.
	private readonly Dictionary<ActionID, int> _fightUses = [];
	private DateTime _lastUseSeen;
	private DateTime _lastCount;
	private float _chargeIdle;
	private bool _counting;
	private string _chargeHeld = string.Empty;

	private static readonly ActionID[] CountedActions = [ActionID.ShieldChargePvE, ActionID.BorrowPvE, ActionID.BeastskinPvE,
		ActionID.VileskinPvE, ActionID.CloudSkimPvE, ActionID.SeedsowerPvE, ActionID.QuellingWavePvE, ActionID.ScaleskinPvE,
		ActionID.SoulCrushPvE, ActionID.ScouringAshPvE];

	/// <summary>
	/// Counts Shield Charge, Borrow and the Beast Mode actions used in the current fight, by RSR or by hand, and the
	/// seconds Shield Charge lay ready against several enemies. Writes the totals to the trace when combat ends.
	/// </summary>
	private void CountFight()
	{
		var now = DateTime.UtcNow;
		if (InCombat)
		{
			if (!_counting)
			{
				_counting = true;
				_fightUses.Clear();
				_chargeIdle = 0f;
				_chargeHeld = string.Empty;
				_lastCount = now;
				// The pull itself - an opening Shield Charge - goes out a moment before the combat flag: a GCD back.
				_lastUseSeen = now.AddSeconds(-DataCenter.DefaultGCDTotal);
			}

			// Every action that went out since the last look, newest first, each by the time it was recorded. Read from
			// the time since the last action instead, each frame gave a slightly different moment and counted the same
			// action again: "Shield Charge 73" in one fight on 04.11.2026.
			var newest = _lastUseSeen;
			foreach (var record in DataCenter.RecordActions)
			{
				if (record.UsedTime <= _lastUseSeen)
				{
					break;
				}

				if (record.UsedTime > newest)
				{
					newest = record.UsedTime;
				}

				// Borrow becomes one action per kin (BorrowPvE_47238 to _47245): each counts as Borrow.
				var used = (ActionID)record.Action.RowId;
				var counted = used.ToString().StartsWith(nameof(ActionID.BorrowPvE), StringComparison.Ordinal)
					? ActionID.BorrowPvE
					: used;
				if (Array.IndexOf(CountedActions, counted) >= 0)
				{
					_fightUses[counted] = _fightUses.GetValueOrDefault(counted) + 1;
				}
			}

			_lastUseSeen = newest;

			if (ShieldChargePvE.EnoughLevel && ShieldChargePvE.Cooldown.HasOneCharge && ShieldChargeFree
				&& NumberOfHostilesInRange > 1)
			{
				_chargeIdle += (float)(now - _lastCount).TotalSeconds;
			}

			_lastCount = now;
			return;
		}

		if (!_counting)
		{
			return;
		}

		_counting = false;
		var uses = string.Empty;
		foreach (var counted in CountedActions)
		{
			if (counted != ActionID.ShieldChargePvE && _fightUses.TryGetValue(counted, out var n))
			{
				uses += $", {counted.ToString().Replace("PvE", string.Empty)} {n}";
			}
		}

		DefenseTrace.Line($"beastmaster fight (by RSR or by hand): Shield Charge {_fightUses.GetValueOrDefault(ActionID.ShieldChargePvE)}"
			+ (ShieldChargePvE.EnoughLevel ? $" (ready with more than one enemy in range for {_chargeIdle:F0} s)" : " (not learned)")
			+ $"{uses}{(uses.Length == 0 ? ", no Borrow and no Beast Mode action" : string.Empty)}");
	}

	// A change of the horns that RSR did not send is his: it stays until the next fight ends.
	private void WatchHand()
	{
		var slots = CurrentPets;
		if (slots.Length < Horns.Length)
		{
			return;
		}

		// A730: the horns as they stood before a board; since 7.58 the game puts them back when he leaves it.
		if (IsInCrucible && !_wasInCrucible)
		{
			_hornsBeforeBoard = _slotsSeen.Length == Horns.Length ? (byte[])_slotsSeen.Clone() : null;
		}

		_wasInCrucible = IsInCrucible;

		var changed = _slotsSeen.Length != Horns.Length;
		for (var i = 0; !changed && i < Horns.Length; i++)
		{
			changed = slots[i] != _slotsSeen[i];
		}

		if (!changed)
		{
			return;
		}

		var first = _slotsSeen.Length == 0;
		_slotsSeen = slots[..Horns.Length].ToArray();

		// On a board the game clears the horns after each battle and K6 sets them on the horn screen, which keeps its own
		// watch for a change by hand; B5 does not run there (A580). What the horns hold there is taken without a judgement,
		// so the board's cleared horns are not his change once he leaves it (A696).
		if (IsInCrucible)
		{
			return;
		}

		// A730: the first change after a board that shows the horns from before it is the game's, not his.
		var restored = _hornsBeforeBoard is { } before && before.AsSpan().SequenceEqual(_slotsSeen);
		_hornsBeforeBoard = null;
		if (restored)
		{
			DefenseTrace.Line("battlehorns put back by the game after the board - taken without a judgement");
			return;
		}

		if (!first && !_heldByHand && !BattlehornAssignmentPending && !HornsAsAssigned)
		{
			_heldByHand = true;
			DefenseTrace.Line($"battlehorns changed by hand to {(BeastmasterPet)_slotsSeen[I]}, {(BeastmasterPet)_slotsSeen[II]}, "
				+ $"{(BeastmasterPet)_slotsSeen[III]} - kept until the next fight ends");
		}
	}

	/// <summary>
	/// True when the player has the level and quest for the given battlehorn; false for any other horn value.
	/// </summary>
	private bool HornAvailable(HornOrder horn) => horn switch
	{
		HornOrder.FirstBattlehorn => FirstBattlehornPvE.Info.EnoughLevelAndQuest(),
		HornOrder.SecondBattlehorn => SecondBattlehornPvE.Info.EnoughLevelAndQuest(),
		HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.Info.EnoughLevelAndQuest(),
		_ => false,
	};

	// B5: out of combat, the familiars for the next fight on the horns - the horn of the familiar out, and a horn the
	// player has not got yet, as they are.
	private void AssignBetweenFights()
	{
		if (InCombat || _heldByHand || BattlehornAssignmentPending || IsInCrucible || !FamiliarListLoaded || BestiaryOpen
			|| Player is not { IsDead: false } player || player.IsCasting || NextEnemy() is not { } next)
		{
			return;
		}

		var slots = CurrentPets;
		if (slots.Length < Horns.Length)
		{
			return;
		}

		var boss = next.IsBossFromIcon();
		var required = SafeFamiliarsWanted(boss);
		_candidates.Clear();
		var reach = 0f;
		foreach (var pet in Pets)
		{
			if (pet != BeastmasterPet.None && FamiliarUnlocked(pet) == true && FamiliarOf(pet) is { } familiar)
			{
				_candidates.Add(pet);
				reach = Math.Max(reach, Math.Max(familiar.TrickRadius, familiar.ReleaseRadius));
			}
		}

		if (_candidates.Count == 0)
		{
			return;
		}

		// The most enemies seen waiting together since the last fight: it only grows until the next one. Read afresh each
		// frame it flipped with whichever enemy was nearest - on 04.11.2026 six assignments in 1.5 s between a pack of one
		// and of two (A523).
		_waitingPeak = Math.Max(_waitingPeak, EnemiesWaitingAround(next, reach));
		var pack = boss ? 1 : Math.Max(1, Math.Max(_lastPeak, _waitingPeak));
		var key = new HornPlanKey(_area, DataCenter.PlayerSyncedLevel(), boss, required, pack, slots[I],
			slots[II], slots[III], ActiveBattlehorn, _candidates.Count, EffectiveNature(HornOrder.FirstBattlehorn),
			EffectiveNature(HornOrder.SecondBattlehorn), EffectiveNature(HornOrder.ThirdBattlehorn));
		if (key == _planKey)
		{
			return;
		}

		_planKey = key;
		var current = new BeastmasterPet[Horns.Length];
		var options = new List<HornOption>[Horns.Length];
		for (var h = 0; h < Horns.Length; h++)
		{
			current[h] = PetOnHorn(Horns[h]);
			options[h] = [];
		}

		for (var h = 0; h < Horns.Length; h++)
		{
			var horn = Horns[h];
			if ((int)horn == ActiveBattlehorn || !HornAvailable(horn))
			{
				// The familiar out keeps its horn: what an assignment does to it is not measured.
				options[h].Add(Option(current[h], horn, boss, pack));
				continue;
			}

			// What the horn holds now stays a choice, an empty horn too: with fewer familiars than horns no trio would be
			// left otherwise.
			if (current[h] == BeastmasterPet.None || !_candidates.Contains(current[h]))
			{
				options[h].Add(Option(current[h], horn, boss, pack));
			}

			foreach (var pet in _candidates)
			{
				var fixedElsewhere = false;
				for (var other = 0; other < Horns.Length; other++)
				{
					fixedElsewhere |= other != h && current[other] == pet
						&& ((int)Horns[other] == ActiveBattlehorn || !HornAvailable(Horns[other]));
				}

				if (!fixedElsewhere)
				{
					options[h].Add(Option(pet, horn, boss, pack));
				}
			}
		}

		var best = (BeastmasterPet[])current.Clone();
		HornPlanScore? bestScore = null;
		foreach (var a in options[I])
		{
			foreach (var b in options[II])
			{
				if (b.Pet != BeastmasterPet.None && b.Pet == a.Pet)
				{
					continue;
				}

				foreach (var c in options[III])
				{
					if (c.Pet != BeastmasterPet.None && (c.Pet == a.Pet || c.Pet == b.Pet))
					{
						continue;
					}

					var score = Score(a, b, c, current, required);
					if (bestScore is not { } known || score.CompareTo(known) > 0)
					{
						bestScore = score;
						best[I] = a.Pet;
						best[II] = b.Pet;
						best[III] = c.Pet;
					}
				}
			}
		}

		var what = $"{(boss ? $"the boss {next.Name}" : $"a pack of {pack}")}, {required} that heal or protect"
			+ $"{(_dangerInArea ? " (danger seen in this area)" : string.Empty)}";
		var changes = false;
		for (var h = 0; h < Horns.Length; h++)
		{
			changes |= best[h] != current[h];
		}

		if (!changes)
		{
			var summary = $"{boss}|{required}|{current[I]},{current[II]},{current[III]}";
			if (summary != _planTraced)
			{
				_planTraced = summary;
				DefenseTrace.Line($"battlehorns for the next fight, {what}: kept {current[I]}, {current[II]}, {current[III]}");
			}

			return;
		}

		_planTraced = string.Empty;
		DefenseTrace.Line($"battlehorns for the next fight, {what}: I {current[I]} -> {best[I]}, II {current[II]} -> {best[II]}, "
			+ $"III {current[III]} -> {best[III]}");
		AssignBattlehorns(best[I], best[II], best[III]);
	}

	// K5 (A589): a stopping Release protects before a battle only when no enemy of it resists the stop by the sheet.
	private static bool OpenToStop(FamiliarProfile familiar, CrucibleBoard.Enemy[]? battle) => OpenTo(battle, StopOf(familiar));

	// K5 (A589, A644): whether no enemy of the battle resists `ailment` by the sheet; true without a battle.
	private static bool OpenTo(CrucibleBoard.Enemy[]? battle, CrucibleBoard.Ailment ailment)
	{
		if (battle == null)
		{
			return true;
		}

		foreach (var enemy in battle)
		{
			if (CrucibleBoard.Resists(enemy, ailment) == true)
			{
				return false;
			}
		}

		return true;
	}

	// K6 (concept 21, "K6: Hörner im Hornfenster", A562): on a Crucible board the horn screen before each battle
	// (AgentXBMPetParty active in mode 2). The team in screen order with its HP (SelectedPets, PetCurrentHealth), the
	// chosen positions in horn order (SelectedPetIds), the battle about to start (the stage list's battle entry); a
	// click on a team member sends [1, position] to the screen and toggles it (Daedalus 74659a6, recorded 22.10.2026).
	private bool _hornScreenHeldByHand;
	private int _hornScreenClicks;
	private DateTime _hornScreenClickAt;
	private string _hornScreenSelection = string.Empty;
	private string _hornScreenTraced = string.Empty;
	private bool _hornScreenOpen;
	private bool _hornScreenReady;

	// AgentXBMStageDetailList.AddonInitState: 2 = entries built (FFXIVClientStructs aad0de6) - the game's state, not a tuned value.
	private const uint StageEntriesBuilt = 2;

	/// <summary>
	/// Assigns the familiars to the three horns on the Crucible's horn screen before a battle, one click per call, by
	/// the best plan for it. Holds back those reserved for the final fight and stops for the battle once the player
	/// changes the selection by hand.
	/// </summary>
	private unsafe void SetHornsOnHornScreen()
	{
		var party = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentXBMPetParty.Instance();
		if (!IsInCrucible || InCombat || party == null
			|| !((FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentInterface*)party)->IsAgentActive() || party->Mode != CrucibleBoard.HornScreenMode)
		{
			// A576, A580: a screen that closed without ever being ready says so once.
			if (_hornScreenOpen && !_hornScreenReady)
			{
				TraceHorn("Crucible horn screen: closed before the battle about to start and the team could be read - horns left as they were");
			}

			_hornScreenOpen = false;
			_hornScreenReady = false;
			_hornScreenHeldByHand = false;
			_hornScreenClicks = 0;
			_hornScreenSelection = string.Empty;
			return;
		}

		_hornScreenOpen = true;
		var team = party->SelectedPets.AsSpan();
		var current = party->PetCurrentHealth;
		var max = party->PetMaxHealth;
		var selected = new List<int>();
		foreach (var chosen in party->SelectedPetIds.AsSpan())
		{
			selected.Add((int)chosen.PetId);
		}

		// A580: the screen is ready once the field agent has built its entries, the battle about to start reads and the
		// window shows. Before, it still holds the last battle's horn positions (on 05.11.2026 four of five screens opened
		// with them, the stage list not yet built, and cleared them 55 ms later) - what is seen then is not the player's.
		var stages = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentXBMStageDetailList.Instance();
		var battle = CrucibleBoard.UpcomingBattle();
		var addon = (FFXIVClientStructs.FFXIV.Component.GUI.AtkUnitBase*)ECommons.DalamudServices.Svc.GameGui.GetAddonByName("XBMPetParty").Address;
		if (stages == null || stages->AddonInitState < StageEntriesBuilt || battle == 0 || team.Length == 0
			|| addon == null || !addon->IsVisible)
		{
			_hornScreenSelection = string.Empty;
			return;
		}

		_hornScreenReady = true;
		var selection = string.Join(",", selected);
		var now = DateTime.UtcNow;
		var clickPending = _hornScreenClicks > 0 && (now - _hornScreenClickAt).TotalSeconds < DataCenter.DefaultGCDTotal;
		// Emptied before RSR's first click is still the game clearing the last battle's horns, not a choice.
		var gameCleared = selection.Length == 0 && _hornScreenClicks == 0;
		if (_hornScreenSelection.Length > 0 && selection != _hornScreenSelection && !clickPending && !gameCleared && !_hornScreenHeldByHand)
		{
			_hornScreenHeldByHand = true;
			TraceHorn($"Crucible horn screen: changed by hand to positions {selection} - kept for this battle");
		}

		if (_hornScreenHeldByHand || (clickPending && selection == _hornScreenSelection))
		{
			return;
		}

		_hornScreenSelection = selection;

		var enemies = CrucibleBoard.EnemiesOf(battle);
		var boss = CrucibleBoard.IsFinalBattle(battle);
		var required = SafeFamiliarsWanted(boss);
		var pack = boss ? 1 : Math.Max(1, enemies.Length);
		// Each horn spends One with Nature by its own setting, so each weighs the team on its own, as B5 does.
		var none = new HornOption(BeastmasterPet.None, false, false, 0f, false, 0f, Lasts: false);
		var options = new List<HornOption>[Horns.Length];
		var position = new Dictionary<BeastmasterPet, int>();
		for (var h = 0; h < Horns.Length; h++)
		{
			options[h] = [];
		}

		var candidates = BoardCandidates(party);
		foreach (var candidate in candidates)
		{
			position[candidate.Pet] = candidate.Position;
		}

		var held = boss ? [] : HeldForFinal(party->ContentId, candidates, boss, pack, enemies, required, none, battle);
		foreach (var (pet, _, hp, full, rank) in candidates)
		{
			if (held.Contains(pet))
			{
				continue;
			}

			for (var h = 0; h < Horns.Length; h++)
			{
				options[h].Add(BoardOption(pet, Horns[h], boss, pack, enemies, hp, full, rank, battle));
			}
		}

		for (var h = 0; h < Horns.Length; h++)
		{
			// A team smaller than the horns leaves a horn empty.
			if (options[h].Count <= h)
			{
				options[h].Add(none);
			}
		}

		var currentPets = new BeastmasterPet[Horns.Length];
		for (var h = 0; h < Horns.Length; h++)
		{
			currentPets[h] = h < selected.Count && selected[h] < team.Length ? (BeastmasterPet)team[selected[h]].PetId : BeastmasterPet.None;
		}

		var best = BestPlan(options, currentPets, required, none);

		var wanted = new List<int>();
		foreach (var option in best)
		{
			if (option.Pet != BeastmasterPet.None)
			{
				wanted.Add(position[option.Pet]);
			}
		}

		var prefix = selected.Count <= wanted.Count;
		for (var i = 0; prefix && i < selected.Count; i++)
		{
			prefix = selected[i] == wanted[i];
		}

		var plan = $"{battle}:{string.Join(",", wanted)}";
		if (prefix && selected.Count == wanted.Count)
		{
			if (plan != _hornScreenTraced)
			{
				_hornScreenTraced = plan;
				TraceHorn($"Crucible horn screen: horns set for battle {battle} ({(boss ? "final fight" : $"{enemies.Length} enemies")}, "
					+ $"{required} that heal or protect): {best[0].Pet}, {best[1].Pet}, {best[2].Pet}"
					+ (held.Count > 0 ? $"; held for the final fight, a use costing up to {LossPerUse(battle)} HP here and {FinalLossPerUse} there: {string.Join(", ", held)}" : string.Empty)
					+ (InterrupterHeld.Overlaps(held) ? $" (for a later battle's interrupt: {string.Join(", ", InterrupterHeld)})" : string.Empty));
			}

			return;
		}

		// The worst order needs every horn cleared once and picked once; twice that covers clicks the screen swallows.
		var worstClicks = 2 * Horns.Length;
		if (_hornScreenClicks >= 2 * worstClicks)
		{
			if (plan != _hornScreenTraced)
			{
				_hornScreenTraced = plan;
				TraceHorn($"Crucible horn screen: gave up after {_hornScreenClicks} clicks - set the horns by hand");
			}

			return;
		}

		// A wrong order is cleared from the back and picked again: horn order is the order of selection.
		var click = prefix ? wanted[selected.Count] : selected[^1];
		ReadOnlySpan<int> sent = [1, click];
		var values = stackalloc FFXIVClientStructs.FFXIV.Component.GUI.AtkValue[sent.Length];
		for (var i = 0; i < sent.Length; i++)
		{
			values[i] = default;
			values[i].Type = FFXIVClientStructs.FFXIV.Component.GUI.AtkValueType.Int;
			values[i].Int = sent[i];
		}

		addon->FireCallback((uint)sent.Length, values, true);
		_hornScreenClicks++;
		_hornScreenClickAt = now;
	}

	// K6 (A579, A585): the living team on the board as the horn screen weighs it - in screen order, with the HP each last
	// left a fight with while the agent has not taken that fight over, its full HP and synced rank; a familiar below the rank
	// the game recommends for this board only when fewer others live than horns.
	private unsafe List<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)> BoardCandidates(
		FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentXBMPetParty* party)
	{
		var team = party->SelectedPets.AsSpan();
		var current = party->PetCurrentHealth;
		var max = party->PetMaxHealth;
		var recommended = CrucibleBoard.RecommendedRank(party->ContentId);
		var adequateLiving = 0;
		for (var i = 0; i < team.Length; i++)
		{
			var pet = (BeastmasterPet)team[i].PetId;
			if (i < current.Length && EffectiveHealth(pet, current[i]) > 0
				&& (party->IsPetOverSyncedRank((uint)pet) || CrucibleBoard.TrueRankOf(party, pet) >= recommended))
			{
				adequateLiving++;
			}
		}

		var candidates = new List<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)>();
		var seen = new HashSet<BeastmasterPet>();
		for (var i = 0; i < team.Length; i++)
		{
			var pet = (BeastmasterPet)team[i].PetId;
			var hp = i < current.Length ? EffectiveHealth(pet, current[i]) : 0u;
			var full = i < max.Length ? max[i] : 0u;
			if (hp == 0 || full == 0 || FamiliarOf(pet) is null || !seen.Add(pet))
			{
				continue;
			}

			// A803: the rank it fights with here - the true one, at most the board's sync.
			var rank = CrucibleBoard.FightingRank(CrucibleBoard.TrueRankOf(party, pet), party->IsPetOverSyncedRank((uint)pet),
				CrucibleBoard.SyncRank(party->ContentId));
			if (adequateLiving >= Horns.Length && !party->IsPetOverSyncedRank((uint)pet) && rank < recommended)
			{
				continue;
			}

			candidates.Add((pet, i, hp, full, rank));
		}

		return candidates;
	}

	// K14 (A631, A662): the final fight's plan from these candidates - the choice its horn screen makes with them - for the
	// campsite, the feed and the reserve (K11); false where the board has no final fight in the sheets. While a campsite can
	// still come, every familiar counts as outlasting a use (its HP may yet be restored, and the plan says whom to restore);
	// once none can, its HP now are its HP in the final fight and count as the horn screen counts them.
	/// <summary>
	/// Works out which familiars the board's final fight would get on its horns and stores them in FinalTeam,
	/// FinalHealers, FinalBattle and FinalLossPerUse. Returns false, changing nothing, when the board has no known
	/// final fight.
	/// </summary>
	private bool PlanFinal(uint board, List<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)> candidates, HornOption none)
	{
		var restAhead = CrucibleRoute.CampsiteAhead();
		var fights = CrucibleBoard.FightsOfBoard(board);
		if (fights.Count == 0 || !CrucibleBoard.IsFinalBattle(fights[0]))
		{
			return false;
		}

		var final = CrucibleBoard.EnemiesOf(fights[0]);
		var finalOptions = new List<HornOption>[Horns.Length];
		for (var h = 0; h < Horns.Length; h++)
		{
			finalOptions[h] = [];
			foreach (var (pet, _, hp, full, rank) in candidates)
			{
				var option = BoardOption(pet, Horns[h], true, 1, final, hp, full, rank, fights[0]);
				finalOptions[h].Add(restAhead ? option with { Lasts = true } : option);
			}

			if (finalOptions[h].Count <= h)
			{
				finalOptions[h].Add(none);
			}
		}

		FinalHealers.Clear();
		FinalTeam.Clear();
		FinalLossPerUse = LossPerUse(fights[0]);
		FinalBattle = fights[0];
		foreach (var option in BestPlan(finalOptions, new BeastmasterPet[Horns.Length], SafeFamiliarsWanted(boss: true), none))
		{
			if (option.Pet != BeastmasterPet.None)
			{
				FinalTeam.Add(option.Pet);
				if (option.Safe)
				{
					_ = FinalHealers.Add(option.Pet);
				}
			}
		}

		FinalTeam.Sort((a, b) => FinalHealers.Contains(b).CompareTo(FinalHealers.Contains(a)));
		return true;
	}

	private int _finalPlanKey;

	// K14 (A662): out of combat on a board, the final fight's plan again whenever what it weighs has changed - the team's HP,
	// the feed, the largest loss of a use, a danger in this area -, so that the campsite and the shop read the plan the final
	// horn screen will choose.
	private unsafe void RefreshFinalPlan()
	{
		var party = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentXBMPetParty.Instance();
		if (!IsInCrucible || InCombat || party == null || party->ContentId == 0 || party->SelectedPets.AsSpan().Length == 0)
		{
			return;
		}

		var candidates = BoardCandidates(party);
		var key = new HashCode();
		key.Add(party->ContentId);
		key.Add(_largestLossPerUse);
		key.Add(CrucibleBoard.FightsOfBoard(party->ContentId) is { Count: > 0 } ofBoard ? LossPerUse(ofBoard[0]) : 0u);
		key.Add(_dangerInArea);
		key.Add(FeedSlotsSeen);
		key.Add(CrucibleRoute.CampsiteAhead());
		foreach (var horn in Horns)
		{
			key.Add(EffectiveNature(horn));
		}

		foreach (var (pet, _, hp, full, rank) in candidates)
		{
			key.Add(pet);
			key.Add(hp);
			key.Add(full);
			key.Add(rank);
		}

		var hash = key.ToHashCode();
		if (hash == _finalPlanKey)
		{
			return;
		}

		_finalPlanKey = hash;
		var before = string.Join(", ", FinalTeam);
		if (PlanFinal(party->ContentId, candidates, new HornOption(BeastmasterPet.None, false, false, 0f, false, 0f, Lasts: false)))
		{
			var after = string.Join(", ", FinalTeam);
			if (after != before)
			{
				TraceHorn($"Crucible final fight's plan: {after} (healers {string.Join(", ", FinalHealers)}) - was {(before.Length > 0 ? before : "none")}");
			}
		}
	}

	// The plan of three horns the score ranks first, from each horn's options; a familiar on one horn only.
	private HornOption[] BestPlan(List<HornOption>[] options, BeastmasterPet[] currentPets, int required, HornOption none)
	{
		HornPlanScore? bestScore = null;
		var best = new[] { none, none, none };
		foreach (var a in options[I])
		{
			foreach (var b in options[II])
			{
				if (b.Pet != BeastmasterPet.None && b.Pet == a.Pet)
				{
					continue;
				}

				foreach (var c in options[III])
				{
					if (c.Pet != BeastmasterPet.None && (c.Pet == a.Pet || c.Pet == b.Pet))
					{
						continue;
					}

					var score = Score(a, b, c, currentPets, required);
					if (bestScore is not { } known || score.CompareTo(known) > 0)
					{
						bestScore = score;
						best = [a, b, c];
					}
				}
			}
		}

		return best;
	}

	// K11 (concept 21, "K11 – Begleiter über das Brett planen", stage 1, A585): before a fight that is not the board's final, the familiars
	// that heal or protect in the plan the final fight would get now - its reserve -, held off this fight when one more use
	// as large as the largest of the board would leave less than another such use for the final; as long as without them
	// the horns fill and as many heal or protect as this fight requires. Else the one with the most HP comes back first.
	// None before a use has been measured.
	// K11 (concept 21, "Der einzige Unterbrecher für einen späteren Kampf", A643): the Soulkin familiars the reserve
	// keeps for a later battle's interrupt, for the trace.
	private static readonly HashSet<BeastmasterPet> InterrupterHeld = [];

	// K11 (A710): what a use costs a familiar in `battle` - the most learned for that fight, without a measure there the
	// largest of any use on this board in this session; 0 before any.
	private static uint LossPerUse(uint battle) => CrucibleBoard.UseLossIn(battle) ?? _largestLossPerUse;

	/// <summary>
	/// Returns the familiars to keep off this fight's horns because a use here could leave them too weak for the final
	/// fight or a later interrupt. Frees those with the most HP until the horns fill and enough heal or protect; empty
	/// before a use was measured.
	/// </summary>
	private HashSet<BeastmasterPet> HeldForFinal(uint board, List<(BeastmasterPet Pet, int Position, uint Hp, uint Full, int Rank)> candidates,
		bool boss, int pack, CrucibleBoard.Enemy[] enemies, int required, HornOption none, uint battle)
	{
		var held = new HashSet<BeastmasterPet>();
		InterrupterHeld.Clear();
		var loss = LossPerUse(battle);
		if (!PlanFinal(board, candidates, none))
		{
			return held;
		}

		var reserve = new List<(BeastmasterPet Pet, uint Hp)>();

		// The reserve waits for a measured use (A585); the plan above does not.
		if (loss == 0u)
		{
			return held;
		}

		foreach (var candidate in candidates)
		{
			if (ShortForFinal(candidate.Pet, candidate.Hp, loss))
			{
				reserve.Add((candidate.Pet, candidate.Hp));
			}
		}

		// K11 (concept 21, "Der einzige Unterbrecher für einen späteren Kampf", A643, A1215): the team's only Soulkin
		// familiar - Soul Crush over Borrow, the board's only interrupt - when a battle still reachable has an interrupt
		// and this one has none; short when a use here would leave it less than a use costs in the dearest of those
		// (learned there, else the largest of this session's uses on the board, at least this fight's).
		if (SoleInterrupterAhead(board, candidates, battle, Math.Max(loss, _largestLossPerUse)) is { } soul
			&& (soul.Hp < loss || soul.Hp - loss < soul.Need)
			&& !reserve.Exists(r => r.Pet == soul.Pet))
		{
			reserve.Add((soul.Pet, soul.Hp));
			_ = InterrupterHeld.Add(soul.Pet);
		}

		// The one with the least HP is held longest: released from the most HP down.
		reserve.Sort((a, b) => a.Hp.CompareTo(b.Hp));
		foreach (var (pet, _) in reserve)
		{
			_ = held.Add(pet);
		}

		while (held.Count > 0 && !Enough())
		{
			_ = held.Remove(reserve[^1].Pet);
			reserve.RemoveAt(reserve.Count - 1);
		}

		return held;

		bool Enough()
		{
			var left = 0;
			var safe = 0;
			foreach (var (pet, _, _, _, _) in candidates)
			{
				if (held.Contains(pet))
				{
					continue;
				}

				left++;
				for (var h = 0; h < Horns.Length; h++)
				{
					if (Option(pet, Horns[h], boss, pack, enemies).Safe)
					{
						safe++;
						break;
					}
				}
			}

			return left >= Math.Min(Horns.Length, candidates.Count) && safe >= required;
		}
	}

	/// <summary>
	/// Rates a set of three horn options for comparison: how many heal or protect, last, fit, stay on their horn,
	/// interrupt, and their summed damage, HP and rank. A familiar that may fall in the fight does not count as healing
	/// or protecting.
	/// </summary>
	private HornPlanScore Score(HornOption a, HornOption b, HornOption c, BeastmasterPet[] current, int required)
	{
		// A637: one that could fall in this fight heals or protects only until it falls - it counts as neither.
		var safe = (a.Safe && a.Lasts ? 1 : 0) + (b.Safe && b.Lasts ? 1 : 0) + (c.Safe && c.Lasts ? 1 : 0);
		var lasting = (a.Lasts ? 1 : 0) + (b.Lasts ? 1 : 0) + (c.Lasts ? 1 : 0);
		var fitting = (a.Fitting ? 1 : 0) + (b.Fitting ? 1 : 0) + (c.Fitting ? 1 : 0);
		var kept = (a.Pet == current[I] ? 1 : 0) + (b.Pet == current[II] ? 1 : 0) + (c.Pet == current[III] ? 1 : 0);
		var healers = (a.TrickHeals ? 1 : 0) + (b.TrickHeals ? 1 : 0) + (c.TrickHeals ? 1 : 0);
		var partly = (a.WardsPartly && a.Lasts ? 1 : 0) + (b.WardsPartly && b.Lasts ? 1 : 0) + (c.WardsPartly && c.Lasts ? 1 : 0);
		var interrupts = a.Interrupts || b.Interrupts || c.Interrupts ? 1 : 0;
		return new HornPlanScore(Math.Min(safe, required), required > 0 ? Math.Min(fitting, 1) : 0,
			a.Damage + b.Damage + c.Damage, _dangerInArea ? safe : 0, kept, safe, healers, a.Health + b.Health + c.Health,
			a.Rank + b.Rank + c.Rank, interrupts, lasting, Math.Min(partly, Math.Max(0, required - safe)));
	}
}
