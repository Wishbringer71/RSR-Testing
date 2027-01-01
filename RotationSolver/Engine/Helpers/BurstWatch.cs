using ECommons.GameHelpers;
using System.Text;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Cooldowns that stood ready in a fight and did not come (concept 03, "Bereit, aber nicht genutzt", A820). Every job or
/// role action of the running rotation for the current mode with a recast group of its own beside the GCD - abilities and GCDs like Technical Step - counts
/// while a charge of it is ready, the player is in combat and a hostile is in range; defence and movement do not, the damaging leaps do (A960). Each
/// stretch longer than a GCD is added up with the reasons <c>CanUse</c> refused it for (<see cref="Refused"/>, fed by
/// <see cref="ActionTracer.Reject"/>), and one trace line per fight names them. It decides nothing: it shows where a
/// rotation waits on purpose - charges pooled, a window awaited - and where a check holds it.
/// </summary>
internal static class BurstWatch
{
	/// <summary>
	/// One watched cooldown with what the current fight gathered on it: seconds ready now and in counted stretches, how
	/// often CanUse refused it and why, and how often it was accepted but not taken.
	/// </summary>
	private sealed class Watched(IBaseAction action)
	{
		public readonly IBaseAction Action = action;
		public readonly bool IsPvP = action.Action.IsPvP;
		public readonly Dictionary<string, int> Reasons = [];
		public float Current;
		public float Held;
		public int Stretches;
		public int Refusals;
		public bool AcceptedNow;
		public int NotTaken;
	}

	private static ICustomRotation? _rotation;
	private static readonly List<Watched> _watched = [];
	private static readonly Dictionary<uint, Watched> _byId = [];
	private static readonly List<Watched> _accepted = [];
	private static DateTime _lastFrame = DateTime.MinValue;

	/// <summary>
	/// <c>CanUse</c> refused <paramref name="action"/> for <paramref name="reason"/> (a fixed string): counted while it is
	/// ready and waits.
	/// </summary>
	internal static void Refused(IBaseAction action, string reason)
	{
		if (!_byId.TryGetValue(action.ID, out var watched) || watched.Current <= 0f)
		{
			return;
		}

		watched.Refusals++;
		watched.Reasons[reason] = watched.Reasons.TryGetValue(reason, out var count) ? count + 1 : 1;
	}

	/// <summary><c>CanUse</c> agreed to <paramref name="action"/>; whether it was taken shows at the end of the choice.</summary>
	internal static void Accepted(IBaseAction action)
	{
		if (_byId.TryGetValue(action.ID, out var watched) && watched.Current > 0f && !watched.AcceptedNow)
		{
			watched.AcceptedNow = true;
			_accepted.Add(watched);
		}
	}

	/// <summary>
	/// The frame's choice is made: an action <c>CanUse</c> agreed to that is neither the next action nor the next GCD was
	/// dropped by a check behind it (A1452).
	/// </summary>
	internal static void Chosen(IAction? next, IAction? gcd)
	{
		for (var i = 0; i < _accepted.Count; i++)
		{
			var watched = _accepted[i];
			watched.AcceptedNow = false;
			if (watched.Action.ID != next?.ID && watched.Action.ID != gcd?.ID)
			{
				watched.NotTaken++;
			}
		}

		_accepted.Clear();
	}

	/// <summary>Once per frame: how long each watched action has stood ready without coming.</summary>
	internal static void Frame()
	{
		var now = DateTime.UtcNow;
		var delta = _lastFrame == DateTime.MinValue ? 0f : (float)(now - _lastFrame).TotalSeconds;
		_lastFrame = now;

		var rotation = DataCenter.CurrentRotation;
		if (!ReferenceEquals(rotation, _rotation))
		{
			Rebuild(rotation);
		}

		// Only while RSR plays: a cooldown the player himself leaves is not the rotation's.
		if (!DataCenter.InCombat || !DataCenter.IsActivated() || Player.Object is not { IsDead: false } || delta <= 0f)
		{
			return;
		}

		var hostileNear = DataCenter.HasHostilesInRange;
		var pvp = DataCenter.IsPvP;
		var gcd = DataCenter.DefaultGCDTotal;
		for (var i = 0; i < _watched.Count; i++)
		{
			var watched = _watched[i];
			var action = watched.Action;
			if (hostileNear && watched.IsPvP == pvp && action.EnoughLevel && action.IsEnabled && action.Cooldown.HasOneCharge)
			{
				watched.Current += delta;
				continue;
			}

			Close(watched, gcd);
		}
	}

