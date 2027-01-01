using ECommons.DalamudServices;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Learns which tankbuster markers are not tankbusters (concept 09, "Tankbuster-Marker: Erkennung und Negativliste"): a
/// negative list built in play once a marker is falsified as a tankbuster after the fact, stored safely.
/// </summary>
/// <remarks>
/// <para>Every marker that the tankbuster paths catch on a party member opens a watch, for the area and boss it appears at:
/// one path serves many fights (DataCenter.TankbusterMarkerKey, A338). An enemy action
/// that reaches the marked member - damage of any amount, blocked, parried or swallowed by a barrier,
/// or a hit turned away by invulnerability or evasion; auto-attacks excluded - confirms it. A watch that closes without such a hit falsifies the path, and it goes on
/// the list; the recognition (DataCenter.UpdateTankbusterTargets, IsTankbusterVfxOn) then ignores it, and with it
/// every reader of the two.</para>
///
/// <para>The watch keeps running for listed paths: a later hit after the same marker takes the path off
/// the list again. A wrong entry therefore costs one missed mitigation, on the next occurrence, and
/// then corrects itself. That is the reason a single observation is enough where no hit has followed the marker in the
/// area yet. Where one has, the first miss is only noted and a second in a row lists it (A1322): in 29 recordings 5 of 497
/// markers brought no hit while the enemy lived, all of paths that usually bring one.</para>
///
/// <para>When a watch closes: once the marker has left the VFX queue - the queue decides how long a
/// marker counts as announcing a hit, and the decision reads the same queue - and every enemy cast that
/// ran while the marker stood has ended, plus one GCD for the hit to arrive. Both errors lean
/// the safe way: a window that is too long lets other damage confirm a marker, so it stays a
/// tankbuster, as before. A confirmed watch stays until its marker has left the queue, so the same marker
/// does not open a second one (A340).</para>
///
/// <para>Inconclusive, and dropped without a verdict: the marked member dead or gone when the window
/// closes, the fight ending first, and an enemy of the marker's moment dead or no longer targetable: its hit did not come
/// because it fell, which says nothing about the marker (A1632; 32 of the 39 markers without a hit).</para>
///
/// <para>Detection and decision are kept apart: this records what the fight showed; the readers of the
/// list decide what to do about it.</para>
/// </remarks>
internal static partial class TankbusterMarkerWatch
{
	/// <summary>
	/// A tankbuster marker seen on a party member and followed until its hit comes or stays out: who, marker path,
	/// when, the enemies then, the end of running casts, and what hit after which delay.
	/// </summary>
	private sealed class Watch
	{
		public required ulong Target { get; init; }
		public required string Path { get; init; }

		// The list entry: the area the marker appeared in, its path and the boss then (DataCenter.TankbusterMarkerKey).
		public required string Key { get; init; }
		public required DateTime Seen { get; init; }

		// The attackable enemies of that moment; which of them set the marker the effect does not say.
		public required ulong[] Enemies { get; init; }

		// The seconds the marker's own path names until its hit, zero where it names none.
		public required float Named { get; init; }
		public required DateTime CastEnds { get; set; }
		public DateTime? LeftQueue { get; set; }
		public bool Hit { get; set; }

		// The hit has taken the path off the list; later hits are no longer this marker's.
		public bool Confirmed { get; set; }

		// The first hit that is not a party-wide action, and its time after the marker: what the marker announced.
		public uint HitAction { get; set; }
		public float HitDelay { get; set; }
	}

	private static readonly List<Watch> _open = [];

