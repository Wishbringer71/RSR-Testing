using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Rates how dangerous each enemy is to the party a second and orders targets by it against HP, for a beastmaster or
/// blue mage without living tank or healer. Rate counts damage dealt and heal gain since the first hit, plus an
/// announced hit; the order counts them over the time the enemy fights, with a GCD of what its kind or the others
/// showed.
/// </summary>
internal static partial class EnemyDanger
{
	/// <summary>
	/// What one enemy did to the party in this fight: damage and hits, healing of other enemies and what it gained
	/// them, and the moments its rate per second is counted from.
	/// </summary>
	private sealed class Record
	{
		// Its first hit or heal; the stream it deals counts from here.
		public DateTime First;

		// Since when it fights: in combat among the hostile targets, at the latest from its first hit (A1531).
		public DateTime Engaged;
		public double Damage;
		public int Hits;
		public double Healed;
		public double HealGain;
		public uint NameId;
		public ulong Source;
		public uint Area;

		// A674: whether it stood among the hostile targets, and the last moment it did so or hit - where its time ends once
		// it has fallen.
		public bool Listed;
		public DateTime Last;
	}

	private static readonly Dictionary<ulong, Record> _bySource = [];

	// A674: per enemy kind (name), the danger per second of its enemies measured in this session's earlier fights - the sum of
	// their rates, how many, and their hits.
	private static readonly Dictionary<uint, (double Rate, int Enemies, int Hits)> _byKind = [];
	private static uint _byKindIn;
	private static uint _recordsIn;

	/// <summary>
	/// Starts an enemy's record at the current time and area; its name id is 0 when the enemy is neither given nor
	/// found by its id.
	/// </summary>
	private static Record NewRecord(ulong source, IBattleChara? known = null)
	{
		var now = DateTime.UtcNow;
		return new Record
		{
			First = now,
			Engaged = now,
			Last = now,
			Source = source,
			Area = DataCenter.TerritoryID,
			NameId = (known ?? Svc.Objects.SearchById(source) as IBattleChara)?.NameId ?? 0u,
		};
	}

	/// <summary>An enemy's hit on the player or a party member, for <paramref name="amount"/> HP. Effect handler.</summary>
	internal static void RecordHit(ulong source, uint amount)
	{
		if (amount == 0 || !DataCenter.InCombat)
		{
			return;
		}

		if (!_bySource.TryGetValue(source, out var record))
		{
			record = NewRecord(source);
			_bySource[source] = record;
		}

		StartStream(record);
		record.Damage += amount;
		record.Hits++;
		record.Last = DateTime.UtcNow;
	}

	/// <summary>
	/// What a barrier took of a hit already recorded, or the whole of one it swallowed (<paramref name="swallowed"/>), which
	/// the game reported as zero (concept 13, "Der geschluckte Teil eines Treffers", A1281).
	/// </summary>
	internal static void AddAbsorbed(ulong source, uint amount, bool swallowed)
	{
		if (swallowed || !_bySource.TryGetValue(source, out var record))
		{
			RecordHit(source, amount);
		}
		else if (DataCenter.InCombat)
		{
			record.Damage += amount;
		}
	}

	/// <summary>
	/// Takes the hostile targets of this update: starts a record for each one in combat without one, marks those with a
	/// record as seen now, and clears all records, kept for their kinds, on a change of area and once nobody fights any
	/// more. Also follows the Crucible's summons.
	/// </summary>
	internal static void Seen(List<IBattleChara> hostiles)
	{
		FollowSummons(hostiles);
		var fighting = DataCenter.InCombat;

		// The records belong to one area: what an enemy of the same name deals in content of another level tells nothing here.
		if (_recordsIn != DataCenter.TerritoryID)
		{
			Clear();
			_recordsIn = DataCenter.TerritoryID;
		}

		if (!fighting && _bySource.Count == 0)
		{
			return;
		}

		var now = DateTime.UtcNow;
		var stillFighting = fighting;
		foreach (var hostile in hostiles)
		{
			if (hostile == null)
			{
				continue;
			}

			stillFighting |= hostile.InCombat();
			if (!_bySource.TryGetValue(hostile.GameObjectId, out var record))
			{
				if (!fighting || !hostile.InCombat())
				{
					continue;
				}

				record = NewRecord(hostile.GameObjectId, hostile);
				_bySource[hostile.GameObjectId] = record;
			}
			else if (!fighting && !hostile.InCombat())
			{
				// It lives and no one fights: what it dealt before says nothing about the time it stands here.
				Keep(record);
				_ = _bySource.Remove(hostile.GameObjectId);
				continue;
			}

			record.Listed = true;
			record.Last = now;
		}

		// The fight is over: the fallen ones' records go to their kinds.
		if (!stillFighting)
		{
			Clear();
		}
	}

