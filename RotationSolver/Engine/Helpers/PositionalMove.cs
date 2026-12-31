using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Hooks.ActionEffectTypes;
using RotationSolver.Integrations.IPC;
using RotationSolver.Updaters;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 02, "Bewegung in die Seite über BossMods Bewegungsmodul" (A928): while the next GCD of a melee needs a side the
/// player is not on and True North does not cover it, BossMod's "Automatic movement" with "Goes to specified positional"
/// walks him into that side - BossMod's pathfinding, danger map, special modes and input handling, no hook of RSR's own.
/// RSR switches its own preset on only for that window and off when the GCD is pressed or a condition falls, and never
/// while BossMod's AI steers or another preset is active; a BossMod without presets has its AI switched on for the window
/// instead (A1614). The step is short (A1432): at most an eighth of a turn around the
/// target, and without a BossMod module of the fight only over an edge the player already stands at. It judges itself: a
/// press from a reported place on the side that the game still judges a miss, or an enemy hit the step may have caused,
/// stops it for that target, a second one for the area.
/// </summary>
internal static class PositionalMove
{
	private const string PresetName = BossModMove.PositionalPreset;
	private const string PositionalModule = "BossMod.Autorotation.MiscAI.GoToPositional";

	// BossMod's preset format: module type names, then track and option names (BossModReborn 8d5ff8e21, JsonPresetConverter).
	// "Pathfind" moves by BossMod's pathfinding to the best spot of the goal zones; "Small" keeps 0.5 y inside the side.
	private const string PresetJson = "{\"Name\":\"" + PresetName + "\",\"Modules\":{"
		+ "\"BossMod.Autorotation.MiscAI.NormalMovement\":[{\"Track\":\"Destination\",\"Option\":\"Pathfind\"}],"
		+ "\"" + PositionalModule + "\":[{\"Track\":\"EdgeBuffer\",\"Option\":\"Small\"}]}}";

	// How far inside the side "Small" ends the step.
	private const float EdgeBuffer = 0.5f;

	// The buffer and one cell of BossMod's map, as wide as the buffer (ArenaBounds): where the last step into the other side
	// ends.
	private const float EdgeReach = 1f;

	private static bool _created, _refused, _active, _leftoverChecked;

	/// <summary>
	/// True while BossMod walks the player into a positional's side for RSR: by RSR's own preset, or in a BossMod
	/// without presets by its AI, lent for the window.
	/// </summary>
	internal static bool Active => _active;
	private static uint _windowAction;
	private static ulong _windowTarget;
	private static EnemyPositional _windowSide;
	private static string _windowName = string.Empty;

	// Where the player stood when the window opened: a hit that reaches this place too is not the step's.
	private static Vector3 _windowFrom;

	// Where he stood when it closed, until PositionalWatch.ReportStep later: BossMod stops walking with the window.
	private static Vector3? _closedAt;
	private static DateTime _closedTime;
	private static bool _ownKeys;

	// How far he came from the place the window opened at.
	private static float _walked;

	// The window that ended with its GCD pressed, judged when the game's answer arrives (PositionalWatch.Landed).
	private static uint _judgeAction;
	private static ulong _judgeTarget;

	private static readonly HashSet<ulong> _stoppedTargets = [];

	// Concept 02 (A948): the facing each enemy had when first seen in this area. One that holds the player as its target
	// and has turned since turns with him; a training dummy holds him and never turns. Exact comparison: a facing nobody
	// changes is the same float frame after frame.
	private static readonly Dictionary<ulong, float> _firstFacing = [];

	// code.md, "Entscheidung zur Laufzeit": the first failure stops the move for its target, the next for the area.
	private static bool _failedInArea, _offInArea;
	private static string? _tracedWhyNot;

	/// <summary>
	/// Runs the walk into a positional each frame: turns RSR's own BossMod preset off if an earlier session left it on,
	/// measures the time after a closed window, then opens the window the next GCD needs or closes the open one.
	/// </summary>
	internal static void Update()
	{
		// RSR's own preset left active by a session that ended without closing it (a crash) is switched off once.
		if (!_leftoverChecked && BMRInfo_IPCSubscriber.IsEnabled)
		{
			_leftoverChecked = true;
			if (!_active && BossModIpc.HasPresets && BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() == PresetName)
			{
				BossModMove.Clear(PresetName, "positional move");
				DefenseTrace.Line($"positional move: {PresetName} was still active from an earlier session - switched off");
			}
		}

		MeasureAfterWindow();

		if (Wanted(out var why) is { } window)
		{
			Open(window);
		}
		else
		{
			Close(why);
		}
	}

