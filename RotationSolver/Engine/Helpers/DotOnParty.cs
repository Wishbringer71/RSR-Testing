using ECommons.DalamudServices;
using ECommons.ExcelServices;
using GameStatus = FFXIVClientStructs.FFXIV.Client.Game.Status;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Enemy damage over time on the party: measured tick by tick, learned per area and status, and how low it alone takes
/// each member before a heal over time laid now would run out (concept 08, "Schaden über Zeit: HoT gegen DoT", A432).
/// </summary>
/// <remarks>
/// The game reports one aggregated tick per target for all its damage over time and one for all its heals over time,
/// and a ground effect's tick apart with its status: ActorControl 0x605 and 0x604, the amount in the second parameter,
/// the ground effect's status in the first (DeathRecap reads them so; cactbot LogGuide, line 24). The amount stands after
/// a barrier - a tick a barrier swallowed whole reads 0 (measured). Before the first tick of a status its
/// strength comes from earlier hits in the same area; a status that states no end of its own counts with the lifetime it
/// was seen to have there, and without one it is left to the heal thresholds. Guessing the rest from the ticks so far
/// was tried in the model and refuted (A431). This class answers what is coming; whether that calls for a heal -
/// threshold, exclusions, Esuna - is the decision's, in <see cref="CustomRotation"/>.
/// </remarks>
internal static class DotOnParty
{
	/// <summary>One damage or heal over time tick: when it came and how many HP it changed.</summary>
	private readonly record struct Tick(DateTime At, uint Amount);

	// One instance of a status: the same status from two enemies is two. Late: first seen on a member the update before
	// did not watch - he joined, or the record was reset -, so when it began is unknown and its end teaches no lifetime.
	// Last: the last update that still saw it.
	/// <summary>
	/// Names one instance of a status: the member, the status and its source - the same status from two enemies is two.
	/// </summary>
	private readonly record struct Instance(uint Member, uint Status, uint Source);

	/// <summary>
	/// What is known of one enemy damage over time on a member: since when and until when it was seen, whether the game
	/// states no end for it, the area, and whether its beginning was missed.
	/// </summary>
	private readonly record struct Seen(DateTime Since, DateTime Last, bool StatesNoEnd, uint Area, bool Late);

	/// <summary>How one member's damage ahead was weighed, for the trace of a decision.</summary>
	internal readonly record struct Weighed(float Tick, bool Measured, int Ticks, float Window, uint HotTick, float HotTicks, float Low,
		float Announced);

	private static readonly Dictionary<uint, Tick> _dot = [];
	private static readonly Dictionary<(uint Member, uint Status), Tick> _hot = [];
	private static readonly Dictionary<uint, Tick> _areaBegan = [];
	private static readonly Dictionary<Instance, Seen> _seen = [];
	private static readonly HashSet<Instance> _present = [];
	private static readonly HashSet<uint> _party = [];
	private static readonly HashSet<uint> _watched = [];
	private static readonly Dictionary<uint, Weighed> _weighed = [];
	private static readonly List<Instance> _gone = [];
	private static readonly List<(float Left, float Strength)> _parts = [];
	private static readonly List<(float LandsIn, float Share)> _hits = [];
	private static bool _unsaved;

	/// <summary>Whether any party member carries an enemy damage over time.</summary>
	internal static bool AnyDot => _seen.Count > 0;

