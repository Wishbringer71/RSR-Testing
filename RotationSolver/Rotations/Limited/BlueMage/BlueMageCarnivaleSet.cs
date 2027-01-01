using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
namespace RotationSolver.Rotations.Limited.BlueMage;

/// <summary>One point of a stage guide as the window shows it: the spell RSR would put in, or what is missing.</summary>
/// <param name="Required">The guide's "Required Spells", else "Recommended Spells".</param>
/// <param name="Spell">The chosen spell's action id, 0 when none of the named spells is learned.</param>
/// <param name="Text">The chosen spell's name, and for whom it stands in; or the names of the spells missing.</param>
/// <param name="InSet">Whether the chosen spell is in the active set already.</param>
public readonly record struct CarnivalePick(bool Required, uint Spell, Phrase Text, bool InSet)
{
	/// <summary>Which spell of the set gives way when the window's "Apply" adds this one; null when none does.</summary>
	public Phrase? Replaces { get; init; }
}

public partial class BlueMageRotation
{
	// A627 (concept 22, "Satz je Stufe aus den Stufenführern"): the spells the stage guide of Blue Academy names for the stage
	// the Masked Carnivale briefing has chosen, and on the player's click the set that holds them.
	private static Dictionary<uint, uint>? _spellByNumber;
	private static readonly Dictionary<int, List<List<Lumina.Excel.Sheets.AOZContentBriefingBNpc>>> _stageEnemies = [];
	private static List<string>? _stageNames;
	private static int _briefedIndex = -1;
	private static int _stageShift;
	private static List<uint> _carnivaleQueue = [];
	private static (int Slot, uint Spell, DateTime At) _carnivaleWrite = (-1, 0, DateTime.MinValue);

	/// <summary>The stage the window shows, 0 while the briefing is closed.</summary>
	public static int CarnivaleStage { get; private set; }

	/// <summary>The stage's name in the client's language, so a wrong reading shows beside the briefing's own.</summary>
	public static string CarnivaleStageName { get; private set; } = string.Empty;

	/// <summary>The guide's points for the stage, required first.</summary>
	public static IReadOnlyList<CarnivalePick> CarnivaleProposal { get; private set; } = [];

	/// <summary>What the last click did, or why it stopped.</summary>
	public static Phrase CarnivaleStatus { get; private set; } = Phrase.None;

	/// <summary>Whether the set is being written for a stage; the improver waits meanwhile.</summary>
	public static bool CarnivaleApplying => _carnivaleQueue.Count > 0 || _carnivaleWrite.Slot >= 0;

	/// <summary>The window's buttons: another stage than the one read from the briefing.</summary>
	public static void ShiftCarnivaleStage(int by)
	{
		_stageShift += by;
	}

	/// <summary>The window's "Apply": the proposal's spells that are not in the set yet, written one slot per frame.</summary>
	public static void RequestCarnivaleSet()
	{
		_carnivaleQueue = [];
		foreach (var pick in CarnivaleProposal)
		{
			if (pick.Spell != 0 && !pick.InSet && !_carnivaleQueue.Contains(pick.Spell))
			{
				_carnivaleQueue.Add(pick.Spell);
			}
		}

		CarnivaleStatus = _carnivaleQueue.Count == 0 ? Loc.Say("Every learned spell of the guide is in the set.") : Loc.Say("Writing the set...");
	}

	/// <summary>
	/// Runs the base's per-frame services and then refreshes the Masked Carnivale spell set proposal.
	/// </summary>
	protected override void UpdateServices()
	{
		base.UpdateServices();
		UpdateCarnivaleSet();
	}

	/// <summary>
	/// While the Masked Carnivale briefing window is open, follows the selected stage, builds the spell proposal for it
	/// and writes queued spells into the active set. Clears everything when the window is closed.
	/// </summary>
	private unsafe void UpdateCarnivaleSet()
	{
		var agent = AgentAozContentBriefing.Instance();
		if (agent == null || !agent->IsAgentActive() || agent->AozContentData == null)
		{
			CarnivaleStage = 0;
			CarnivaleProposal = [];
			CarnivaleStatus = Phrase.None;
			_carnivaleQueue = [];
			_carnivaleWrite = (-1, 0, DateTime.MinValue);
			_briefedIndex = -1;
			return;
		}

		var index = agent->AozContentData->SelectedContentIndex;
		if (index != _briefedIndex)
		{
			_briefedIndex = index;
			_stageShift = 0;
		}

		var names = StageNames();
		var stage = Math.Clamp(index + 1 + _stageShift, 1, Math.Max(1, names.Count));
		_stageShift = stage - index - 1;
		CarnivaleStage = stage;
		CarnivaleStageName = stage <= names.Count ? names[stage - 1] : string.Empty;
		var proposal = Propose(stage, DataCenter.BluSlots);
		CarnivaleProposal = proposal;
		NameReplaced(proposal, DataCenter.BluSlots);
		WriteCarnivaleSet();
	}

