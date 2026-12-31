using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Where the enemies have been over the player's last GCD, so a damage area can be laid where they stay: at least one
/// has been inside it throughout that GCD, and no fewer are inside now than, of those still alive, were inside at its
/// start; and the tank has gathered the pack - no enemy out of combat in the area or, in a duty, within a tank's area
/// attack reach, none come into combat there within that GCD (concept 03, "Schadensflächen erst, wo die Gegner
/// bleiben", A350-A354).
/// </summary>
/// <remarks>
/// <para>Enemies move about inside an area without leaving it; and in a big pull not all fit into it - one pushing in
/// pushes another out and takes its place - while enemies die over time, so a plain count of the enemies inside the area
/// cannot be it. What wastes an area is the pack moving on, not
/// an enemy shifting inside it, a swap at its edge or a death. The count compares the same enemies: a swap leaves it, a
/// death leaves both sides, a pack moving on takes it down. A rule that let nobody leave was open only 14-51 % of the
/// time a big pull stayed in the model; this one 61-75 %, and it closes on a pack moving on within the GCD
/// (damage_area_model.py).</para>
/// <para>A tank stops on the way to pick up the next group with an area attack that draws enmity and,
/// since his rotation may be elsewhere just then, waits until it has gone out before he moves on. That group stood idle
/// where it was - by its track it has stayed - and the pack he brought settles around him while he waits; in the model
/// the area went out at every such stop. An enemy out of combat in the area or within the tank's reach is one he is
/// about to pick up, and a group just come into combat there is one he moves on with; laid on an idle group, the area
/// would also pull it. Out of combat is the enemy's own combat flag with no target - WrathCombo reads the same flag for
/// "Only Attack Targets Already In Combat" (not a game source). One first seen already in combat counts as just come
/// into combat: a group pulled out of the player's sight shows up that way. Only where it stands counts - in the area
/// or at a tank -, so an add wave across the room holds nothing up. An idle enemy at a tank counts only in a duty that
/// is not a field operation: there every enemy a tank stands at is about to be pulled, in the open world a passive one
/// may stand there for good. A striking dummy never moves and is left out.</para>
/// <para>The game gives no movement state for an enemy - only for the player (AgentMap) - so the track is the position
/// the client shows at each target update, a new point whenever it changes. A GCD in the area is what tells a stop from
/// a pause: a pack following its tank at run speed crosses an area of 5 y in under a second. An enemy seen for the first
/// time within that GCD has not stayed anywhere yet; one arriving does not hold the area up. Updated by the target
/// update, read there by the rotation.</para>
/// </remarks>
internal static class HostileMovement
{
	private static readonly Dictionary<ulong, List<(DateTime At, Vector3 Pos)>> _tracks = [];
	private static readonly HashSet<ulong> _present = [];
	private static readonly List<ulong> _gone = [];
	private static readonly HashSet<ulong> _outOfCombat = [];
	private static readonly Dictionary<ulong, DateTime> _cameIntoCombat = [];
	private static readonly object _gradeGate = new();
	private static LaidArea? _laid;
	private static float _tankReach;
	private static readonly Dictionary<ulong, List<(DateTime At, Vector3 Pos)>> _idleTracks = [];
	private static DateTime _idleAskedUntil;

