using ECommons.GameHelpers;
using GameStatus = FFXIVClientStructs.FFXIV.Client.Game.Status;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// When a status on the player runs out, where the game speeds its countdown up (concept 03, "Status, unter denen nicht
/// gehandelt werden soll", "Beschleunigte Frist", A1352). Althyk's Time and Tide lays the running status anew with another
/// parameter and the time it had left; from then on the server counts it down five times as fast as shown.
/// </summary>
internal static class StatusCountdown
{
	// Shown seconds per second that passes. 24 of 24 carriers of Arcane Fever: 7.98 s shown, gone after 1.61 s; six times
	// the server named the time left in between - 4.86 to 2.19 s - and it was gone after a fifth of each (22.12.2026).
	private const float HurriedPace = 5f;

	private readonly record struct Hurried(DateTime From, float Shown, DateTime Due);

	private static readonly Dictionary<uint, (ushort Param, float Shown)> _before = [];
	private static readonly Dictionary<uint, Hurried> _hurried = [];
	private static readonly HashSet<uint> _worn = [];
	private static readonly List<uint> _gone = [];

	// Statuses that outlasted the reckoned moment: their shown time counts again until the plugin is loaded anew.
	private static readonly HashSet<uint> _ordinary = [];

	private static readonly FrameCached<bool> _followed = new(Follow);

	/// <summary>Seconds until the player's status runs out: the shown time, or less while the game counts it down faster.</summary>
	internal static float Left(in GameStatus status)
	{
		_ = _followed.Value;
		return _hurried.TryGetValue(status.StatusId, out var hurried)
			? Math.Min(status.RemainingTime, Math.Max(0f, (float)(hurried.Due - DateTime.Now).TotalSeconds))
			: status.RemainingTime;
	}

	/// <summary>Once per update, asked or not: the change shows only against the reading before it.</summary>
	internal static void Update() => _ = _followed.Value;

	private static bool Follow()
	{
		var now = DateTime.Now;
		_worn.Clear();
		foreach (ref readonly var status in Player.Object.GetStatuses())
		{
			var id = (uint)status.StatusId;
			if (id == 0 || status.RemainingTime <= 0f)
			{
				continue;
			}

			_ = _worn.Add(id);
			if (_before.TryGetValue(id, out var before) && before.Param != status.Param && !_ordinary.Contains(id)
				&& status.RemainingTime <= before.Shown + Math.Max(0f, TankbusterForecast.RoundTrip) && ParamSaysNothingElse(id))
			{
				_hurried[id] = new Hurried(now, status.RemainingTime, now.AddSeconds(status.RemainingTime / HurriedPace));
				DefenseTrace.Line($"countdown sped up: status #{id} laid anew with parameter {before.Param} -> {status.Param},"
					+ $" {status.RemainingTime:F1} s shown, due in {status.RemainingTime / HurriedPace:F1} s");
			}

			_before[id] = (status.Param, status.RemainingTime);
		}

		_gone.Clear();
		foreach (var id in _before.Keys)
		{
			if (!_worn.Contains(id))
			{
				_gone.Add(id);
			}
		}

		foreach (var id in _gone)
		{
			_ = _before.Remove(id);
			if (_hurried.Remove(id, out var ended))
			{
				DefenseTrace.Line($"countdown sped up: status #{id} gone {(now - ended.From).TotalSeconds:F1} s after, reckoned {(ended.Due - ended.From).TotalSeconds:F1} s");
			}
		}

		_gone.Clear();
		foreach (var (id, hurried) in _hurried)
		{
			if ((now - hurried.Due).TotalSeconds > DataCenter.DefaultGCDTotal)
			{
				_gone.Add(id);
			}
		}

		foreach (var id in _gone)
		{
			_ = _hurried.Remove(id);
			_ = _ordinary.Add(id);
			DefenseTrace.Line($"countdown not sped up: status #{id} still lies a GCD after the reckoned moment - its shown time counts from now on");
		}

		return true;
	}

	// The parameter is a stack count or the strength of an effect where the sheet says so; then its change says nothing
	// about the time.
	private static bool ParamSaysNothingElse(uint statusId)
		=> Service.GetSheet<Lumina.Excel.Sheets.Status>().GetRowOrDefault(statusId) is { MaxStacks: 0, ParamModifier: 0, ParamEffect: 0 };
}