	// What "Apply" would take out: its own search for a slot, run over a copy of the set.
	private static void NameReplaced(List<CarnivalePick> picks, uint[] slots)
	{
		var after = (uint[])slots.Clone();
		for (var i = 0; i < picks.Count; i++)
		{
			var spell = picks[i].Spell;
			var slot = spell == 0 || Array.IndexOf(after, spell) >= 0 ? -1 : FreeSlot(after);
			if (slot < 0)
			{
				continue;
			}

			if (after[slot] != 0)
			{
				picks[i] = picks[i] with { Replaces = Loc.Say($"replaces {SpellName(after[slot], 0)} in slot {slot + 1}") };
			}

			after[slot] = spell;
		}
	}

	// Per point the first learned spell it names; where it asks for a kind of spell and none of those is learned, a learned
	// one of that kind (StandIn). Physical abilities all count: the guide of stage 32 wants as many as fit.
	/// <summary>
	/// Returns the points for a stage: per point of its guide the first learned spell, else a learned one of the kind
	/// it asks for, else what is missing, and every learned physical ability where it asks for those; then RSR's own
	/// points for weaknesses, control chains, the basics and enemies nothing else hurts. Empty for an unknown stage.
	/// </summary>
	private List<CarnivalePick> Propose(int stage, uint[] slots)
	{
		var picks = new List<CarnivalePick>();
		if (!CarnivaleSets.Stages.TryGetValue(stage, out var points))
		{
			return picks;
		}

		var learned = new Dictionary<uint, IBaseAction>();
		foreach (var action in AllBaseActions)
		{
			if (action != null && action.Action.ClassJob.RowId == (uint)ECommons.ExcelServices.Job.BLU && action.EnoughLevel
				&& action.Info.IsQuestUnlocked())
			{
				learned[action.ID] = action;
			}
		}

		foreach (var required in new[] { true, false })
		{
			foreach (var point in points)
			{
				if (point.Required != required)
				{
					continue;
				}

				uint chosen = 0;
				var text = Phrase.None;
				var missing = Phrase.None;
				foreach (var number in point.Spells)
				{
					var id = SpellOf(number);
					if (id != 0 && learned.TryGetValue(id, out var action))
					{
						chosen = id;
						text = Phrase.Raw(action.Name);
						break;
					}

					var name = SpellName(id, number);
					missing = missing.IsEmpty ? Phrase.Raw(name) : Loc.Say($"{missing} or {name}");
				}

				var example = SpellOf(point.Example);
				if (chosen == 0 && StandIn(point.Kind, example, learned, slots) is { } standIn)
				{
					chosen = standIn.ID;
					text = Loc.Say($"{standIn.Name} (for {SpellName(example, point.Example)})");
				}

				if (chosen == 0)
				{
					text = Loc.Say($"not learned: {missing}");
					if (point.Kind != CarnivaleSets.Kind.Named)
					{
						text += Loc.Say(" (an example; another of its kind does too)");
					}
				}

				picks.Add(new CarnivalePick(required, chosen, text + ImmuneNote(stage, chosen),
					chosen != 0 && Array.IndexOf(slots, chosen) >= 0));
				if (chosen == 0 || point.Kind != CarnivaleSets.Kind.PhysicalAbility)
				{
					continue;
				}

				foreach (var action in learned.Values)
				{
					if (action.ID != chosen && IsPhysicalAbility(action))
					{
						picks.Add(new CarnivalePick(required, action.ID, Phrase.Raw(action.Name) + ImmuneNote(stage, action.ID),
							Array.IndexOf(slots, action.ID) >= 0));
					}
				}
			}
		}

		AddWeaknessFillers(stage, points, learned, slots, picks);
		AddChains(stage, points, learned, slots, picks);
		AddBasics(stage, learned, slots, picks);
		AddCoverageFillers(stage, learned, slots, picks);
		return picks;
	}

