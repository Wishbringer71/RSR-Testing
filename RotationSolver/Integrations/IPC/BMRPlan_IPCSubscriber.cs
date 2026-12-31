using Dalamud.Plugin.Ipc;
using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using ECommons.Logging;

#pragma warning disable CS0649

namespace RotationSolver.Integrations.IPC;

internal static partial class BMRPlan_IPCSubscriber
{
	private static readonly EzIPCDisposalToken[] _disposalTokens =
		BossModIpc.Bind(typeof(BMRPlan_IPCSubscriber), SafeWrapper.AnyException);

	internal static bool IsEnabled => IPCSubscriber_Common.IsReady("BossModReborn");

	[EzIPC("Plan.GetUpcomingActions", true)]
	internal static Func<float, string>? GetUpcomingActions;

	private static ICallGateSubscriber<object>? _actionsChangedSubscriber;
	private static Action? _actionsChangedCallback;

	internal static bool SubscribeActionsChanged(Action callback)
	{
		UnsubscribeActionsChanged();

		try
		{
			_actionsChangedCallback = callback;
			_actionsChangedSubscriber = Svc.PluginInterface.GetIpcSubscriber<object>($"{BossModIpc.Prefix}.Plan.ActionsChanged");
			_actionsChangedSubscriber.Subscribe(OnActionsChanged);
			return true;
		}
		catch (Exception ex)
		{
			PluginLog.LogDebug($"[BMRPlan_IPCSubscriber] Failed to subscribe to Plan.ActionsChanged: {ex}");
			_actionsChangedSubscriber = null;
			_actionsChangedCallback = null;
			return false;
		}
	}

	internal static void UnsubscribeActionsChanged()
	{
		if (_actionsChangedSubscriber != null)
		{
			try
			{
				_actionsChangedSubscriber.Unsubscribe(OnActionsChanged);
			}
			catch (Exception ex)
			{
				PluginLog.LogDebug($"[BMRPlan_IPCSubscriber] Failed to unsubscribe from Plan.ActionsChanged: {ex}");
			}
			finally
			{
				_actionsChangedSubscriber = null;
			}
		}

		_actionsChangedCallback = null;
	}

	private static void OnActionsChanged() => _actionsChangedCallback?.Invoke();

	/// <summary>
	/// Asks BossMod for the actions planned within <paramref name="lookAheadSeconds"/>; null when the call failed or gave no
	/// answer, which is not an empty plan (concept 03, "Eine geplante Aktion von BossMod verfällt mit ihrem Plan").
	/// </summary>
	internal static List<BMRPlannedAction>? GetUpcomingPlannedActions(float lookAheadSeconds)
	{
		var func = GetUpcomingActions;
		if (func == null)
		{
			LogChange($"GetUpcomingActions IPC func is not bound ({BossModIpc.Prefix}.Plan.GetUpcomingActions endpoint not found).");
			return null;
		}

		var json = string.Empty;
		try
		{
			json = func(lookAheadSeconds);
			if (string.IsNullOrEmpty(json))
			{
				LogChange("Plan.GetUpcomingActions gave no answer.");
				return null;
			}

			var result = System.Text.Json.JsonSerializer.Deserialize<List<BMRPlannedAction>>(json) ?? [];
			LogPlan(result);
			return result;
		}
		catch (Exception ex)
		{
			PluginLog.LogDebug($"[BMRPlan_IPCSubscriber] Failed to read Plan.GetUpcomingActions result \"{json}\": {ex}");
			return null;
		}
	}

	internal static void Dispose()
	{
		UnsubscribeActionsChanged();
		IPCSubscriber_Common.DisposeAll(_disposalTokens);
	}
}
