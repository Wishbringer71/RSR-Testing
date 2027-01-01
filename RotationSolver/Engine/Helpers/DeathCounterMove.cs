using ECommons.GameHelpers;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Lets BossMod walk the player to the cure while a status that kills at zero and healing does not end runs on him: by
/// RSR's own preset or, where BossMod has no presets, its AI; never over another active preset. An AI of the player's that
/// walks already is lent the values for the counter, unsaved - with presets only the mode "Full" for "Positional only". A
/// second failure stops it for that status in the area.
/// </summary>
internal static class DeathCounterMove
{
	private const string PresetName = BossModMove.DeathCounterPreset;

	// BossMod's preset format: module type name, then track and option names (BossModReborn d73435e, NormalMovement).
	private const string PresetJson = "{\"Name\":\"" + PresetName + "\",\"Modules\":{"
		+ "\"BossMod.Autorotation.MiscAI.NormalMovement\":[{\"Track\":\"Destination\",\"Option\":\"Pathfind\"}]}}";

	// Without presets BossMod's AI walks him (A1614), his own AI included: the fight's module alone says where he stands, so
	// nothing else in the AI's settings may draw him elsewhere - to a fixed spot it walks without reading the module's zones -,
	// and it neither targets nor acts.
	private static readonly (string Name, string Value)[] _fullMovement = [("MovementMode", "Full")];
	private static readonly (string Name, string Value)[] _moduleAlone =
	[
		("AllowActions", "false"), ("FollowSlot", "0"), ("FollowTarget", "false"), ("StayNearTarget", "false"), ("StayNearRole", "None"),
		("LooseFollow", "false"), ("StayInLeylines", "false"), ("AlwaysGoToPositional", "false"), ("MoveToFixedSpot", "false"), ("UptimeRange", "Any"),
	];

	private static bool _created, _refused, _leftoverChecked;
	private static uint _status;
	private static string _statusName = string.Empty;
	private static float _left;
	private static DateTime _openedAt;

	// Review A990: a counter that ended is judged only once its last time left and a GCD have passed - the death at its
	// expiry may come a frame after the status went, and a cleansed one must show no death in that span.
	private static (uint Status, string Name, float Left, float Walked, DateTime Until)? _verdictDue;
	// code.md, "Entscheidung zur Laufzeit": a move that costs only damage when wrong stays after the first failure; the
	// second one for a status ends it until the area changes.
	private static readonly HashSet<uint> _failedOnce = [], _off = [];
	private static string? _tracedWhyNot;
	// Review A1001: the counter BossMod did not take the preset for - asked once per counter, not every frame.
	private static uint _notTakenFor;

	// A1003: BossMod's AI movement mode, read once per counter; the value RSR replaced with "Full", null while it has not.
	private const string ModeNode = "AIConfig", ModeField = "MovementMode", ModeFull = "Full", ModePositional = "PositionalOnly";
	private static uint _modeAskedFor;
	private static string? _modeLentFrom;
	// A1530: BossMod named its effective mode, so "Full" stands as its override; whether another plugin had set one before.
	private static bool _modeByOverride, _modeOverriddenBefore;
	// Without presets: the counter's values stand on the player's own running AI.
	private static bool _aiLent;

	// A1396: BossMod reads its goal zones only while the player is not casting, and computes the way beside the game thread:
	// one frame asks, one computes, one takes the answer. RSR's updates come at most once a frame, so counting them never
	// counts too few. An answer that shows only after the next cast has begun came later, and the wait grows by one.
	private const int ShortestReply = 3;
	private static int _reply = ShortestReply, _castFree, _castRuns;
	private static bool _lateAnswerCounted;

	// The gaze pause, and how long the way was when the walk was last seen under way.
	private static bool _standsForGaze;
	private static float _wayLeft;

	// RSR acts for a counter: its preset walks the player or it set BossMod's AI to full movement.
	private static bool Acting => _status != 0;

	/// <summary>
	/// No spell with a cast time starts now (concept 03, "Tödlicher Zähler", A1396): BossMod has a way to the cure, and a
	/// cast would hold the player on it, or he stands for a gaze and walks on right after it.
	/// </summary>
	internal static bool HoldsCasts => Acting && (_standsForGaze || DataCenter.BMRIsNavigating);