	/// <summary>
	/// Takes the game's verdict on a positional press, margin radians inside its side (negative outside): only for the
	/// press that ended a walk it traces the verdict, and a miss on the side, without True North and from a reported
	/// place, stops the walk for that target, a second failure for the area.
	/// </summary>
	internal static void Judged(uint actionId, ulong targetId, float margin, bool hit, bool miss, bool trueNorth, bool reported)
	{
		if (actionId != _judgeAction || targetId != _judgeTarget || _judgeAction == 0)
		{
			return;
		}

		_judgeAction = 0;
		var verdict = hit == miss ? "unknown" : hit ? "hit" : "miss";
		DefenseTrace.Line($"positional move: {_windowName} pressed {float.RadiansToDegrees(margin):F1}° inside its side, "
			+ $"true north {(trueNorth ? "yes" : "no")} - {verdict}{(reported ? string.Empty : ", still walking or just arrived")}");

		// Pressed before the server had the new place, the miss says nothing about the side.
		if (!trueNorth && margin >= 0f && miss && !hit && reported)
		{
			Fail(targetId, "on the side the game still judged a miss");
		}
	}

	/// <summary>
	/// An enemy action other than a raidwide reached the player: while BossMod walks him for a positional, the move stops,
	/// unless the hit would have found him where he stood before (concept 02, "Welcher Treffer zählt", A1432).
	/// </summary>
	internal static void HitOnPlayer(ActionEffectSet set, Lumina.Excel.Sheets.Action action, bool marked)
	{
		if (!_active)
		{
			return;
		}

		var name = action.Name.ToString();
		if (marked || HitsOldPlaceToo(set, action))
		{
			DefenseTrace.Line($"positional move: {name} hit you, it would have at the old place too - not counted");
			return;
		}

		Fail(_windowTarget, $"{name} hit you while BossMod walked you");
	}

	// What is aimed at the player follows him; a circle covers both places or not. A cone, a line and a ring hit by side
	// and direction, and their shape is not known for every action: they count.
	private static bool HitsOldPlaceToo(ActionEffectSet set, Lumina.Excel.Sheets.Action action)
	{
		if (Player.Object is not { } player)
		{
			return false;
		}

		if (set.Target?.GameObjectId == player.GameObjectId)
		{
			return true;
		}

		if ((CastType)action.CastType != CastType.Circle || action.TargetArea || (set.Target ?? set.Source) is not { } centre)
		{
			return false;
		}

		var reach = action.EffectRange + player.HitboxRadius
			+ (centre.GameObjectId == set.Source?.GameObjectId ? 0f : centre.HitboxRadius);
		return Flat(player.Position - centre.Position) <= reach && Flat(_windowFrom - centre.Position) <= reach;
	}

	private static float Flat(Vector3 way) => new Vector2(way.X, way.Z).Length();

	/// <summary>
	/// Ends a running positional walk and clears everything learned for the area: enemies it was stopped for, their
	/// first facings, the failure count and the pending judgement.
	/// </summary>
	internal static void AreaChanged()
	{
		Close("area changed");
		_stoppedTargets.Clear();
		_firstFacing.Clear();
		_failedInArea = _offInArea = false;
		_judgeAction = 0;
		_closedAt = null;
		_tracedWhyNot = null;
	}

	internal static void Dispose() => Close("RSR unloads");

	/// <summary>
	/// One occasion for a positional walk: the GCD, its target, the side it needs and the action's name.
	/// </summary>
	private readonly record struct Window(uint Action, ulong Target, EnemyPositional Side, string Name);

