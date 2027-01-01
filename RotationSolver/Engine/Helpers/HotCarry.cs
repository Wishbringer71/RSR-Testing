namespace RotationSolver.Engine.Helpers;

/// <summary>
/// "Leave a member out of danger to his heal over time": whether a member is left to his heal over time, decided once per
/// member and frame, with what it measures - the hits on the party and each member's health over the last server tick -,
/// its learning and its trace. Concept 07, "Ohne Gefahr trägt der HoT" (A1041). Read by the heal flags
/// (<c>StateUpdater.ShouldHealSingle</c>, the area count) and by the heal target choice with the need filter
/// (<see cref="ActionTargetInfo"/>), so the flag and the target agree.
/// </summary>
/// <remarks>
/// <para>With no aggro on a member and no damage event coming, successive HoTs are enough to heal him; only aggro or a
/// damage event calls for the stronger heal.</para>
/// <para>The floor: the critical line plus the largest damage a member nobody attacked took in this area within one
/// server tick. What reached an unattacked member here can reach him again unannounced - an area cast missing from the
/// list, a hit without a cast bar, BossModReborn without a module. Before such a hit in the area none is left alone: a hit
/// on a member an enemy attacks says nothing about what reaches the others.</para>
/// <para>Learning (<c>code.md</c>, "Entscheidung zur Laufzeit"): a member left alone stays watched until he stands above the
/// single heal threshold again, the line below which he would have been healed without the rule. Dead, or in the critical
/// class after his health sank, in that time: the rule took the buffer a heal would have given, and it is off in this area
/// from then on, which is the behaviour without it.</para>
/// </remarks>
internal static class HotCarry
{
	private static readonly object _hitGate = new();

	// Hits on members within the running server tick, by member: when the tick's first hit came, the shares summed, the last.
	private static readonly Dictionary<ulong, (long Start, float Sum, long Last)> _hits = [];

	// The largest damage an unattacked member took within one tick in this area, as a share of his maximum HP.
	private static float _largestUnattacked;

	// Whether enemy damage on an unattacked member was seen in this area: before it, the floor is unknown.
	private static bool _anyUnattackedHit;

	// Each member's HP over the last tick: changes only, the newest one older than the tick kept as its start.
	private static readonly Dictionary<ulong, List<(long At, uint Hp)>> _course = [];

	// Members left alone and not yet back above the single heal threshold: their health when last left alone.
	private static readonly Dictionary<ulong, float> _watched = [];
	private static readonly List<ulong> _done = [];

	private static readonly HashSet<ulong> _before = [];
	private static readonly HashSet<ulong> _now = [];
	private static readonly Dictionary<ulong, (long Frame, bool Carried)> _decided = [];
	private static long _frame;
	private static bool _off;

	/// <summary>Whether the rule failed in this area: a member it left to his heal over time came near death.</summary>
	internal static bool OffInArea => _off;

	/// <summary>
	/// An enemy's damage on a party member, from the effect handler: <paramref name="share"/> of his maximum HP;
	/// <paramref name="attacked"/> when an enemy had him targeted.
	/// </summary>
	internal static void NoteHit(ulong memberId, float share, bool attacked)
	{
		if (share <= 0f)
		{
			return;
		}

		var now = Environment.TickCount64;
		lock (_hitGate)
		{
			var sameTick = _hits.TryGetValue(memberId, out var hit) && now - hit.Start <= DotTickTracker.TickMs;
			var sum = sameTick ? hit.Sum + share : share;
			_hits[memberId] = (sameTick ? hit.Start : now, sum, now);
			if (!attacked)
			{
				_anyUnattackedHit = true;
				_largestUnattacked = MathF.Max(_largestUnattacked, sum);
			}
		}
	}

	/// <summary>
	/// Whether <paramref name="member"/> is left to his heal over time: in a fight outside PvP he carries one, no enemy targets
	/// him or hit him within the last server tick, his HP is not below any level of that tick, no announced damage would
	/// leave him at or below the critical class's line by its measured size within two heal GCDs, he stands above the floor,
	/// and no Doom asks for full health. Concept 07, "Ohne Gefahr trägt der HoT" (A1041).
	/// </summary>
	internal static bool CarriesOutOfDanger(IBattleChara member)
	{
		if (!Service.Config.HotOutOfDanger || !DataCenter.InCombat || DataCenter.IsPvP || _off || member == null
			|| member.IsDead || member.MaxHp == 0)
		{
			return false;
		}

		if (_decided.TryGetValue(member.GameObjectId, out var d) && d.Frame == _frame)
		{
			return d.Carried;
		}

		var id = member.GameObjectId;
		var carried = member.GetHealthRatio() > Floor(out _)
			&& member.HealOverTimeLeft() > 0f
			&& !member.DoomNeedHealing()
			&& !DataCenter.TargetedPartyMembers.Contains(id)
			&& !HitWithinTick(id)
			&& !FellWithinTick(id, member.CurrentHp)
			// The last resort's reach and one heal GCD more: a smaller heal lands first once he is released, and the full heal
			// stays the last resort behind it, not the first choice (concept 07).
			&& !DataCenter.LastResortDeficit(member, LastResortHeal.RaiseWindowLeft(member), out _,
				DataCenter.DefaultGCDRemain + DataCenter.DefaultGCDTotal + DataCenter.DefaultGCDTotal);
		return Decide(member, carried);
	}

