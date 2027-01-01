using Dalamud.Game;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Hooks.ActionEffectTypes;
using RotationSolver.Engine.Data.Resources;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The statuses under which acting harms the player, told by their own effect text: damage with every action, or a moment
/// at which acting sets off the penalty (concept 03, "Status, unter denen nicht gehandelt werden soll", A1284).
/// </summary>
internal static partial class NoCastingStatusHelper
{
	private enum StopKind
	{
		None,
		EveryAction,
		Moment,
	}

	/// <summary>
	/// Seconds until acting does harm under the statuses the player carries. <paramref name="Harm"/>: 0 under one that
	/// damages every action, else until the next moment a text names. <paramref name="Window"/>: until the last
	/// <see cref="ResolveWindow"/> of any other listed status. <see cref="float.MaxValue"/> for none.
	/// </summary>
	internal readonly record struct StopTimes(float Harm, float Window);

	private static readonly FrameCached<StopTimes> _stop = new(Read);

	internal static StopTimes Stop => _stop.Value;

	private static readonly ConcurrentDictionary<uint, StopKind> _kinds = [];

	// The statuses of the second and third kind the player carries whose time has been seen running: 0 seconds left means
	// "due now" for them, not "endless", until the game takes the status off.
	private static readonly HashSet<uint> _timed = [];
	private static readonly HashSet<uint> _worn = [];
	private static readonly List<uint> _ended = [];

	// The last moment that passed, and the last damage of the player to himself, each with his last action before it; the
	// game gives the two in either order.
	private static (uint Status, DateTime At, DateTime OwnAction) _lastMoment;
	private static (DateTime At, DateTime OwnAction) _lastSelfHit;

	// His last action as of the previous reading: the penalty itself comes as an action of his and must not count as one.
	private static DateTime _ownAction = DateTime.MinValue;

	// When the effect of his last action arrived, as the packets come: a penalty after the end is laid to an action only
	// where its effect came after the end too.
	private static DateTime _ownLanding = DateTime.MinValue;

	// Statuses whose penalty hit the player although nothing was under way by the reckoning: held for ResolveWindow again.
	private static readonly HashSet<uint> _wider = [];

	// Statuses that punished an action after their end as well: nothing goes for a GCD past it. And until when that holds.
	private static readonly HashSet<uint> _after = [];
	private static DateTime _afterUntil = DateTime.MinValue;

	// "Fire-aspected damage is taken with every action" (Pyretic, six rows), "Damage is taken each time an action is used"
	// (Causality); no field of the sheet tells them from a penalty at the end (Status sheet, English, 22.12.2026).
	private static readonly Regex EveryActionWording = new("with every action|each time an action", RegexOptions.IgnoreCase);

	// "Any movement when effect wears off will result in detonation" (Acceleration Bomb, Authority's Hold), "if moving when
	// the effect wears off" (Churning), "Will become Pyretic when this effect expires" (Boiling, Heatstroke, Arcane Fever),
	// "any action, auto-attack, or movement taken after status ends" (Extreme Caution). An action sets the bomb off as a
	// step does: one that landed 0.09 s before the end did, one 0.89 s before did not (22.12.2026).
	private static readonly Regex MomentWording = new(
		"mov(?:ement|ing) when (?:the )?effect wears off|become Pyretic when this effect expires|taken after status ends",
		RegexOptions.IgnoreCase);

	/// <summary>Whether the status deals damage with every action for as long as it lasts, whatever language the client shows.</summary>
	/// <param name="statusId">The status.</param>
	/// <returns>True for such a status; false when the sheet cannot be read.</returns>
	internal static bool DamagesEveryAction(uint statusId) => KindOf(statusId) == StopKind.EveryAction;

	/// <summary>Whether the player took a built-in row off "No-casting debuffs": it holds nothing for him then.</summary>
	internal static bool TakenOffTheList(uint statusId)
		=> !OtherConfiguration.NoCastingStatus.Contains(statusId) && Array.IndexOf(StatusLists.NoCastingStatus, statusId) >= 0;

	/// <summary>
	/// Classifies a status by its English effect text: every action does harm, acting at one moment does harm, or
	/// neither. Kept per status; an unreadable sheet counts as neither for the rest of the session.
	/// </summary>
	private static StopKind KindOf(uint statusId)
	{
		if (_kinds.TryGetValue(statusId, out var known))
		{
			return known;
		}

		var kind = StopKind.None;
		try
		{
			if (Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(ClientLanguage.English) is { } sheet
				&& sheet.TryGetRow(statusId, out var row))
			{
				var text = row.Description.ToString();
				kind = EveryActionWording.IsMatch(text) ? StopKind.EveryAction
					: MomentWording.IsMatch(text) ? StopKind.Moment : StopKind.None;
			}
		}
		catch (Exception)
		{
			// A sheet that cannot be read answers nothing; a listed status keeps the window before its end.
			kind = StopKind.None;
		}

		_kinds[statusId] = kind;
		return kind;
	}

