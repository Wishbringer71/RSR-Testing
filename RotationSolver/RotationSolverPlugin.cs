using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.DutyState;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ImGuiMethods;
using ECommons.Logging;
using Lumina.Excel.Sheets;
using RebornMaterial;
using RotationSolver.Commands;
using RotationSolver.Integrations.ActionTimeline;
using RotationSolver.Integrations.IPC;
using RotationSolver.UI;
using RotationSolver.UI.TeachingMode;
using RotationSolver.UI.TeachingMode.ElementSpecial;
using RotationSolver.UI.Windows;
using RotationSolver.Updaters;
using Player = ECommons.GameHelpers.Player;

namespace RotationSolver;

public sealed partial class RotationSolverPlugin : IAsyncDalamudPlugin
{
	private readonly WindowSystem windowSystem;
	private readonly WindowAppearanceStore windowAppearance = new();
	private bool windowAppearancePending;
	private bool? _lastCompactLayout;
	private float _windowCloseTimeLeft;

	private static MainWindow? _mainWindow;
	private static bool _restoreMainWindowPending;
	private static bool _restoreStateWindowPending;
	private static FullControlWindow? _fullControlWindow;
	private static NextActionWindow? _nextActionWindow;
	private static InterceptedActionWindow? _interceptedActionWindow;
	private static ActionTimelineWindow? _actionTimelineWindow;
	private static OverlayWindow? _overlayWindow;
	private static StateControlWindow? _stateControlWindow;
	private static EasterEggWindow? _easterEggWindow;
	private static FirstStartTutorialWindow? _firstStartTutorialWindow;
	private static UpdateNotesWindow? _updateNotesWindow;

	private static readonly List<IDisposable> _dis = [];
	public static string Name => "Rotation Solver Reborn";
	internal static readonly List<DrawingHighlightHotbarBase> _drawingElements = [];

	private static readonly Random _random = new();

	internal static IPCProvider IPCProvider { get; private set; } = null!;
	private static volatile bool _disposed;

	public RotationSolverPlugin(IDalamudPluginInterface pluginInterface)
	{
		ECommonsMain.Init(pluginInterface, this, ECommons.Module.DalamudReflector, ECommons.Module.ObjectFunctions, ECommons.Module.SplatoonAPI);

		M3.ElementBaseline = M3Appearance.StandardElementBaseline;
		M3.Initialize(pluginInterface, Service.Config);
		M3Tooltip.Handler = ImguiTooltips.ShowTooltip;

		M3Brand.Name = Name;
		M3Brand.Version = typeof(RotationSolverPlugin).Assembly.GetName().Version?.ToString() ?? string.Empty;
		M3Brand.FallbackIcon = FontAwesomeIcon.Fire;
		M3Brand.LogoCornerFraction = 0.047f;
		M3Brand.SetLogoResource(typeof(RotationSolverPlugin).Assembly, "RotationSolver.Images.Logo.png");

		_dis.Add(new Service());

		ActionTracer.Init();

		IPCProvider = new();

		_mainWindow = new();
		_fullControlWindow = new();
		_nextActionWindow = new();
		_interceptedActionWindow = new();
		_actionTimelineWindow = new();
		_overlayWindow = new();
		_diagnosticsWindow = new();
		_stateControlWindow = new();
		_crucibleTeamWindow = new();
		_crucibleShopWindow = new();
		_crucibleCampWindow = new();
		_crucibleRouteWindow = new();
		_carnivaleSetWindow = new();
		_crucibleTreasureWindow = new();
		_crucibleSpoilsWindow = new();
		_easterEggWindow = new();
		_firstStartTutorialWindow = new();
		_updateNotesWindow = new();

		windowSystem = new WindowSystem(Name);
		windowSystem.AddWindow(_mainWindow);
		windowSystem.AddWindow(_fullControlWindow);
		windowSystem.AddWindow(_nextActionWindow);
		windowSystem.AddWindow(_interceptedActionWindow);
		windowSystem.AddWindow(_actionTimelineWindow);
		windowSystem.AddWindow(_overlayWindow);
		windowSystem.AddWindow(_diagnosticsWindow);
		windowSystem.AddWindow(_stateControlWindow);
		windowSystem.AddWindow(_crucibleTeamWindow);
		windowSystem.AddWindow(_crucibleShopWindow);
		windowSystem.AddWindow(_crucibleCampWindow);
		windowSystem.AddWindow(_crucibleRouteWindow);
		windowSystem.AddWindow(_carnivaleSetWindow);
		windowSystem.AddWindow(_crucibleTreasureWindow);
		windowSystem.AddWindow(_crucibleSpoilsWindow);
		windowSystem.AddWindow(_easterEggWindow);
		windowSystem.AddWindow(_firstStartTutorialWindow);
		windowSystem.AddWindow(_updateNotesWindow);

		Svc.PluginInterface.UiBuilder.OpenConfigUi += OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.OpenMainUi += OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.Draw += OnDraw;
	}