	/// <summary>Once per frame, after the party list and before the heal flags: each member's course, and the members watched.</summary>
	internal static void Update()
	{
		_frame++;
		_before.Clear();
		foreach (var id in _now)
		{
			_ = _before.Add(id);
		}

		_now.Clear();
		if (!DataCenter.InCombat)
		{
			// The fight ended: what is open is not scored, and the course starts anew.
			_watched.Clear();
			_course.Clear();
			return;
		}

		var now = Environment.TickCount64;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member != null)
			{
				Follow(member, now);
			}
		}

		_done.Clear();
		foreach (var (id, leftAt) in _watched)
		{
			IBattleChara? member = null;
			for (var i = 0; i < party.Count; i++)
			{
				if (party[i]?.GameObjectId == id)
				{
					member = party[i];
					break;
				}
			}

			if (member == null)
			{
				_done.Add(id);
				continue;
			}

			var ratio = member.IsDead ? 0f : member.GetActualHealthRatio();
			if (!_off && (member.IsDead || (member.IsInCriticalClass() && ratio < leftAt)))
			{
				_off = true;
				DefenseTrace.Line($"heal over time left alone: {member.Name.TextValue} fell"
					+ $" {(member.IsDead ? "dead" : $"to {ratio:P0}")} before reaching {Service.Config.HealthSingleSpell:P0}; off in this area");
			}

			if (_off || member.IsDead || ratio >= Service.Config.HealthSingleSpell)
			{
				_done.Add(id);
			}
		}

		foreach (var id in _done)
		{
			_ = _watched.Remove(id);
		}
	}

	/// <summary>Forgets the members: out of a party.</summary>
	internal static void Clear()
	{
		_before.Clear();
		_now.Clear();
		_decided.Clear();
		_watched.Clear();
		_course.Clear();
	}

	/// <summary>A new area: what failed or was measured elsewhere does not hold here.</summary>
	internal static void AreaChanged()
	{
		Clear();
		_off = false;
		lock (_hitGate)
		{
			_hits.Clear();
			_largestUnattacked = 0f;
			_anyUnattackedHit = false;
		}
	}

	// The floor: the critical line plus the largest damage on an unattacked member here within a tick; out of reach while
	// nothing was measured, so none is left alone.
	private static float Floor(out float largest)
	{
		lock (_hitGate)
		{
			largest = _largestUnattacked;
			return _anyUnattackedHit ? Service.Config.HealthForDyingTanks + largest : float.PositiveInfinity;
		}
	}

	/// <summary>
	/// True when a hit on this member was recorded within the last 3 s tick of heals and damage over time.
	/// </summary>
	private static bool HitWithinTick(ulong id)
	{
		lock (_hitGate)
		{
			return _hits.TryGetValue(id, out var hit) && Environment.TickCount64 - hit.Last <= DotTickTracker.TickMs;
		}
	}

	// Whether his HP now is below a level he had within the last tick.
	/// <summary>
	/// True while his HP now is below a level he had within the last tick; true as well for a member without a recorded
	/// course, so an unknown one counts as fallen.
	/// </summary>
	private static bool FellWithinTick(ulong id, uint hp)
	{
		if (!_course.TryGetValue(id, out var course))
		{
			return true;
		}

		for (var i = 0; i < course.Count; i++)
		{
			if (hp < course[i].Hp)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Records the member's HP whenever it changes and keeps the changes of the last 3 s tick plus the level that tick
	/// began with. Time in milliseconds.
	/// </summary>
	private static void Follow(IBattleChara member, long now)
	{
		if (!_course.TryGetValue(member.GameObjectId, out var course))
		{
			course = [];
			_course[member.GameObjectId] = course;
		}

		var hp = member.CurrentHp;
		if (course.Count == 0 || course[^1].Hp != hp)
		{
			course.Add((now, hp));
		}

		// Older than the tick: gone, but the newest of them is the level the tick began with.
		var keepFrom = 0;
		for (var i = 1; i < course.Count; i++)
		{
			if (now - course[i].At > DotTickTracker.TickMs)
			{
				keepFrom = i;
			}
		}

		if (keepFrom > 0)
		{
			course.RemoveRange(0, keepFrom);
		}
	}

	/// <summary>
	/// A heal flag held its heal back for <paramref name="member"/> because he is left to his heal over time: he is watched until
	/// he stands above the single heal threshold again, and noted once per stretch of frames in which a heal is held for him.
	/// Only the flags call it - the target choice steers a heal some flag already called for and holds none back.
	/// </summary>
	internal static void NoteLeftAlone(IBattleChara member)
	{
		var ratio = member.GetActualHealthRatio();
		_watched[member.GameObjectId] = ratio;
		if (_now.Add(member.GameObjectId) && !_before.Contains(member.GameObjectId))
		{
			var floor = Floor(out _);
			DefenseTrace.Line($"heal over time left alone: {member.Name.TextValue} at {ratio:P0}, heal over time"
				+ $" {member.HealOverTimeLeft():F1} s, floor {floor:P0}, no aggro, no hit or fall within a tick, no announced hit"
				+ $" reaches the critical line (BossModReborn timeline {(Service.Config.UseBmrTimeline ? "on" : "off")})");
		}
	}

	// Keeps the decision for this frame, so every reader in it gets the same answer.
	private static bool Decide(IBattleChara member, bool carried)
	{
		_decided[member.GameObjectId] = (_frame, carried);
		return carried;
	}
}
