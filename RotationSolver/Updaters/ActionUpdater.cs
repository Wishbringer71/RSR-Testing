using Dalamud.Game.ClientState.Conditions;
using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using RotationSolver.Commands;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Updaters;

internal static partial class ActionUpdater
{
	internal static long AutoCancelTick { get; set; }

	private static readonly EzIPCDisposalToken[] _disposalTokens;

	static ActionUpdater()
	{
		_disposalTokens = EzIPC.Init(typeof(ActionUpdater), "RotationSolverReborn.ActionUpdater");
	}

	internal static void Dispose() => IPCSubscriber_Common.DisposeAll(_disposalTokens);

	[EzIPCEvent] public static Action<uint> NextGCDActionChanged = delegate { };
	[EzIPCEvent] public static Action<uint> NextActionChanged = delegate { };

	[EzIPCEvent] public static Action<byte> DesiredPositionalChanged = delegate { };

	private static IAction? _nextAction;
	internal static IAction? NextAction
	{
		get => _nextAction;
		set
		{
			if (_nextAction != value)
			{
				_nextAction = value;
				NextActionChanged?.Invoke(_nextAction?.ID ?? 0);
			}
		}
	}

	private static IBaseAction? _nextGCDAction;
	internal static IBaseAction? NextGCDAction
	{
		get => _nextGCDAction;
		set
		{
			if (_nextGCDAction != value)
			{
				_nextGCDAction = value;
				NextGCDActionChanged?.Invoke(_nextGCDAction?.AdjustedID ?? 0);
				DesiredPositional = CalculateDesiredPositional();
			}
		}
	}

	private static EnemyPositional _desiredPositional = EnemyPositional.None;

	internal static EnemyPositional DesiredPositional
	{
		get => _desiredPositional;
		private set
		{
			if (_desiredPositional != value)
			{
				_desiredPositional = value;
				DesiredPositionalChanged?.Invoke((byte)_desiredPositional);
			}
		}
	}

	private static EnemyPositional CalculateDesiredPositional()
	{
		var action = NextGCDAction;
		if (action == null)
		{
			return EnemyPositional.None;
		}

		var positional = action.Setting.EnemyPositional != EnemyPositional.None
			? action.Setting.EnemyPositional
			: ConfigurationHelper.ActionPositional.TryGetValue((ActionID)action.ID, out var listed) ? listed : EnemyPositional.None;

		// A819 (concept 02, "Positionals"): no side where a step brings nothing - True North still covers the next GCD,
		// or its target is hit fully from anywhere. BossModReborn's AI otherwise walks there for nothing.
		if (positional == EnemyPositional.None
			|| PositionalWatch.TrueNorthCovers(DataCenter.DefaultGCDRemain)
			|| action.Target.Target is { } target && !target.HasPositional())
		{
			return EnemyPositional.None;
		}

		return positional;
	}

	internal static void ClearNextAction()
	{
		NextAction = NextGCDAction = null;
		DesiredPositional = EnemyPositional.None;
	}

	internal static void UpdateNextAction()
	{
		ActionTracer.Enabled = Service.Config.EnableActionTracer;
		ActionTracer.MirrorToPluginLog = Service.Config.TraceMirrorToPluginLog;

		var localPlayer = Player.Object;
		var customRotation = DataCenter.CurrentRotation;

		ActionTracer.BeginFrame();
		try
		{
			if (localPlayer != null && customRotation != null
				&& customRotation.TryInvoke(out var newAction, out var gcdAction))
			{
				NextAction = newAction;
				NextGCDAction = gcdAction as IBaseAction;
				return;
			}

			NextAction = NextGCDAction = null;
		}
		catch (Exception ex)
		{
			LogError("Failed to update the next action in the rotation", ex);
			NextAction = NextGCDAction = null;
		}
		finally
		{
			ActionTracer.EndFrame(NextAction);
			// A923: a stretch with the GCD free and none coming, with what was chosen and refused.
			GcdIdleWatch.Frame(NextGCDAction);
			BurstWatch.Chosen(NextAction, NextGCDAction);
			// A819: True North and the target's status change without a new GCD; the side is asked again each frame.
			DesiredPositional = CalculateDesiredPositional();
		}
	}

