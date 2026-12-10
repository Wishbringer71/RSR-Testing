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
	internal static DateTime AutoCancelTime { get; set; } = DateTime.MinValue;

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
			// A819: True North and the target's status change without a new GCD; the side is asked again each frame.
			DesiredPositional = CalculateDesiredPositional();
		}
	}

	internal static void UpdateCombatInfo()
	{
		var now = DateTime.Now;
		UpdateCombatTime(now);
		UpdateSlots();
		UpdateMoving(now);
		UpdateLifetime(now);
		BurstWatch.Frame();
		OwnSpeed.Frame(now);
	}

	private static DateTime _startCombatTime = DateTime.MinValue;
	private static void UpdateCombatTime(DateTime now)
	{
		var lastInCombat = DataCenter.InCombat;
		DataCenter.InCombat = Svc.Condition[ConditionFlag.InCombat];

		var starts = !lastInCombat && DataCenter.InCombat;
		var ends = lastInCombat && !DataCenter.InCombat;
		// Read before the end clears it: the length of a fight joined at load is not its length (A1033).
		var joined = DataCenter.CombatStartUnknown;
		DataCenter.CombatFrame(starts, ends);
		if (starts)
		{
			_startCombatTime = now;
			DataCenter.EnemyHitPlayerThisFight = false;
			// Every combat in the trace, independent of the paths that write in it: a session without these lines did not
			// write at all, one with them and nothing else wrote nothing on its paths (A417). The ordinary GCD at the speed of
			// this moment, beside a weaponskill's, shows that a caster's spell speed is in it (concept 03, A865).
			// The speeds and the meal with its values and remaining time, read once here (concept 03, A872).
			var spellJob = DataCenter.Role is JobRole.Healer or JobRole.RangedMagical;
			var ordinary = ActionManagerHelper.GetDefaultAdjustedRecastTime();
			if (DataCenter.CombatStartUnknown)
			{
				DefenseTrace.Line("combat joined at plugin load - its start is not known, so no rule takes it for the opener");
			}

			DefenseTrace.Line($"combat started; ordinary GCD {ordinary:F2} s "
				+ $"({(spellJob ? "spell" : "weaponskill")}), weaponskill "
				+ $"{ActionManager.GetAdjustedRecastTime(ActionType.Action, (uint)ActionID.HeatedSplitShotPvE) / 1000f:F2} s; "
				+ OwnSpeed.CombatStarted(now, ordinary));
		}
		else if (ends)
		{
			OwnSpeed.CombatEnded();
			DefenseTrace.Line($"combat ended after {(joined ? "at least " : string.Empty)}{(now - _startCombatTime).TotalSeconds:F0} s");
			DataCenter.LastPullSeconds = (float)(now - _startCombatTime).TotalSeconds;
			// A fight joined at load is no pull whose length the next one here can go by (A1033): no territory, no length.
			DataCenter.LastPullTerritoryId = joined ? 0 : DataCenter.Territory?.Id ?? 0;
			// A809 (concept 13, "Kampfende"): a fight's gaze registrations end here, also with RSR off after a wipe.
			GazeWatch.EndFight();
			// A820 (concept 03, "Bereit, aber nicht genutzt"): which cooldowns stood ready in this fight and did not come.
			BurstWatch.EndFight();
			DynamicRotation.FightEnded();
			// A969 (concept 08, "Protokoll"): a sleep chosen before the end lapses because the fight ended.
			SleepInterruptWatch.NoteLapse(null, "the fight ended");
			DataCenter.EnemyHitPlayerThisFight = false;
			_startCombatTime = DateTime.MinValue;

			if (DataCenter.AutoOffAfterCombatEnabled && !DataCenter.IsHenched && !DataCenter.IsAutoDuty)
			{
				AutoCancelTime = now.AddSeconds(Service.Config.AutoOffAfterCombatTime);
			}
		}

		DataCenter.CombatTimeRaw = _startCombatTime == DateTime.MinValue
			? 0
			: (float)(now - _startCombatTime).TotalSeconds;
	}

	private static unsafe void UpdateSlots()
	{
		var actionManager = ActionManager.Instance();
		if (actionManager == null)
		{
			return;
		}

		if (DataCenter.Job == ECommons.ExcelServices.Job.BLU)
		{
			for (var i = 0; i < DataCenter.BluSlots.Length; i++)
			{
				DataCenter.BluSlots[i] = actionManager->GetActiveBlueMageActionInSlot(i);
			}

			BlueMageSetTrace.SlotsRead(DataCenter.BluSlots);
			BlueMageSetTrace.BriefingRead();
		}
		else if (DataCenter.BluSlots.AsSpan().ContainsAnyExcept(0u))
		{
			Array.Clear(DataCenter.BluSlots);
		}

		if (DataCenter.IsInDuty)
		{
			for (ushort i = 0; i < DataCenter.DutyActions.Length; i++)
			{
				DataCenter.DutyActions[i] = DutyActionManager.GetDutyActionId(i);
			}
		}
		else if (DataCenter.DutyActions.AsSpan().ContainsAnyExcept(0u))
		{
			Array.Clear(DataCenter.DutyActions);
		}
	}

	private static bool _lastIsMoving = false;
	private static DateTime _startMovingTime = DateTime.MinValue;
	private static DateTime _stopMovingTime = DateTime.MinValue;
	private static void UpdateMoving(DateTime now)
	{
		if (_lastIsMoving && !DataCenter.IsMoving)
		{
			_stopMovingTime = now;
		}
		else if (DataCenter.IsMoving && !_lastIsMoving)
		{
			_startMovingTime = now;
		}

		DataCenter.StopMovingRaw = DataCenter.IsMoving
			? 0
			: Math.Min(10, (float)(now - _stopMovingTime).TotalSeconds);

		DataCenter.MovingRaw = DataCenter.IsMoving
			? Math.Min(10, (float)(now - _startMovingTime).TotalSeconds)
			: 0;

		_lastIsMoving = DataCenter.IsMoving;
	}

	private static DateTime _startDeadTime = DateTime.MinValue;
	private static DateTime _startAliveTime = DateTime.Now;
	private static bool _isDead = true;
	private static bool _changedArea;
	internal static void MarkAreaChange()
	{
		_changedArea = true;
	}

	public static void UpdateLifetime(DateTime now)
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
			_startAliveTime = now;
		}
		switch (lastDead)
		{
			case true when !_isDead:
				_startAliveTime = now;
				break;
			case false when _isDead:
				_startDeadTime = now;
				break;
		}

		DataCenter.DeadTimeRaw = _isDead
			? Math.Min(10, (float)(now - _startDeadTime).TotalSeconds)
			: 0;

		DataCenter.AliveTimeRaw = _isDead
			? 0
			: Math.Min(10, (float)(now - _startAliveTime).TotalSeconds);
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

		if (player.IsCasting && (player.TotalCastTime - player.CurrentCastTime) > DataCenter.CalculatedActionAhead)
		{
			return false;
		}

		if (DataCenter.AnimationLock > 0f)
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

		// The emergency heal ability goes past a GCD the game has queued (concept 07, "Hinter dem eingereihten GCD", A1036).
		var am = ActionManager.Instance();
		if (am != null
			&& am->ActionQueued
			&& NextAction != null
			&& am->QueuedActionId != NextAction.AdjustedID
			&& !CustomRotation.IsEmergencyHealAhead(NextAction))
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