	/// <summary>
	/// Opens watches for new markers and settles the ones whose window has closed. Called once per
	/// framework cycle, on the game thread.
	/// </summary>
	public static void Update()
	{
		if (!DataCenter.InCombat)
		{
			_open.Clear();
			return;
		}

		var now = DateTime.UtcNow;
		var queue = DataCenter.VfxDataQueue;

		foreach (var vfx in queue)
		{
			if (string.IsNullOrEmpty(vfx.Path) || !DataCenter.IsTankbusterMarkerPath(vfx.Path) || IsWatched(vfx))
			{
				continue;
			}

			if (Svc.Objects.SearchById(vfx.ObjectId) is not IBattleChara target || !target.IsParty())
			{
				continue;
			}

			_open.Add(new Watch
			{
				Target = vfx.ObjectId,
				Path = vfx.Path.ToLowerInvariant(),
				Key = DataCenter.TankbusterMarkerKey(vfx.Path),
				Seen = vfx.Time,
				Enemies = EnemiesNow(),
				Named = NamedSeconds(vfx.Path),
				CastEnds = now + TimeSpan.FromSeconds(LongestEnemyCastRemaining()),
			});
		}

		var gcd = TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal);
		var changed = false;
		var learned = false;
		for (var i = _open.Count - 1; i >= 0; i--)
		{
			var watch = _open[i];

			if (watch.Hit)
			{
				if (!watch.Confirmed)
				{
					changed |= OtherConfiguration.TankbusterMarkerWithoutHit.Remove(watch.Key);
					changed |= OtherConfiguration.TankbusterMarkerWithoutHitGame.Remove(watch.Key);
					learned |= Learn(watch);
					watch.Confirmed = true;
				}

				// Kept until its marker has left the queue. Dropped at once, the same marker - still in the queue,
				// as most hits come before its five seconds are up - opened a new watch on the next cycle, no second
				// hit confirmed that one, and the path went on the list after the tankbuster that had just confirmed
				// it: every other time the marker came, it was taken for no tankbuster (trace of 23.10.2026, A340).
				if (!InQueue(queue, watch))
				{
					_open.RemoveAt(i);
				}

				continue;
			}

			// A cast that begins while the marker still stands belongs to it as much as one already
			// running when it appeared - an eight-second lock-on is often followed by its cast, and a
			// window fixed at the marker's first frame closed before that hit (re-audit of A189).
			if (watch.LeftQueue == null)
			{
				var castEnds = now + TimeSpan.FromSeconds(LongestEnemyCastRemaining());
				if (castEnds > watch.CastEnds)
				{
					watch.CastEnds = castEnds;
				}

				if (!InQueue(queue, watch))
				{
					watch.LeftQueue = now;
				}
			}

			if (watch.LeftQueue is not { } left)
			{
				continue;
			}

			var closes = (left > watch.CastEnds ? left : watch.CastEnds) + gcd;
			if (now < closes)
			{
				continue;
			}

			_open.RemoveAt(i);
			if (Svc.Objects.SearchById(watch.Target) is IBattleChara target && !target.IsDead && target.IsParty()
				&& AllStillStand(watch.Enemies))
			{
				// A marker a hit has followed here before: the first miss is noted, the second in a row lists it (A1322).
				if (DataCenter.TryGetMarkerHit(watch.Key, out var before) && !before.Missed)
				{
					before.Missed = true;
					learned = true;
					DefenseTrace.Line($"tankbuster marker {watch.Key}: no hit this time, still taken for one");
					continue;
				}

				changed |= OtherConfiguration.TankbusterMarkerWithoutHit.Add(watch.Key);
				// Stage 4a (concept 13): locked in the version that saw it; unread, it stays taken over and does not hold.
				if (OtherConfiguration.GameVersion is { } game
					&& (!OtherConfiguration.TankbusterMarkerWithoutHitGame.TryGetValue(watch.Key, out var seen) || seen != game))
				{
					OtherConfiguration.TankbusterMarkerWithoutHitGame[watch.Key] = game;
					changed = true;
				}
			}
		}

		if (changed)
		{
			_ = OtherConfiguration.SaveTankbusterMarkerWithoutHit();
		}