	// Spells for a weakness to control no point of the guide uses (concept 22, "Kontrollketten im Satz", A1514): where the
	// stage names neither Ultravibration nor a required point, the Ram's Voice and Ultravibration for an enemy open to
	// Petrification, Missile for another that fixed damage works on; both Knight's Tours for one that takes Bind and Slow
	// but no fixed damage.
	private void AddChains(int stage, CarnivaleSets.Pick[] points, Dictionary<uint, IBaseAction> learned, uint[] slots, List<CarnivalePick> picks)
	{
		var solved = false;
		foreach (var point in points)
		{
			solved |= point.Required;
			foreach (var number in point.Spells)
			{
				solved |= SpellOf(number) == UltravibrationPvE.ID;
			}
		}

		var freezes = !solved && learned.ContainsKey(TheRamsVoicePvE.ID) && learned.ContainsKey(UltravibrationPvE.ID);
		Phrase? frozen = null, halved = null, chained = null;
		var acts = StageEnemies(stage);
		for (var act = 0; act < acts.Count; act++)
		{
			foreach (var enemy in acts[act])
			{
				var nameId = enemy.BNpcName.RowId;
				if (freezes && !MaskedCarnivaleHelper.IsImmuneTo(nameId, CarnivaleControl.Petrification))
				{
					frozen ??= Loc.Say($"{EnemyName(enemy)} (act {act + 1})");
				}
				else if (!MaskedCarnivaleHelper.IsImmuneTo(nameId, CarnivaleControl.FlatOrDeath))
				{
					if (MaskedCarnivaleHelper.ResistanceTo(nameId, MissilePvE.Action) != MobResistance.Immune)
					{
						halved ??= Loc.Say($"{EnemyName(enemy)} (act {act + 1})");
					}
				}
				else if (!MaskedCarnivaleHelper.IsImmuneTo(nameId, CarnivaleControl.Bind)
					&& !MaskedCarnivaleHelper.IsImmuneTo(nameId, CarnivaleControl.Slow)
					&& MaskedCarnivaleHelper.ResistanceTo(nameId, WhiteKnightsTourPvE.Action) != MobResistance.Immune)
				{
					chained ??= Loc.Say($"{EnemyName(enemy)} (act {act + 1})");
				}
			}
		}

		if (frozen is { } kill)
		{
			picks.Add(new CarnivalePick(false, TheRamsVoicePvE.ID, Loc.Say($"{TheRamsVoicePvE.Name} - freezes {kill} for {UltravibrationPvE.Name}"),
				Array.IndexOf(slots, TheRamsVoicePvE.ID) >= 0));
			picks.Add(new CarnivalePick(false, UltravibrationPvE.ID, Loc.Say($"{UltravibrationPvE.Name} - kills {kill} once it is frozen"),
				Array.IndexOf(slots, UltravibrationPvE.ID) >= 0));
		}

		if (halved is { } half && !solved && learned.ContainsKey(MissilePvE.ID))
		{
			picks.Add(new CarnivalePick(false, MissilePvE.ID, Loc.Say($"{MissilePvE.Name} - takes half the HP of {half} when it lands"),
				Array.IndexOf(slots, MissilePvE.ID) >= 0));
		}

		if (chained is { } chain && learned.ContainsKey(WhiteKnightsTourPvE.ID) && learned.ContainsKey(BlackKnightsTourPvE.ID))
		{
			foreach (var tour in new[] { WhiteKnightsTourPvE, BlackKnightsTourPvE })
			{
				picks.Add(new CarnivalePick(false, tour.ID, Loc.Say($"{tour.Name} - in turn with the other tour, on {chain}"),
					Array.IndexOf(slots, tour.ID) >= 0));
			}
		}
	}

	// The set the guides take for granted and do not name (concept 22, "Das Grundset", A1355).
	private enum Basic : byte
	{
		Mimicry,
		Heal,
		MagicFiller,
		PhysicalFiller,
		Interrupt,
	}

