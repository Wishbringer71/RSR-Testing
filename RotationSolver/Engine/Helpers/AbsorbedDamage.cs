using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// What a barrier took of a hit (concept 13, "Der geschluckte Teil eines Treffers", A1281). The game reports only the part
/// that got through - zero where the barrier took all of it -, so a hit read by its report alone looks as small as the
/// party's barriers were large: measured over 6,216 hits partly absorbed, the health fell by the reported amount in 6,208.
/// </summary>
/// <remarks>
/// The barrier shown when the report arrives, less what earlier hits still under way take of it, less the barrier left once
/// the game has applied the hit. It is known a median 0.62 s after the report, so whoever measures a hit asks for it with
/// <see cref="Hit.Then"/>. The client can confirm the hit before the barrier it shows falls: read at once, five of seven
/// tankbusters on a tank behind a barrier counted 0 % absorbed (A1551), so a hit waits until the barrier has moved. The game shows a barrier in whole per cent of the maximum HP; no finer figure exists. Effect
/// handler and target update, both on the game thread.
/// </remarks>
internal static class AbsorbedDamage
{
	/// <summary>One hit whose absorbed part is not known yet.</summary>
	internal sealed class Hit(IBattleChara member, uint sequence, uint amount)
	{
		private readonly List<Action<Hit>> _readers = [];

		internal IBattleChara Member { get; } = member;
		internal ulong Id { get; } = member.GameObjectId;
		internal uint Sequence { get; } = sequence;
		internal uint Amount { get; } = amount;
		internal uint MaxHp { get; } = member.MaxHp;
		internal long HpBefore { get; } = member.CurrentHp;
		internal long Since { get; } = Environment.TickCount64;

		// In per cent of the maximum HP, as the game shows it: what stood for this hit, the last value seen, the lowest.
		internal int Barrier { get; set; } = member.ShieldPercentage;
		internal int Last { get; set; } = member.ShieldPercentage;
		internal int Lowest { get; set; } = member.ShieldPercentage;

		// Seen in the client's list; a new barrier came while the hit was under way.
		internal bool Listed { get; set; }
		internal bool Raised { get; set; }

		// The game has applied it; the barrier shown had not moved yet.
		internal bool Applied { get; set; }

		// Applied, nothing got through and the barrier never moved: smaller than the per cent the game shows, a true zero.
		internal bool BelowDisplay => Applied && !Raised && Amount == 0;

		/// <summary>Whether a barrier stood when the hit was reported.</summary>
		internal bool HadBarrier { get; } = member.ShieldPercentage > 0;

		/// <summary>What the barrier took, as a share of the maximum HP; read in <see cref="Then"/>.</summary>
		internal float Share { get; private set; }

		/// <summary>
		/// Gives what the barrier took of the hit in HP, the share times the maximum HP; 0 until the hit is settled, so
		/// read it in Then.
		/// </summary>
		internal uint Absorbed => (uint)(Share * MaxHp);

		/// <summary>
		/// Whether the game confirmed the hit and no new barrier came meanwhile. Otherwise <see cref="Share"/> is what the
		/// barrier has verifiably lost, a lower bound.
		/// </summary>
		internal bool Exact { get; private set; }

		/// <summary>Calls <paramref name="reader"/> once the absorbed part is known; always, at the latest when the wait is over.</summary>
		internal void Then(Action<Hit> reader) => _readers.Add(reader);

		/// <summary>
		/// Stores the absorbed part, given in percent of maximum HP and kept as a 0..1 share, with whether it is exact,
		/// then calls every reader registered through Then.
		/// </summary>
		internal void Settle(int absorbed, bool exact)
		{
			Share = absorbed / 100f;
			Exact = exact;
			foreach (var reader in _readers)
			{
				reader(this);
			}
		}
	}

	private static readonly List<Hit> _open = [];