	private static TimeSpan Window => TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal);

	/// <summary>
	/// How far a tank's area attack reaches around him: the effect range of the four tanks' first area attack, from the
	/// action sheet (5 y each in 7.5). Kept once read; a sheet not ready yet is asked again.
	/// </summary>
	private static float TankReach => _tankReach > 0f ? _tankReach : _tankReach = LongestEffectRange(
		ActionID.TotalEclipsePvE, ActionID.OverpowerPvE, ActionID.UnleashPvE, ActionID.DemonSlicePvE);

	// Where a tank stands at an enemy he is about to pull with his area attack: in a duty, not in the open world or a
	// field operation, where passive enemies stand about.
	private static bool PullsEveryEnemy => DataCenter.IsInDuty && !DataCenter.IsInFieldOperations;

	/// <summary>Takes the positions of this update's enemies, and when each came into combat.</summary>
	internal static void Update(List<IBattleChara> hostiles)
	{
		var now = DateTime.UtcNow;
		var window = Window;
		var start = now - window;
		_present.Clear();
		foreach (var enemy in hostiles)
		{
			if (enemy == null)
			{
				continue;
			}

			var id = enemy.GameObjectId;
			_ = _present.Add(id);
			var seen = _tracks.TryGetValue(id, out var track);
			if (!seen)
			{
				track = [];
				_tracks[id] = track;
			}

			Keep(track!, now, start, enemy.Position);

			if (enemy.IsDummy())
			{
				continue;
			}

			if (!enemy.IsEngaged())
			{
				_ = _outOfCombat.Add(id);
				_ = _cameIntoCombat.Remove(id);
			}
			else if (_outOfCombat.Remove(id) || !seen)
			{
				_cameIntoCombat[id] = now;
			}
		}

		_gone.Clear();
		foreach (var id in _tracks.Keys)
		{
			if (!_present.Contains(id))
			{
				_gone.Add(id);
			}
		}

		foreach (var (id, since) in _cameIntoCombat)
		{
			if (now - since >= window)
			{
				_gone.Add(id);
			}
		}

		foreach (var id in _gone)
		{
			if (!_present.Contains(id))
			{
				_ = _tracks.Remove(id);
				_ = _outOfCombat.Remove(id);
			}

			_ = _cameIntoCombat.Remove(id);
		}

		Grade(hostiles, now);
	}

	/// <summary>
	/// Takes the positions of every figure not fighting yet (<see cref="DataCenter.NotFightingYet"/>) in
	/// <paramref name="figures"/> - all targetable ones, since an engage setting leaves such enemies out of the hostile list
	/// while an area hits them all the same. Kept only while <see cref="IdleArrival"/> has been asked within the last GCD,
	/// so no job pays for it that has nothing placed (concept 03, A1055).
	/// </summary>
	internal static void TrackIdle(List<IBattleChara> figures)
	{
		var now = DateTime.UtcNow;
		if (now > _idleAskedUntil)
		{
			_idleTracks.Clear();
			return;
		}

		var start = now - Window;
		_present.Clear();
		foreach (var figure in figures)
		{
			if (figure == null || figure.IsDead || !DataCenter.NotFightingYet(figure) || !figure.IsEnemy())
			{
				continue;
			}

			var id = figure.GameObjectId;
			_ = _present.Add(id);
			if (!_idleTracks.TryGetValue(id, out var track))
			{
				track = [];
				_idleTracks[id] = track;
			}

			Keep(track, now, start, figure.Position);
		}

		_gone.Clear();
		foreach (var id in _idleTracks.Keys)
		{
			if (!_present.Contains(id))
			{
				_gone.Add(id);
			}
		}

		foreach (var id in _gone)
		{
			_ = _idleTracks.Remove(id);
		}
	}

	/// <summary>
	/// Seconds until the first enemy not fighting yet that hitting would pull (<see cref="DataCenter.PullsIfHit"/>, as an
	/// action that also heals with <paramref name="healsToo"/>) reaches the edge of the area of <paramref name="radius"/>
	/// around <paramref name="centre"/>, at the rate it has closed in on it over the last GCD; <see cref="float.MaxValue"/>
	/// when none outside is closing in. <paramref name="inside"/>: one such enemy is inside the area now, its hitbox within
	/// the radius as the game's area check has it. <paramref name="gap"/>: how far the first one still is from the edge.
	/// Keeps the figures' track for one more GCD (concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen", A1055).
	/// </summary>
	internal static float IdleArrival(Vector3 centre, float radius, bool healsToo, out bool inside, out float gap)
	{
		var now = DateTime.UtcNow;
		var window = Window;
		_idleAskedUntil = now + window;
		inside = false;
		gap = float.MaxValue;
		var first = float.MaxValue;
		foreach (var (id, track) in _idleTracks)
		{
			if (track.Count == 0 || Svc.Objects.SearchById(id) is not IBattleChara enemy || enemy.IsDead
				|| !DataCenter.PullsIfHit(enemy, healsToo))
			{
				continue;
			}

			var hitbox = enemy.HitboxRadius;
			var gapNow = Vector3.Distance(centre, enemy.Position) - hitbox - radius;
			if (gapNow <= 0f)
			{
				inside = true;
				continue;
			}

			// The position held at the start of the GCD was held until its next point: from then on, not from when the
			// enemy first stood there, or a long stop would dilute the rate of the walk after it.
			var (at, pos) = track[0];
			var since = at > now - window ? at : now - window;
			var span = (float)(now - since).TotalSeconds;
			var closed = Vector3.Distance(centre, pos) - hitbox - radius - gapNow;
			if (span <= 0f || closed <= 0f)
			{
				continue;
			}

			var seconds = gapNow / (closed / span);
			if (seconds < first)
			{
				first = seconds;
				gap = gapNow;
			}
		}

		return first;
	}

	/// <summary>
	/// Whether an enemy not fighting yet that is inside the area now, as <see cref="IdleArrival"/> counts it, stood outside
	/// it a GCD ago and came closer in both halves of that GCD: the approach the rule is there to see, unlike one that set
	/// off at the edge or appeared inside. <paramref name="walked"/>: how much closer it came in that GCD (A1441).
	/// </summary>
	internal static bool IdleWalkedIn(Vector3 centre, float radius, bool healsToo, out float walked)
	{
		var now = DateTime.UtcNow;
		var start = now - Window;
		var middle = start + (now - start).Divide(2);
		foreach (var (id, track) in _idleTracks)
		{
			if (track.Count == 0 || track[0].At > start || Svc.Objects.SearchById(id) is not IBattleChara enemy || enemy.IsDead
				|| !DataCenter.PullsIfHit(enemy, healsToo))
			{
				continue;
			}

			var edge = radius + enemy.HitboxRadius;
			var last = Vector3.Distance(centre, enemy.Position);
			var first = Vector3.Distance(centre, PositionAt(track, start));
			var half = Vector3.Distance(centre, PositionAt(track, middle));
			if (last <= edge && first > edge && first > half && half > last)
			{
				walked = first - last;
				return true;
			}
		}

		walked = 0f;
		return false;
	}

	// Where the figure stood at a moment its track covers: a point holds until the next one.
	private static Vector3 PositionAt(List<(DateTime At, Vector3 Pos)> track, DateTime moment)
	{
		var pos = track[0].Pos;
		foreach (var (at, stood) in track)
		{
			if (at > moment)
			{
				break;
			}

			pos = stood;
		}

		return pos;
	}

	/// <summary>Forgets every enemy, when there are none; an area still being graded is written as it stands.</summary>
	internal static void Clear()
	{
		_tracks.Clear();
		_idleTracks.Clear();
		_outOfCombat.Clear();
		_cameIntoCombat.Clear();
		lock (_gradeGate)
		{
			Finish();
		}
	}

	/// <summary>
	/// Whether an area of <paramref name="radius"/> around <paramref name="centre"/> holds its enemies: at least one of
	/// <paramref name="hostiles"/> - the living ones - has been inside it throughout the last GCD, and no fewer are inside
	/// it now than were inside at the start of that GCD; no enemy out of combat is inside it or, in a duty, within a party
	/// tank's area attack reach, and none inside it or at a tank came into combat within that GCD. Inside is the enemy's
	/// hitbox within the radius, as the game's area check has it.
	/// </summary>
	internal static bool AreaHolds(Vector3 centre, float radius, List<IBattleChara> hostiles)
	{
		var now = DateTime.UtcNow;
		var start = now - Window;
		var pullsEveryEnemy = PullsEveryEnemy;
		var stayed = false;
		var atStart = 0;
		var insideNow = 0;
		foreach (var enemy in hostiles)
		{
			if (enemy == null || enemy.IsDead)
			{
				continue;
			}

			var id = enemy.GameObjectId;
			var hitbox = enemy.HitboxRadius;
			var inNow = Inside(enemy.Position, centre, radius, hitbox);
			if (_outOfCombat.Contains(id) ? inNow || (pullsEveryEnemy && NearTank(enemy.Position, hitbox))
				: _cameIntoCombat.ContainsKey(id) && (inNow || NearTank(enemy.Position, hitbox)))
			{
				return false;
			}

			if (!_tracks.TryGetValue(id, out var track) || track.Count == 0)
			{
				continue;
			}

			var known = track[0].At <= start;
			var alwaysInside = known;
			foreach (var (_, pos) in track)
			{
				alwaysInside &= Inside(pos, centre, radius, hitbox);
			}

			// The position held at the start of the GCD is the first of the track when it began before it.
			if (known && Inside(track[0].Pos, centre, radius, hitbox))
			{
				atStart++;
			}

			if (inNow)
			{
				insideNow++;
			}

			stayed |= alwaysInside && inNow;
		}

		return stayed && insideNow >= atStart;
	}

	/// <summary>
	/// An area the player laid: <paramref name="name"/>, <paramref name="radius"/> around <paramref name="centre"/> for
	/// <paramref name="duration"/> seconds. Graded over its duration and written to the defence trace: how long enemies
	/// were in it, and how long the enemies it was laid on were alive outside it - a pack that moved on. Called by the
	/// effect handler.
	/// </summary>
	/// <remarks>
	/// The measure for a rule whose answer falls in play. It does not steer the rule: learning the wait from areas left
	/// behind would need a bound on how long a stay still counts as a pause - an area that worked for 10 s is hardly
	/// wasted, but 10 s of waiting at every stop would cost much - and that bound has no source (A353).
	/// </remarks>
	internal static void AreaLaid(string name, Vector3 centre, float radius, float duration, List<IBattleChara> hostiles)
	{
		lock (_gradeGate)
		{
			Finish();
			if (duration <= 0f)
			{
				return;
			}

			var now = DateTime.UtcNow;
			var laid = new LaidArea(name, centre, radius, duration, now);
			foreach (var enemy in hostiles)
			{
				if (enemy != null && !enemy.IsDead && Inside(enemy.Position, centre, radius, enemy.HitboxRadius))
				{
					_ = laid.LaidOn.Add(enemy.GameObjectId);
				}
			}

			_laid = laid;
		}
	}

	/// <summary>
	/// Adds the time since the last look to the player's laid area, as held while an enemy is in it or as left while
	/// those it was laid on live outside it, and reports it when it ends. After a gap longer than a GCD the area is
	/// dropped ungraded.
	/// </summary>
	private static void Grade(List<IBattleChara> hostiles, DateTime now)
	{
		lock (_gradeGate)
		{
			if (_laid is not { } laid)
			{
				return;
			}

			var until = now < laid.Ends ? now : laid.Ends;
			var step = until - laid.Seen;

			// Not watched in between (RSR off): one look cannot stand for that stretch, so the area goes ungraded.
			if (step > Window)
			{
				_laid = null;
				return;
			}

			if (step > TimeSpan.Zero)
			{
				var anyInside = false;
				var laidOnAlive = false;
				foreach (var enemy in hostiles)
				{
					if (enemy == null || enemy.IsDead)
					{
						continue;
					}

					anyInside |= Inside(enemy.Position, laid.Centre, laid.Radius, enemy.HitboxRadius);
					laidOnAlive |= laid.LaidOn.Contains(enemy.GameObjectId);
				}

				if (anyInside)
				{
					laid.Held += step.TotalSeconds;
				}
				else if (laidOnAlive)
				{
					laid.Left += step.TotalSeconds;
				}

				laid.Seen = until;
			}

			if (now >= laid.Ends)
			{
				Finish();
			}
		}
	}

	// Under _gradeGate.
	/// <summary>
	/// Ends the watch on the laid area and traces how many seconds enemies were in it and how many they were alive
	/// outside it; does nothing without one.
	/// </summary>
	private static void Finish()
	{
		if (_laid is not { } laid)
		{
			return;
		}

		_laid = null;
		DefenseTrace.Line($"damage area {laid.Name} ({laid.Duration:F0} s, on {laid.LaidOn.Count}): enemies in it "
			+ $"{laid.Held:F1} s, the ones it was laid on alive outside it {laid.Left:F1} s"
			+ (Service.Config.DamageAreasWhereEnemiesStay ? string.Empty : " (rule off)"));
	}

	// A new point whenever the position changes; the last position held before the window began stays: it is where the
	// enemy stood at its start.
	private static void Keep(List<(DateTime At, Vector3 Pos)> track, DateTime now, DateTime start, Vector3 at)
	{
		if (track.Count == 0 || track[^1].Pos != at)
		{
			track.Add((now, at));
		}

		var keepFrom = 0;
		while (keepFrom + 1 < track.Count && track[keepFrom + 1].At <= start)
		{
			keepFrom++;
		}

		if (keepFrom > 0)
		{
			track.RemoveRange(0, keepFrom);
		}
	}

	/// <summary>
	/// True when the position, with the enemy's hitbox radius, is within reach of a living tank of the party.
	/// </summary>
	private static bool NearTank(Vector3 pos, float hitbox)
	{
		var reach = TankReach;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && !member.IsDead && member.IsJobCategory(JobRole.Tank)
				&& Inside(pos, member.Position, reach, hitbox))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Returns the largest effect range in yalms among the actions, from the sheet; 0 when none is found.
	/// </summary>
	private static float LongestEffectRange(params ActionID[] actions)
	{
		var sheet = Service.GetSheet<Lumina.Excel.Sheets.Action>();
		float longest = 0;
		foreach (var action in actions)
		{
			if (sheet.TryGetRow((uint)action, out var row))
			{
				longest = Math.Max(longest, row.EffectRange);
			}
		}

		return longest;
	}

	private static bool Inside(Vector3 pos, Vector3 centre, float radius, float hitbox)
		=> Vector3.Distance(centre, pos) - hitbox <= radius;

	/// <summary>
	/// A damage area the player laid, with its place, size and duration, the enemies it was laid on and the seconds
	/// measured so far with enemies in it and with those enemies outside it.
	/// </summary>
	private sealed class LaidArea(string name, Vector3 centre, float radius, float duration, DateTime at)
	{
		public string Name { get; } = name;
		public Vector3 Centre { get; } = centre;
		public float Radius { get; } = radius;
		public float Duration { get; } = duration;
		public DateTime Ends { get; } = at.AddSeconds(duration);
		public HashSet<ulong> LaidOn { get; } = [];
		public DateTime Seen { get; set; } = at;
		public double Held { get; set; }
		public double Left { get; set; }
	}
}