	/// <summary>Whether the party member <paramref name="entityId"/> carries an enemy damage over time.</summary>
	internal static bool AnyDotOn(uint entityId)
	{
		foreach (var instance in _seen.Keys)
		{
			if (instance.Member == entityId)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// A damage-over-time tick on <paramref name="entityId"/> (ActorControl 0x605): the aggregated one with
	/// <paramref name="statusId"/> 0. A ground effect's tick, with its status, is left out: it lasts as long as he stands
	/// in it, not as long as a status runs.
	/// </summary>
	internal static void RecordDotTick(uint entityId, uint statusId, uint amount)
	{
		if (statusId != 0 || !_party.Contains(entityId))
		{
			return;
		}

		_dot[entityId] = new Tick(DateTime.UtcNow, amount);

		// Only a tick one instance of one status dealt alone can teach that status, and one a barrier swallowed whole
		// teaches nothing. Above the level the content syncs to or in an unrestricted party (A466), a tick is smaller than in sync and would rate the damage
		// over time too low for the synced runs after it (A452).
		if (amount == 0 || !TryOnlyInstance(entityId, out var instance)
			|| !_seen.TryGetValue(instance, out var seen)
			|| DataCenter.OutOfSyncReason(Svc.Objects.SearchById(instance.Source) as IBattleChara) != null)
		{
			return;
		}

		lock (OtherConfiguration.DotStoreGate)
		{
			Reading(seen.Area, instance.Status).AddTick(amount, OtherConfiguration.GameVersion);
		}

		// Written when a status goes, not on every tick of every member.
		_unsaved = true;
	}

	/// <summary>
	/// A heal-over-time tick on <paramref name="entityId"/> (ActorControl 0x604): the aggregated one with
	/// <paramref name="statusId"/> 0, a ground effect's with its status.
	/// </summary>
	internal static void RecordHotTick(uint entityId, uint statusId, uint amount)
	{
		if (!_party.Contains(entityId))
		{
			return;
		}

		var now = DateTime.UtcNow;
		if (StatusHelper.IsHealingArea((StatusID)statusId) && !HealsAnyone(statusId, now))
		{
			// Its first tick arrives before the status list that carries it: written once a member carries it (TraceAreaBegan).
			_areaBegan[statusId] = new Tick(now, amount);
		}

		_hot[(entityId, statusId)] = new Tick(now, amount);
	}

	/// <summary>
	/// How long the healing area ticking on the member <paramref name="entityId"/> still runs, by the status on the one who
	/// laid it; 0 when none ticks on him. Concept 07, "Ein laufender HoT senkt die Heilschwellen" (A1521).
	/// </summary>
	internal static float HealingAreaLeft(uint entityId)
	{
		var now = DateTime.UtcNow;
		var longest = 0f;
		foreach (var (key, tick) in _hot)
		{
			if (key.Member == entityId && StillTicks(tick, now) && StatusHelper.IsHealingArea((StatusID)key.Status))
			{
				longest = Math.Max(longest, LongestCarried(key.Status));
			}
		}

		return longest;
	}

	/// <summary>
	/// Whether the healing area <paramref name="statusId"/> heals others and not <paramref name="entityId"/>, who carries its
	/// status as the one who laid it. Before its first tick on anyone it is taken to reach him.
	/// </summary>
	internal static bool StandsOutside(uint entityId, uint statusId)
	{
		var now = DateTime.UtcNow;
		return HealsAnyone(statusId, now) && !(_hot.TryGetValue((entityId, statusId), out var own) && StillTicks(own, now));
	}

	// The line for a healing area that began to tick, with what is left of it. Nobody in the party carrying it while its tick
	// still counts: the one who laid it belongs to another party.
	private static void TraceAreaBegan(DateTime now)
	{
		foreach (var (statusId, tick) in _areaBegan)
		{
			var left = LongestCarried(statusId);
			if (left > 0f)
			{
				_ = _areaBegan.Remove(statusId);
				DefenseTrace.Line($"area heal: status {statusId} begins to tick, {left:F1} s left, {tick.Amount} HP");
			}
			else if (!StillTicks(tick, now))
			{
				_ = _areaBegan.Remove(statusId);
				DefenseTrace.Line($"area heal: status {statusId} ticked for {tick.Amount} HP, nobody in the party carries it");
			}
		}
	}

	/// <summary>
	/// True while the last heal tick of this status on any party member is recent enough that it still counts as
	/// ticking.
	/// </summary>
	private static bool HealsAnyone(uint statusId, DateTime now)
	{
		foreach (var (key, tick) in _hot)
		{
			if (key.Status == statusId && StillTicks(tick, now))
			{
				return true;
			}
		}

		return false;
	}

	// Halfway between the next tick being due and the one after it: measured, the next comes after 3.0 s and one left out
	// shows as 6.
	private static bool StillTicks(Tick tick, DateTime now)
	{
		return (now - tick.At).TotalMilliseconds * 2 <= DotTickTracker.TickMs * 3;
	}

	/// <summary>
	/// Returns the longest remaining time in seconds of this status on any party member; 0 when nobody carries it.
	/// </summary>
	private static float LongestCarried(uint statusId)
	{
		var longest = 0f;
		foreach (var member in DataCenter.PartyMembers)
		{
			foreach (ref readonly var status in member.GetStatuses())
			{
				if (status.StatusId == statusId)
				{
					longest = Math.Max(longest, status.RemainingTime);
				}
			}
		}

		return longest;
	}

	/// <summary>
	/// Follows the enemy damage over time on every party member, once per update after the party list: an instance seen
	/// for the first time is noted, and one that stated no end of its own teaches its lifetime when it goes - from its
	/// start to the last update that saw it - unless it was first seen late, its bearer died, the area changed or the
	/// fight ended, which cut it short or hid its start.
	/// </summary>
	internal static void Update()
	{
		var now = DateTime.UtcNow;
		var area = DataCenter.TerritoryID;
		_party.Clear();
		_present.Clear();
		foreach (var member in DataCenter.PartyMembers)
		{
			_ = _party.Add(member.EntityId);
		}

		TraceAreaBegan(now);

		foreach (var member in DataCenter.PartyMembers)
		{
			if (!member.IsAlive())
			{
				continue;
			}

			foreach (ref readonly var status in member.GetStatuses())
			{
				if (!IsEnemyDot(status))
				{
					continue;
				}

				var key = new Instance(member.EntityId, status.StatusId, status.SourceObject.ObjectId);
				_ = _present.Add(key);
				_seen[key] = _seen.TryGetValue(key, out var seen)
					? seen with { Last = now }
					: new Seen(now, now, status.RemainingTime <= 0f, area, !_watched.Contains(member.EntityId));
			}
		}

		_watched.Clear();
		_watched.UnionWith(_party);

		_gone.Clear();
		foreach (var key in _seen.Keys)
		{
			if (!_present.Contains(key))
			{
				_gone.Add(key);
			}
		}

		foreach (var key in _gone)
		{
			var seen = _seen[key];
			_ = _seen.Remove(key);
			if (!seen.StatesNoEnd || seen.Late || seen.Area != area || !DataCenter.InCombat || !BearerAlive(key.Member))
			{
				continue;
			}

			lock (OtherConfiguration.DotStoreGate)
			{
				Reading(area, key.Status).AddEnd((float)(seen.Last - seen.Since).TotalSeconds, OtherConfiguration.GameVersion);
			}

			_unsaved = true;
		}

		if (_unsaved && _gone.Count > 0)
		{
			_unsaved = false;
			_ = OtherConfiguration.SaveDotOnParty();
		}

		Forget(_dot);
		Forget(_weighed);
		List<(uint Member, uint Status)>? staleHot = null;
		foreach (var key in _hot.Keys)
		{
			if (!_party.Contains(key.Member))
			{
				(staleHot ??= []).Add(key);
			}
		}

		if (staleHot != null)
		{
			foreach (var key in staleHot)
			{
				_ = _hot.Remove(key);
			}
		}
	}

	/// <summary>
	/// Every living party member whose enemy damage over time is known ahead, with the lowest share of his maximum HP
	/// it alone takes him to within <paramref name="hotSeconds"/> - the time of a heal over time laid now -, the heals
	/// over time already on him counted in, and the measured hits announced on him (concept 08, "Aufbau von H1 mit Lernen",
	/// A1407); lowest first. A member under a heal over time that has not ticked yet is
	/// left out until its first tick tells its size.
	/// </summary>
	internal static List<(IBattleChara Member, float Low)> Project(float hotSeconds)
	{
		List<(IBattleChara Member, float Low)> found = [];
		if (hotSeconds <= 0f || !AnyDot)
		{
			return found;
		}

		var area = DataCenter.TerritoryID;
		var now = DateTime.UtcNow;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (!member.IsAlive() || member.MaxHp == 0
				|| !TryDamageAhead(member, area, now, out var tick, out var left, out var measured, out var learnedAll))
			{
				continue;
			}

			var window = Math.Min(hotSeconds, left);
			var dotTicks = (int)Math.Ceiling(member.DotTicksBetween(0f, window));

			// The heals over time on him, from any source, at the size of what still ticks - for
			// as long as all of them run: once the first ends, that size is no longer what comes.
			var hotLeft = float.MaxValue;
			var anyHot = false;
			foreach (ref readonly var status in member.GetStatuses())
			{
				if (status.StatusId != 0 && StatusHelper.IsHealOverTime((StatusID)status.StatusId))
				{
					anyHot = true;
					hotLeft = Math.Min(hotLeft, Math.Min(StatusHelper.LeftOrLasting(member, in status), window));
				}
			}

			var areaLeft = HealingAreaLeft(member.EntityId);
			if (areaLeft > 0f)
			{
				anyHot = true;
				hotLeft = Math.Min(hotLeft, areaLeft);
			}

			var hotTick = 0u;
			if (anyHot)
			{
				// One whose tick is overdue (StillTicks) or never came was laid just now: its size is not known yet, so he
				// waits for its first tick instead of drawing a second one on top.
				hotTick = HotNow(member.EntityId, now);
				if (hotTick == 0)
				{
					continue;
				}
			}

			var hotTicks = anyHot ? member.DotTicksBetween(0f, Math.Min(window, hotLeft)) : 0f;

			// Each tick ahead loses what the instances still running at it deal. One that ends earlier stops counting
			// from then, at its share of the tick: its learned strength, in a measured tick scaled to the tick, since
			// the learned figures are the highest seen; where not every instance has one, nothing is taken off - the
			// safe side.
			var scale = learnedAll > 0f ? (measured ? tick / learnedAll : 1f) : 0f;
			float top = member.MaxHp;
			var health = (float)member.CurrentHp;
			var low = health;
			var announced = 0f;
			var hit = 0;
			DataCenter.CollectMeasuredHitsOn(member, window, _hits);
			for (var k = 1; k <= dotTicks; k++)
			{
				// A hit lands between the ticks around it.
				while (hit < _hits.Count && member.DotTicksBetween(0f, _hits[hit].LandsIn) < k)
				{
					TakeHit();
				}

				var loss = tick;
				foreach (var (partLeft, strength) in _parts)
				{
					if (partLeft < window && member.DotTicksBetween(0f, partLeft) < k)
					{
						loss -= strength * scale;
					}
				}

				health -= Math.Max(0f, loss);
				if (k <= hotTicks)
				{
					health = Math.Min(top, health + hotTick);
				}

				low = Math.Min(low, health);
			}

			while (hit < _hits.Count)
			{
				TakeHit();
			}

			var lowRatio = low / top;
			found.Add((member, lowRatio));
			_weighed[member.EntityId] = new Weighed(tick, measured, dotTicks, window, hotTick, hotTicks, lowRatio, announced);

			void TakeHit()
			{
				announced += _hits[hit].Share;
				health -= _hits[hit++].Share * top;
				low = Math.Min(low, health);
			}
		}

		found.Sort(static (a, b) => a.Low.CompareTo(b.Low));
		return found;
	}

	/// <summary>How <paramref name="member"/>'s damage ahead was weighed last, for the trace of a decision.</summary>
	internal static bool TryWeighed(IBattleChara member, out Weighed weighed)
	{
		return _weighed.TryGetValue(member.EntityId, out weighed);
	}

	/// <summary>The job of <paramref name="member"/>, for a trace line in place of his name.</summary>
	internal static string JobOf(IBattleChara member)
	{
		return ((Job)member.ClassJob.RowId).ToString();
	}

	/// <summary>
	/// True when every enemy damage over time on member is one Esuna is about to clear: dispellable, with enough time
	/// left, and borne by no other party member - one that is stays with the heal over time. True as well when he
	/// carries none.
	/// </summary>
	internal static bool OnlyDispellable(IBattleChara member)
	{
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (IsEnemyDot(status) && (!StatusHelper.CanDispel(status, 1 + DataCenter.DefaultGCDRemain) || BorneByAnother(member, status.StatusId)))
			{
				return false;
			}
		}

		return true;
	}