	/// <summary>
	/// Returns the positional walk the next GCD calls for, or null with the reason in why. Needs MoveIntoPositionals, a
	/// melee job in PvE combat, BossMod free to walk and a side near enough to reach in time; an open window stays
	/// while its GCD and side hold.
	/// </summary>
	private static Window? Wanted(out string why)
	{
		why = string.Empty;
		var side = ActionUpdater.DesiredPositional;
		if (!Service.Config.MoveIntoPositionals || !DataCenter.IsActivated() || !DataCenter.InCombat || DataCenter.IsPvP
			|| DataCenter.Role != JobRole.Melee || side is not (EnemyPositional.Rear or EnemyPositional.Flank)
			|| ActionUpdater.NextGCDAction is not { } gcd || gcd.Target.Target is not { } target || Player.Object is not { } player)
		{
			why = "no side needed";
			return null;
		}

		if (!_firstFacing.ContainsKey(target.GameObjectId))
		{
			_firstFacing[target.GameObjectId] = target.Rotation;
		}

		var keep = _active && gcd.ID == _windowAction && target.GameObjectId == _windowTarget && side == _windowSide;
		if (!keep && target.FindEnemyPositional() == side)
		{
			why = "on the side";
			return null;
		}

		// A positional ability woven before this GCD - Trick Attack - needs where the player stands now.
		if (ActionUpdater.NextAction is IBaseAction next && next != gcd && ConfigurationHelper.ActionPositional.ContainsKey((ActionID)next.ID))
		{
			why = $"{next.Name} first";
			return null;
		}

		why = _offInArea ? "a second failure in this area"
			: _stoppedTargets.Contains(target.GameObjectId) ? "a failure at this target"
			: TurnsWithPlayer(target, player) ? "the target turns with you"
			: !BMRInfo_IPCSubscriber.IsEnabled ? "BossMod is not running"
			: _refused ? "BossMod refused the preset"
			: DeathCounterMove.Active ? "a death counter runs"
			: BossModMove.AiWalks() ? "BossMod's AI walks you in this fight"
			: GazeWatch.AnyPending() ? "a gaze is due"
			: FacingHold.Pending() ? "a forced march is due"
			: BossModMove.ForeignPreset() is { } other ? $"your BossMod preset {other} is active"
			: BossModMove.MovementPaused ? "BossMod's movement is paused"
			: Svc.Targets.Target?.GameObjectId != target.GameObjectId ? "the weaponskill goes at another enemy than your target"
			: TooFar(target, player, side, keep);
		if (why.Length > 0)
		{
			TraceWhyNot(why);
			return null;
		}

		return new Window(gcd.ID, target.GameObjectId, side, gcd.Name);
	}

	// Concept 02, "Höchstweg" and "Ohne laufendes BossMod-Modul" (A1432): the edge of the needed side is the nearest one, or
	// the player would be led around the target; without a module BossMod's map only knows areas with a cast bar. "Nur ein
	// Schritt, der ankommt" (A1613): a step that is not over when RSR decides on True North, or when the server last hears
	// of the place before the GCD, moves the player for nothing; a step that runs already is not taken back.
	private static string TooFar(IBattleChara target, IGameObject player, EnemyPositional side, bool keep)
	{
		if (PositionalWatch.MarginTo(target, side) is not { } margin || margin >= 0f)
		{
			return string.Empty;
		}

		if (-margin > PositionalWatch.HalfQuarter)
		{
			return "the side is more than an eighth of a turn away";
		}

		var toEdge = Flat(player.Position - target.Position) * MathF.Sin(-margin);
		if (!DataCenter.BMRHasActiveModule && toEdge > EdgeReach)
		{
			return "no BossMod module runs and you do not stand at the edge";
		}

		var due = MathF.Max(PositionalWatch.ReportStep, CustomRotation.TrueNorthDue);
		return !keep && KillOrder.OwnSpeed is > 0f and var speed && (toEdge + EdgeBuffer) / speed > DataCenter.DefaultGCDRemain - due
			? "the step would come too late for the GCD" : string.Empty;
	}

	private static bool TurnsWithPlayer(IBattleChara target, IGameObject player)
	{
		return target.TargetObjectId == player.GameObjectId
			&& _firstFacing.TryGetValue(target.GameObjectId, out var first) && target.Rotation != first;
	}