	public async Task LoadAsync(CancellationToken cancellationToken)
	{
		_disposed = false;
		var textureWarmupTask = Svc.Framework.Run(() =>
		{
			_ = ThreadLoadImageHandler.TryGetIconTextureWrap(0, true, out _);
		}, cancellationToken);

		try
		{
			if (File.Exists(Svc.PluginInterface.ConfigFile.FullName))
			{
				var json = await File.ReadAllTextAsync(Svc.PluginInterface.ConfigFile.FullName, cancellationToken);
				var oldConfigs = JsonConvert.DeserializeObject<Configs>(json) ?? new Configs();

				// The file as it was, before a version change carries it over (A389). A copy that fails costs the copy only,
				// not the settings.
				if (oldConfigs.Version != Configs.CurrentVersion)
				{
					try
					{
						File.Copy(Svc.PluginInterface.ConfigFile.FullName,
							Path.Combine(Svc.PluginInterface.ConfigFile.DirectoryName ?? string.Empty, $"RotationSolver_Version{oldConfigs.Version}.json"), true);
					}
					catch (Exception copyEx)
					{
						PluginLog.Warning($"Failed to keep the config of version {oldConfigs.Version}: {copyEx.Message}");
					}
				}

				Service.Config = Configs.Migrate(oldConfigs);
			}
			else
			{
				Service.Config = new Configs();
			}
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to load config: {ex.Message}");
			BackupUnreadableConfig();
			Service.Config = new Configs();
		}

		await OtherConfiguration.InitAsync(cancellationToken);

		await textureWarmupTask;

		await Svc.Framework.Run(() =>
		{
			if (_disposed)
			{
				return;
			}

			ExceptionTrace.Enable(); // A798: every exception in RSR's code reported once per place, caught or not

			MajorUpdater.Enable();
			AutoAttackUpdater.Enable();
			NoFallDamageUpdater.Enable();
			Watcher.Enable();
			ActionQueueManager.Enable();
			ActionManagerEx.Enable();
			BMRPlanUpdater.Enable();
			ActionContextMenu.Init();
			HotbarHighlightManager.Init();
			BestiaryTrace.Enable();
			CrucibleWindowTrace.Enable();
			PullGuard.Enable(); // A1036: ready checks begin and end at their log messages
			// A739 (concept 24): the core compiled ahead, off the game's thread, before the first fight calls it.
			WarmUp.Core();

			Svc.DutyState.DutyStarted += DutyState_DutyStarted;
			Svc.DutyState.DutyWiped += DutyState_DutyWiped;
			Svc.DutyState.DutyCompleted += DutyState_DutyCompleted;
			Svc.ClientState.TerritoryChanged += ClientState_TerritoryChanged;
			ClientState_TerritoryChanged(Svc.ClientState.TerritoryType);

			ChangeUITranslation();
		}, cancellationToken);
	}

	private static void BackupUnreadableConfig()
	{
		try
		{
			var file = Svc.PluginInterface.ConfigFile;
			if (File.Exists(file.FullName) && file.DirectoryName != null)
			{
				File.Copy(file.FullName, Path.Combine(file.DirectoryName, "RotationSolver_LoadFailed.json"), true);
			}
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to back up the unreadable config: {ex.Message}");
		}
	}

	private static void DutyState_DutyCompleted(IDutyStateEventArgs e)
	{
		var delay = TimeSpan.FromSeconds(_random.Next(4, 6));
		_ = Svc.Framework.RunOnTick(() =>
		{
			if (_disposed)
			{
				return;
			}

			_ = Service.Config.DutyEnd.AddMacro();

			if (Service.Config.AutoOffWhenDutyCompleted)
			{
				RSCommands.CancelState();
			}
		}, delay);
	}

	private static void ClientState_TerritoryChanged(uint id)
	{
		DataCenter.ResetAllRecords();
		DataCenter.ResetHealMeasurements();
		LastResortHeal.AreaChanged();
		HotCarry.AreaChanged();
		PositionalWatch.AreaChanged();
		DeathCounterMove.AreaChanged();
		PositionalMove.AreaChanged();
		FacingHold.AreaChanged();
		ArenaEdgeWatch.AreaChanged();
		ActionTargetInfo.AreaChanged();
		DynamicRotation.AreaChanged();
		MacroUpdater.Clear();

		if (id == 0)
		{
			PluginLog.Information("Invalid territory id: 0");
			return;
		}

		if (!Service.GetSheet<TerritoryType>().TryGetRow(id, out var territory))
		{
			PluginLog.Warning($"Unknown territory id: {id}");
			return;
		}

		DataCenter.Territory = new TerritoryInfo(territory);

		// Each area in the trace, and the file open again if it had failed since (A417).
		DefenseTrace.EnsureOpen("it was closed by a failure");
		DefenseTrace.Line($"territory {id} {DataCenter.Territory.Name}");

		try
		{
			DataCenter.CurrentRotation?.OnTerritoryChanged();
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed on Territory changed: {ex.Message}");
		}
	}