	/// <summary>
	/// Returns the hit of set on member as one whose absorbed part is still to be known, and keeps it open until
	/// settled; a hit already open is returned again. Null when the report is the whole hit - damage on a member
	/// without a barrier -, when it carries no damage, or when the member is dead.
	/// </summary>
	internal static Hit? Follow(ActionEffectSet set, IBattleChara member)
	{
		var sequence = set.Header.GlobalEffectCounter;
		var id = member.GameObjectId;
		foreach (var known in _open)
		{
			if (known.Sequence == sequence && known.Id == id)
			{
				return known;
			}
		}

		if (member.IsDead || member.MaxHp == 0)
		{
			return null;
		}

		var damaged = false;
		uint amount = 0;
		foreach (var effect in set.TargetEffects)
		{
			if (effect.TargetID == id)
			{
				effect.ForEach(entry =>
				{
					if (ActionEffectReading.IsDamage(entry.type))
					{
						damaged = true;
						amount += ActionEffectReading.DamageOnTarget(entry);
					}
				});
			}
		}

		if (!damaged || (amount > 0 && member.ShieldPercentage == 0))
		{
			return null;
		}

		// With RSR off nothing updates the open hits; the next one ends those whose wait is over.
		Expire();
		var hit = new Hit(member, sequence, amount);
		_open.Add(hit);
		return hit;
	}

	/// <summary>Every frame: which open hits the game has applied, and what their barriers lost.</summary>
	internal static void Update()
	{
		for (var i = 0; i < _open.Count;)
		{
			if (!TrySettle(_open[i], i))
			{
				i++;
			}
		}
	}

	/// <summary>
	/// Closes every open hit that has waited longer than the longest wait for a report, with the barrier loss seen so
	/// far; it counts as exact only for a hit too small to move the displayed barrier.
	/// </summary>
	private static void Expire()
	{
		var now = Environment.TickCount64;
		for (var i = 0; i < _open.Count;)
		{
			var hit = _open[i];
			if (now - hit.Since > ReportedDamage.LongestWaitMs)
			{
				Settle(hit, i, hit.Barrier - hit.Lowest, hit.BelowDisplay);
			}
			else
			{
				i++;
			}
		}
	}

	/// <summary>
	/// Updates the barrier readings of one open hit and settles it once the game has applied it and its barrier has
	/// moved, or once the member is gone or the wait is over. Returns whether the hit was settled and so removed from
	/// the open list.
	/// </summary>
	private static bool TrySettle(Hit hit, int index)
	{
		if (!hit.Member.IsValid() || hit.Member.GameObjectId != hit.Id || Environment.TickCount64 - hit.Since > ReportedDamage.LongestWaitMs)
		{
			Settle(hit, index, hit.Barrier - hit.Lowest, hit.BelowDisplay);
			return true;
		}

		var dead = hit.Member.IsDead;
		int now = dead ? (byte)0 : hit.Member.ShieldPercentage;
		hit.Raised |= now > hit.Last;
		hit.Last = now;
		hit.Lowest = Math.Min(hit.Lowest, now);

		var applied = dead || hit.Applied || (hit.Amount > 0 && hit.Member.CurrentHp + hit.Amount <= hit.HpBefore);
		if (!applied)
		{
			var state = ReportedDamage.StateOf(hit.Member, hit.Sequence);
			applied = state == ReportState.Confirmed || (state == ReportState.Missing && hit.Listed);
			hit.Listed |= state != ReportState.Missing;
		}

		if (!applied)
		{
			return false;
		}

		if (!dead && !hit.Raised && hit.Barrier > 0 && now >= hit.Barrier)
		{
			hit.Applied = true;
			return false;
		}

		// A hit of zero did not kill him: what his barrier lost with his death says nothing about it.
		var exact = !hit.Raised && !(dead && hit.Amount == 0);
		Settle(hit, index, hit.Barrier - (hit.Raised ? hit.Lowest : now), exact);
		return true;
	}

	/// <summary>
	/// Removes the hit from the open list, takes its absorbed percent (at least 0) off the starting barrier of every
	/// other open hit on the same member and reports the result to the hit's readers.
	/// </summary>
	private static void Settle(Hit hit, int index, int absorbed, bool exact)
	{
		absorbed = Math.Max(0, absorbed);
		_open.RemoveAt(index);

		// The barrier shown when a later hit was reported still held what this one took.
		foreach (var later in _open)
		{
			if (later.Id == hit.Id)
			{
				later.Barrier = Math.Max(0, later.Barrier - absorbed);
			}
		}

		hit.Settle(absorbed, exact);
	}
}