	/// <summary>
	/// An enemy healed another enemy for <paramref name="amount"/> HP. What the heal gains is the damage the healed deals
	/// in the time it now lives longer: the HP over the rate at which it falls (its corrected time to kill against its
	/// HP), times its own danger per second. Effect handler.
	/// </summary>
	internal static void RecordHeal(ulong source, IBattleChara healed, uint amount)
	{
		if (amount == 0 || !DataCenter.InCombat || healed.GameObjectId == source || healed.CurrentHp == 0)
		{
			return;
		}

		if (!_bySource.TryGetValue(source, out var record))
		{
			record = NewRecord(source);
			_bySource[source] = record;
		}

		StartStream(record);
		record.Healed += amount;
		var ttk = healed.GetCorrectedTTK();
		if (!float.IsNaN(ttk) && ttk > 0f)
		{
			record.HealGain += amount * (ttk / healed.CurrentHp) * OwnRate(healed.GameObjectId);
		}
	}

	/// <summary>
	/// Whether <paramref name="source"/> has hit the player, a party member or one of the player's own objects, or healed
	/// another enemy, since the records were last cleared (concept 21, K8, "Zeitpunkt im Kampf", A665).
	/// </summary>
	internal static bool HasActed(ulong source)
	{
		return _bySource.TryGetValue(source, out var record) && (record.Hits > 0 || record.Healed > 0d);
	}

	/// <summary>
	/// Forgets every record: out of combat, or when the lists are cleared. A674: what each enemy with a hit showed stays for its
	/// kind, for the enemies of that kind still unmeasured.
	/// </summary>
	internal static void Clear()
	{
		foreach (var (_, record) in _bySource)
		{
			Keep(record);
		}

		_bySource.Clear();
		_lead = 0;
	}

	/// <summary>
	/// Adds the enemy's danger per second and its hits to the figures kept for its kind, which hold for one area only;
	/// skips one that never hit, has no name or never stood among the hostile targets.
	/// </summary>
	private static void Keep(Record record)
	{
		if (record.Hits == 0 || record.NameId == 0u || !record.Listed)
		{
			return;
		}

		// The kinds hold for one area: the same name in content of another level deals other damage.
		if (record.Area != _byKindIn)
		{
			_byKind.Clear();
			_byKindIn = record.Area;
		}

		var (rate, enemies, hits) = _byKind.TryGetValue(record.NameId, out var known) ? known : default;
		_byKind[record.NameId] = (rate + RateSinceEngaged(record), enemies + 1, hits + record.Hits);
	}

	// A674: the danger per second of enemies of this kind measured in this area - its other enemies in this fight and
	// those of earlier fights, each until it fell -, and their hits; false when none of the kind has hit.
	private static bool KindRate(IBattleChara enemy, out float rate, out int hits)
	{
		rate = 0f;
		hits = 0;
		if (enemy.NameId == 0u)
		{
			return false;
		}

		var (sum, enemies, kindHits) = _byKindIn == DataCenter.TerritoryID && _byKind.TryGetValue(enemy.NameId, out var known)
			? known : default;
		hits = kindHits;
		foreach (var (source, record) in _bySource)
		{
			if (source != enemy.GameObjectId && record.NameId == enemy.NameId && record.Hits > 0 && record.Listed)
			{
				sum += RateSinceEngaged(record);
				enemies++;
				hits += record.Hits;
			}
		}

		if (enemies == 0 || sum <= 0d)
		{
			return false;
		}

		rate = (float)(sum / enemies);
		return true;
	}

	/// <summary>
	/// The enemy's danger to the party per second (HP points): its measured rate, the heal gain over the same time, and a
	/// hit it announces now. <paramref name="hits"/> is the number of its measured hits; <paramref name="announced"/>
	/// whether an announced hit counts in it.
	/// </summary>
	internal static float Rate(IBattleChara enemy, out int hits, out bool announced)
	{
		var rate = MeasuredRate(enemy, out hits);
		var cast = AnnouncedRate(enemy);
		announced = cast > 0f;
		return rate + cast;
	}

	/// <summary>
	/// The HP the party loses per second to every living enemy in combat (<see cref="Rate"/>), one RSR may not attack now
	/// included: it strikes on (concept 07, "Die Aggro", A1847).
	/// </summary>
	internal static float PartyStream()
	{
		var stream = 0f;
		foreach (var enemy in DataCenter.LivingEnemies)
		{
			if (enemy != null && enemy.CurrentHp > 0 && enemy.InCombat())
			{
				stream += Rate(enemy, out _, out _);
			}
		}

		return stream;
	}

