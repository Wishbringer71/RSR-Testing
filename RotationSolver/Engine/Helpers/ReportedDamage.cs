using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Damage the game has reported on the player or a party member and not yet taken from his health (concept 09, "Ein
/// gemeldeter Treffer, der tötet", A617; concept 07, "Der gemeldete Treffer", A1276).
/// </summary>
/// <remarks>
/// <para>The game reports a hit (its action effect) before it takes the health: measured over 690 hits on the player,
/// the result came 0.58 s later in the median, within 1.34 s for 95 %, at the longest 3.6 s (ACT line 21/22
/// against line 37 of the same sequence). The client keeps the reported effects per character and marks each confirmed
/// once its result arrives (<c>BattleChara.ActionEffectHandler.IncomingEffects</c>, <c>TargetConfirmed</c>; ClientStructs
/// 0adb2e5). This reads that list for the player and for every member of his party.</para>
///
/// <para>The report names what is left after the barrier: over 4,765 hits on members behind one, the health alone fell by it in
/// 4,580 (A1275). So it is held against the health, never against health and barrier.</para>
///
/// <para>An entry counts until the game confirms it or the health has fallen by it since it was first
/// seen. Each fall belongs to one entry, the confirmed one or else the oldest it covers, and lowers the health the others are
/// held against: over 59,624 landed hits, one landing ended 4,902 others still on their way when each was held against
/// the whole fall, 42 this way (A1537). One that never lands - damage past death, under an invulnerability - ends after a GCD, or after the longest
/// wait from report to damage measured in this session where that is longer. What stood in the list when
/// the reading began - on loading, after a death, in a new area - never counts: the server's sequence only rises.</para>
///
/// <para>An action that hits one character several times lists each hit under the same sequence with its own target index, and
/// each lands and is confirmed by itself (196 of 67,800 reports, A1582): an entry is the sequence and the index.</para>
///
/// <para>This answers what is on its way; what to do about it is the tank rule's
/// (<c>CustomRotation.InvulnerabilityAgainstReportedDeath</c>) and healing's (<see cref="ObjectHelper.ReportedLoss"/>).</para>
/// </remarks>
internal static unsafe class ReportedDamage
{
	// When each unconfirmed entry was first seen, and the health then, less what other entries took since: its landing is a
	// fall by its amount.
	private sealed class Seen(long tick, long hp, uint amount)
	{
		public readonly long Tick = tick;
		public readonly uint Amount = amount;
		public long Hp = hp;
	}

	private static readonly Watch _player = new();
	private static readonly Dictionary<ulong, Watch> _members = [];
	private static readonly HashSet<ulong> _inParty = [];
	private static readonly List<ulong> _left = [];
	private static uint _territory;
	private static long _longestWaitMs;

	/// <summary>The damage reported on the player and not yet taken from his health, in HP.</summary>
	internal static uint Pending => _player.Pending;

	/// <summary>The damage reported on this character and not yet taken from the health: the player or a party member, else 0.</summary>
	internal static uint PendingOn(ulong id)
	{
		return Player.Object is { } player && player.GameObjectId == id ? _player.Pending
			: _members.TryGetValue(id, out var watch) ? watch.Pending
			: 0;
	}

	/// <summary>
	/// How long an entry may stay unconfirmed: the longest wait measured in this session, never below a GCD - a small early
	/// maximum would end an entry before it lands.
	/// </summary>
	internal static long LongestWaitMs => Math.Max(_longestWaitMs, (long)TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal).TotalMilliseconds);

	/// <summary>
	/// Where the effect of <paramref name="sequence"/> stands in the client's list of <paramref name="who"/>; an action that hits
	/// him several times is open until all its hits are confirmed.
	/// </summary>
	internal static ReportState StateOf(IBattleChara who, uint sequence)
	{
		if (who.Address == nint.Zero)
		{
			return ReportState.Missing;
		}

		var state = ReportState.Missing;
		foreach (ref readonly var entry in who.Struct()->ActionEffectHandler.IncomingEffects)
		{
			if (entry.GlobalSequence == sequence)
			{
				if (!entry.TargetConfirmed)
				{
					return ReportState.Open;
				}

				state = ReportState.Confirmed;
			}
		}

		return state;
	}

	/// <summary>
	/// Reads the client's list once per frame, on the game thread; the party's too where its list was read this frame
	/// (<paramref name="party"/>), as an older one may name a member who is gone.
	/// </summary>
	internal static void Update(bool party)
	{
		if (DataCenter.TerritoryID != _territory)
		{
			_territory = DataCenter.TerritoryID;
			_player.Forget();
			_members.Clear();
			return;
		}

		var player = Player.Object;
		if (player == null)
		{
			_player.Forget();
			_members.Clear();
			return;
		}

		_player.Read(player);
		if (!party)
		{
			_members.Clear();
			return;
		}

		_inParty.Clear();
		var members = DataCenter.PartyMembers;
		for (var i = 0; i < members.Count; i++)
		{
			var member = members[i];
			if (member == null || !member.IsValid() || member.GameObjectId == player.GameObjectId)
			{
				continue;
			}

			var id = member.GameObjectId;
			_ = _inParty.Add(id);
			if (!_members.TryGetValue(id, out var watch))
			{
				_members[id] = watch = new Watch();
			}

			watch.Read(member);
		}

		_left.Clear();
		foreach (var id in _members.Keys)
		{
			if (!_inParty.Contains(id))
			{
				_left.Add(id);
			}
		}

		foreach (var id in _left)
		{
			_ = _members.Remove(id);
		}
	}

	// One character's list.
	private sealed class Watch
	{
		private readonly Dictionary<(uint Sequence, byte Index), Seen> _firstSeen = [];
		// Entries that have landed by the fall of health, kept until the list drops them: measured once, never again
		// counted (measured every frame, the longest wait grew by a frame at a time to 100 s, A634).
		private readonly HashSet<(uint Sequence, byte Index)> _landed = [];
		private readonly HashSet<(uint Sequence, byte Index)> _present = [];
		private readonly List<(uint Sequence, byte Index)> _gone = [];
		private readonly List<(uint Sequence, byte Index)> _open = [];
		private uint _baseline;
		private bool _reading;
		private long _fatalSince;

		internal uint Pending { get; private set; }

		/// <summary>
		/// Drops everything known about this character's reported hits, so that the next reading starts from a new
		/// baseline.
		/// </summary>
		internal void Forget()
		{
			Pending = 0;
			_firstSeen.Clear();
			_landed.Clear();
			_reading = false;
			_fatalSince = 0;
		}

		/// <summary>
		/// Reads the game's list of hits reported on a character and sets Pending to the damage, in HP, not yet taken
		/// from his health. The first call only sets the baseline; an entry counts until confirmed, until the health
		/// fell by it, or until its longest wait has passed.
		/// </summary>
		internal void Read(IBattleChara who)
		{
			Pending = 0;
			if (who.IsDead || who.Address == nint.Zero)
			{
				TraceFatal(who, 0);
				Forget();
				return;
			}

			var handler = &who.Struct()->ActionEffectHandler;
			if (!_reading)
			{
				// What stands in the list already - an earlier death's overkill, an area left - is never confirmed and never counts.
				_baseline = 0;
				foreach (ref readonly var entry in handler->IncomingEffects)
				{
					_baseline = Math.Max(_baseline, entry.GlobalSequence);
				}

				_reading = true;
				return;
			}

			var now = Environment.TickCount64;
			long hp = who.CurrentHp;
			var window = LongestWaitMs;

			// The confirmed ones first: their falls are theirs, before an open entry is held against the health.
			if (_firstSeen.Count > 0)
			{
				foreach (ref readonly var entry in handler->IncomingEffects)
				{
					var key = (entry.GlobalSequence, entry.TargetIndex);
					if (entry.TargetConfirmed && _firstSeen.TryGetValue(key, out var confirmed))
					{
						Land(key, confirmed, now);
					}
				}
			}

			_present.Clear();
			_open.Clear();
			foreach (ref readonly var entry in handler->IncomingEffects)
			{
				// The list is the one of effects coming in on this character, as BossModReborn reads it per actor
				// (WorldStateGameSync).
				if (entry.GlobalSequence <= _baseline)
				{
					continue;
				}

				var key = (entry.GlobalSequence, entry.TargetIndex);
				if (_landed.Contains(key))
				{
					_ = _present.Add(key);
					continue;
				}

				if (entry.TargetConfirmed)
				{
					continue;
				}

				var amount = DamageOf(entry.Effects);
				if (amount == 0)
				{
					continue;
				}

				_ = _present.Add(key);
				if (!_firstSeen.ContainsKey(key))
				{
					_firstSeen[key] = new Seen(now, hp, amount);
				}

				_open.Add(key);
			}

			// The oldest first: the server takes them in the order it reported them.
			_open.Sort();
			foreach (var key in _open)
			{
				var first = _firstSeen[key];

				// The health has fallen by it since it was first seen: it has landed, whether or not the confirmation flag
				// was set - what counts on the flag alone would linger a whole window and add itself to the next hit.
				// One past its window will not land and takes no other's fall.
				if (now - first.Tick <= window && hp + first.Amount <= first.Hp)
				{
					Land(key, first, now);
					_ = _landed.Add(key);
				}
			}

			// An entry overwritten in the list before it was confirmed is gone with it.
			_gone.Clear();
			foreach (var key in _firstSeen.Keys)
			{
				if (!_present.Contains(key))
				{
					_gone.Add(key);
				}
			}

			foreach (var key in _gone)
			{
				_ = _firstSeen.Remove(key);
			}

			foreach (var first in _firstSeen.Values)
			{
				if (now - first.Tick <= window)
				{
					Pending += first.Amount;
				}
			}

			_landed.IntersectWith(_present);
			TraceFatal(who, now);
		}

		// This entry has landed: its fall of the health is spent for the others still on their way.
		private void Land((uint Sequence, byte Index) key, Seen landed, long now)
		{
			MeasureWait(now - landed.Tick);
			_ = _firstSeen.Remove(key);
			foreach (var other in _firstSeen.Values)
			{
				other.Hp -= landed.Amount;
			}
		}

		// One line when the reported damage reaches the health, one for what came of it. By job, never by name.
		private void TraceFatal(IBattleChara who, long now)
		{
			var fatal = Pending > 0 && Pending >= who.CurrentHp && !who.IsDead;
			if (fatal == _fatalSince > 0)
			{
				return;
			}

			var job = who.ClassJob.Value.Abbreviation.ToString();
			if (fatal)
			{
				_fatalSince = now;
				DefenseTrace.Line($"reported death: {Pending} on {job} at {who.CurrentHp} of {who.MaxHp} HP");
				return;
			}

			// The client marks him dead a few frames after his health has reached zero.
			DefenseTrace.Line($"reported death: {job} {(who.IsDead || who.CurrentHp == 0 ? "died" : "lived")} after {Environment.TickCount64 - _fatalSince} ms");
			_fatalSince = 0;
		}
	}

	/// <summary>
	/// Raises the longest wait between a hit's report and its damage (milliseconds) seen this session, and traces a new
	/// maximum.
	/// </summary>
	private static void MeasureWait(long waitMs)
	{
		if (waitMs > _longestWaitMs)
		{
			_longestWaitMs = waitMs;
			DefenseTrace.Line($"reported damage: the longest wait from report to damage is now {_longestWaitMs} ms");
		}
	}

	/// <summary>Returns the damage of all effects one action has on a target, in HP; 0 when it does none.</summary>
	private static uint DamageOf(FFXIVClientStructs.FFXIV.Client.Game.Character.ActionEffectHandler.TargetEffects effects)
	{
		uint sum = 0;
		foreach (ref readonly var effect in effects.Effects)
		{
			// The client's effect and ECommons' entry are the same eight bytes; ECommons calls Param3 mult and Param4 flags.
			sum += ActionEffectReading.DamageOnTarget(new EffectEntry
			{
				type = (ActionEffectType)effect.Type,
				param0 = effect.Param0,
				param1 = effect.Param1,
				param2 = effect.Param2,
				mult = effect.Param3,
				flags = effect.Param4,
				value = effect.Value,
			});
		}

		return sum;
	}
}

/// <summary>Where a reported effect stands in the client's list (<see cref="ReportedDamage.StateOf"/>).</summary>
internal enum ReportState
{
	/// <summary>Not in the list: not entered yet, or overwritten.</summary>
	Missing,

	/// <summary>Reported, its result still to come.</summary>
	Open,

	/// <summary>Its result has arrived.</summary>
	Confirmed,
}
