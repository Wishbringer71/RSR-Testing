using Dalamud.Game.ClientState.Conditions;
using Dalamud.Plugin.Services;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using RotationSolver.Commands;
using RotationSolver.Integrations.IPC;
using RotationSolver.UI.TeachingMode;

namespace RotationSolver.Updaters;

internal static class MajorUpdater
{
	private static TimeSpan _timeSinceUpdate = TimeSpan.Zero;
	private static bool _rotationsLoaded;
	private static bool _bmrDataLive;
	private static bool _wasActivated;
	private static bool _wasStateActive;

	private static readonly List<VfxNewData> _vfxRemaining = [];
	private static readonly List<string> _expiredWarnings = [];

	public static bool IsValid
	{
		get
		{
			if (!Player.Available)
			{
				return false;
			}

			return !Svc.Condition[ConditionFlag.BetweenAreas] && !Svc.Condition[ConditionFlag.BetweenAreas51] && !Svc.Condition[ConditionFlag.LoggingOut];
		}
	}

	private static readonly HashSet<string> _loggedErrors = [];
	private const int MaxLoggedErrors = 256;

	public static void Enable()
	{
		Svc.Framework.Update += OnUpdate;
	}

	private static void OnUpdate(IFramework framework)
	{
		DataCenter.NextFrame();
		if (!ShouldRunThisCycle(framework, out var isValid))
		{
			return;
		}

		// A827 (concept 03, "Dritte Invariante"): no figure held from an earlier frame is read after it left the table.
		Run("StaleFigures.Prune", StaleFigures.Prune);

		UpdateCost.Step("teaching");
		if (Service.Config.TeachingMode)
		{
			Run("HotbarHighlightManager.HotbarIDs.Clear", HotbarHighlightManager.HotbarIDs.Clear);
		}

		if (!isValid)
		{
			UpdateCost.Step("invalid");
			Run("RSRInvalidUpdate", InvalidUpdate);
			DataCenter.HostileListLive = false;
			Run("RotationServices", RotationServices);
			return;
		}

		UpdateCost.Step("rotation load");
		Run("ActionUpdater.UpdateCombatInfo", ActionUpdater.UpdateCombatInfo);
		Run("RotationUpdater.UpdateRotation", RotationUpdater.UpdateRotation);

		var isActivated = DataCenter.IsActivated();
		var isStateActive = DataCenter.IsActivatedIPC();
		ActivatedCoreUpdate(isActivated, isStateActive);
		ActivatedHighlightUpdate(isActivated);
		// After the frame's lists are built, on or off (concept 03, "Vierte Invariante", A576).
		UpdateCost.Step("rotation services");
		Run("RotationServices", RotationServices);
		UpdateCost.Step("common");
		CommonUpdate();
		UpdateCost.Step("cleanup");
		Run("CleanupUpdate", CleanupUpdate);

		// After the cleanup, so a marker's watch sees it leave the queue in the cycle it does.
		UpdateCost.Step("tank watches and forecast");
		Run("TankbusterMarkerWatch.Update", TankbusterMarkerWatch.Update);
		Run("TankSwapWatch.Update", TankSwapWatch.Update);
		Run("TankbusterForecast.Update", TankbusterForecast.Update);
		Run("LateBuff.Update", LateBuff.Update);
		Run("StunWatch.Update", StunWatch.Update);
		Run("NightmareWatch.Update", NightmareWatch.Update);
		Run("SleepInterruptWatch.Update", SleepInterruptWatch.Update);
		Run("AreaDisplay.Update", AreaDisplay.Update);
		// A928 (concept 02): after the rotation chose, BossMod's movement for the next GCD's side.
		// A990: the death counter move first - while it walks, the positional move gives way.
		Run("DeathCounterMove.Update", DeathCounterMove.Update);
		// A1007: before the positional move, which gives way while a forced march binds the facing.
		Run("FacingHold.Update", FacingHold.Update);
		Run("PositionalMove.Update", PositionalMove.Update);

		UpdateCost.Step("rotation state");
		StateUpdate();
		UpdateCost.Step("misc");
		Run("Secondary RSRUpdate", MiscAndTargetFreelyUpdate);
		UpdateCost.End(framework);
	}