	// A kind of the basics no point covers yet gets a point of its own, so "Apply" keeps or adds it: the best of its kind in
	// the set, else the best learned.
	private static void AddBasics(int stage, Dictionary<uint, IBaseAction> learned, uint[] slots, List<CarnivalePick> picks)
	{
		foreach (var basic in Enum.GetValues<Basic>())
		{
			var covered = false;
			foreach (var pick in picks)
			{
				covered |= learned.TryGetValue(pick.Spell, out var picked) && WorthAs(basic, picked) != null;
			}

			if (covered)
			{
				continue;
			}

			IBaseAction? best = null;
			var bestInSet = false;
			var bestWorth = 0f;
			foreach (var action in learned.Values)
			{
				if (WorthAs(basic, action) is not { } worth)
				{
					continue;
				}

				var inSet = Array.IndexOf(slots, action.ID) >= 0;
				if (best == null || (inSet && !bestInSet) || (inSet == bestInSet && worth > bestWorth))
				{
					(best, bestInSet, bestWorth) = (action, inSet, worth);
				}
			}

			var kind = basic switch
			{
				Basic.Mimicry => Loc.Say("a role to mimic"),
				Basic.Heal => Loc.Say("a heal"),
				Basic.MagicFiller => Loc.Say("a magic filler spell"),
				Basic.PhysicalFiller => Loc.Say("a physical filler spell"),
				_ => Loc.Say("an interrupt"),
			};
			picks.Add(best == null
				? new CarnivalePick(false, 0, Loc.Say($"not learned: {kind} (every stage guide expects one)"), false)
				: new CarnivalePick(false, best.ID, Loc.Say($"{best.Name} - {kind} (every stage guide expects one)") + ImmuneNote(stage, best.ID), bestInSet));
		}
	}

	// How well the spell serves as this kind of the basics; null when it is not of the kind.
	private static float? WorthAs(Basic basic, IBaseAction action)
	{
		switch (basic)
		{
			case Basic.Mimicry:
				return action.ID == (uint)ActionID.AethericMimicryPvE ? 0f : null;
			case Basic.Heal:
				return HealWorth(action);
			case Basic.Interrupt:
				return ActionTooltip.InterruptsTarget(action.ID) ? 0f : null;
			default:
				return IsFiller(action) && !ActionTooltip.InterruptsTarget(action.ID)
					&& AttackTypeKind.IsPhysical(action.Action.AttackType.RowId) == (basic == Basic.PhysicalFiller)
					&& ActionTooltip.TryPotencyOn(action.ID, 1, out var potency) ? potency / SpellTime(action) : null;
		}
	}

	// The healing per time of a heal without a recast of its own and without damage, under Aetheric Mimicry: Healer, which the
	// basics take along; 0 for White Wind, which heals by the player's own HP and states no potency.
	private static float? HealWorth(IBaseAction action)
	{
		if (!IsFiller(action) || ActionTooltip.TryPotencyOn(action.ID, 1, out _))
		{
			return null;
		}

		return ActionTooltip.TryStatedHealerCurePotency(action.ID, out var cure) || ActionTooltip.TryStatedCurePotency(action.ID, out cure)
			? cure / SpellTime(action)
			: ActionTooltip.HealsToo(action.ID) ? 0f : null;
	}

	// A spell to cast again and again: a GCD without a recast of its own that does not take the player down.
	private static bool IsFiller(IBaseAction action)
	{
		return action.Info.IsGeneralGCD && action.Cooldown.RecastTimeOneChargeRaw <= WeaponTotal && !ActionTooltip.IncapacitatesSelf(action.ID);
	}

	// A762 (concept 22, "Jeder Gegner braucht einen Zauber, der ihn trifft"): an enemy of the stage immune to every damaging
	// spell of the proposal gets a recommended point: the filler with the most damage per time on it, first of those in the
	// set. The rest of the set does not count, since "Apply" may replace it (A1355).
	private static void AddCoverageFillers(int stage, Dictionary<uint, IBaseAction> learned, uint[] slots, List<CarnivalePick> picks)
	{
		var acts = StageEnemies(stage);
		var told = new HashSet<uint>();
		var held = new Dictionary<uint, IBaseAction>();
		foreach (var (id, action) in learned)
		{
			if (Array.IndexOf(slots, id) >= 0)
			{
				held[id] = action;
			}
		}

		for (var act = 0; act < acts.Count; act++)
		{
			foreach (var enemy in acts[act])
			{
				var nameId = enemy.BNpcName.RowId;
				if (!told.Add(nameId) || Hurts(nameId, picks))
				{
					continue;
				}

				var best = BestFiller(held, null, nameId) ?? BestFiller(learned, null, nameId);
				var name = EnemyName(enemy);
				picks.Add(best == null
					? new CarnivalePick(false, 0, Loc.Say($"not learned: a spell that hurts {name} (act {act + 1}), immune to every damaging spell of this list"), false)
					: new CarnivalePick(false, best.ID, Loc.Say($"{best.Name} - hurts {name} (act {act + 1}), immune to every other damaging spell of this list"),
						Array.IndexOf(slots, best.ID) >= 0));
			}
		}
	}