	private static void DutyState_DutyStarted(IDutyStateEventArgs e)
	{
		if (!Player.Available)
		{
			return;
		}

		if (!TargetFilter.PlayerJobCategory(JobRole.Tank) && !TargetFilter.PlayerJobCategory(JobRole.Healer))
		{
			return;
		}

		if (DataCenter.Territory?.IsHighEndDuty ?? false)
		{
			var warning = string.Format(UiString.HighEndWarning.GetDescription(), DataCenter.Territory.ContentFinderName);
			BasicWarningHelper.AddSystemWarning(warning);
		}
	}

	private static void DutyState_DutyWiped(IDutyStateEventArgs e)
	{
		if (!Player.Available)
		{
			return;
		}

		DataCenter.ResetAllRecords();
	}

	private bool HasOpenWindow()
	{
		var windows = windowSystem.Windows;
		for (var i = 0; i < windows.Count; i++)
		{
			if (windows[i].IsOpen)
			{
				return true;
			}
		}

		return false;
	}

	private void OnDraw()
	{
		if (Svc.GameGui.GameUiHidden)
		{
			return;
		}

		if (HasOpenWindow() || Service.Config.ShowStateControlWindow.Value || _restoreMainWindowPending || _restoreStateWindowPending)
		{
			_windowCloseTimeLeft = 0.1f;
		}
		else if (_windowCloseTimeLeft > 0)
		{
			_windowCloseTimeLeft -= ImGui.GetIO().DeltaTime;
		}
		else if (!windowAppearancePending)
		{
			return;
		}

		Loc.ApplyFonts();
		var compactLayout = Service.Config.UiCompactLayout;
		if (_lastCompactLayout != compactLayout)
		{
			_lastCompactLayout = compactLayout;
			M3Appearance.ApplyDensity();
		}
		M3.BeginFrame();
		if (_restoreMainWindowPending)
		{
			_restoreMainWindowPending = false;
			_mainWindow?.Restore();
		}

		if (_restoreStateWindowPending)
		{
			_restoreStateWindowPending = false;
			_stateControlWindow?.Restore();
		}

		if (windowAppearance.Sync(windowSystem, Service.Config.WindowOpacities, Service.Config.WindowBlurs))
		{
			windowAppearancePending = true;
		}

		windowSystem.Draw();
		if (windowAppearancePending && !ImGui.IsAnyItemActive())
		{
			windowAppearancePending = false;
			Service.Config.Save();
		}
	}

	internal static void ChangeUITranslation()
	{
		// Informational version, not AssemblyVersion: the latter must be purely numeric, so a fork
		// tag like 7.5.5.41+wsh1 would lose its suffix and read as the stock plugin.
		var assembly = typeof(MainWindow).Assembly;
		var version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
			?? assembly.GetName().Version?.ToString() ?? "?.?.?";
		_mainWindow!.WindowName = UiString.ConfigWindowHeader.GetDescription() + version + "###rsrConfigWindow";

		RSCommands.Disable();
		RSCommands.Enable();
	}

	private void OnOpenConfigUi()
	{
		OpenConfigWindow();
	}

	internal static void OpenConfigWindow()
	{
		if (_mainWindow is { IsOpen: true, IsMinimized: true })
		{
			_restoreMainWindowPending = true;
			return;
		}

		_mainWindow?.Toggle();
	}

	internal static void ToggleStateControlWindow()
	{
		if (_stateControlWindow is { IsOpen: true, IsMinimized: true })
		{
			_restoreStateWindowPending = true;
			return;
		}

		_stateControlWindow?.Toggle();
	}

	internal static void OpenStateControlWindow()
	{
		if (_stateControlWindow == null)
		{
			return;
		}

		_stateControlWindow.IsOpen = true;
		_stateControlWindow.Restore();
	}

	internal static void OpenTicTacToe()
	{
		_easterEggWindow?.IsOpen = true;
	}

	internal static void ShowConfigWindow(MainWindowTab? tab = null)
	{
		if (_mainWindow == null)
		{
			return;
		}

		_mainWindow.OpenAndRestore();
		if (tab.HasValue)
		{
			_mainWindow.SetActiveTab(tab.Value);
		}
	}

	internal static void OpenFirstStartTutorial()
	{
		if (_firstStartTutorialWindow?.IsOpen == true)
		{
			return;
		}

		_firstStartTutorialWindow?.Toggle();
	}