	// A damage over time another member bears as well is left to the heal over time, not to Esuna (concept 07, "Reinigung
	// oder Heilung", A565) - so it does not count as one Esuna is about to clear.
	private static bool BorneByAnother(IBattleChara member, uint statusId)
	{
		foreach (var other in DataCenter.PartyMembers)
		{
			if (other == null || other.GameObjectId == member.GameObjectId)
			{
				continue;
			}

			foreach (ref readonly var status in other.GetStatuses())
			{
				if (status.StatusId == statusId)
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>Forgets everything followed - on leaving an area or a fight, where nothing of it carries over.</summary>
	internal static void Clear()
	{
		_dot.Clear();
		_hot.Clear();
		_areaBegan.Clear();
		_seen.Clear();
		_present.Clear();
		_party.Clear();
		_watched.Clear();
		_weighed.Clear();
	}

	// The tick he takes, how long it still runs, and each instance's time left with its learned strength (_parts). The
	// tick: the last one measured, once it came after his damage over time began, plus the strength learned in this
	// area for an instance put on since - one with none learned counts from its first tick -; the learned strengths of
	// all his instances before any measured tick, and in place of a tick a barrier swallowed whole. The end: the latest
	// of his instances, from their own time or, where they state none, from the lifetime learned here. learnedAll is the
	// sum of all learned strengths, or -1 where one has none. False where tick or end is unknown.
	private static bool TryDamageAhead(IBattleChara member, uint area, DateTime now, out float tick, out float left, out bool measured,
		out float learnedAll)
	{
		tick = 0f;
		left = 0f;
		measured = false;
		learnedAll = 0f;
		_parts.Clear();
		var hasLast = _dot.TryGetValue(member.EntityId, out var last);
		var earliest = DateTime.MaxValue;
		var learnedNewer = 0f;
		var any = false;
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (!_seen.TryGetValue(new Instance(member.EntityId, status.StatusId, status.SourceObject.ObjectId), out var seen))
			{
				continue;
			}

			any = true;
			earliest = seen.Since < earliest ? seen.Since : earliest;
			var (ticks, strength, ends, lifetime) = Learned(area, status.StatusId);
			float statusLeft;
			if (status.RemainingTime > 0f)
			{
				statusLeft = status.RemainingTime;
			}
			else if (ends > 0)
			{
				statusLeft = Math.Max(0f, lifetime - (float)(now - seen.Since).TotalSeconds);
			}
			else
			{
				return false;
			}

			left = Math.Max(left, statusLeft);
			_parts.Add((statusLeft, ticks > 0 ? strength : 0f));
			learnedAll = ticks > 0 && learnedAll >= 0f ? learnedAll + strength : -1f;
			if (hasLast && seen.Since > last.At && ticks > 0)
			{
				learnedNewer += strength;
			}
		}

		if (!any || left <= 0f)
		{
			return false;
		}

		if (hasLast && last.At >= earliest && (last.Amount > 0 || learnedAll <= 0f))
		{
			tick = last.Amount + learnedNewer;
			measured = true;
		}
		else
		{
			tick = learnedAll;
		}

		return tick > 0f;
	}

	/// <summary>
	/// Returns what was learned of a status in an area: the count and strength of its ticks and the count and length of
	/// its observed lifetimes, by the current game version once that has measured one; all 0 when unknown.
	/// </summary>
	private static (int Ticks, float Strength, int Ends, float Lifetime) Learned(uint area, uint status)
	{
		lock (OtherConfiguration.DotStoreGate)
		{
			if (!OtherConfiguration.DotOnParty.TryGetValue(area, out var known) || !known.Statuses.TryGetValue(status, out var reading))
			{
				return (0, 0f, 0, 0f);
			}

			// Per game version (concept 08, "Spielversion", A1043): this version's figure once it measured one.
			var (ticks, strength, _) = reading.TickRead();
			var (ends, lifetime, _) = reading.EndRead();
			return (ticks, strength, ends, lifetime);
		}
	}

	// What still ticks on him, by the bound a healing area counts by, so one that counts always has its size: the aggregated tick and each ground effect's; 0 where none did.
	private static uint HotNow(uint entityId, DateTime now)
	{
		var sum = 0u;
		foreach (var (key, tick) in _hot)
		{
			if (key.Member == entityId && StillTicks(tick, now))
			{
				sum += tick.Amount;
			}
		}

		return sum;
	}

	// An enemy's damage over time: the status says so in its own text, and nobody of the party put it on.
	private static bool IsEnemyDot(in GameStatus status)
	{
		return status.StatusId != 0 && !_party.Contains(status.SourceObject.ObjectId)
			&& StatusHelper.IsDamageOverTime([(StatusID)status.StatusId]);
	}

	/// <summary>
	/// Concept 03, "Zielart ohne Tank und Heiler" (A723): the enemy that laid the one enemy damage over time
	/// <paramref name="entityId"/> carries - the one an aggregated tick on him belongs to; false for a member with none or
	/// several, whose tick cannot be told apart.
	/// </summary>
	internal static bool TryOnlySource(uint entityId, out uint source)
	{
		source = 0;
		if (!_party.Contains(entityId) || !TryOnlyInstance(entityId, out var instance))
		{
			return false;
		}

		source = instance.Source;
		return source != 0;
	}

	// The one enemy damage over time instance on him, false where there are none or more.
	private static bool TryOnlyInstance(uint entityId, out Instance instance)
	{
		instance = default;
		var count = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.EntityId != entityId)
			{
				continue;
			}

			foreach (ref readonly var status in member.GetStatuses())
			{
				if (IsEnemyDot(status))
				{
					count++;
					instance = new Instance(entityId, status.StatusId, status.SourceObject.ObjectId);
				}
			}
		}

		return count == 1;
	}

