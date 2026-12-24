namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The own damage buffs that open a window (<c>ActionBasicInfo.IsOwnDamageWindow</c>) of the running rotation, for the
/// questions about the time beyond the next GCD: does one run, does one still come before the target falls (concept 03,
/// "K1, erster Schritt – Grundlagen" and "K2 – Kampfende: Grundlagen", A1466, A1467). Game thread.
/// </summary>
internal static class OwnWindows
{
	private static ICustomRotation? _rotation;
	private static int _level;
	private static readonly List<(IBaseAction Action, float Lasts)> _windows = [];
	private static IBaseAction? _dance;

	/// <summary>The windows of the running rotation, each with the seconds it lasts.</summary>
	internal static List<(IBaseAction Action, float Lasts)> All
	{
		get
		{
			Sync();
			return _windows;
		}
	}

	/// <summary>The dance of the running rotation whose finish opens a window; null without one at this level.</summary>
	internal static IBaseAction? Dance
	{
		get
		{
			Sync();
			return _dance;
		}
	}

	/// <summary>Whether another window than <paramref name="action"/>'s runs, any without one: they belong to one burst.</summary>
	internal static bool AnotherRuns(IBaseAction? action)
	{
		Sync();
		foreach (var (other, lasts) in _windows)
		{
			if (other.ID != action?.ID && other.Cooldown.IsCoolingDown && other.Cooldown.RecastTimeElapsedRaw < lasts)
			{
				return true;
			}
		}

		// The finish of a dance has the recast of a GCD, so it is no window above; Devilment belongs to it (A1474).
		return StatusHelper.PlayerHasStatus(true, StatusID.TechnicalFinish);
	}

	/// <summary>
	/// Whether a window opens before the target falls in <paramref name="ttk"/> s: a recast ends while the target still lives
	/// as long as the action asks of it. <paramref name="nextIn"/> is the seconds until the first recast
	/// ends, NaN when the job has no window at this level.
	/// </summary>
	internal static bool OpensBefore(float ttk, out float nextIn)
	{
		Sync();
		nextIn = float.NaN;
		var opens = false;
		foreach (var (action, _) in _windows)
		{
			var back = action.Cooldown.IsCoolingDown ? Math.Max(0f, action.Cooldown.RecastTimeRemain) : 0f;
			var needed = action is BaseAction own && own.NoFightFollows(DataCenter.HostileTarget) ? 0f : action.Config.TimeToKill;
			opens |= action.IsEnabled && back + needed < ttk;
			nextIn = float.IsNaN(nextIn) ? back : Math.Min(nextIn, back);
		}

		return opens;
	}

	// The list changes only with the rotation and the level (a level sync).
	private static void Sync()
	{
		var rotation = DataCenter.CurrentRotation;
		var level = DataCenter.PlayerSyncedLevel();
		if (ReferenceEquals(_rotation, rotation) && _level == level)
		{
			return;
		}

		_rotation = rotation;
		_level = level;
		_windows.Clear();
		_dance = null;
		foreach (var action in rotation?.AllBaseActions ?? [])
		{
			if (action.EnoughLevel && action.Info.IsOwnDamageWindow(out var lasts, out _))
			{
				_windows.Add((action, lasts));
			}
			else if (action.EnoughLevel && DowntimeHold.IsDance(action, out _, out _))
			{
				_dance = action;
			}
		}
	}
}