		if (learned)
		{
			_ = OtherConfiguration.SaveTankbusterMarkerHits();
		}
	}

	// What hit after the marker, for the tank plan to meet the marker when no cast comes with it (concept 09, A340). The
	// store keeps the entry: another action replaces it, the same one keeps the shorter time, so a defence timed by it comes
	// early rather than late, and a new game version that lays the hit steadily later refutes it (concept 13, "Stufe 6").
	private static bool Learn(Watch watch)
	{
		if (watch.HitAction == 0)
		{
			// Only a party-wide action hit: nothing to learn from it, yet the marker did not miss twice in a row (A1322, A1563).
			if (!DataCenter.TryGetMarkerHit(watch.Key, out var known) || !known.Missed)
			{
				return false;
			}

			known.Missed = false;
			return true;
		}

		var changed = OtherConfiguration.MeasureMarkerHit(watch.Key, watch.HitAction, watch.HitDelay, out var refuted);
		if (refuted != null)
		{
			DefenseTrace.Line(refuted);
		}

		return changed;
	}

	// The seconds in a marker's path: "tank_lockonae_6m_8s_01x", "tank_laser_7sec_lockon01p", "tank_lockon04_7sk1",
	// "sharelaser2tank5sec_c0k1". A radius ("6m") is none.
	[System.Text.RegularExpressions.GeneratedRegex(@"(?<=[a-z_])(?<seconds>\d{1,2})s(?:ec|k\d|_)", System.Text.RegularExpressions.RegexOptions.IgnoreCase)]
	private static partial System.Text.RegularExpressions.Regex SecondsInPath();

	/// <summary>Returns the seconds a marker's effect path names until its hit; 0 when it names none.</summary>
	private static float NamedSeconds(string path)
		=> SecondsInPath().Match(path) is { Success: true } match
			&& float.TryParse(match.Groups["seconds"].Value, System.Globalization.CultureInfo.InvariantCulture, out var seconds)
			? seconds
			: 0f;

	/// <summary>
	/// Whether a tankbuster marker on a party member still announces its hit after <paramref name="usual"/> seconds, the time
	/// any marker is kept: until the hit has come, at most until one GCD past the longest of that time, the seconds its path
	/// names and the longest delay measured after it in this area (concept 09, "Wie lange ein Marker gilt", A1321: 226 of 483
	/// hits after such markers came later than five seconds). The queue keeps it that long, so recognition, plan, help and
	/// watch all see it.
	/// </summary>
	public static bool StillDue(VfxNewData vfx, double usual)
	{
		foreach (var watch in _open)
		{
			if (!IsOf(watch, vfx))
			{
				continue;
			}

			var until = Math.Max(usual, watch.Named);
			if (DataCenter.TryGetMarkerHit(watch.Key, out var hit))
			{
				until = Math.Max(until, hit.Latest);
			}

			return !watch.Hit && vfx.TimeDuration.TotalSeconds <= until + DataCenter.DefaultGCDTotal;
		}

		return false;
	}

	private static bool IsOf(Watch watch, VfxNewData vfx)
		=> watch.Target == vfx.ObjectId && watch.Seen == vfx.Time
			&& string.Equals(watch.Path, vfx.Path, StringComparison.OrdinalIgnoreCase);

	// The entry the marker's watch was opened under - the boss of that moment -, else the one it would open now.
	private static string KeyOf(VfxNewData vfx)
	{
		foreach (var watch in _open)
		{
			if (IsOf(watch, vfx))
			{
				return watch.Key;
			}
		}

		return DataCenter.TankbusterMarkerKey(vfx.Path);
	}

	/// <summary>
	/// True when the hit announced by this marker has arrived; false when it has not or the marker is not watched.
	/// </summary>
	private static bool HasLanded(VfxNewData vfx)
	{
		foreach (var watch in _open)
		{
			if (IsOf(watch, vfx))
			{
				return watch.Hit;
			}
		}

		return false;
	}

	/// <summary>
	/// The hit learned for a tankbuster marker standing on <paramref name="objectId"/> (not on the list of markers without
	/// a hit), with the seconds left until it by the shortest learned time - the marker whose hit comes first when several
	/// stand. From then until the longest learned time none are left: the hit is due any moment (A1321). None once it landed.
	/// For the tank plan when no cast comes with the marker (concept 09, A340); wait: the seconds after that in which the
	/// hit can still come, where its delay scatters.
	/// </summary>
	public static bool LearnedHitOn(ulong objectId, out uint actionId, out float remaining, out float delay, out float wait)
	{
		actionId = 0;
		remaining = float.MaxValue;
		delay = 0f;
		wait = 0f;
		var queue = DataCenter.VfxDataQueue;
		if (queue == null || queue.IsEmpty)
		{
			return false;
		}

		var now = DateTime.UtcNow;
		foreach (var vfx in queue)
		{
			if (vfx.ObjectId != objectId || string.IsNullOrEmpty(vfx.Path) || !DataCenter.IsTankbusterMarkerPath(vfx.Path))
			{
				continue;
			}

			var key = KeyOf(vfx);
			if (DataCenter.MarkerLockHolds(key) || !DataCenter.TryGetMarkerHit(key, out var hit))
			{
				continue;
			}

			var stood = (float)(now - vfx.Time).TotalSeconds;
			if (stood > hit.Latest || HasLanded(vfx))
			{
				continue;
			}

			var left = Math.Max(0f, hit.Delay - stood);
			if (left < remaining)
			{
				actionId = hit.ActionId;
				remaining = left;
				delay = hit.Delay;
				wait = Math.Max(0f, hit.Delay + hit.Scatter - stood - left);
			}
		}

		return actionId != 0;
	}

	/// <summary>
	/// An enemy action that is not an auto-attack damaged <paramref name="targetId"/>. Called from the
	/// effect handler, on the game thread. Returns whether a marker on that member stood for the hit
	/// that is not on the learned list of markers without one - the hit was a tankbuster on them. A party-wide
	/// action (<paramref name="partyWide"/>) still confirms the marker but is not learned as what it announced.
	/// </summary>
	public static bool RecordHit(ulong targetId, uint actionId, bool partyWide)
	{
		var marked = false;
		foreach (var watch in _open)
		{
			if (watch.Target == targetId && !watch.Confirmed)
			{
				watch.Hit = true;
				marked |= !DataCenter.MarkerLockHolds(watch.Key);
				if (!partyWide && watch.HitAction == 0)
				{
					watch.HitAction = actionId;
					watch.HitDelay = (float)(DateTime.UtcNow - watch.Seen).TotalSeconds;
				}
			}
		}

		return marked;
	}

	/// <summary>
	/// The first hit after a marker on <paramref name="targetId"/>, <paramref name="hitId"/>, counts in the tankbuster table
	/// under <paramref name="key"/> - the id of the cast it landed from (A454): learned as that, so the plan for a marker
	/// with no cast reads the whole series the table keeps there. Called from the effect handler, on the game thread.
	/// </summary>
	public static void LearnAs(ulong targetId, uint hitId, uint key)
	{
		foreach (var watch in _open)
		{
			if (watch.Target == targetId && !watch.Confirmed && watch.HitAction == hitId)
			{
				watch.HitAction = key;
			}
		}
	}

	/// <summary>True when this marker already has an open watch.</summary>
	private static bool IsWatched(VfxNewData vfx)
	{
		foreach (var watch in _open)
		{
			if (IsOf(watch, vfx))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>True when the watch's marker is still in the queue of effects given.</summary>
	private static bool InQueue(IEnumerable<VfxNewData> queue, Watch watch)
	{
		foreach (var vfx in queue)
		{
			if (IsOf(watch, vfx))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The object ids of all living enemies at this moment, those RSR may not attack included: each may be the one that strikes (A1870).</summary>
	private static ulong[] EnemiesNow()
	{
		var enemies = DataCenter.LivingEnemies;
		var ids = new ulong[enemies.Count];
		for (var i = 0; i < ids.Length; i++)
		{
			ids[i] = enemies[i].GameObjectId;
		}

		return ids;
	}

	/// <summary>
	/// True when every one of these enemies still exists, lives and can be targeted; true for an empty list.
	/// </summary>
	private static bool AllStillStand(ulong[] enemies)
	{
		foreach (var id in enemies)
		{
			if (Svc.Objects.SearchById(id) is not IBattleChara { IsDead: false, IsTargetable: true })
			{
				return false;
			}
		}

		return true;
	}

	// Every casting figure of the enemy side: a helper often casts the hit a marker announces (A334), or a boss no attack may
	// hit for a phase (A1846), and read from the hostile list alone the window closes one GCD after the marker left the queue,
	// before such a hit.
	private static float LongestEnemyCastRemaining()
	{
		var longest = 0f;
		foreach (var hostile in DataCenter.CastingEnemies)
		{
			if (hostile != null && hostile.IsValid() && hostile.IsCasting)
			{
				var remaining = hostile.TotalCastTime - hostile.CurrentCastTime;
				if (remaining > longest)
				{
					longest = remaining;
				}
			}
		}

		return longest;
	}
}
