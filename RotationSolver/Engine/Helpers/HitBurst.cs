using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// The most HP one enemy took within one GCD - the shortest heal lead - from the player, or from the player's own objects
/// (the beastmaster's familiar), in this fight; and per enemy kind in this area. Summed over the enemies attacking a
/// holder, it is what the holder loses in a lead when their hits land together (concept 21, K9, "Messung", A1218).
/// </summary>
/// <remarks>
/// A measured rate spreads the hits of several attackers over time, and the largest hit is one attacker's: four enemies
/// hitting 100 every 3 s take 400 in a GCD of 2.5 s when they land together, while the rate gives 333 and the largest hit
/// 100. Recorded by the effect handler and read by the rotation, both on the game thread.
/// </remarks>
internal static class HitBurst
{
	/// <summary>
	/// The hits of one enemy on one holder within the last GCD with their sum in HP, the largest such sum so far and
	/// the enemy's name id.
	/// </summary>
	private sealed class Source
	{
		public readonly Queue<(DateTime At, uint Amount)> Recent = new();
		public uint InWindow;
		public uint Worst;
		public uint Kind;
	}

	private static readonly Dictionary<(bool OnPlayer, ulong Source), Source> _bySource = [];

	private static readonly Dictionary<(bool OnPlayer, uint Kind), uint> _byKind = [];
	private static uint _byKindIn;

	// The kinds that hit the player with magic in this area (concept 01, Scaleskin, A1238).
	private static readonly HashSet<uint> _magicKinds = [];

	/// <summary>
	/// An enemy's hit on the player (<paramref name="onPlayer"/>) or on one of his own objects, for
	/// <paramref name="amount"/> HP, <paramref name="magic"/> when the packet marks it as magic. Effect handler.
	/// </summary>
	internal static void Record(bool onPlayer, ulong source, uint amount, bool magic)
	{
		var window = DataCenter.DefaultGCDTotal;
		if (amount == 0 || !DataCenter.InCombat || window <= 0f)
		{
			return;
		}

		if (_byKindIn != DataCenter.TerritoryID)
		{
			// Content of another level deals other damage under the same name.
			_byKind.Clear();
			_magicKinds.Clear();
			_byKindIn = DataCenter.TerritoryID;
		}

		if (!_bySource.TryGetValue((onPlayer, source), out var record))
		{
			record = new Source { Kind = Svc.Objects.SearchById(source) is IBattleChara chara ? chara.NameId : 0u };
			_bySource[(onPlayer, source)] = record;
		}

		if (magic && onPlayer && record.Kind != 0u)
		{
			_magicKinds.Add(record.Kind);
		}

		var now = DateTime.UtcNow;
		while (record.Recent.Count > 0 && (now - record.Recent.Peek().At).TotalSeconds >= window)
		{
			record.InWindow -= record.Recent.Dequeue().Amount;
		}

		record.Recent.Enqueue((now, amount));
		record.InWindow += amount;
		record.Worst = Math.Max(record.Worst, record.InWindow);
		if (record.Kind != 0u)
		{
			var key = (onPlayer, record.Kind);
			_byKind[key] = Math.Max(_byKind.TryGetValue(key, out var known) ? known : 0u, record.Worst);
		}
	}

	/// <summary>
	/// The most <paramref name="enemy"/> or an enemy of its kind in this area took within one GCD from the player
	/// (<paramref name="onPlayer"/>) or from his own objects; zero while neither has hit them.
	/// </summary>
	internal static uint Worst(bool onPlayer, IBattleChara enemy)
	{
		var own = _bySource.TryGetValue((onPlayer, enemy.GameObjectId), out var record) ? record.Worst : 0u;
		var kind = enemy.NameId != 0u && _byKindIn == DataCenter.TerritoryID
			&& _byKind.TryGetValue((onPlayer, enemy.NameId), out var known) ? known : 0u;
		return Math.Max(own, kind);
	}

	/// <summary>Whether <paramref name="enemy"/>'s kind has hit the player with magic in this area.</summary>
	internal static bool HitsPlayerWithMagic(IBattleChara enemy)
	{
		return _byKindIn == DataCenter.TerritoryID && _magicKinds.Contains(enemy.NameId);
	}

	/// <summary>
	/// The sum of <see cref="Worst"/> over the hostile targets attacking <paramref name="holder"/> or
	/// <paramref name="alsoAttacking"/> (zero for none): what the player (<paramref name="onPlayer"/>) or his own object
	/// loses in a lead when their hits land together.
	/// </summary>
	internal static uint Sum(bool onPlayer, ulong holder, ulong alsoAttacking = 0)
	{
		var sum = 0u;
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			var target = hostile.TargetObjectId;
			if (target != 0 && (target == holder || target == alsoAttacking))
			{
				sum += Worst(onPlayer, hostile);
			}
		}

		return sum;
	}

	/// <summary>Forgets the enemies of this fight; the kinds stay for the area.</summary>
	internal static void Clear()
	{
		_bySource.Clear();
	}
}