	/// <summary>The fight ended: one line with every action that stood ready longer than a GCD, longest first.</summary>
	internal static void EndFight()
	{
		var gcd = DataCenter.DefaultGCDTotal;
		for (var i = 0; i < _watched.Count; i++)
		{
			Close(_watched[i], gcd);
		}

		_watched.Sort(static (a, b) => b.Held.CompareTo(a.Held));
		var line = new StringBuilder();
		for (var i = 0; i < _watched.Count; i++)
		{
			var watched = _watched[i];
			if (watched.Stretches == 0)
			{
				continue;
			}

			_ = line.Append(line.Length == 0 ? string.Empty : "; ")
				.Append($"{watched.Action.Name} {watched.Held:F1} s in {watched.Stretches}");
			if (watched.Refusals == 0 && watched.NotTaken == 0)
			{
				_ = line.Append(" (not asked)");
				continue;
			}

			_ = line.Append(" (");
			if (watched.Refusals > 0)
			{
				_ = line.Append("refused");
				foreach (var (reason, count) in watched.Reasons)
				{
					_ = line.Append($" {reason} {count}");
				}
			}

			if (watched.NotTaken > 0)
			{
				_ = line.Append(watched.Refusals > 0 ? ", " : string.Empty).Append($"accepted, not taken {watched.NotTaken}");
			}

			_ = line.Append(')');
		}

		if (line.Length > 0)
		{
			DefenseTrace.Line($"ready but unused over the fight: {line}");
		}

		for (var i = 0; i < _watched.Count; i++)
		{
			var watched = _watched[i];
			watched.Current = watched.Held = 0f;
			watched.Stretches = watched.Refusals = watched.NotTaken = 0;
			watched.Reasons.Clear();
		}

		_lastFrame = DateTime.MinValue;
	}

	// A stretch ends and counts when it outlasted a GCD; the refusals count over all the fight's ready time.
	private static void Close(Watched watched, float gcd)
	{
		if (watched.Current <= 0f)
		{
			return;
		}

		if (watched.Current > gcd)
		{
			watched.Held += watched.Current;
			watched.Stretches++;
		}

		watched.Current = 0f;
	}

	/// <summary>
	/// Fills the watch list anew for the given rotation with the current job's PvE and PvP actions that have a recast
	/// group beside the GCD, leaving out defence, movement without damage and investigating actions; empty for null.
	/// </summary>
	private static void Rebuild(ICustomRotation? rotation)
	{
		_rotation = rotation;
		_watched.Clear();
		_byId.Clear();
		_accepted.Clear();
		if (rotation == null)
		{
			return;
		}

		foreach (var action in rotation.AllBaseActions)
		{
			// A828: only what the job has - the rotation carries the role actions of every role. A855, A864: not Teleport, Dig
			// or a duty's vehicle actions, which stood in every line - their job category is "All Classes" (row 1) or none
			// (row 0); IsPlayerAction would also drop Starry Muse, Solar Bahamut and other real cooldowns. The mode (PvE or
			// PvP) is compared per frame.
			var row = action.Action;
			if (!row.IsInJob() || row.ClassJobCategory.RowId <= 1 || row.CooldownGroup == ActionHelper.GCDCooldownGroup
				|| DefensiveValues.For(action.ID) != default
				// A960: the damaging leaps count as well (Stardiver stood unasked in 9 of 11 windows, unseen here).
				|| action.Setting.SpecialType is not (SpecialActionType.None or SpecialActionType.MeleeRangedAttack
					or SpecialActionType.HostileMovingAttack)
				|| ActionTooltip.OnlyInvestigates(action.ID)
				|| _byId.ContainsKey(action.ID))
			{
				continue;
			}

			var watched = new Watched(action);
			_watched.Add(watched);
			_byId[action.ID] = watched;
		}
	}
}