	internal static void UpdateCombatInfo()
	{
		var now = Environment.TickCount64;
		UpdateCombatTime(now);
		UpdateSlots();
		UpdateMoving(now);
		UpdateLifetime(now);
		BurstWatch.Frame();
		OwnSpeed.Frame(DateTime.UtcNow);
	}

	private static long _startCombatTick;
	private static void UpdateCombatTime(long now)
	{
		var lastInCombat = DataCenter.InCombat;
		DataCenter.InCombat = Svc.Condition[ConditionFlag.InCombat];

		var starts = !lastInCombat && DataCenter.InCombat;
		var ends = lastInCombat && !DataCenter.InCombat;
		// Read before the end clears it: the length of a fight joined at load is not its length (A1033).
		var joined = DataCenter.CombatStartUnknown;
		var pending = DataCenter.CombatStartPending;
		// The status alone is not the start: for who is raised or joins in the middle of a fight it comes on minutes after the
		// pull (concept 03, "Ein Kampf, der vor dem Laden begann", A1755).
		_startCombatTick = DataCenter.CombatFrame(starts, ends, now, _startCombatTick);
		if (pending && DataCenter.InCombat && !DataCenter.CombatStartPending)
		{
			DefenseTrace.Line("an enemy fights the party - the combat status from the plugin load counts as this pull from here");
		}

		if (starts)
		{
			DataCenter.EnemyHitPlayerThisFight = false;
			// Every combat in the trace, independent of the paths that write in it: a session without these lines did not
			// write at all, one with them and nothing else wrote nothing on its paths (A417). The ordinary GCD at the speed of
			// this moment, beside a weaponskill's, shows that a caster's spell speed is in it (concept 03, A865).
			// The speeds and the meal with its values and remaining time, read once here (concept 03, A872).
			var spellJob = DataCenter.Role is JobRole.Healer or JobRole.RangedMagical;
			var ordinary = ActionManagerHelper.GetDefaultAdjustedRecastTime();
			if (DataCenter.CombatStartUnknown && !DataCenter.CombatJoinedLate)
			{
				DefenseTrace.Line("combat joined at plugin load - its start is not known, so no rule takes it for the opener");
			}

			if (DataCenter.CombatStartPending)
			{
				DefenseTrace.Line("combat status on at plugin load with no enemy fighting the party - the start is the first one that does");
			}

			DefenseTrace.Line($"combat started; ordinary GCD {ordinary:F2} s "
				+ $"({(spellJob ? "spell" : "weaponskill")}), weaponskill "
				+ $"{ActionManager.GetAdjustedRecastTime(ActionType.Action, (uint)ActionID.HeatedSplitShotPvE) / 1000f:F2} s; "
				+ OwnSpeed.CombatStarted(DateTime.UtcNow, ordinary));
		}
		else if (ends)
		{
			OwnSpeed.CombatEnded();
			float pullSeconds = (float)TimeSpan.FromMilliseconds(now - _startCombatTick).TotalSeconds;
			DefenseTrace.Line($"combat ended after {(joined ? "at least " : string.Empty)}{pullSeconds:F0} s");
			DataCenter.LastPullSeconds = pullSeconds;
			// A fight joined at load is no pull whose length the next one here can go by (A1033): no territory, no length.
			DataCenter.LastPullTerritoryId = joined ? 0 : DataCenter.Territory?.Id ?? 0;
			// A809 (concept 03, "Kampfende"): a fight's gaze registrations end here, also with RSR off after a wipe.
			GazeWatch.EndFight();
			// A820 (concept 03, "Bereit, aber nicht genutzt"): which cooldowns stood ready in this fight and did not come.
			BurstWatch.EndFight();
			LearnedSources.EndFight();
			DynamicRotation.FightEnded();
			// A969 (concept 08, "Protokoll"): a sleep chosen before the end lapses because the fight ended.
			SleepInterruptWatch.NoteLapse(null, "the fight ended");
			DataCenter.EnemyHitPlayerThisFight = false;
			_startCombatTick = 0;

			if (DataCenter.AutoOffAfterCombatEnabled && !DataCenter.IsHenched && !DataCenter.IsAutoDuty)
			{
				AutoCancelTick = now + (long)(Service.Config.AutoOffAfterCombatTime * 1000f);
			}
		}

		DataCenter.CombatTimeRaw = _startCombatTick == 0
			? 0
			: Math.Max(0, (now - _startCombatTick) * 0.001f);
	}