	/// <summary>
	/// Whether the press of this spell waits for BossMod's answer: cast upon cast leaves no frame without one, and BossMod
	/// would never find the way (A1396). Only the press waits, a few frames; the rotation's choice stays.
	/// </summary>
	internal static bool AwaitsWay(IAction? action)
		=> Acting && _castFree < _reply && action is IBaseAction { Info.CastTime: > 0f };

	/// <summary>RSR's own preset walks the player now; the positional move gives way while it does.</summary>
	internal static bool Active { get; private set; }

	/// <summary>
	/// Per frame: follows the death counter on the player, judges the last one, and starts, pauses or ends BossMod's
	/// walk to the cure. It runs only with MoveToEndDeathCounter on, RSR active and in combat, and not for a status
	/// switched off in this area.
	/// </summary>
	internal static void Update()
	{
		if (BossModIpc.HasPresets)
		{
			_ = BossModMove.AiWalks();
		}

		if (!_leftoverChecked && BMRInfo_IPCSubscriber.IsEnabled)
		{
			_leftoverChecked = true;
			if (!Active && BossModIpc.HasPresets && BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() == PresetName)
			{
				BossModMove.Clear(PresetName, "death counter move");
				DefenseTrace.Line($"death counter move: {PresetName} was still active from an earlier session - switched off");
			}
		}

		var player = Player.Object;
		CountCastFree(player);
		JudgeDue(player);
		var (status, left) = player == null ? (0u, 0f) : Running(player);
		if (Acting && player == null)
		{
			Stop("no player");
		}
		else if (Acting && player!.IsDead)
		{
			// Review A1001: the counter kills only at zero - a death while it last showed more than a GCD came from elsewhere.
			if (_left > DataCenter.DefaultGCDTotal)
			{
				DefenseTrace.Line($"death counter move: you died with {_left:F1} s left on {_statusName} - not the counter");
			}
			else
			{
				Failed(_status, _statusName, (float)(DateTime.UtcNow - _openedAt).TotalSeconds);
			}

			Stop("you died");
		}
		else if (Acting && StatusHelper.TimedStatusLeft(player!, _status) <= 0f)
		{
			_verdictDue = (_status, _statusName, _left, (float)(DateTime.UtcNow - _openedAt).TotalSeconds,
				DateTime.UtcNow.AddSeconds(_left + DataCenter.DefaultGCDTotal));
			Stop("the counter ended");
		}
		else if (Acting)
		{
			// A second counter with less time does not change which one RSR walks for: the move runs until this one ends.
			_left = StatusHelper.TimedStatusLeft(player!, _status);
		}

		if (status == 0)
		{
			_notTakenFor = 0;
			_modeAskedFor = 0;
			Stop("no death counter runs");
			return;
		}

		var why = !Service.Config.MoveToEndDeathCounter ? "the option is off"
			: !DataCenter.IsActivated() ? "RSR does not play"
			: !DataCenter.InCombat ? "not in combat"
			: _off.Contains(status) ? $"off for {StatusHelper.StatusNameOf(status)} in this area - it ran out twice"
			: !BMRInfo_IPCSubscriber.IsEnabled ? "BossMod is not running"
			: string.Empty;
		if (why.Length > 0)
		{
			Stop(why);
			TraceWhyNot(why);
			return;
		}

		// With the mode or the values lent, the AI walks him: RSR's preset gives way to it and to the player's, they stay.
		var aiWalks = BossModMove.AiWalks();
		var lent = BossModIpc.HasPresets ? LendFullMovement(status, left) : aiWalks && !BossModMove.MovementPaused && LendToAi(status, left);
		why = aiWalks ? "BossMod's AI walks you in this fight"
			: BossModMove.MovementPaused ? "BossMod's movement is paused"
			: _refused ? "BossMod refused the preset"
			: BossModMove.ForeignPreset() is { } other ? $"your BossMod preset {other} is active"
			: string.Empty;
		if (why.Length > 0)
		{
			_standsForGaze = false;
			if (lent)
			{
				ClosePreset();
			}
			else
			{
				Stop(why);
				TraceWhyNot(why);
			}

			return;
		}

		if (StandsForGaze(left))
		{
			ClosePreset();
			return;
		}

		Open(status, left);
	}