	/// <summary>
	/// Reads the player's statuses for the seconds until acting harms him: Harm is 0 under a status that hurts with
	/// every action and for a GCD past the end of one that punished an action there, else the next harmful moment;
	/// Window is the start of the last stretch of any other listed status. MaxValue for none. Also notes statuses that
	/// ended.
	/// </summary>
	private static StopTimes Read()
	{
		var harm = float.MaxValue;
		var window = float.MaxValue;
		_worn.Clear();
		StatusCountdown.Update();
		if (Player.Object == null)
		{
			_timed.Clear();
			return new StopTimes(harm, window);
		}

		foreach (ref readonly var status in Player.Object.GetStatuses())
		{
			var id = status.StatusId;
			if (id == 0)
			{
				continue;
			}

			var kind = KindOf(id);
			if (kind == StopKind.None ? !OtherConfiguration.NoCastingStatus.Contains(id) || FacingHold.AnswersFor(id) : TakenOffTheList(id))
			{
				continue;
			}

			if (kind == StopKind.EveryAction)
			{
				harm = 0f;
				continue;
			}

			_ = _worn.Add(id);
			var remaining = Math.Max(0f, StatusCountdown.Left(in status));
			if (remaining > 0f)
			{
				_ = _timed.Add(id);
			}
			else if (!_timed.Contains(id))
			{
				continue;
			}

			if (kind == StopKind.Moment && !_wider.Contains(id))
			{
				harm = Math.Min(harm, remaining);
			}
			else
			{
				window = Math.Min(window, Math.Max(0f, remaining - ResolveWindow));
			}
		}

		NoteEnded();
		if (DateTime.UtcNow < _afterUntil)
		{
			harm = 0f;
		}

		_ownAction = DateTime.UtcNow - DataCenter.TimeSinceLastAction;
		return new StopTimes(harm, window);
	}

	// A moment that has passed, with the player's last action before it: one trace line, and what a penalty is read against.
	/// <summary>
	/// A moment that has passed, with the player's last action before it: one trace line, what a penalty is read
	/// against, and for a status that punished past its end the start of the GCD held beyond it.
	/// </summary>
	private static void NoteEnded()
	{
		_ended.Clear();
		foreach (var id in _timed)
		{
			if (!_worn.Contains(id))
			{
				_ended.Add(id);
			}
		}

		foreach (var id in _ended)
		{
			_ = _timed.Remove(id);
			if (KindOf(id) != StopKind.Moment)
			{
				continue;
			}

			_lastMoment = (id, DateTime.UtcNow, _ownAction);
			if (_after.Contains(id))
			{
				_afterUntil = DateTime.UtcNow.AddSeconds(DataCenter.DefaultGCDTotal);
			}

			DefenseTrace.Line($"stop moment passed: status #{id} ended, last own action {SecondsBefore(_ownAction, DateTime.UtcNow):F1} s before");
			Judge();
		}
	}

	private static double SecondsBefore(DateTime action, DateTime moment) => (moment - action).TotalSeconds;

	/// <summary>
	/// Notes damage of the player to himself: as such a moment passes, that is its penalty (&lt;see cref="Judge"/&gt;).
	/// Any other effect of his is noted as the landing of his last action.
	/// </summary>
	internal static void ObserveHitOnSelf(ActionEffectSet set, ulong playerId)
	{
		if ((_timed.Count == 0 && _lastMoment.Status == 0) || set.Source?.GameObjectId != playerId)
		{
			return;
		}

		var hurt = false;
		foreach (var effect in set.TargetEffects)
		{
			if (effect.TargetID == playerId)
			{
				effect.ForEach(entry => hurt |= entry.type == ActionEffectType.Damage);
			}
		}

		if (hurt)
		{
			_lastSelfHit = (DateTime.UtcNow, _ownAction);
			Judge();
		}
		else
		{
			_ownLanding = DateTime.UtcNow;
		}
	}

	// The penalty of a moment, hit and end within a GCD of each other. With an action of the player in the ResolveWindow
	// before, the reckoning was too short for this status, and it is held for that window again until the plugin is loaded
	// anew; without one he moved, and nothing changes. Where the hit came after the end and after an action that arrived only
	// then, the status punishes past its end, as Extreme Caution's text says, and a GCD beyond it is held from then on (A1733).
	private static void Judge()
	{
		if (_lastMoment.Status == 0 || Math.Abs((_lastMoment.At - _lastSelfHit.At).TotalSeconds) > DataCenter.DefaultGCDTotal)
		{
			return;
		}

		var status = _lastMoment.Status;
		if (_ownLanding > _lastMoment.At && _lastSelfHit.At >= _ownLanding)
		{
			var late = SecondsBefore(_lastMoment.At, _ownLanding);
			_lastMoment = default;
			_lastSelfHit = default;
			_ = _after.Add(status);
			DefenseTrace.Line($"stop moment of status #{status} hit you for an action {late:F1} s after its end - held for a GCD past its end from now on");
			return;
		}

		var before = _lastSelfHit.At < _lastMoment.At
			? SecondsBefore(_lastSelfHit.OwnAction, _lastSelfHit.At)
			: SecondsBefore(_lastMoment.OwnAction, _lastMoment.At);
		_lastMoment = default;
		_lastSelfHit = default;
		var acted = before < ResolveWindow;
		if (acted)
		{
			_ = _wider.Add(status);
		}

		DefenseTrace.Line($"stop moment of status #{status} hit you, last own action {before:F1} s before - "
			+ (acted ? $"held for its last {ResolveWindow:F0} s from now on" : "no action, so a step or a turn set it off"));
	}
}