	internal static void ShowFirstStartTutorialIfNeeded()
	{
		_firstStartTutorialWindow?.OpenIfFirstStart();
	}

	internal static void OpenChangelog()
	{
		_updateNotesWindow?.IsOpen = true;
	}

	internal static void ShowChangelogIfUpdated()
	{
		_updateNotesWindow?.OpenIfUpdated();
	}

	internal static void UpdateDisplayWindow()
	{
		var isValid = MajorUpdater.IsValid && DataCenter.CurrentRotation != null;

		isValid &= !Service.Config.OnlyShowWithHostileOrInDuty
				|| Svc.Condition[ConditionFlag.BoundByDuty]
				|| AnyHostileTargetWithinDistance(25);

		_fullControlWindow!.IsOpen = isValid && Service.Config.ShowControlWindow;
		_nextActionWindow!.IsOpen = isValid && Service.Config.ShowNextActionWindow;
		_interceptedActionWindow!.IsOpen = isValid && Service.Config.ShowInterceptedActionWindow;
		_diagnosticsWindow!.IsOpen = isValid && Service.Config.ShowDiagnosticsWindow;
		UpdateActionTimeline(isValid);
		_overlayWindow!.IsOpen = isValid && Service.Config.TeachingMode && HotbarHighlightManager.Enable && HotbarHighlightManager.Elements2D.Length > 0;
	}

	private static void UpdateActionTimeline(bool isValid)
	{
		var config = Service.Config;
		if (!config.ShowActionTimelineWindow)
		{
			_actionTimelineWindow!.IsOpen = false;
			ActionTimelineManager.DisposeInstance();
			return;
		}

		ActionTimelineManager.Instance.Update();

		_actionTimelineWindow!.IsOpen = isValid
			&& (!config.ActionTimelineOnlyWhenActive || DataCenter.IsActivated())
			&& (!config.ActionTimelineOnlyInCombat || DataCenter.InCombat);
	}

	private static bool AnyHostileTargetWithinDistance(float distance)
	{
		foreach (var target in DataCenter.AllHostileTargets)
		{
			if (target.DistanceToPlayer() < distance)
			{
				return true;
			}
		}
		return false;
	}

	public async ValueTask DisposeAsync()
	{
		ExceptionTrace.Disable();
		_disposed = true;
		MajorUpdater.Dispose();
		WarmUp.Dispose();

		ActionTracer.Shutdown();

		// The effect handler goes first, then the stores are written. Watcher is what adds readings
		// to the learned damage table; saving while it is still hooked let a reading arrive between
		// the snapshot and the unhook, and that reading existed nowhere afterwards - not in the file,
		// and not in memory once the plugin was gone.
		Watcher.Disable();

		windowAppearance.Sync(windowSystem, Service.Config.WindowOpacities, Service.Config.WindowBlurs);
		Service.Config.Save();

		var saveLists = OtherConfiguration.Save();

		AutoAttackUpdater.Disable();
		NoFallDamageUpdater.Disable();
		RSCommands.Disable();
		ActionQueueManager.Disable();
		ActionManagerEx.DisposeInstance();
		BMRPlanUpdater.Disable();
		// A928: BossMod's movement preset does not stay on without RSR.
		DeathCounterMove.Dispose();
		PositionalMove.Dispose();
		ActionContextMenu.Dispose();
		BestiaryTrace.Disable();
		CrucibleWindowTrace.Disable();
		PullGuard.Disable();
		IPCProvider?.Dispose();
		ActionUpdater.Dispose();
		Svc.PluginInterface.UiBuilder.OpenConfigUi -= OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.OpenMainUi -= OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.Draw -= OnDraw;

		Svc.DutyState.DutyStarted -= DutyState_DutyStarted;
		Svc.DutyState.DutyWiped -= DutyState_DutyWiped;
		Svc.DutyState.DutyCompleted -= DutyState_DutyCompleted;
		Svc.ClientState.TerritoryChanged -= ClientState_TerritoryChanged;

		foreach (var item in _dis)
		{
			item.Dispose();
		}
		_dis.Clear();

		HotbarDisabledColor.ResetOnUnload();
		HotbarHighlightManager.Dispose();
		ActionTimelineManager.DisposeInstance();
		M3.Dispose();

		BMRInfo_IPCSubscriber.Dispose();
		BMRTimeline_IPCSubscriber.Dispose();
		BMRPlan_IPCSubscriber.Dispose();
		Navmesh_IPCSubscriber.Dispose();
		BMRCrucible_IPCSubscriber.Dispose();
		Wrath_IPCSubscriber.Dispose();

		await saveLists;
		await SettingsFile.Retry;

		ECommonsMain.Dispose();
	}
}