	// Whether a damaging spell of the proposal is not one the enemy is immune to.
	private static bool Hurts(uint nameId, List<CarnivalePick> picks)
	{
		foreach (var pick in picks)
		{
			if (pick.Spell != 0 && HurtsWith(nameId, pick.Spell))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// True when the spell has a stated potency above 0 and the enemy kind is not immune to it; an unknown resistance
	/// counts as no immunity.
	/// </summary>
	private static bool HurtsWith(uint nameId, uint spell)
	{
		return ActionTooltip.TryPotencyOn(spell, 1, out var potency) && potency > 0f
			&& Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(spell) is { } row
			&& MaskedCarnivaleHelper.ResistanceTo(nameId, row) != MobResistance.Immune;
	}

	// The learned filler - a GCD without a recast of its own, with a potency in its text - with the most potency per time
	// times its factor on the enemy (none when immune, the weakness factor when weak; an enemy of 0 is no enemy, factor 1),
	// of the element when one is given.
	private static IBaseAction? BestFiller(Dictionary<uint, IBaseAction> learned, Aspect? element, uint nameId)
	{
		IBaseAction? best = null;
		var bestRate = 0f;
		foreach (var action in learned.Values)
		{
			if ((element is { } aspect && action.Action.Aspect != (byte)aspect) || !IsFiller(action)
				|| !ActionTooltip.TryPotencyOn(action.ID, 1, out var potency))
			{
				continue;
			}

			var factor = MaskedCarnivaleHelper.ResistanceTo(nameId, action.Action) switch
			{
				MobResistance.Immune => 0f,
				MobResistance.Weak => OwnHitWatch.WeaknessFactor,
				_ => 1f,
			};
			var rate = potency * factor / SpellTime(action);
			if (rate > bestRate)
			{
				best = action;
				bestRate = rate;
			}
		}

		return best;
	}

	// A647: an element an enemy of the stage is weak to and no filler point of the guide names gets a recommended point - the
	// learned filler of that element (a GCD without a recast of its own, a potency in its text) with the most potency per
	// time on one target. The guide's points come first; it knows what the sheet does not.
	private static void AddWeaknessFillers(int stage, CarnivaleSets.Pick[] points, Dictionary<uint, IBaseAction> learned,
		uint[] slots, List<CarnivalePick> picks)
	{
		var actions = Service.GetSheet<Lumina.Excel.Sheets.Action>();
		var named = new HashSet<byte>();
		foreach (var point in points)
		{
			// Only the guide's filler points name an element to fight with; Ice Spikes on stage 12 is a defence.
			if (point.Kind != CarnivaleSets.Kind.Filler)
			{
				continue;
			}

			foreach (var number in point.Spells)
			{
				if (actions.GetRowOrDefault(SpellOf(number)) is { } row)
				{
					_ = named.Add(row.Aspect);
				}
			}
		}

		var acts = StageEnemies(stage);
		foreach (var element in new[] { Aspect.Fire, Aspect.Ice, Aspect.Wind, Aspect.Earth, Aspect.Lightning, Aspect.Water })
		{
			if (named.Contains((byte)element) || WeakEnemy(acts, element) is not { } weak)
			{
				continue;
			}

			var best = BestFiller(learned, element, 0);
			var name = ElementName(element);
			picks.Add(best == null
				? new CarnivalePick(false, 0, Loc.Say($"not learned: a spell of the element {name}, which {weak} is weak to"), false)
				: new CarnivalePick(false, best.ID, Loc.Say($"{best.Name} - element {name}, which {weak} is weak to") + ImmuneNote(stage, best.ID),
					Array.IndexOf(slots, best.ID) >= 0));
		}
	}

	// The first enemy of the stage weak to the element, with its act; null when none is.
	private static Phrase? WeakEnemy(IReadOnlyList<List<Lumina.Excel.Sheets.AOZContentBriefingBNpc>> acts, Aspect element)
	{
		for (var act = 0; act < acts.Count; act++)
		{
			foreach (var enemy in acts[act])
			{
				if (MaskedCarnivaleHelper.GetAspectResistance(enemy.BNpcName.RowId, element) == MobResistance.Weak)
				{
					return Loc.Say($"{EnemyName(enemy)} (act {act + 1})");
				}
			}
		}

		return null;
	}

	// The enemies of the stage immune to the spell, by the sheet: the guide may name it for enemies the sheet does not list
	// (stage 28: the fire spell is for the undead that appear in the fight; Durinn is immune to fire), so it is told, not
	// dropped (A647). Not told for a spell the immunity does not touch: an interrupt, or one without damage (A1353).
	/// <summary>
	/// Returns the word for an element in the window's text: fire, ice, wind, earth, lightning or water; for any other
	/// aspect the enum's own name.
	/// </summary>
	private static Phrase ElementName(Aspect element)
	{
		return element switch
		{
			Aspect.Fire => Loc.Say("fire"),
			Aspect.Ice => Loc.Say("ice"),
			Aspect.Wind => Loc.Say("wind"),
			Aspect.Earth => Loc.Say("earth"),
			Aspect.Lightning => Loc.Say("lightning"),
			Aspect.Water => Loc.Say("water"),
			_ => Phrase.Raw(element.ToString()),
		};
	}

	/// <summary>
	/// Returns a note naming the enemies of the stage, with their act, that are immune to the spell. Empty when none
	/// is, for a spell that states no damage, and for one that interrupts.
	/// </summary>
	private static Phrase ImmuneNote(int stage, uint spell)
	{
		if (spell == 0 || Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(spell) is not { } row
			|| !ActionTooltip.StatesDamage(spell) || ActionTooltip.InterruptsTarget(spell))
		{
			return Phrase.None;
		}

		var immune = new List<Phrase>();
		var acts = StageEnemies(stage);
		for (var act = 0; act < acts.Count; act++)
		{
			foreach (var enemy in acts[act])
			{
				if (MaskedCarnivaleHelper.ResistanceTo(enemy.BNpcName.RowId, row) == MobResistance.Immune)
				{
					immune.Add(Loc.Say($"{EnemyName(enemy)} (act {act + 1})"));
				}
			}
		}

		return immune.Count == 0 ? Phrase.None : Loc.Say($" - immune: {Phrase.Join(", ", immune)}");
	}

	/// <summary>Returns the enemy's display name, or "enemy" with its id when the sheet has none.</summary>
	private static string EnemyName(Lumina.Excel.Sheets.AOZContentBriefingBNpc enemy)
	{
		return enemy.BNpcName.ValueNullable is { } row && EnemyNames.Shown(row) is { Length: > 0 } name ? name : $"enemy {enemy.BNpcName.RowId}";
	}

	/// <summary>
	/// The enemies of each act of a Masked Carnivale stage, from the sheets (concept 22, "Die Gegner einer Stufe stehen in
	/// den Blättern", A627, A647): the <c>AOZContent</c> row whose Order is the stage names per act a fight type and a row -
	/// fight type 1 a group in <c>AOZArrangement</c> (its subrows), 2 and 3 a boss in <c>AOZBoss</c> (BlueMageSetBuilder
	/// 213d3d9 checks this against the stage names: stage 3 is Zipacna, 25 Azulmagia, 32 Goldor).
	/// </summary>
	internal static IReadOnlyList<List<Lumina.Excel.Sheets.AOZContentBriefingBNpc>> StageEnemies(int stage)
	{
		if (_stageEnemies.TryGetValue(stage, out var known))
		{
			return known;
		}

		var acts = new List<List<Lumina.Excel.Sheets.AOZContentBriefingBNpc>>();
		_stageEnemies[stage] = acts;
		var arrangements = Svc.Data.GetSubrowExcelSheet<Lumina.Excel.Sheets.AOZArrangement>();
		var bosses = Service.GetSheet<Lumina.Excel.Sheets.AOZBoss>();
		foreach (var content in Service.GetSheet<Lumina.Excel.Sheets.AOZContent>())
		{
			if (content.Order != stage)
			{
				continue;
			}

			foreach (var (row, fightType) in new[] { (content.Act1.RowId, content.Act1FightType), (content.Act2.RowId, content.Act2FightType),
				(content.Act3.RowId, content.Act3FightType) })
			{
				if (row == 0)
				{
					continue;
				}

				var enemies = new List<Lumina.Excel.Sheets.AOZContentBriefingBNpc>();
				if (fightType == 1)
				{
					if (arrangements != null && arrangements.TryGetRow(row, out var group))
					{
						foreach (var member in group)
						{
							if (member.AOZContentBriefingBNpc.ValueNullable is { } enemy)
							{
								enemies.Add(enemy);
							}
						}
					}
				}
				else if (bosses.GetRowOrDefault(row)?.Boss.ValueNullable is { } boss)
				{
					enemies.Add(boss);
				}

				acts.Add(enemies);
			}

			break;
		}

		return acts;
	}

	// A learned spell that does what the example does (concept 22, "Ersatz derselben Art", A1354), the most of it first and
	// one in the set before any other. None puts the player down (Self-destruct, Final Sting).
	private static IBaseAction? StandIn(CarnivaleSets.Kind kind, uint example, Dictionary<uint, IBaseAction> learned, uint[] slots)
	{
		if (kind == CarnivaleSets.Kind.Named || Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(example) is not { } model)
		{
			return null;
		}

		IBaseAction? best = null;
		var bestInSet = false;
		var bestWorth = 0f;
		foreach (var action in learned.Values)
		{
			if (ActionTooltip.IncapacitatesSelf(action.ID) || WorthAs(kind, action, model) is not { } worth)
			{
				continue;
			}

			var inSet = Array.IndexOf(slots, action.ID) >= 0;
			if (best == null || (inSet && !bestInSet) || (inSet == bestInSet && worth > bestWorth))
			{
				(best, bestInSet, bestWorth) = (action, inSet, worth);
			}
		}

		return best;
	}

	// How much of what the kind asks for the spell gives; null when it is not of the kind.
	private static float? WorthAs(CarnivaleSets.Kind kind, IBaseAction action, Lumina.Excel.Sheets.Action model)
	{
		var row = action.Action;
		var filler = row.CooldownGroup == model.CooldownGroup && row.Recast100ms <= model.Recast100ms;
		switch (kind)
		{
			case CarnivaleSets.Kind.Filler:
				var sameDamage = row.Aspect == model.Aspect && (row.Aspect is >= (byte)Aspect.Fire and <= (byte)Aspect.Water
					|| AttackTypeKind.IsPhysical(row.AttackType.RowId) == AttackTypeKind.IsPhysical(model.AttackType.RowId));
				// An instant example is one because the stage lets nobody stand: stage 32 circles around Goldor.
				return filler && sameDamage && (model.Cast100ms != 0 || row.Cast100ms == 0) && !ActionTooltip.InterruptsTarget(action.ID)
					&& ActionTooltip.TryPotencyOn(action.ID, 1, out var potency) ? potency / SpellTime(action) : null;
			case CarnivaleSets.Kind.Stun:
				return action.Setting.IsStunSpell && ActionTooltip.TryStatedDuration(action.ID, out var seconds) ? seconds : null;
			case CarnivaleSets.Kind.Heal:
				return HealWorth(action);
			case CarnivaleSets.Kind.PhysicalAbility:
				return IsPhysicalAbility(action) && ActionTooltip.TryPotencyOn(action.ID, 1, out var strength) ? strength : null;
			default:
				return null;
		}
	}

	private static bool IsPhysicalAbility(IBaseAction action)
	{
		return action.Info.IsAbility && AttackTypeKind.IsPhysical(action.Action.AttackType.RowId) && ActionTooltip.StatesDamage(action.ID);
	}

	// One slot per frame, out of combat and not between areas, read back before the next: free slots first, then from the last
	// slot backwards the slots whose spell no point of the stage names.
	private unsafe void WriteCarnivaleSet()
	{
		var slots = DataCenter.BluSlots;
		if (_carnivaleWrite.Slot >= 0)
		{
			if (slots[_carnivaleWrite.Slot] == _carnivaleWrite.Spell)
			{
				_carnivaleWrite = (-1, 0, DateTime.MinValue);
			}
			else if ((DateTime.UtcNow - _carnivaleWrite.At).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}
			else
			{
				CarnivaleStatus = Loc.Say($"The game did not take {SpellName(_carnivaleWrite.Spell, 0)} in slot {_carnivaleWrite.Slot + 1} - stopped.");
				_carnivaleQueue = [];
				_carnivaleWrite = (-1, 0, DateTime.MinValue);
				return;
			}
		}

		if (_carnivaleQueue.Count == 0)
		{
			return;
		}

		var manager = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance();
		var player = Player;
		if (DataCenter.InCombat || player == null || player.IsCasting || manager == null || manager->ActionQueued
			|| Svc.Condition[Dalamud.Game.ClientState.Conditions.ConditionFlag.BetweenAreas]
			|| Svc.Condition[Dalamud.Game.ClientState.Conditions.ConditionFlag.BetweenAreas51])
		{
			return;
		}

		var spell = _carnivaleQueue[0];
		_carnivaleQueue.RemoveAt(0);
		if (Array.IndexOf(slots, spell) >= 0)
		{
			return;
		}

		var slot = FreeSlot(slots);
		if (slot < 0)
		{
			CarnivaleStatus = Loc.Say($"No slot left for {SpellName(spell, 0)} - every slot holds a spell of the guide.");
			_carnivaleQueue = [];
			return;
		}

		var old = slots[slot];
		manager->AssignBlueMageActionToSlot(slot, spell);
		_carnivaleWrite = (slot, spell, DateTime.UtcNow);
		DefenseTrace.Line($"carnivale set: stage {CarnivaleStage}, slot {slot + 1} #{old} -> {SpellName(spell, 0)} #{spell} (on the player's click)");
		if (_carnivaleQueue.Count == 0)
		{
			CarnivaleStatus = Loc.Say($"Set written for stage {CarnivaleStage}.");
		}
	}

	/// <summary>
	/// Returns the index of a spell set slot to write to: an empty one, else the last whose spell neither the stage's
	/// stored sets nor the proposal use; -1 when every slot is needed.
	/// </summary>
	private static int FreeSlot(uint[] slots)
	{
		var empty = Array.IndexOf(slots, 0u);
		if (empty >= 0)
		{
			return empty;
		}

		var named = new HashSet<uint>();
		if (CarnivaleSets.Stages.TryGetValue(CarnivaleStage, out var points))
		{
			foreach (var point in points)
			{
				foreach (var number in point.Spells)
				{
					_ = named.Add(SpellOf(number));
				}
			}
		}

		foreach (var pick in CarnivaleProposal)
		{
			_ = named.Add(pick.Spell);
		}

		for (var i = slots.Length - 1; i >= 0; i--)
		{
			if (!named.Contains(slots[i]))
			{
				return i;
			}
		}

		return -1;
	}

	// Spellbook number -> action, through AozActionTransient (Number) and AozAction (Action), which share their rows.
	private static uint SpellOf(uint number)
	{
		if (_spellByNumber == null)
		{
			_spellByNumber = [];
			var actions = Service.GetSheet<Lumina.Excel.Sheets.AozAction>();
			foreach (var row in Service.GetSheet<Lumina.Excel.Sheets.AozActionTransient>())
			{
				if (row.Number != 0 && actions.GetRowOrDefault(row.RowId) is { } aoz)
				{
					_spellByNumber[row.Number] = aoz.Action.RowId;
				}
			}
		}

		return _spellByNumber.TryGetValue(number, out var id) ? id : 0;
	}

	/// <summary>
	/// Returns the spell's name from the game sheet, or "spell" with its book number when it has none.
	/// </summary>
	private static string SpellName(uint id, uint number)
	{
		return Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(id)?.Name.ToString() is { Length: > 0 } name
			? name
			: $"spell {number}";
	}

	// The stage names in the client's language: the Masked Carnivale's duties, ordered by their content.
	private static List<string> StageNames()
	{
		if (_stageNames != null)
		{
			return _stageNames;
		}

		var duties = new List<(uint Content, string Name)>();
		foreach (var row in Service.GetSheet<Lumina.Excel.Sheets.ContentFinderCondition>())
		{
			if (row.ContentType.RowId == (uint)TerritoryContentType.TheMaskedCarnivale)
			{
				duties.Add((row.Content.RowId, row.Name.ToString()));
			}
		}

		duties.Sort((a, b) => a.Content.CompareTo(b.Content));
		_stageNames = [];
		foreach (var duty in duties)
		{
			_stageNames.Add(duty.Name);
		}

		return _stageNames;
	}
}
