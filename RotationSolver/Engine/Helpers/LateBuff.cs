using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Where inside the GCD an own damage buff goes (concept 03, "Der eigene Verstärker spät im GCD", A1475): its time starts with
/// the landing, so a later press covers one GCD more at some GCD lengths. It waits only where that extra GCD costs less than
/// it brings (late_buff_model.py), with the lag from press to landing measured at every use. Game thread.
/// </summary>
internal static class LateBuff
{
	// The room on each side of the press aimed at. The lag scatters by less than 0.05 s; without room - a GCD of exactly
	// 2.50 s - the press misses its GCD and slips by a whole one (late_buff_model.py: 1.4 GCDs lost per use).
	private const float LeastRoom = 0.1f;

	// The most each use may move the next one, in GCDs: beyond it the later uses lose more than the extra GCD brings.
	private const float MostDrift = 0.5f;

	// Rounding of the sheet's times: 60 s over 2.4 s are 25 GCDs, not 25.0001.
	private const float Rounding = 0.0001f;

	private static readonly Dictionary<uint, float> _lags = [];
	private static readonly Dictionary<(uint Action, uint Status), bool> _named = [];
	private static uint _landing;
	private static uint _waiting;
	private static uint _traced;
	private static long _waitingFrame = -1;
	private static float _lastPress;

	/// <summary>The action kept out of <c>CanUse</c> while the rotation is asked for another one to fill the wait.</summary>
	internal static uint Held { get; set; }

	/// <summary>
	/// True while act is an own damage buff of the player alone that covers one GCD more when pressed later in this
	/// GCD, and that moment is still ahead; marks it as the waiting buff Crowds reads this frame. False before its lag
	/// was measured once, while another window runs, or when each use would drift too far.
	/// </summary>
	internal static bool Waits(IAction? act)
	{
		if (act is not IBaseAction action || !InOrdinaryGcd()
			|| !action.Info.IsOwnDamageWindow(out var lasts, out var recast) || ActionTooltip.ReachesParty(action.AdjustedID)
			|| !_lags.TryGetValue(action.AdjustedID, out var lag) || OwnWindows.AnotherRuns(action))
		{
			return false;
		}

		var gcd = DataCenter.DefaultGCDTotal;
		var window = ActionHelper.AbilityWindowFor(action.AdjustedID);
		var first = (((int)((lasts / gcd) + Rounding) + 1) * gcd) - lasts - lag;
		var last = gcd - window;
		var room = (last - first) / 2f;
		var drift = (MathF.Ceiling((recast / gcd) - Rounding) * gcd) - recast;
		// The earliest press is the end of the lock of the GCD before; where it already covers that GCD, waiting wins nothing.
		if (first <= window || room < LeastRoom || drift > MostDrift * gcd || DataCenter.DefaultGCDElapsed >= first + room)
		{
			return false;
		}

		_waiting = action.AdjustedID;
		_waitingFrame = DataCenter.Frame;
		_lastPress = last;
		if (_traced != _waiting)
		{
			_traced = _waiting;
			DefenseTrace.Line($"late buff: {action.Name} waits until {first + room:F2} s of the GCD of {gcd:F2} s - one GCD more under it "
				+ $"(lag {lag:F2} s, each use {drift:F2} s later)");
		}

		return true;
	}

	/// <summary>Whether the lock of <paramref name="act"/> would run past the last press of the buff that waits.</summary>
	internal static bool Crowds(IAction? act)
	{
		return act != null && _waitingFrame == DataCenter.Frame
			&& DataCenter.DefaultGCDElapsed + ActionHelper.AbilityWindowFor(act is IBaseAction ? act.AdjustedID : 0) > _lastPress;
	}

	/// <summary>Measures the lag of a buff that was just pressed: the first frame its status lies on the player.</summary>
	internal static void Update()
	{
		if (!DataCenter.InCombat || DataCenter.IsPvP || Player.Object == null)
		{
			_landing = 0;
			return;
		}

		foreach (var (action, lasts) in OwnWindows.All)
		{
			var id = action.AdjustedID;
			var elapsed = action.Cooldown.IsCoolingDown ? action.Cooldown.RecastTimeElapsedRaw : float.MaxValue;
			if (elapsed > DataCenter.DefaultGCDTotal)
			{
				if (_landing == id)
				{
					_landing = 0;
				}

				continue;
			}

			if (_landing == id || !TryRest(id, out var rest))
			{
				continue;
			}

			_landing = id;
			// The time the status has run already comes off: a frame that hitched sees it late.
			_lags[id] = Math.Max(0f, elapsed - Math.Clamp(lasts - rest, 0f, elapsed));
			if (_traced == id)
			{
				_traced = 0;
				var gcd = DataCenter.DefaultGCDTotal;
				var pressed = DataCenter.DefaultGCDElapsed - elapsed;
				pressed = pressed < 0f ? pressed + gcd : pressed;
				DefenseTrace.Line($"late buff: {action.Name} went at {pressed:F2} s of the GCD, landed after {_lags[id]:F2} s - "
					+ $"{(int)((pressed + _lags[id] + lasts) / gcd) - (int)((lasts / gcd) + Rounding)} GCD(s) more under it");
			}
		}
	}

	// A GCD of another length (after a dancer's finish) has another rhythm than the ones the buff will cover.
	/// <summary>
	/// True while a GCD of the ordinary length runs in combat outside PvP; a GCD of another length, as after a dancer's
	/// finish, has another rhythm than the ones the buff will cover.
	/// </summary>
	private static bool InOrdinaryGcd()
	{
		return DataCenter.InCombat && !DataCenter.IsPvP && DataCenter.DefaultGCDRemain > 0f
			&& Math.Abs(DataCenter.DefaultGCDTotal - ActionManagerHelper.GetDefaultAdjustedRecastTime()) < LeastRoom;
	}

	// The seconds left of the action's status on the player, from the list the server fills: StatusHelper counts a status as
	// there from the effect packet on, before its time starts.
	private static bool TryRest(uint actionId, out float rest)
	{
		rest = 0f;
		if (Player.Object is not { } player)
		{
			return false;
		}

		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.SourceObject.ObjectId == player.EntityId && Named(actionId, status.StatusId))
			{
				rest = status.RemainingTime;
				return rest > 0f;
			}
		}

		return false;
	}

	// The status of these buffs carries the name of its action and raises damage by its own text.
	private static bool Named(uint actionId, uint statusId)
	{
		if (_named.TryGetValue((actionId, statusId), out var known))
		{
			return known;
		}

		var name = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Action>(Dalamud.Game.ClientLanguage.English)?.GetRowOrDefault(actionId)?.Name.ToString();
		var status = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English)?.GetRowOrDefault(statusId)?.Name.ToString();
		return _named[(actionId, statusId)] = !string.IsNullOrEmpty(name) && name == status && StatusHelper.RaisesDamageDealt((StatusID)statusId);
	}
}