	/// <summary>
	/// Starts the walk for this window: creates RSR's BossMod preset on first use and hands BossMod the side to go to.
	/// Does nothing when the window is open already; a refusal is traced and, without preset support, blocks the target
	/// for this area.
	/// </summary>
	private static void Open(Window window)
	{
		if (BossModIpc.HasPresets && !_created)
		{
			// Without BossMod's preset interface (an older BossMod) nothing is decided; it is asked again next time.
			if (BMRInfo_IPCSubscriber.PresetsCreate?.Invoke(PresetJson, true) is not { } created)
			{
				TraceWhyNot("BossMod has no preset interface");
				return;
			}

			_created = true;
			_refused = !created;
			if (_refused)
			{
				DefenseTrace.Line($"positional move: BossMod refused the preset {PresetName} - its modules or options have other names now");
				return;
			}
		}

		if (_active && window.Action == _windowAction && window.Target == _windowTarget && window.Side == _windowSide)
		{
			return;
		}

		if (!Walks(window.Side))
		{
			// Without presets a refusal takes the AI back and stands until BossMod names its settings otherwise; asked every
			// frame, each time setting and clearing the others, it would also fill the trace.
			Close("BossMod did not take the side");
			TraceWhyNot("BossMod did not take the side");
			if (!BossModIpc.HasPresets)
			{
				_ = _stoppedTargets.Add(window.Target);
			}

			return;
		}

		if (!_active || window.Target != _windowTarget)
		{
			_windowFrom = Player.Object?.Position ?? default;
		}

		_active = true;
		(_windowAction, _windowTarget, _windowSide, _windowName) = (window.Action, window.Target, window.Side, window.Name);
		_tracedWhyNot = null;
		DefenseTrace.Line($"positional move: BossMod walks you to the {window.Side.ToString().ToLowerInvariant()} for {window.Name}");
	}

	// Without presets the AI walks in the mode that only goes to the side: no dodging, no following, no target of its own.
	/// <summary>
	/// Hands BossMod the side to go to and returns whether it accepted: through RSR's preset, switched on if it is not
	/// yet; without presets by taking BossMod's AI in the mode that only goes to the side: no dodging, no following, no
	/// target of its own.
	/// </summary>
	private static bool Walks(EnemyPositional side)
	{
		if (!BossModIpc.HasPresets)
		{
			return BossModMove.TakeAi(PresetName, [("MovementMode", "PositionalOnly"), ("FollowRSRDesiredPositional", "false"), ("DesiredPositional", side.ToString())],
				[("AllowActions", "false")]);
		}

		return BMRInfo_IPCSubscriber.PresetsAddTransientStrategy?.Invoke(PresetName, PositionalModule, "Positional", side.ToString()) == true
			&& (_active || BMRInfo_IPCSubscriber.PresetsSetActive?.Invoke(PresetName) == true);
	}

	/// <summary>
	/// Ends the open positional walk, takes RSR's preset off BossMod, measures how far the player came and, when the
	/// GCD was pressed, marks it for judgement. Does nothing when no walk is open.
	/// </summary>
	private static void Close(string why)
	{
		if (!_active)
		{
			return;
		}

		_active = false;
		(_closedAt, _closedTime, _ownKeys) = (Player.Object?.Position, DateTime.UtcNow, false);
		_walked = _closedAt is { } at ? Flat(at - _windowFrom) : 0f;
		BossModMove.Clear(PresetName, "positional move");

		// Pressed: the next GCD is another one now; its answer judges the move.
		if (ActionUpdater.NextGCDAction?.ID != _windowAction)
		{
			(_judgeAction, _judgeTarget) = (_windowAction, _windowTarget);
		}

		DefenseTrace.Line($"positional move: off for {_windowName} - {why}");
	}

	// Concept 02, "Tragende Annahmen" (A1432): whether BossMod stopped walking with the window, or the player walked on by his own keys.
	private static void MeasureAfterWindow()
	{
		if (_closedAt is not { } from)
		{
			return;
		}

		_ownKeys |= DataCenter.BMRMoveRequested;
		if (_active || Player.Object is not { } player)
		{
			_closedAt = null;
		}
		else if ((DateTime.UtcNow - _closedTime).TotalSeconds >= PositionalWatch.ReportStep)
		{
			_closedAt = null;
			DefenseTrace.Line($"positional move: {Flat(player.Position - from):F1} y further after the window, your own keys {(_ownKeys ? "yes" : "no")}, {_walked:F1} y in it");
		}
	}

	/// <summary>
	/// Ends the walk after a failure and blocks it for this target; the second failure blocks it for the whole area.
	/// </summary>
	private static void Fail(ulong targetId, string why)
	{
		Close(why);
		_ = _stoppedTargets.Add(targetId);
		_offInArea = _failedInArea;
		_failedInArea = true;
		DefenseTrace.Line(_offInArea
			? $"positional move: stopped for this area - {why}, the second time"
			: $"positional move: stopped for this target - {why}");
	}

	/// <summary>
	/// Writes why no positional walk starts to the trace, only when the reason differs from the last one written.
	/// </summary>
	private static void TraceWhyNot(string why)
	{
		if (_tracedWhyNot != why)
		{
			_tracedWhyNot = why;
			DefenseTrace.Line($"positional move: not now - {why}");
		}
	}
}
