using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Writes each window of the Crucible (name begins with "XBM") with its values to DefenseTrace.log at its first setup
/// and refresh in a run, the shop and the team screen before a board at every opening, and clicks on the windows that
/// start a board. Also learns ranks and HP points from the result window and the gear held.
/// </summary>
internal static class CrucibleWindowTrace
{
	private const string Prefix = "XBM";
	private static readonly HashSet<string> _seen = [];
	private static int _run = -1;

	/// <summary>
	/// Registers the listeners for the Crucible's windows, for input on the windows that may start a board and for
	/// territory changes.
	/// </summary>
	public static void Enable()
	{
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PostSetup, OnWindow);
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PostRefresh, OnWindow);
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PreReceiveEvent, StartWindows, OnTeamWindowEvent);
		Svc.ClientState.TerritoryChanged += OnTerritoryChanged;
	}

	// K7 (A821, A824): every click and input of the windows that may start a board - the team window, the board choice and
	// the duty confirmation -, so that RSR's "Start" can send the one that does. No source names it: LazyCrucible lists
	// "challenge = [8]" on the board choice and "commence" on the confirmation as inputs it never sends. It only listens.
	private const string ConfirmWindow = "ContentsFinderConfirm";
	private static readonly string[] StartWindows = ["XBMPetParty", "XBMStageList", "XBMStageDetailList", "XBMStageMap", ConfirmWindow];

	// The duty confirmation shows for every duty; it counts only after a Crucible window had an event in this territory.
	private static bool _crucibleEventSeen;

	private static void OnTerritoryChanged(uint territory)
	{
		_crucibleEventSeen = false;
	}

	/// <summary>
	/// Traces each click or input on the windows that may start a Crucible board, with event type, parameter and node.
	/// The duty confirmation counts only after a Crucible window had an event in this territory.
	/// </summary>
	private static unsafe void OnTeamWindowEvent(AddonEvent type, AddonArgs args)
	{
		try
		{
			if (args is not AddonReceiveEventArgs received)
			{
				return;
			}

			// Clicks and input only: the pointer moving over the window sends events of its own every frame.
			if (BestiaryTrace.PointerOnly((AtkEventType)received.AtkEventType))
			{
				return;
			}

			var confirm = args.AddonName == ConfirmWindow;
			if (confirm && !_crucibleEventSeen)
			{
				return;
			}

			_crucibleEventSeen |= !confirm;
			var atkEvent = (AtkEvent*)received.AtkEvent;
			var node = atkEvent == null || atkEvent->Node == null ? 0u : atkEvent->Node->NodeId;
			DefenseTrace.Line($"crucible window {args.AddonName} event: type {(AtkEventType)received.AtkEventType}, param {received.EventParam}, "
				+ $"node {node}, in the board {DataCenter.IsInCrucible}");
		}
		catch (Exception ex)
		{
			// Written once per place by ExceptionTrace (A798); the game's event goes on.
			Svc.Log.Warning($"[CrucibleWindowTrace] start window event not read: {ex.Message}");
		}
	}

	// K7 (A799): the board's result window - per familiar of the team its rank before and after the run, not synced, read in
	// a trace: value 72 the count, from 73 the icons (242000 plus the Bestiary number), from 121 the ranks
	// before and from 137 after, in blocks of 16.
	private const string ResultWindow = "XBMResult";
	private const int ResultCount = 72;
	private const int ResultFirstIcon = 73;
	private const int ResultBlock = 16;
	private const int ResultRankBeforeBlock = 3;
	private const int ResultRankAfterBlock = 4;
	private const int FamiliarIconBase = 242000;

	// A1011 (concept 21, "Gerade der LP-Punkte"): the result window's player HP at the end (value 11) and the points
	// they brought (value 12), read in 39 result windows (the points on one line with the HP on each board).
	private const int ResultHp = 11;
	private const int ResultHpPoints = 12;
	private const string ResultHpSeen = "XBMResult hp points";

	// Once a run, at the first refresh that holds both values with HP.
	/// <summary>
	/// Hands the player's HP at the end and the points they brought from the result window's values to CrucibleBoard
	/// and returns true; false without recording while one is missing, not a number or the HP are 0. Does not itself
	/// limit to once a run: the caller does.
	/// </summary>
	private static unsafe bool ReadResultHpPoints(AtkValue* values, uint count)
	{
		if (!BestiaryTrace.TryReadValue(values, count, ResultHp, out var hp) || hp.Type != AtkValueType.UInt || hp.UInt == 0
			|| !BestiaryTrace.TryReadValue(values, count, ResultHpPoints, out var points) || points.Type != AtkValueType.UInt)
		{
			return false;
		}

		CrucibleBoard.RecordHpPoints(CrucibleBoard.CurrentBoard, hp.UInt, points.UInt);
		return true;
	}

	// Every value is checked - icon of a familiar, ranks within the highest, after not below before -; one that fails drops
	// the whole reading, and the trace says so.
	/// <summary>
	/// Learns each familiar's rank after the run from the result window's values. Every value is checked - icon of a
	/// familiar, ranks within the highest, after not below before -; one that fails drops the whole reading, and the
	/// trace says so; without a valid count of familiars it does nothing, untraced.
	/// </summary>
	private static unsafe void ReadResultRanks(AtkValue* values, uint count)
	{
		if (!BestiaryTrace.TryReadValue(values, count, ResultCount, out var countValue) || countValue.Type != AtkValueType.UInt
			|| countValue.UInt == 0 || countValue.UInt > ResultBlock)
		{
			return;
		}

		var maxRank = CrucibleBoard.MaxRank;
		var ranks = new List<(BeastmasterPet, int, int)>((int)countValue.UInt);
		for (var i = 0; i < (int)countValue.UInt; i++)
		{
			if (!BestiaryTrace.TryReadValue(values, count, ResultFirstIcon + i, out var icon)
				|| !BestiaryTrace.TryReadValue(values, count, ResultFirstIcon + (ResultRankBeforeBlock * ResultBlock) + i, out var before)
				|| !BestiaryTrace.TryReadValue(values, count, ResultFirstIcon + (ResultRankAfterBlock * ResultBlock) + i, out var after))
			{
				DefenseTrace.Line($"crucible result: ranks not read - value {i} of the familiars unreadable");
				return;
			}

			var pet = icon.Int - FamiliarIconBase;
			if (icon.Type != AtkValueType.Int || pet <= 0 || !Enum.IsDefined((BeastmasterPet)(byte)pet) || pet > byte.MaxValue
				|| before.Type != AtkValueType.UInt || after.Type != AtkValueType.UInt
				|| before.UInt == 0 || after.UInt < before.UInt || (maxRank > 0 && after.UInt > maxRank))
			{
				DefenseTrace.Line($"crucible result: ranks not read - familiar {i} does not read as one (icon {icon.Int}, ranks {before.UInt} to {after.UInt})");
				return;
			}

			ranks.Add(((BeastmasterPet)(byte)pet, (int)before.UInt, (int)after.UInt));
		}

		CrucibleBoard.RecordFamiliarRanks(ranks);
	}

	// K13 (A808): the windows that list the gear held, each from its first value - ten places of five values (held, -, icon,
	// XBMItem row, name), read in four days of traces (the Sacrifice Ring on place 1 in each).
	private const int HudGearFirst = 60;
	private const int TreasureGearFirst = 75;
	private const int BootyGearFirst = 78;
	private const int ShopGearFirst = 205;
	private const int GearPlaces = 10;
	private const int GearPlaceValues = 5;
	private const int GearRowValue = 3;

	/// <summary>
	/// Returns the index of the first value of the held-gear list in the named Crucible window, or -1 for a window
	/// without one.
	/// </summary>
	private static int GearListStart(string addon) => addon switch
	{
		"XBMContentsMainHUD" => HudGearFirst,
		"XBMContentsTreasure" => TreasureGearFirst,
		"XBMContentsBooty" => BootyGearFirst,
		"XBMContentsItemShop" => ShopGearFirst,
		_ => -1,
	};

	// K13 (A808): the gear the window shows held; nothing when the window is not filled yet or a place does not read as the
	// layout says - then what was known stays.
	private static unsafe void ReadGearHeld(AtkValue* values, uint count, int first)
	{
		if (count < first + (GearPlaces * GearPlaceValues))
		{
			return;
		}

		var gear = new List<ushort>(GearPlaces);
		for (var i = 0; i < GearPlaces; i++)
		{
			var at = first + (i * GearPlaceValues);
			if (!BestiaryTrace.TryReadValue(values, count, at, out var held) || held.Type != AtkValueType.Bool)
			{
				return;
			}

			if (!held.Bool)
			{
				continue;
			}

			if (!BestiaryTrace.TryReadValue(values, count, at + GearRowValue, out var row) || row.Type != AtkValueType.UInt
				|| row.UInt == 0 || row.UInt > ushort.MaxValue)
			{
				return;
			}

			gear.Add((ushort)row.UInt);
		}

		BeastmasterRotation.NoteGearHeld(gear, GearPlaces);
	}

	/// <summary>Removes the window listeners and the territory handler; what was seen stays in memory.</summary>
	public static void Disable()
	{
		Svc.AddonLifecycle.UnregisterListener(OnWindow);
		Svc.AddonLifecycle.UnregisterListener(OnTeamWindowEvent);
		Svc.ClientState.TerritoryChanged -= OnTerritoryChanged;
	}

	/// <summary>
	/// Writes the values of each Crucible window to the trace once per run, the shop and the team screen at every
	/// opening. Also takes the familiar ranks and HP points from the result window and the held gear from the windows
	/// that list it.
	/// </summary>
	private static unsafe void OnWindow(AddonEvent type, AddonArgs args)
	{
		// A796: also the team screen before a board - since 7.58 it shows the true rank beside the synced one, which no
		// structure of the client names yet (concept 21, K7 "Leveln").
		if (!args.AddonName.StartsWith(Prefix, StringComparison.Ordinal)
			|| !(DataCenter.IsInCrucible || BeastmasterRotation.CrucibleTeamScreenOpen(out _)))
		{
			return;
		}

		var (count, values) = args switch
		{
			AddonSetupArgs setup => (setup.AtkValueCount, setup.AtkValues),
			AddonRefreshArgs refresh => (refresh.AtkValueCount, refresh.AtkValues),
			_ => (0u, nint.Zero),
		};
		if (CrucibleBoard.Run != _run)
		{
			_run = CrucibleBoard.Run;
			_seen.Clear();
		}

		// A796: a shop and the team screen before a board at every opening - each shop offers other wares, and the gear held
		// changes between them; the other windows once a run. A808: with the refresh that brings their values.
		var everyOpening = type == AddonEvent.PostSetup
			&& (args.AddonName == "XBMContentsItemShop" || (args.AddonName == "XBMPetParty" && !DataCenter.IsInCrucible));
		if (args.AddonName == ResultWindow && type == AddonEvent.PostRefresh)
		{
			ReadResultRanks((AtkValue*)values, count);
			if (!_seen.Contains(ResultHpSeen) && ReadResultHpPoints((AtkValue*)values, count))
			{
				_ = _seen.Add(ResultHpSeen);
			}
		}

		if (type == AddonEvent.PostRefresh && DataCenter.IsInCrucible && GearListStart(args.AddonName) is >= 0 and var first)
		{
			ReadGearHeld((AtkValue*)values, count, first);
		}

		// A808: their values come with the refresh after the setup (the setup holds none) - each opening writes its refresh.
		if (everyOpening)
		{
			_ = _seen.Remove($"{args.AddonName} {AddonEvent.PostRefresh}");
		}

		if (everyOpening || _seen.Add($"{args.AddonName} {type}"))
		{
			DefenseTrace.Line($"crucible window {args.AddonName} {type}: {BestiaryTrace.Values((AtkValue*)values, count)}");
		}
	}
}
