using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "BossModReborns Reihenfolge und Sperren" (A1702): the rank BossModReborn's module gives each enemy, read into
/// <see cref="DataCenter.BMRTargets"/>. Among the enemies an action reaches the highest rank goes first; the lowest, which
/// it calls likely to wipe the party, is no target of any attack.
/// </summary>
internal static class BossModOrder
{
	// AIHints.Enemy.PriorityForbidden in BossModReborn; check_bmr_contract.py holds the number.
	private const int Forbidden = -4;

	private static readonly HashSet<ulong> _forbidden = [];
	private static readonly Dictionary<ulong, string> _traced = [];
	private static readonly List<ulong> _released = [];
	private static readonly List<IBattleChara> _first = [];
	private static string _tracedFirst = string.Empty;
	private static int _firstKey;
	private static bool _orders;

	/// <summary>Whether the module's rank bars every attack on this enemy now.</summary>
	internal static bool IsForbidden(IBattleChara enemy) => _forbidden.Contains(enemy.GameObjectId);

	/// <summary>Whether BossModReborn's module says to stun this enemy's cast. No setting is read here.</summary>
	internal static bool ShouldBeStunned(IBattleChara enemy)
		=> DataCenter.BMRTargets.TryGetValue(enemy.EntityId, out var told) && told.ShouldBeStunned;

	/// <summary>Whether BossModReborn's module says to interrupt this enemy's cast. No setting is read here.</summary>
	internal static bool ShouldBeInterrupted(IBattleChara enemy)
		=> DataCenter.BMRTargets.TryGetValue(enemy.EntityId, out var told) && told.ShouldBeInterrupted;

	/// <summary>
	/// The candidates with the highest rank, one the module does not name counting as 0; the same candidates when the order does
	/// not apply or all rank alike. <paramref name="spreading"/>: a damage over time being spread takes every rank above 0 as 0.
	/// </summary>
	internal static IEnumerable<IBattleChara> HighestRanked(IEnumerable<IBattleChara> candidates, bool spreading)
	{
		if (!_orders)
		{
			return candidates;
		}

		var best = int.MinValue;
		var alike = true;
		foreach (var enemy in candidates)
		{
			var rank = RankOf(enemy, spreading);
			alike &= best == int.MinValue || rank == best;
			best = Math.Max(best, rank);
		}

		if (alike)
		{
			return candidates;
		}

		var highest = new List<IBattleChara>();
		foreach (var enemy in candidates)
		{
			if (RankOf(enemy, spreading) == best)
			{
				highest.Add(enemy);
			}
		}

		return highest;
	}

	/// <summary>
	/// Works out the forbidden enemies from the last reading and writes every change to the trace; called once per target
	/// update, before the lists of targets are built. <paramref name="all"/> holds every targetable battle character.
	/// </summary>
	internal static void Update(List<IBattleChara> all)
	{
		_forbidden.Clear();
		_first.Clear();
		// The Crucible has its own rules, drawn from the same modules (concept 21, K12).
		_orders = Service.Config.FollowBossModTargetOrder && !DataCenter.IsPvP && !DataCenter.IsInCrucible && DataCenter.BMRTargets.Count > 0;
		if (!_orders && _traced.Count == 0 && _tracedFirst.Length == 0)
		{
			return;
		}

		var highest = 0;
		if (_orders)
		{
			foreach (var enemy in all)
			{
				if (!enemy.IsEnemy() || !DataCenter.BMRTargets.TryGetValue(enemy.EntityId, out var told))
				{
					continue;
				}

				if (told.Priority == Forbidden && Bars(enemy))
				{
					_ = _forbidden.Add(enemy.GameObjectId);
					if (_traced.TryAdd(enemy.GameObjectId, enemy.Name.TextValue))
					{
						DefenseTrace.Line($"bossmod order: {enemy.Name.TextValue} forbidden");
					}
				}

				if (told.Priority > highest)
				{
					highest = told.Priority;
					_first.Clear();
				}

				if (told.Priority == highest && highest > 0)
				{
					_first.Add(enemy);
				}
			}
		}

		Trace(highest);
	}

	/// <summary>
	/// The rank BossModReborn's module gives this enemy, 0 when it names none; with spreading, a rank above 0 counts as
	/// 0.
	/// </summary>
	private static int RankOf(IBattleChara enemy, bool spreading)
	{
		var rank = DataCenter.BMRTargets.TryGetValue(enemy.EntityId, out var told) ? told.Priority : 0;
		return spreading ? Math.Min(rank, 0) : rank;
	}

	// Where the rank only holds BossModReborn's own automation back, or RSR judges the enemy itself, it orders but does not bar.
	private static bool Bars(IBattleChara enemy)
		=> !DataCenter.IsInQuestBattle && !enemy.IsDummy() && !enemy.HasStatus(false, StatusID.DirectionalParry);

	/// <summary>
	/// Writes to the trace which forbidden enemies are free again or gone, and which enemies go first with which rank
	/// (highest), each only when it changes.
	/// </summary>
	private static void Trace(int highest)
	{
		_released.Clear();
		foreach (var (id, _) in _traced)
		{
			if (!_forbidden.Contains(id))
			{
				_released.Add(id);
			}
		}

		foreach (var id in _released)
		{
			DefenseTrace.Line($"bossmod order: {_traced[id]} {(Svc.Objects.SearchById(id) is IBattleChara { CurrentHp: > 0 } ? "free again" : "gone")}");
			_ = _traced.Remove(id);
		}

		// The names are put together only when the enemies in front or their rank changed.
		var key = _first.Count > 0 ? HashCode.Combine(highest, _first.Count) : 0;
		foreach (var enemy in _first)
		{
			key ^= enemy.GameObjectId.GetHashCode();
		}

		if (key == _firstKey)
		{
			return;
		}

		_firstKey = key;
		var first = string.Empty;
		if (_first.Count > 0)
		{
			var names = new SortedSet<string>(StringComparer.Ordinal);
			foreach (var enemy in _first)
			{
				_ = names.Add(enemy.Name.TextValue);
			}

			first = $"{string.Join(", ", names)} first (rank {highest})";
		}

		if (first != _tracedFirst)
		{
			_tracedFirst = first;
			DefenseTrace.Line($"bossmod order: {(first.Length > 0 ? first : "none first")}");
		}
	}
}