	private static bool _hasBluSlots;
	private static bool _hasDutyActions;

	private static unsafe void UpdateSlots()
	{
		var actionManager = ActionManager.Instance();
		if (actionManager == null)
		{
			return;
		}

		if (DataCenter.Job == ECommons.ExcelServices.Job.BLU)
		{
			_hasBluSlots = true;
			for (var i = 0; i < DataCenter.BluSlots.Length; i++)
			{
				DataCenter.BluSlots[i] = actionManager->GetActiveBlueMageActionInSlot(i);
			}

			BlueMageSetTrace.SlotsRead(DataCenter.BluSlots);
			BlueMageSetTrace.BriefingRead();
		}
		else if (_hasBluSlots)
		{
			_hasBluSlots = false;
			Array.Clear(DataCenter.BluSlots);
		}

		if (DataCenter.IsInDuty)
		{
			_hasDutyActions = true;
			for (ushort i = 0; i < DataCenter.DutyActions.Length; i++)
			{
				DataCenter.DutyActions[i] = DutyActionManager.GetDutyActionId(i);
			}
		}
		else if (_hasDutyActions)
		{
			_hasDutyActions = false;
			Array.Clear(DataCenter.DutyActions);
		}
	}

	private static bool _lastIsMoving = false;
	private static long _startMovingTick = Environment.TickCount64;
	private static long _stopMovingTick = Environment.TickCount64 - 10000;
	private static void UpdateMoving(long now)
	{
		if (_lastIsMoving && !DataCenter.IsMoving)
		{
			_stopMovingTick = now;
		}
		else if (DataCenter.IsMoving && !_lastIsMoving)
		{
			_startMovingTick = now;
		}

		DataCenter.StopMovingRaw = DataCenter.IsMoving
			? 0
			: Math.Min(10, (now - _stopMovingTick) * 0.001f);

		DataCenter.MovingRaw = DataCenter.IsMoving
			? Math.Min(10, (now - _startMovingTick) * 0.001f)
			: 0;

		_lastIsMoving = DataCenter.IsMoving;
	}

	private static long _startDeadTick = Environment.TickCount64 - 10000;
	private static long _startAliveTick = Environment.TickCount64;
	private static bool _isDead = true;
	private static bool _changedArea;
	internal static void MarkAreaChange()
	{
		_changedArea = true;
	}

	public static void UpdateLifetime(long now)
	{
		var player = Player.Object;
		if (player == null)
		{
			DataCenter.DeadTimeRaw = 0;
			DataCenter.AliveTimeRaw = 0;
			return;
		}

		var lastDead = _isDead;
		_isDead = player.IsDead;

		if (_changedArea)
		{
			_changedArea = false;
			_startAliveTick = now;
		}
		switch (lastDead)
		{
			case true when !_isDead:
			_startAliveTick = now;
			break;
			case false when _isDead:
			_startDeadTick = now;
			DataCenter.LastOwnDeathTick = now;
			break;
		}

		DataCenter.DeadTimeRaw = _isDead
			? Math.Min(10, (now - _startDeadTick) * 0.001f)
			: 0;

		DataCenter.AliveTimeRaw = _isDead
			? 0
			: Math.Min(10, (now - _startAliveTick) * 0.001f);
	}