	/// <summary>
	/// Tells whether the party member with this entity id is alive; false when no party member has the id.
	/// </summary>
	private static bool BearerAlive(uint entityId)
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.EntityId == entityId)
			{
				return member.IsAlive();
			}
		}

		return false;
	}

	// Called under the store's gate.
	/// <summary>
	/// Returns the learned reading of a status in an area and creates empty entries for area and status where none is
	/// stored, so it writes to the store. Called under the store's gate.
	/// </summary>
	private static DotReading Reading(uint area, uint status)
	{
		if (!OtherConfiguration.DotOnParty.TryGetValue(area, out var known))
		{
			OtherConfiguration.DotOnParty[area] = known = new DotArea();
		}

		if (!known.Statuses.TryGetValue(status, out var reading))
		{
			known.Statuses[status] = reading = new DotReading();
		}

		return reading;
	}

	/// <summary>Removes the entries of everyone who is not in the party as last recorded.</summary>
	private static void Forget<T>(Dictionary<uint, T> byMember)
	{
		List<uint>? stale = null;
		foreach (var id in byMember.Keys)
		{
			if (!_party.Contains(id))
			{
				(stale ??= []).Add(id);
			}
		}

		if (stale != null)
		{
			foreach (var id in stale)
			{
				_ = byMember.Remove(id);
			}
		}
	}
}