	// Walking turns the player, and BossMod drops its movement only for the gazes it knows: RSR's own preset rests for the
	// lead in which the gaze watch turns him away (A1396). Not where the counter would run out on the rest of the way - it
	// kills for certain. Without a measured lead there is nothing to time the rest by.
	private static bool StandsForGaze(float left)
	{
		if (Active && DataCenter.BMRIsNavigating)
		{
			_wayLeft = MovementLock.WalkToAiDestination();
		}

		var gaze = GazeWatch.LandsIn();
		var lead = GazeWatch.MeasuredLead();
		var stands = !float.IsInfinity(lead) && gaze <= lead && left - gaze > _wayLeft;
		if (stands && !_standsForGaze && Active)
		{
			DefenseTrace.Line($"death counter move: {_statusName} stands for a gaze, {gaze:F2} s left");
		}

		return _standsForGaze = stands;
	}

	/// <summary>
	/// Counts the frames since the player last cast, up to the number BossMod needs to answer. When BossMod's way
	/// appears only just after a cast has begun, that number grows by one, as long as the wait stays under a GCD.
	/// </summary>
	private static void CountCastFree(IBattleChara? player)
	{
		if (player is not { IsCasting: true })
		{
			_castRuns = 0;
			_lateAnswerCounted = false;
			_castFree = Math.Min(_castFree + 1, _reply);
			return;
		}

		_castRuns++;
		_castFree = 0;
		var frame = AnimationLockTweak.MeanFrameTime;
		if (Active && !_lateAnswerCounted && _castRuns <= _reply && DataCenter.BMRIsNavigating
			&& frame > 0f && _reply * frame < DataCenter.DefaultGCDTotal)
		{
			_lateAnswerCounted = true;
			_reply++;
			DefenseTrace.Line($"death counter move: BossMod answered during a cast - casts wait {_reply} frames");
		}
	}

	/// <summary>
	/// Ends the move and forgets the pending verdict and the statuses that failed or were switched off, so each is
	/// tried again in the new area.
	/// </summary>
	internal static void AreaChanged()
	{
		Stop("area changed");
		_modeAskedFor = 0;
		_verdictDue = null;
		_failedOnce.Clear();
		_off.Clear();
		_tracedWhyNot = null;
	}

	internal static void Dispose() => Stop("RSR unloads");

