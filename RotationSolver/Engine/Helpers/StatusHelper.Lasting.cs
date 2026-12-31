using ECommons.DalamudServices;
using GameStatus = FFXIVClientStructs.FFXIV.Client.Game.Status;

namespace RotationSolver.Engine.Helpers;

public static partial class StatusHelper
{
	/// <summary>
	/// One status as laid: its bearer, its id and the object that put it on. Key for remembered end times.
	/// </summary>
	private readonly record struct Laid(ulong Bearer, uint Status, uint Source);

	// When a status read within its last GCD runs out, by the client's own countdown.
	private static readonly Dictionary<Laid, DateTime> _runsOut = [];
	private static readonly List<Laid> _runOut = [];

	/// <summary>
	/// Seconds left on <paramref name="status"/> of <paramref name="bearer"/>; <see cref="float.MaxValue"/> for one without an
	/// end, shown as 0 or less. The client shows 0 for a lasting status and, for up to a second until the server takes it away, for a timed one
	/// that has counted out: that one is known by its countdown read before and has 0 left (concept 03, "Restzeit 0 eines
	/// Status: endlos oder gerade abgelaufen", A1542).
	/// </summary>
	internal static float LeftOrLasting(IBattleChara bearer, in GameStatus status)
	{
		var left = status.RemainingTime;
		var gcd = DataCenter.DefaultGCDTotal;
		if (left > gcd)
		{
			return left;
		}

		if (left < 0f)
		{
			return float.MaxValue;
		}

		var laid = new Laid(bearer.GameObjectId, status.StatusId, status.SourceObject.ObjectId);
		var now = DateTime.UtcNow;
		if (left > 0f)
		{
			if (!_runsOut.ContainsKey(laid))
			{
				ForgetRunOut(now, gcd);
			}

			_runsOut[laid] = now.AddSeconds(left);
			return left;
		}

		// The game counts down by its frames, this moment is the computer's clock: the first 0 can come up to a frame before it.
		return _runsOut.TryGetValue(laid, out var end) && end - now <= Svc.Framework.UpdateDelta && (now - end).TotalSeconds <= gcd
			? 0f
			: float.MaxValue;
	}

	/// <summary>Forgets remembered status ends that lie more than one GCD in the past.</summary>
	private static void ForgetRunOut(DateTime now, float gcd)
	{
		_runOut.Clear();
		foreach (var (laid, end) in _runsOut)
		{
			if ((now - end).TotalSeconds > gcd)
			{
				_runOut.Add(laid);
			}
		}

		foreach (var laid in _runOut)
		{
			_ = _runsOut.Remove(laid);
		}
	}
}