	internal static bool CanDoAction()
	{
		if (DataCenter.IsTargetOnly)
		{
			return false;
		}

		var player = Player.Object;
		if (player == null || player.CurrentHp == 0)
		{
			return false;
		}

		var isPvPPurifyNeeded = DataCenter.IsPvP && StatusHelper.PlayerHasStatus(false, StatusHelper.PurifyPvPStatuses);
		if (HoldForManualPlacement(isPvPPurifyNeeded))
		{
			return false;
		}

		if (!isPvPPurifyNeeded && IsPlayerOccupied())
		{
			return false;
		}

		if (PlayerHasLockActions(trace: true))
		{
			return false;
		}

		if (NextAction == null)
		{
			return false;
		}

		// One condition for the press and for its measurement (A744): a change to it reaches both.
		if (GateClosedByCastOrLock() || DeathCounterMove.AwaitsWay(NextAction))
		{
			return false;
		}

		return RSCommands.CanDoAnAction(ActionHelper.CanUseGCD);
	}

	internal static bool PlayerHasLockActions(bool trace = false)
	{
		if (DataCenter.IsPvP)
		{
			return false;
		}

		var minRemaining = 1 + DataCenter.DefaultGCDRemain;
		foreach (ref readonly var status in Player.Object.GetStatuses())
		{
			if (StatusHelper.LocksActions(status, minRemaining))
			{
				// Only where the rotation is held (A971), not when the debug window asks.
				if (trace && status.RemainingTime == 0f)
				{
					DynamicRotation.HeldByEndlessStatus(status.StatusId);
				}

				return true;
			}
		}
		return false;
	}

	private unsafe static bool IsPlayerOccupied()
	{
		if (Svc.Objects.LocalPlayer?.IsTargetable != true)
		{
			return true;
		}

		if (Svc.Condition[ConditionFlag.OccupiedInQuestEvent]
			|| Svc.Condition[ConditionFlag.OccupiedInCutSceneEvent]
			|| Svc.Condition[ConditionFlag.Occupied33]
			|| Svc.Condition[ConditionFlag.Occupied38]
			|| Svc.Condition[ConditionFlag.Jumping61]
			|| Svc.Condition[ConditionFlag.BetweenAreas]
			|| Svc.Condition[ConditionFlag.BetweenAreas51]
			|| Svc.Condition[ConditionFlag.Mounted]
			|| Svc.Condition[ConditionFlag.SufferingStatusAffliction2]
			|| (Svc.Condition[ConditionFlag.RolePlaying] && !DataCenter.IsInQuestBattle)
			|| Svc.Condition[ConditionFlag.InFlight]
			|| Svc.Condition[ConditionFlag.Diving]
			|| Svc.Condition[ConditionFlag.Swimming]
			|| Svc.Condition[ConditionFlag.Unconscious]
			|| Svc.Condition[ConditionFlag.InThisState89]
			|| Svc.Condition[ConditionFlag.MeldingMateria])
		{
			return true;
		}

		// The emergency heal ability and the mitigation in the last gap before a hit go past a GCD the game has queued
		// (concept 07, "Hinter dem eingereihten GCD", A1036, A1754).
		var am = ActionManager.Instance();
		if (am != null
			&& am->ActionQueued
			&& NextAction != null
			&& am->QueuedActionId != NextAction.AdjustedID
			&& !CustomRotation.GoesAheadOfGcd(NextAction))
		{
			return true;
		}

		return false;
	}

	private static void LogError(string message, Exception ex)
	{
		BasicWarningHelper.AddSystemWarning($"{message} because: {ex.Message}");
		PluginLog.Error($"{message} because: {ex.Message}");
	}
}