	// The death counter on the player with the least time left, and that time.
	private static (uint Status, float Left) Running(IBattleChara player)
	{
		var found = 0u;
		var least = float.MaxValue;
		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId != 0 && status.RemainingTime > 0f && status.RemainingTime < least && StatusHelper.IsDeathCounter(status.StatusId))
			{
				found = status.StatusId;
				least = status.RemainingTime;
			}
		}

		return (found, found == 0 ? 0f : least);
	}

	// The counter RSR walked for ended: a death before its verdict is due is a failure, none a cleanse.
	private static void JudgeDue(IBattleChara? player)
	{
		if (_verdictDue is not { } due)
		{
			return;
		}

		if (player is { IsDead: true })
		{
			_verdictDue = null;
			Failed(due.Status, due.Name, due.Walked);
		}
		else if (DateTime.UtcNow > due.Until)
		{
			_verdictDue = null;
			DefenseTrace.Line($"death counter move: {due.Name} ended after {due.Walked:F1} s, {due.Left:F1} s left (cleansed)");
		}
	}

	/// <summary>
	/// Notes that a counter ran out while BossMod walked the player; the second failure of the same status switches the
	/// move off for it until the area changes.
	/// </summary>
	private static void Failed(uint status, string name, float walked)
	{
		var second = !_failedOnce.Add(status);
		if (second)
		{
			_ = _off.Add(status);
		}

		DefenseTrace.Line($"death counter move: {name} ran out while BossMod walked you ({walked:F1} s)"
			+ (second ? " - off for it in this area, the second time" : string.Empty));
	}

	/// <summary>
	/// Starts the walk to the cure with RSR's own BossMod preset, created on first use, or with BossMod's AI where it
	/// has no presets. Does nothing while it runs or after BossMod refused it for this status.
	/// </summary>
	private static void Open(uint status, float left)
	{
		if (Active)
		{
			return;
		}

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
				DefenseTrace.Line($"death counter move: BossMod refused the preset {PresetName} - its module or option has another name now");
				return;
			}
		}

		if (status == _notTakenFor)
		{
			return;
		}

		if (!(BossModIpc.HasPresets ? BMRInfo_IPCSubscriber.PresetsSetActive?.Invoke(PresetName) == true
			: BossModMove.TakeAi(PresetName, _fullMovement, _moduleAlone)))
		{
			_notTakenFor = status;
			TraceWhyNot("BossMod did not take the preset");
			return;
		}

		Active = true;
		// The player switched his own AI off meanwhile: RSR's hold carries the values from now on.
		_aiLent = false;
		_castFree = 0;
		Begin(status, left);
		DefenseTrace.Line($"death counter move: {_statusName} runs, {left:F1} s left - BossMod walks you");
	}

	// The counter RSR acts for, kept until it ends: what the verdict is judged against.
	private static void Begin(uint status, float left)
	{
		if (!Acting)
		{
			(_status, _statusName, _left, _openedAt) = (status, StatusHelper.StatusNameOf(status), left, DateTime.UtcNow);
			// What BossMod last answered was asked before RSR acted.
			(_castFree, _wayLeft) = (0, 0f);
			_tracedWhyNot = null;
		}
	}

	// The player's own AI walks: it gets the counter's values until the counter ends. Asked once per counter.
	private static bool LendToAi(uint status, float left)
	{
		if (_aiLent || _modeAskedFor == status)
		{
			return _aiLent;
		}

		_modeAskedFor = status;
		_aiLent = BossModMove.LendToAi(PresetName, _fullMovement, _moduleAlone);
		if (_aiLent)
		{
			Begin(status, left);
			DefenseTrace.Line($"death counter move: {_statusName} runs, {left:F1} s left - BossMod's AI walks you by the fight's module alone");
		}

		return _aiLent;
	}

	// Concept 03, the section on BossMod's AI in "Positional only" mode (A1003): in that mode BossMod's AI only walks to positionals, and while it
	// is on BossMod's own movement module - RSR's preset - does nothing. RSR cannot read whether the AI is on, so it sets
	// the mode to "Full" whenever it reads "PositionalOnly"; with the AI off the field does nothing. True while it stands
	// on "Full" by RSR for this counter. Where BossMod names its effective mode, that is read and overridden: another
	// plugin's override goes before the player's setting, and the setting stays the player's (A1530).
	private static bool LendFullMovement(uint status, float left)
	{
		if (_modeLentFrom != null)
		{
			return true;
		}

		if (_modeAskedFor == status)
		{
			return false;
		}

		_modeAskedFor = status;
		try
		{
			if (BMRInfo_IPCSubscriber.AiGetMovementMode?.Invoke() is { } effective)
			{
				if (effective != ModePositional)
				{
					return false;
				}

				_modeOverriddenBefore = BMRInfo_IPCSubscriber.AiIsMovementModeOverridden?.Invoke() == true;
				if (BMRInfo_IPCSubscriber.AiSetMovementModeOverride?.Invoke(ModeFull) != true)
				{
					TraceWhyNot("BossMod did not take movement mode Full");
					return false;
				}

				_modeByOverride = true;
				ModeLent(status, left);
				return true;
			}

			if (BMRInfo_IPCSubscriber.Configuration is not { } configuration
				|| BMRInfo_IPCSubscriber.SetTransient is not { } setTransient)
			{
				return false;
			}

			// An older BossMod without the field answers with one line of error text, never the mode's name.
			if (configuration([ModeNode, ModeField], false) is not [ModePositional])
			{
				return false;
			}

			_ = setTransient([ModeNode, ModeField, ModeFull]);
			if (configuration([ModeNode, ModeField], false) is not [ModeFull])
			{
				TraceWhyNot("BossMod did not take movement mode Full");
				return false;
			}
		}
		catch (Exception ex)
		{
			TraceWhyNot($"BossMod's movement mode could not be set: {ex.Message}");
			return false;
		}

		_modeByOverride = false;
		ModeLent(status, left);
		return true;
	}

	/// <summary>
	/// Notes that BossMod's AI movement mode was changed from positional only to full for this counter, starts acting
	/// for it and traces it. The mode itself is set by the caller.
	/// </summary>
	private static void ModeLent(uint status, float left)
	{
		_modeLentFrom = ModePositional;
		Begin(status, left);
		DefenseTrace.Line($"death counter move: {_statusName} runs, {left:F1} s left - BossMod's AI walks you in movement mode Full");
	}

	// The mode back, unsaved, as RSR gives back BossMod's lock tweaks - only while it still stands on RSR's "Full".
	private static void GiveModeBack()
	{
		if (_modeLentFrom is not { } original)
		{
			return;
		}

		_modeLentFrom = null;
		try
		{
			if (_modeByOverride ? OverrideGivenBack(original) : SettingGivenBack(original))
			{
				DefenseTrace.Line($"death counter move: movement mode {original} given back");
			}
			else
			{
				DefenseTrace.Line("death counter move: movement mode changed meanwhile - left as it is");
			}
		}
		catch (Exception ex)
		{
			DefenseTrace.Line($"death counter move: giving back movement mode {original} failed: {ex.Message}");
		}
	}

	// An override another plugin removed or changed meanwhile is no longer RSR's.
	private static bool OverrideGivenBack(string original)
		=> BMRInfo_IPCSubscriber.AiIsMovementModeOverridden?.Invoke() == true
			&& BMRInfo_IPCSubscriber.AiGetMovementMode?.Invoke() == ModeFull
			&& (_modeOverriddenBefore
				? BMRInfo_IPCSubscriber.AiSetMovementModeOverride?.Invoke(original)
				: BMRInfo_IPCSubscriber.AiClearMovementModeOverride?.Invoke()) == true;

	// An explicit set, unsaved, touches this one field only.
	/// <summary>
	/// Sets BossMod's AI movement mode back to original, unsaved and this one field only, and returns true; returns
	/// false and changes nothing when the mode no longer stands on RSR's "Full" or cannot be read.
	/// </summary>
	private static bool SettingGivenBack(string original)
	{
		if (BMRInfo_IPCSubscriber.Configuration is not { } configuration || configuration([ModeNode, ModeField], false) is not [ModeFull])
		{
			return false;
		}

		_ = configuration([ModeNode, ModeField, original], false);
		return true;
	}

	/// <summary>
	/// Takes RSR's walk away from BossMod if it is active; the counter stays followed and a lent AI movement mode
	/// stays.
	/// </summary>
	private static void ClosePreset()
	{
		if (!Active)
		{
			return;
		}

		Active = false;
		BossModMove.Clear(PresetName, "death counter move");
	}

	/// <summary>
	/// Ends everything RSR does for the current counter: closes the preset, gives back the AI movement mode or the
	/// values lent to the player's AI, and traces the reason. Does nothing when RSR acts for none.
	/// </summary>
	private static void Stop(string why)
	{
		if (!Acting)
		{
			return;
		}

		ClosePreset();
		GiveModeBack();
		if (_aiLent)
		{
			_aiLent = false;
			BossModMove.GiveAiBack();
		}

		_status = 0;
		_modeAskedFor = 0;
		_standsForGaze = false;
		DefenseTrace.Line($"death counter move: off for {_statusName} - {why}");
	}

	/// <summary>Traces why the move does not run, once until the reason changes.</summary>
	private static void TraceWhyNot(string why)
	{
		if (_tracedWhyNot != why)
		{
			_tracedWhyNot = why;
			DefenseTrace.Line($"death counter move: not now - {why}");
		}
	}
}
