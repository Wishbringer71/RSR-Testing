using ECommons.GameHelpers;
using RotationSolver.Engine.State;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Whether the health forecast of a party member has grounds: a single hit is no fall that goes on. Concept 08, "Ein
/// einzelner Treffer ist noch kein Fall" (A1574). Read by <see cref="ObjectHelper.GetForecastSurvivingShare(IBattleChara, bool)"/>,
/// so every heal threshold follows.
/// </summary>
/// <remarks>
/// <para>After one large hit the forecast's correction stands at its limit and reads the hit as a stream that runs on:
/// of the seconds in which it read a member other than a tank under 65 % who stood above it, 8 % came true. It counts
/// with either ground: the falls repeat within the reach of a heal, or one more hit of the largest size a member of his
/// kind took lately would leave him at the threshold of the heal that asks or under it. So only a hit whose like would not bring him
/// to be healed either is left alone. A lower line spares more heals and loses members in the heal model wherever a large
/// hit comes without a cast bar.</para>
/// <para>Learning (<c>code.md</c>, "Entscheidung zur Laufzeit"): a member whose heal was held is watched for the reach of a
/// heal; dead or near death in it (<see cref="ObjectHelper.StandsNearDeath"/>), the forecast counts every fall again in this
/// area, which is the behaviour without the rule.</para>
/// </remarks>
internal static class FallGrounds
{
	// How long a hit says what the next one may take (concept 08, A1574).
	private const long MemoryMs = 30_000;

	/// <summary>
	/// The latest health sample of a party member as a 0..1 ratio, with the times in milliseconds of that sample and of
	/// his last two drops.
	/// </summary>
	private struct Course
	{
		public float Ratio;
		public long At;
		public long Fall;
		public long FallBefore;
	}

	private static readonly Dictionary<ulong, Course> _courses = [];

	// The falls of the last MemoryMs by kind, and the largest of each: tanks, and everybody else, as what hits a tank says
	// nothing about the others.
	private static readonly List<(long At, float Fall)>[] _falls = [[], []];
	private static readonly float[] _largest = [0f, 0f];

	private static readonly Dictionary<ulong, long> _held = [];
	private static readonly List<ulong> _done = [];
	private static long _interval;
	private static bool _off;

	/// <summary>One health sample of the party, right after <see cref="DataCenter.RecordedHP"/> took it, every <paramref name="interval"/> ms.</summary>
	internal static void Sample(List<IBattleChara> party, long now, long interval)
	{
		_interval = interval;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null)
			{
				continue;
			}

			var id = member.GameObjectId;
			if (member.IsDead || member.CurrentHp == 0)
			{
				// What killed him is a hit of the size of his last health. Raised, he starts anew: the rise from the floor is no
				// course.
				if (_courses.Remove(id, out var last))
				{
					_falls[Kind(member)].Add((now, last.Ratio));
				}

				continue;
			}

			var ratio = member.GetActualHealthRatio();
			// A gap in the samples hides what happened in it.
			if (!_courses.TryGetValue(id, out var course) || now - course.At > 2 * interval)
			{
				course = new Course { Fall = long.MinValue / 2, FallBefore = long.MinValue / 2 };
			}
			else if (ratio < course.Ratio)
			{
				course.FallBefore = course.Fall;
				course.Fall = now;
				_falls[Kind(member)].Add((now, course.Ratio - ratio));
			}

