using ECommons.GameHelpers;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Updaters;

/// <summary>Reads what BossModReborn says about each enemy, the player's facing and his spot (concept 03).</summary>
internal static partial class BossModUpdater
{
	/// <summary>
	/// Fills <see cref="DataCenter.BMRTargets"/>; leaves it empty without an active module, with a BossModReborn before
	/// 7.5.8.40 and when the call fails.
	/// </summary>
	private static void ReadTargets()
	{
		var targets = DataCenter.BMRTargets;
		targets.Clear();
		if (!DataCenter.BMRHasActiveModule)
		{
			return;
		}

		foreach (var target in ListOf<BMRTimeline_IPCSubscriber.Target>(BMRTimeline_IPCSubscriber.GetTargets, "Hints.GetTargets") ?? [])
		{
			targets[target.ID] = new(target.Priority, target.ShouldBeInterrupted, target.ShouldBeStunned);
		}
	}

	/// <summary>
	/// Fills <see cref="DataCenter.BMRDirections"/>, asking for the list only while there is one; a duty can forbid a direction
	/// without an active module.
	/// </summary>
	private static void ReadDirections()
	{
		var directions = DataCenter.BMRDirections;
		directions.Clear();
		if (BossModIpc.HasPresets || SafeCall(BMRTimeline_IPCSubscriber.ForbiddenDirectionsCount, 0, "Hints.ForbiddenDirectionsCount") == 0)
		{
			return;
		}

		foreach (var direction in ListOf<BMRTimeline_IPCSubscriber.ForbiddenDirection>(BMRTimeline_IPCSubscriber.GetForbiddenDirections,
			"Hints.GetForbiddenDirections") ?? [])
		{
			directions.Add(new(direction.Center, direction.HalfWidth, direction.In));
		}
	}

	/// <summary>
	/// What BossModReborn says of the player's spot since 7.5.8.40: when a zone on it turns active, whether it lies outside the
	/// arena, and how long he may stand before its AI has to walk. All unknown before, without a player and when a call fails.
	/// </summary>
	private static void ReadSpot()
	{
		DataCenter.BMRSpotActivation = null;
		DataCenter.BMROutsideArena = false;
		DataCenter.BMRNaviLeeway = null;
		if (BossModIpc.HasPresets || Player.Object is not { } player)
		{
			return;
		}

		if (BMRInfo_IPCSubscriber.NaviLeeway is { } leeway)
		{
			DataCenter.BMRNaviLeeway = SafeCall<float?>(() => leeway(), null, "AI.NaviLeeway");
		}

		if (BMRTimeline_IPCSubscriber.PositionSafeFor is { } safeFor)
		{
			var position = player.Position;
			DataCenter.BMRSpotActivation = SafeCall<float?>(() => safeFor(position), null, "Hints.PositionSafeFor");
			DataCenter.BMROutsideArena = DataCenter.BMRSpotActivation == 0f
				&& !SafeCall(() => BMRTimeline_IPCSubscriber.IsInArena?.Invoke(position) ?? true, true, "Hints.IsInArena");
		}
	}

	/// <summary>
	/// The entries of one of BossModReborn's lists; null when it has none to ask or the call fails. The version that renamed its
	/// functions brought the lists; the one before would refuse every call with an exception.
	/// </summary>
	private static List<T>? ListOf<T>(Func<string>? list, string endpoint)
	{
		if (BossModIpc.HasPresets || list == null)
		{
			return null;
		}

		try
		{
			return BMRTimeline_IPCSubscriber.ReadList<T>(list());
		}
		catch (Exception ex)
		{
			LogIpcError(endpoint, ex);
			return null;
		}
	}
}