	// The part of it that has landed: the enemy's own hits and the heal gain, since the first of them.
	private static float MeasuredRate(IBattleChara enemy, out int hits)
	{
		hits = 0;
		if (!_bySource.TryGetValue(enemy.GameObjectId, out var record))
		{
			return 0f;
		}

		hits = record.Hits;
		return (float)((record.Damage + record.HealGain) / Elapsed(record));
	}

	// The HP all enemies lose per second together, from the course of each (GetTTK), 0 before any lost some. An area attack
	// counts on everyone it hits, so this is rather above what one enemy would lose with every hit on it.
	private static readonly FrameCached<float> _enemyLoss = new(SumEnemyLoss);

	/// <summary>
	/// Adds up the HP all hostile targets lose per second, each from its HP over its time to kill; 0 while none has a
	/// finite one.
	/// </summary>
	private static float SumEnemyLoss()
	{
		var sum = 0f;
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			var falls = hostile.GetTTK();
			if (falls > 0f && float.IsFinite(falls))
			{
				sum += hostile.CurrentHp / falls;
			}
		}

		return sum;
	}

	// Whether the enemy can fall before the cast it runs ends, with every hit on it: only then does striking it prevent the
	// hit it announces (A1391). Yes while no enemy has lost HP measurably.
	private static bool CanFallBeforeCastEnds(IBattleChara enemy)
	{
		var loss = _enemyLoss.Value;
		return loss <= 0f || enemy.CurrentHp <= loss * (enemy.TotalCastTime - enemy.CurrentCastTime);
	}

	// Damage per second from the enemy's own hits alone, for the gain of a heal on it.
	private static float OwnRate(ulong enemy)
	{
		return _bySource.TryGetValue(enemy, out var record) ? (float)(record.Damage / Elapsed(record)) : 0f;
	}

	// From the first hit to now, at least a GCD: one hit right now is no rate of its own.
	/// <summary>
	/// Returns the seconds from the enemy's first hit to now, or to when it was last seen or hit once it is gone from
	/// the hostile list, at least a GCD: one hit right now is no rate of its own.
	/// </summary>
	private static double Elapsed(Record record)
	{
		return Math.Max((End(record) - record.First).TotalSeconds, DataCenter.DefaultGCDTotal);
	}

	// A674: an enemy that stood in the hostile list and is gone from it has fallen (or left), and its time ends where it was
	// last seen or hit.
	private static DateTime End(Record record)
	{
		return record.Listed && !DataCenter.AllHostileTargetIds.Contains(record.Source) ? record.Last : DateTime.UtcNow;
	}

	// The first hit or heal of an enemy that already fought without one.
	private static void StartStream(Record record)
	{
		if (record.Hits == 0 && record.Healed <= 0d)
		{
			record.First = DateTime.UtcNow;
		}
	}

	// A hit the enemy announces by its cast now: at the player, or reaching him, with the share the learned tables give
	// it, over the cast time left (at least a GCD). Zero when it casts nothing measured at him.
	/// <summary>
	/// A hit the enemy announces by its cast now: at the player, or reaching him, with the share the learned tables
	/// give it - an aimed one under the mitigation still standing when it lands -, over the cast time left (at least a
	/// GCD). Zero when it casts nothing measured at him.
	/// </summary>
	private static float AnnouncedRate(IBattleChara enemy)
	{
		var player = Player.Object;
		if (player == null || !enemy.IsCasting || player.MaxHp == 0)
		{
			return 0f;
		}

		var aimed = enemy.CastTargetObjectId == player.GameObjectId;
		if (!aimed && !DataCenter.CastReachesPlayer(enemy))
		{
			return 0f;
		}

		var id = enemy.CastActionId;
		var share = 0f;
		if (aimed)
		{
			share = TankbusterTable.PredictedShareOf(id, player, enemy, enemy.TotalCastTime - enemy.CurrentCastTime);
		}

		if (share <= 0f)
		{
			share = DataCenter.LearnedAreaShare(id);
		}

		if (share <= 0f)
		{
			return 0f;
		}

		var left = Math.Max(enemy.TotalCastTime - enemy.CurrentCastTime, DataCenter.DefaultGCDTotal);
		return share * player.MaxHp / left;
	}

	// Danger per second over HP, and its relative uncertainty: a count of n hits scatters by 1/sqrt(n); an announced hit
	// is known; with neither there is nothing to rank by.
	private static float Priority(IBattleChara enemy, out float uncertainty)
	{
		// Asked twice per candidate for every action that picks a target: once per frame is enough.
		var cache = _priorities.Value;
		if (cache.TryGetValue(enemy.GameObjectId, out var known))
		{
			uncertainty = known.Uncertainty;
			return known.Priority;
		}

		// K3 of the Crucible (A1237): the last starter's fall ends its summons' danger too.
		var rate = OwnDanger(enemy, out uncertainty);
		AddSummons(enemy, ref rate, ref uncertainty);

		// K3 of the Crucible (concept 21, A549): its fall comes sooner by the weakness bonus on the share of damage hitting it.
		var fallsIn = Math.Max(1u, enemy.CurrentHp) / CrucibleBoard.FallSpeedup(enemy.NameId);
		var priority = rate <= 0f ? 0f : rate / fallsIn;
		cache[enemy.GameObjectId] = (priority, uncertainty);
		return priority;
	}

	private static readonly FrameCached<Dictionary<ulong, (float Priority, float Uncertainty)>> _priorities = new(() => []);

	/// <summary>
	/// Compares for the target selection: the larger priority first; while neither has one, the Crucible sheet's
	/// strength over HP where it rates both, else the fewer HP first. The enemy attacked now keeps its place until
	/// another's priority less its uncertainty exceeds this one's plus its own, so the target does not jump on noise.
	/// </summary>
	internal static int Compare(IBattleChara a, IBattleChara b)
	{
		var pa = Priority(a, out var ua);
		var pb = Priority(b, out var ub);
		if (pa <= 0f && pb <= 0f)
		{
			// K3 of the Crucible (A549): before any enemy has hit, the sheet's rating of its strength over its HP; elsewhere,
			// and for enemies the sheet does not rate, the fewer HP first.
			var sa = CrucibleBoard.SheetDanger(a.NameId) / Math.Max(1u, a.CurrentHp);
			var sb = CrucibleBoard.SheetDanger(b.NameId) / Math.Max(1u, b.CurrentHp);
			return sa > 0f && sb > 0f && sa != sb ? sb.CompareTo(sa)
				: a.CurrentHp != b.CurrentHp ? a.CurrentHp.CompareTo(b.CurrentHp) : Nearer(a, b);
		}

		var current = Svc.Targets.Target?.GameObjectId ?? 0;
		if (a.GameObjectId == current)
		{
			return pb * (1f - ub) > pa * (1f + ua) ? 1 : -1;
		}

		if (b.GameObjectId == current)
		{
			return pa * (1f - ua) > pb * (1f + ub) ? -1 : 1;
		}

		var byPriority = pb.CompareTo(pa);
		return byPriority != 0 ? byPriority : a.CurrentHp != b.CurrentHp ? a.CurrentHp.CompareTo(b.CurrentHp) : Nearer(a, b);
	}

	// A660 (concept 21, K3): of two equally urgent enemies - the same danger over the same HP, as six alike wisps - the one
	// nearer to the player: the way there is damage lost, and one running at him meets him instead of arriving first.
	private static int Nearer(IBattleChara a, IBattleChara b)
	{
		return a.DistanceToPlayer().CompareTo(b.DistanceToPlayer());
	}

	private static ulong _lead;
	private static DateTime _leadTraced = DateTime.MinValue;

	/// <summary>A line when the enemy the order puts first changes, at most once a GCD.</summary>
	internal static void NoteLead(IBattleChara? lead)
	{
		if (lead == null || lead.GameObjectId == _lead
			|| (DateTime.UtcNow - _leadTraced).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_lead = lead.GameObjectId;
		_leadTraced = DateTime.UtcNow;
		var rate = OwnDanger(lead, out _);
		var expected = Expected(lead, out _, out var basis, out var ofKind);
		_ = _bySource.TryGetValue(lead.GameObjectId, out var record);
		var fought = record == null ? 0d : (End(record) - record.Engaged).TotalSeconds;
		DefenseTrace.Line($"targeting by danger: {lead.Name.TextValue} first, {rate:F1} HP per second over {lead.CurrentHp} HP"
			+ $" ({record?.Hits ?? 0} hit(s) in {fought:F1} s"
			+ $"{(CanFallBeforeCastEnds(lead) && AnnouncedRate(lead) > 0f ? ", an announced hit counted" : string.Empty)}"
			+ $"{(expected ? $", a GCD weighed by {basis} hit(s) of {(ofKind ? "its kind" : "the other enemies")}" : string.Empty)}"
			+ $"{SummonsNote(lead)}{ReviveNote(lead)})");
	}
}