	private static bool ShouldRunThisCycle(IFramework framework, out bool isValid)
	{
		isValid = false;
		try
		{
			_timeSinceUpdate += framework.UpdateDelta;

			if (Service.Config.MinUpdatingTime > 0f && _timeSinceUpdate < TimeSpan.FromSeconds(Service.Config.MinUpdatingTime))
			{
				return false;
			}

			_timeSinceUpdate = TimeSpan.Zero;
			UpdateCost.Begin();
			UpdateCost.Step("gate");
			isValid = IsValid;
			RotationSolverPlugin.ShowFirstStartTutorialIfNeeded();

			if (isValid)
			{
				RotationSolverPlugin.ShowChangelogIfUpdated();

				if (!_rotationsLoaded)
				{
					RotationUpdater.LoadBuiltInRotations();
					_rotationsLoaded = true;
				}
			}

			return true;
		}
		catch (Exception ex)
		{
			LogOnce("GateUpdate Exception", ex);
			return false;
		}
	}

	// A576: the rotation's services, every frame the player is loaded - RSR on or off, between areas too, where the Crucible's
	// screens may open. Each service guards what it needs itself.
	private static void RotationServices()
	{
		if (Player.Available && DataCenter.CurrentRotation is CustomRotation rotation)
		{
			rotation.InvokeServices();
		}
	}

	private static void InvalidUpdate()
	{
		if (_wasActivated)
		{
			_wasActivated = false;
			ResetBmrDataIfLive();
		}

		if (_wasStateActive)
		{
			_wasStateActive = false;
			Run("Wrath_IPCSubscriber.Release", Wrath_IPCSubscriber.Release);
		}

		Service.CanMove = true;

		if (Svc.Condition[ConditionFlag.BetweenAreas])
		{
			ActionUpdater.MarkAreaChange();
		}

		RSCommands.UpdateRotationState();
		ActionUpdater.ClearNextAction();
		MiscUpdater.UpdateEntry();
	}

