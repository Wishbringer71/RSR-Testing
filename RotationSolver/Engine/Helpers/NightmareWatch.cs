using System.Collections.Concurrent;
using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 01, C1 "Albtraum der Dressur" (A1258): which kinds of enemies a Nightmare holds, as this session has shown it -
/// one that landed, one the game reported as fully resisted, and one that ended with time left on a living enemy, which a
/// hit has woken. No sheet states it outside the boards. Recognition only; the readers decide what it is worth.
/// </summary>
internal static class NightmareWatch
{
	// Per kind (NameId): whether a Nightmare holds it.
	private static readonly ConcurrentDictionary<uint, bool> _kinds = new();

	// The Nightmares running: when each landed, and the time left on it when it was last seen (0 until it is listed).
	private static readonly ConcurrentDictionary<ulong, (DateTime Landed, float Left)> _held = new();

	/// <summary>Records a Nightmare that landed on a target or that it fully resisted. Called by the effect handler.</summary>
	internal static void Observe(ulong target, bool landed)
	{
		if (Svc.Objects.SearchById(target) is not IBattleChara { NameId: not 0u } enemy)
		{
			return;
		}

		if (landed)
		{
			_held[target] = (DateTime.UtcNow, 0f);
		}

		Learn(enemy, landed, landed ? "landed" : "fully resisted");
	}

	/// <summary>Follows the Nightmares running, to see one that ends before its time. Called once per framework cycle.</summary>
	internal static void Update()
	{
		if (_held.IsEmpty)
		{
			return;
		}

		foreach (var (target, seen) in _held)
		{
			if (Svc.Objects.SearchById(target) is not IBattleChara { IsDead: false } enemy)
			{
				_held.TryRemove(target, out _);
				continue;
			}

			var left = enemy.StatusTime(false, StatusID.Nightmare);
			if (left > 0f)
			{
				_held[target] = (seen.Landed, left);
				continue;
			}

			// Not in the status list yet: the effect comes ahead of it.
			if (seen.Left <= 0f && (DateTime.UtcNow - seen.Landed).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				continue;
			}

			_held.TryRemove(target, out _);
			if (seen.Left > DataCenter.DefaultGCDTotal)
			{
				Learn(enemy, false, $"ended with {seen.Left:F1} s left");
			}
		}
	}

	/// <summary>Whether a Nightmare holds <paramref name="enemy"/>'s kind; null while this session has not shown it.</summary>
	internal static bool? HoldsKind(IBattleChara enemy)
		=> _kinds.TryGetValue(enemy.NameId, out var holds) ? holds : null;

	/// <summary>
	/// Stores for this session whether a Nightmare holds this enemy's kind (name id) and traces it; does nothing when
	/// that is already known.
	/// </summary>
	private static void Learn(IBattleChara enemy, bool holds, string what)
	{
		if (!_kinds.TryGetValue(enemy.NameId, out var known) || known != holds)
		{
			_kinds[enemy.NameId] = holds;
			DefenseTrace.Line($"nightmare on {enemy.Name.TextValue}: {what} - its kind counts as {(holds ? "held" : "not held")} by it");
		}
	}
}