			course.Ratio = ratio;
			course.At = now;
			_courses[id] = course;
		}

		for (var kind = 0; kind < _falls.Length; kind++)
		{
			var falls = _falls[kind];
			var old = 0;
			while (old < falls.Count && now - falls[old].At >= MemoryMs)
			{
				old++;
			}

			falls.RemoveRange(0, old);
			_largest[kind] = 0f;
			for (var i = 0; i < falls.Count; i++)
			{
				_largest[kind] = MathF.Max(_largest[kind], falls[i].Fall);
			}
		}

		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { IsDead: false } member)
			{
				NoteHeld(member, now);
			}
		}
	}

	/// <summary>
	/// Whether the forecast counts for <paramref name="member"/>. True as well where nothing is measured - enemies, figures outside
	/// the party, a member just seen - and after it failed in this area.
	/// </summary>
	/// <param name="member">The member.</param>
	/// <param name="instant">True for a heal that lands at the next weave: abilities have thresholds of their own (A1669).</param>
	internal static bool Count(IBattleChara member, bool instant)
	{
		if (_off || !_courses.TryGetValue(member.GameObjectId, out var course))
		{
			return true;
		}

		// Falls are seen once per sample, so up to one sample late.
		var reach = ReachMs + _interval;
		if (course.Fall - course.FallBefore < reach && Environment.TickCount64 - course.Fall < reach)
		{
			return true;
		}

		var line = instant
			? MathF.Max(Service.Config.HealthSingleAbility, Service.Config.HealthAreaAbility)
			: MathF.Max(Service.Config.HealthSingleSpell, Service.Config.HealthAreaSpell);
		return member.GetHealthRatio() - _largest[Kind(member)] <= line;
	}

	/// <summary>
	/// Watches, every frame after the party list, the members whose heal was held: one dead or near death switches the
	/// rule off in this area, so every fall counts again; one past his watch time or gone from the party is no longer
	/// watched.
	/// </summary>
	internal static void Update()
	{
		if (_held.Count == 0)
		{
			return;
		}

		var now = Environment.TickCount64;
		_done.Clear();
		foreach (var (id, until) in _held)
		{
			IBattleChara? member = null;
			var party = DataCenter.PartyMembers;
			for (var i = 0; i < party.Count; i++)
			{
				if (party[i]?.GameObjectId == id)
				{
					member = party[i];
					break;
				}
			}

			if (member != null && !_off && (member.IsDead || member.StandsNearDeath()))
			{
				_off = true;
				DefenseTrace.Line($"forecast held: {member.Name.TextValue} {(member.IsDead ? "dead" : $"at {member.GetActualHealthRatio():P0}")}"
					+ " within the reach of the heal held back; off in this area");
			}

			if (member == null || now >= until || _off)
			{
				_done.Add(id);
			}
		}

		foreach (var id in _done)
		{
			_ = _held.Remove(id);
		}
	}

	/// <summary>Forgets the members: out of a party.</summary>
	internal static void Clear()
	{
		_courses.Clear();
		_held.Clear();
		for (var kind = 0; kind < _falls.Length; kind++)
		{
			_falls[kind].Clear();
			_largest[kind] = 0f;
		}
	}

	/// <summary>A new area: what hit elsewhere, and what failed there, does not hold here.</summary>
	internal static void AreaChanged()
	{
		Clear();
		_off = false;
	}

	// How far a heal looks ahead at most: the rest of a GCD and a full one.
	private static long ReachMs => (long)TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal * 2).TotalMilliseconds;

	private static int Kind(IBattleChara member) => member.IsJobCategory(JobRole.Tank) ? 0 : 1;

	// A heal spell held: he stands at or above the single spell threshold and the forecast on every fall reads him under it. Noted
	// where the heal is the player's own to give: on himself, and on the party as a healer.
	private static void NoteHeld(IBattleChara member, long now)
	{
		var ratio = member.GetHealthRatio();
		var threshold = Service.Config.HealthSingleSpell;
		if (!Service.Config.HealAheadOfDamage || !DataCenter.InCombat || ratio < threshold
			|| (DataCenter.Role != JobRole.Healer && member.GameObjectId != Player.Object?.GameObjectId) || Count(member, false))
		{
			return;
		}

		var forecast = ratio * member.GetMeasuredSurvivingShare(false);
		if (forecast >= threshold)
		{
			return;
		}

		if (!_held.ContainsKey(member.GameObjectId))
		{
			DefenseTrace.Line($"forecast held -> {member.Name.TextValue} at {ratio:P0}, forecast {forecast:P0} after a single hit,"
				+ $" largest hit {_largest[Kind(member)]:P0}");
		}

		_held[member.GameObjectId] = now + ReachMs;
	}
}