	private static void ActivatedCoreUpdate(bool isActivated, bool isStateActive)
	{
		var autoOnEnabled = Service.Config.AutoOnYes && (Service.Config.StartOnAllianceIsInCombat2
			|| Service.Config.StartOnAttackedBySomeone2
			|| Service.Config.StartOnFieldOpInCombat2
			|| Service.Config.StartOnPartyIsInCombat2) && !DataCenter.IsInDutyReplay();

		var buildsList = DataCenter.TakeHostileListAsk() || autoOnEnabled;
		UpdateCost.Step("targets");
		if (isActivated)
		{
			Run("(RSRActivatedCore): TargetUpdater.UpdateTargets", TargetUpdater.UpdateTargets);
		}
		else if (buildsList)
		{
			Run("(RSRActivatedCore): TargetUpdater.UpdateTargetsForAutoOn", TargetUpdater.UpdateTargetsForAutoOn);
		}

		// The hostile lists count as built only in a frame that built them: with RSR off and only auto-on, out of combat
		// they are rebuilt every few frames (upstream 5c0ae7580), and a service reading them in between saw old ones.
		DataCenter.HostileListLive = (buildsList || isActivated) && TargetUpdater.UpdatedThisFrame;
		if (autoOnEnabled || isActivated)
		{
			// The player's objects, every frame: a status keeps the id of the object that put it on (A514).
			Run("(RSRActivatedCore): StatusHelper.NoteOwnedObjects", StatusHelper.NoteOwnedObjects);
		}
		else
		{
			Run("StatusHelper.NoteOwnedObjectsWhileOff", StatusHelper.NoteOwnedObjectsWhileOff);
		}

		if (!isActivated)
		{
			if (_wasActivated)
			{
				_wasActivated = false;
				ActionUpdater.ClearNextAction();
			}

			if (_wasStateActive)
			{
				_wasStateActive = false;
				Service.CanMove = true;
				Run("(RSRActivatedCore): Wrath_IPCSubscriber.Release", Wrath_IPCSubscriber.Release);
			}

			ResetBmrDataIfLive();
			// A809 (concept 03, "Nachlauf bis zum Paket"): the gap between updates counts only while RSR runs.
			GazeWatch.Idle();
			return;
		}

		_wasActivated = true;
		UpdateCost.Step("BossModReborn");

		if (DataCenter.BMREnabled)
		{
			_bmrDataLive = true;
			Run("(RSRActivatedCore): BossModUpdater.Update", BossModUpdater.Update);
			Run("(RSRActivatedCore): BMRPlanUpdater.Update", BMRPlanUpdater.Update);
		}
		else
		{
			ResetBmrDataIfLive();
		}

		UpdateCost.Step("state");
		Run("(RSRActivatedCore): StateUpdater.UpdateState", StateUpdater.UpdateState);
		// A774 (concept 13): turn away from a gaze about to land, before the rotation picks its next action.
		Run("(RSRActivatedCore): GazeWatch.TurnAway", GazeWatch.TurnAway);
		// A744 (concept 24): whether the gate below would press at all this cycle, for the cost line.
		UpdateCost.NoteGateClosed(ActionUpdater.GateClosedByCastOrLock());
		UpdateCost.Step("next action (rotation)");
		Run("(RSRActivatedCore): RotationUpdater.UpdateRotationFrame", RotationUpdater.UpdateRotationFrame);
		Run("(RSRActivatedCore): ActionUpdater.UpdateNextAction", ActionUpdater.UpdateNextAction);

		UpdateCost.Step("action");
		if (isStateActive)
		{
			_wasStateActive = true;
			Run("(RSRActivatedCore): AutoAttackUpdater.Update", AutoAttackUpdater.Update);

			var canDoAction = false;
			try
			{
				canDoAction = ActionUpdater.CanDoAction();
			}
			catch (Exception ex)
			{
				LogOnce("(RSRActivatedCore): ActionUpdater.CanDoAction Exception", ex);
			}

			try
			{
				MovingUpdater.UpdateCanMove(canDoAction);
			}
			catch (Exception ex)
			{
				LogOnce("(RSRActivatedCore): MovingUpdater.UpdateCanMove Exception", ex);
			}

			if (canDoAction)
			{
				Run("(RSRActivatedCore): RSCommands.DoAction", RSCommands.DoAction);
			}

			if (DataCenter.IsTargetOnly)
			{
				Run("(RSRActivatedCore): RSCommands.UpdateTargetFromNextAction (TargetOnly)", RSCommands.UpdateTargetFromNextAction);
			}

			Run("(RSRActivatedCore): Wrath_IPCSubscriber.DisableAutoRotation", Wrath_IPCSubscriber.DisableAutoRotation);
		}
		else if (_wasStateActive)
		{
			_wasStateActive = false;
			Service.CanMove = true;
			Run("(RSRActivatedCore): Wrath_IPCSubscriber.Release", Wrath_IPCSubscriber.Release);
		}

		if (!DataCenter.IsTargetOnly && Service.Config.TeachingMode && Service.Config.TeachingModeAutoTarget && DataCenter.InCombat)
		{
			Run("(RSRActivatedCore): RSCommands.UpdateTargetFromNextAction (TeachingMode)", RSCommands.UpdateTargetFromNextAction);
		}
	}

	private static void ResetBmrDataIfLive()
	{
		if (!_bmrDataLive)
		{
			return;
		}

		_bmrDataLive = false;
		DataCenter.ResetBmrData();
		DataCenter.ResetBmrPlanData();
		BMRPlanUpdater.Reset();
	}

	private static void ActivatedHighlightUpdate(bool isActivated)
	{
		UpdateCost.Step("highlight");
		if (!isActivated)
		{
			Run("Hotbar Highlight Clear", HotbarHighlightManager.ClearElements);

			if (HotbarDisabledColor.HasTint)
			{
				Run("Hotbar Disabled Redden", HotbarDisabledColor.Reset);
			}
			return;
		}

		if (Service.Config.TeachingMode && ActionUpdater.NextAction is not null)
		{
			Run("Hotbar Highlighting", () =>
			{
				var hotbar = HotbarAddonHelper.GetHotbarID(ActionUpdater.NextAction);
				if (hotbar.HasValue)
				{
					_ = HotbarHighlightManager.HotbarIDs.Add(hotbar.Value);
				}
			});

			Run("Hotbar Highlight Update", HotbarHighlightManager.UpdateElements);
		}
		else
		{
			Run("Hotbar Highlight Clear", HotbarHighlightManager.ClearElements);
		}

		// Its own step: "highlight" carried two thirds of the cycle in the trace of 18.10.2026, and the teaching
		// highlight and the tint are two features with two settings (A327).
		UpdateCost.Step("hotbar tint");
		if (Service.Config.ReddenDisabledHotbarActions || HotbarDisabledColor.HasTint)
		{
			Run("Hotbar Disabled Redden", HotbarDisabledColor.ApplyFrame);
		}
	}

