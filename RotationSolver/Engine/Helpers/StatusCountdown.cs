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

	// By its source too: the same status laid by two enemies stands twice, each with its own parameter and time.
	private readonly record struct Laid(uint Status, uint Source);

	/// <summary>
	/// A status whose countdown the game has sped up: since when, the seconds shown then, and when it really runs out.
	/// </summary>
	private readonly record struct Hurried(DateTime From, float Shown, DateTime Due);

	private static readonly Dictionary<Laid, (ushort Param, float Shown)> _before = [];
	private static readonly Dictionary<Laid, Hurried> _hurried = [];
	private static readonly HashSet<Laid> _worn = [];
	private static readonly List<Laid> _gone = [];

	// Statuses that outlasted the reckoned moment: their shown time counts again until the plugin is loaded anew.
	private static readonly HashSet<uint> _ordinary = [];

	private static readonly FrameCached<bool> _followed = new(Follow);

	/// <summary>Seconds until the player's status runs out: the shown time, or less while the game counts it down faster.</summary>
	internal static float Left(in GameStatus status)
	{
		_ = _followed.Value;
		return _hurried.TryGetValue(new Laid(status.StatusId, status.SourceObject.ObjectId), out var hurried)
			? Math.Min(status.RemainingTime, Math.Max(0f, (float)(hurried.Due - DateTime.UtcNow).TotalSeconds))
			: status.RemainingTime;
	}

	/// <summary>Once per update, asked or not: the change shows only against the reading before it.</summary>
	internal static void Update() => _ = _followed.Value;

	/// <summary>
	/// Compares the player's statuses with the previous reading to find a countdown the game has sped up, and works out
	/// its real end; one that outlasts it is read as shown from then on. Run once per frame; always returns true.
	/// </summary>
	private static bool Follow()
	{
		var now = DateTime.UtcNow;
		_worn.Clear();
		foreach (ref readonly var status in Player.Object.GetStatuses())
		{
			var id = (uint)status.StatusId;
			if (id == 0 || status.RemainingTime <= 0f)
			{
				continue;
			}

			var laid = new Laid(id, status.SourceObject.ObjectId);
			_ = _worn.Add(laid);
			if (_before.TryGetValue(laid, out var before) && before.Param != status.Param && !_ordinary.Contains(id)
				&& status.RemainingTime <= before.Shown + Math.Max(0f, TankbusterForecast.RoundTrip) && ParamSaysNothingElse(id))
			{
				_hurried[laid] = new Hurried(now, status.RemainingTime, now.AddSeconds(status.RemainingTime / HurriedPace));
				DefenseTrace.Line($"countdown sped up: status #{id} laid anew with parameter {before.Param} -> {status.Param},"
					+ $" {status.RemainingTime:F1} s shown, due in {status.RemainingTime / HurriedPace:F1} s");
			}

			// The end stays where it was reckoned: the shown time runs on at the ordinary pace, so a fifth of it later reads too
			// late - except where the server sent the time left anew, and then it names the end sooner (A1733).
			else if (_hurried.TryGetValue(laid, out var hurried) && now.AddSeconds(status.RemainingTime / HurriedPace) is var named
				&& named < hurried.Due)
			{
				_hurried[laid] = hurried with { Due = named };
			}

			_before[laid] = (status.Param, status.RemainingTime);
		}

		_gone.Clear();
		foreach (var laid in _before.Keys)
		{
			if (!_worn.Contains(laid))
			{
				_gone.Add(laid);
			}
		}

		foreach (var laid in _gone)
		{
			_ = _before.Remove(laid);
			if (_hurried.Remove(laid, out var ended))
			{
				DefenseTrace.Line($"countdown sped up: status #{laid.Status} gone {(now - ended.From).TotalSeconds:F1} s after, reckoned {(ended.Due - ended.From).TotalSeconds:F1} s");
			}
		}

		_gone.Clear();
		foreach (var (laid, hurried) in _hurried)
		{
			if ((now - hurried.Due).TotalSeconds > DataCenter.DefaultGCDTotal)
			{
				_gone.Add(laid);
			}
		}

		foreach (var laid in _gone)
		{
			_ = _hurried.Remove(laid);
			_ = _ordinary.Add(laid.Status);
			DefenseTrace.Line($"countdown not sped up: status #{laid.Status} still lies a GCD after the reckoned moment - its shown time counts from now on");
		}

		return true;
	}

	// The parameter is a stack count or the strength of an effect where the sheet says so; then its change says nothing
	// about the time.
	/// <summary>
	/// True when the status sheet gives the status's parameter no meaning of its own - no stacks, no strength of an
	/// effect -, so a change of it can tell a sped-up countdown. False for any other status and without a sheet row.
	/// </summary>
	private static bool ParamSaysNothingElse(uint statusId)
		=> Service.GetSheet<Lumina.Excel.Sheets.Status>().GetRowOrDefault(statusId) is { MaxStacks: 0, ParamModifier: 0, ParamEffect: 0 };
}