	private static void CommonUpdate()
	{
		Run("NoFallDamageUpdater.Update", NoFallDamageUpdater.Update);
		Run("MacroUpdater.UpdateMacro", MacroUpdater.UpdateMacro);
		Run("CommonUpdate", RotationSolverPlugin.UpdateDisplayWindow);

		Run("HotbarKeybindHelper.Update", HotbarKeybindHelper.Update);
	}

	private static void CleanupUpdate()
	{
		if (DataCenter.SystemWarnings.Count > 0)
		{
			var expiry = DateTime.UtcNow - TimeSpan.FromMinutes(10);
			_expiredWarnings.Clear();
			foreach (var kvp in DataCenter.SystemWarnings)
			{
				if (kvp.Value < expiry)
				{
					_expiredWarnings.Add(kvp.Key);
				}
			}
			foreach (var key in _expiredWarnings)
			{
				_ = DataCenter.SystemWarnings.Remove(key);
			}
		}

		if (DataCenter.VfxDataQueue.IsEmpty)
		{
			return;
		}

		_vfxRemaining.Clear();
		while (DataCenter.VfxDataQueue.TryDequeue(out var vfx))
		{
			try
			{
				var keepFor = vfx.Duration >= 0.5f ? vfx.Duration : 5.0;
				if (vfx.TimeDuration.TotalSeconds <= keepFor || TankbusterMarkerWatch.StillDue(vfx, keepFor))
				{
					_vfxRemaining.Add(vfx);
				}
			}
			catch
			{
				_vfxRemaining.Add(vfx);
			}
		}

		foreach (var item in _vfxRemaining)
		{
			DataCenter.VfxDataQueue.Enqueue(item);
		}
	}

	private static void StateUpdate()
	{
		Run("RotationAndStateUpdate", RSCommands.UpdateRotationState);

		if (Service.Config.TeachingMode)
		{
			Run("HotbarHighlightManager.UpdateSettings", HotbarHighlightManager.UpdateSettings);
		}
	}

	private static void MiscAndTargetFreelyUpdate()
	{
		MiscUpdater.UpdateMisc();

		if (!DataCenter.TargetFreelyEnabled || DataCenter.IsPvP || !DataCenter.State || !DataCenter.InCombat
			|| ActionUpdater.NextAction != null || Player.Object == null || Svc.Targets.Target != null)
		{
			return;
		}

		IBattleChara? closestEnemy = null;
		var minDistance = float.MaxValue;

		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy == null || !enemy.IsEnemy() || enemy == Player.Object)
			{
				continue;
			}

			var distance = Vector3.Distance(Player.Object.Position, enemy.Position);
			if (distance < minDistance)
			{
				minDistance = distance;
				closestEnemy = enemy;
			}
		}

		if (closestEnemy == null)
		{
			return;
		}

		if (!Service.Config.TargetDelayEnable)
		{
			Svc.Targets.Target = closestEnemy;
		}
		else
		{
			RSCommands.SetTargetWithDelay(closestEnemy);
		}
	}

	private static void Run(string context, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			LogOnce(context + " Exception", ex);
		}
	}

	private static void LogOnce(string context, Exception ex)
	{
		var key = $"{context}|{ex.GetType().FullName}|{ex.Message}";
		if (_loggedErrors.Count >= MaxLoggedErrors)
		{
			_loggedErrors.Clear();
		}

		if (!_loggedErrors.Add(key))
		{
			return;
		}

		PluginLog.Error($"{context}: {ex}");
		if (Service.Config.InDebug)
		{
			_ = BasicWarningHelper.AddSystemWarning(context);
		}
	}

	public static void Dispose()
	{
		Svc.Framework.Update -= OnUpdate;

		Service.CanMove = true;
		try
		{
			Wrath_IPCSubscriber.Release();
		}
		catch (Exception ex)
		{
			LogOnce("Wrath_IPCSubscriber.Release Exception", ex);
		}

		BMRPlanUpdater.Disable();
		DataCenter.CurrentDutyRotation?.Dispose();
		DataCenter.CurrentDutyRotation = null;
		MacroUpdater.Clear();
		_wasActivated = false;
		_wasStateActive = false;

		MiscUpdater.Dispose();
		ActionUpdater.ClearNextAction();
		AutoAttackUpdater.Disable();
	}
}
