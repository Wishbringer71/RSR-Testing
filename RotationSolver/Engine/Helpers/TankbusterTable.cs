using ECommons.DalamudServices;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Learns what each tankbuster does unmitigated - all hits of one cast on one tank and their span - and forecasts its
/// share on a target now. Hits are scaled back by the mitigation that stood; unrated mitigation leaves the figure too
/// low, never too high. Casts aimed at non-tanks go to a table of their own. Detection only: readers decide.
/// </summary>
internal static class TankbusterTable
{
	/// <summary>
	/// True when the action is a raidwide for everything that protects a tank: it is on the area list and no stored landing
	/// hit tanks alone while another member stood in its reach (<see cref="TankbusterReading.TankOnly"/>). The file keeps
	/// raidwides stored earlier as a marker's tankbuster; prediction and recognition pass over them through this.
	/// </summary>
	internal static bool IsPartyWide(uint actionId)
	{
		if (!IsListedArea(actionId))
		{
			return false;
		}

		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			return !(OtherConfiguration.TankbusterPotential.TryGetValue(actionId, out var reading) && reading.TankOnly);
		}
	}

	/// <summary>Whether the action is on the area list, whatever has been seen of it since.</summary>
	private static bool IsListedArea(uint actionId) => OtherConfiguration.HostileCastingArea.Contains(actionId);

	// When a listed action last hit a member who is no tank: a raidwide laid on each member by a caster of its own lands in
	// one packet per member, and the tank's alone is then no hit on the tank only (concept 13, "Kein Raidwide").
	private static readonly Dictionary<uint, DateTime> _listedOnOthers = [];

	// The listed action whose landing, now being read, hit tanks alone; 0 for any other.
	private static uint _onTanksAlone;

	/// <summary>
	/// Whether this landing of a listed action hit tanks alone while another living, vulnerable party member stood in its
	/// reach, and no packet of the same action hit a non-tank within a global cooldown: it is then a tankbuster for the
	/// tank's readers. A later packet on a non-tank takes the series back. Reach ignores shape and direction, because the
	/// cone that passes the party is the very case (concept 13, "Kein Raidwide").
	/// </summary>
	internal static bool LandedOnTanksAlone(Lumina.Excel.Sheets.Action hit, IBattleChara source, HashSet<ulong> struck)
	{
		_onTanksAlone = 0;
		if (struck.Count == 0 || !IsListedArea(hit.RowId))
		{
			return false;
		}

		var now = DateTime.UtcNow;
		IBattleChara? tank = null;
		foreach (var id in struck)
		{
			if (Svc.Objects.SearchById(id) is not IBattleChara member || !member.IsJobCategory(JobRole.Tank))
			{
				_listedOnOthers[hit.RowId] = now;
				foreach (var series in _series)
				{
					if (series.TankOnly && series.Hit == hit.RowId && series.Open(now))
					{
						series.Spoiled ??= "the listed action hit another member too";
					}
				}

				return false;
			}

			tank = member;
		}

		if (_listedOnOthers.TryGetValue(hit.RowId, out var others) && (now - others).TotalSeconds <= LeastSeriesWindow)
		{
			return false;
		}

		var fromTarget = hit.Range > 0 && !hit.CanTargetSelf && hit.EffectRange > 0;
		var centre = fromTarget ? tank! : source;
		var reach = (hit.EffectRange > 0 ? hit.EffectRange : Math.Max(0, (int)hit.Range)) + (fromTarget ? 0f : source.HitboxRadius);
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || member.IsDead || struck.Contains(member.GameObjectId) || member.InvulnerableThrough(0f))
			{
				continue;
			}

			var dx = member.Position.X - centre.Position.X;
			var dz = member.Position.Z - centre.Position.Z;
			if (MathF.Sqrt((dx * dx) + (dz * dz)) - member.HitboxRadius <= reach)
			{
				_onTanksAlone = hit.RowId;
				return true;
			}
		}

		return false;
	}

	// A cast followed so its hits can be told as its landing (A454): who cast what at whom - a player, or none -, its name
	// and attack type, when its bar ends, the time a further hit may follow the previous one, and how the plan takes it
	// now. A new cast of the same action by the same caster - its elapsed time went back - is a new instance; the old one
	// keeps its hits until its window has passed.
	private sealed class FollowedCast
	{
		public required ulong Caster { get; init; }
		public required uint Action { get; init; }
		public required string Name { get; init; }
		public required uint AttackType { get; init; }
		public required ulong TargetId { get; init; }
		public required float Window { get; init; }
		public DateTime EndsAt { get; set; }
		public float Elapsed { get; set; }
		public DateTime LastHit { get; set; }

		// Listed or measured: the plan takes it for a tankbuster as it is.
		public required bool Tankbuster { get; init; }

		// Taken for one only by the fallback of DataCenter.IsHostileCastingTank: cast at its own target, a tank (A452). Set
		// once the fallback takes it in the cast's run: it asks within the flag's landing window, and read only when the
		// cast was first seen, a cast then longer than two GCDs was never taken (A540).
		public bool Aimed { get; set; }

		// Aimed at a tank when first seen: the only target the fallback above takes.
		public required bool AtTank { get; init; }

		// Cast at a player who is no tank: learned in the table of aimed hits (A540). A helper's cast counts: the target is
		// named by the cast itself, not read from whom the caster attacks - in M4 each Cell Explosion came from its own
		// untargetable copy of the boss, one per player.
		public required bool AtNonTank { get; init; }

		public bool Open(DateTime now) => now <= (LastHit > EndsAt ? LastHit : EndsAt).AddSeconds(Window);
	}

	// The hits one cast lands on one tank in a row (A454): the id the reading is kept under, the name a further hit carries,
	// the cast or the first hit's source it continues from, until when, their unmitigated sum, whether the first came under
	// a vulnerability the tank carried, whether every hit so far came only through a cast at its own target, and why it may
	// not be stored - a hit that made it unfit (Spoiled) or one that did no damage (Incomplete). Stored when it ends.
	private sealed class Series
	{
		public required ulong TargetId { get; init; }
		public required string TargetName { get; init; }
		public required uint Key { get; init; }

		// The first hit's own id, and whether it is a listed area action that hit tanks alone (LandedOnTanksAlone).
		public required uint Hit { get; init; }
		public required bool TankOnly { get; init; }
		public required string Name { get; init; }
		public required FollowedCast? Cast { get; init; }
		public required ulong SourceId { get; init; }
		public required float Window { get; init; }
		public required bool Vulnerable { get; init; }
		public required DateTime First { get; init; }
		public long FirstFrame { get; } = DataCenter.Frame;
		public DateTime Last { get; set; }
		public float Sum { get; set; }
		public int Hits { get; set; }
		public bool AimedOnly { get; set; }
		public string? Spoiled { get; set; }
		public bool Incomplete { get; set; }

		// A hit of it was blocked or parried: it took less than the cast does (concept 13, rule 2).
		public bool Softened { get; set; }

		// Hits whose absorbed part is still to be known: stored only after them (A1281).
		public int Waiting { get; set; }

		// On a member who is no tank: stored in the table of aimed hits, not here (A540).
		public required bool NonTank { get; init; }

		// How large the struck job's HP pool is against the one the aimed hits are stored for (HpPool).
		public required float Pool { get; init; }

		public bool Open(DateTime now) => now <= Last.AddSeconds(Window);
	}

	// Which mitigation the forecast lays on against an attack type (MitigationFactor), and how well a followed cast
	// explains a hit: its own id before its name, the hitter's own cast before another's.
	/// <summary>
	/// Sorts an attack type into physical, magical or any other kind. Used to keep a hit from being explained by a cast
	/// of a different definite kind, since the forecast lays mitigation on by the cast's kind.
	/// </summary>
	private enum DamageKind
	{
		Other,
		Physical,
		Magical,
	}

	private enum Match
	{
		OwnId,
		OwnName,
		OtherId,
		OtherName,
		None,
	}

	private static readonly List<FollowedCast> _casts = [];
	private static readonly List<Series> _series = [];
	private static readonly Dictionary<uint, string> _names = [];

	/// <summary>
	/// Follows every cast of the enemies the cast recognition reads (<see cref="DataCenter.AreaCasters"/>) but a raidwide's,
	/// so a hit can be told as the landing of its cast - under the cast's own id, or under another row of its name, from
	/// the caster or from a helper (concept 13, "Ein Tankbuster ist der Cast samt seiner Treffer", A454). Notes how the
	/// plan takes each: listed or measured, or only by the fallback of <see cref="DataCenter.IsHostileCastingTank"/> - a
	/// targetable enemy, not a helper, casting at its own target, a tank, uninterruptibly and for longer than a GCD. Neither
	/// list nor marker names those, so their hits went unmeasured, and plan and invulnerability never took a lethal one: it
	/// killed at every repeat (A452). Stores the series that have ended. With every
	/// target update, for every role - the table learns from every tank it sees hit; with RSR off and no auto-on, the
	/// targets are not updated, nothing is followed, and a series is stored when the next hit comes in.
	/// </summary>
	internal static void UpdateCasts()
	{
		var casters = DataCenter.AreaCasters;
		if (!DataCenter.InCombat || casters == null)
		{
			ClearCasts();
			return;
		}

		var now = DateTime.UtcNow;
		var least = LeastSeriesWindow;
		for (var i = 0; i < casters.Count; i++)
		{
			var h = casters[i];
			if (h == null || !h.IsCasting || IsPartyWide(h.CastActionId))
			{
				continue;
			}

			var cast = LatestCast(h.GameObjectId, h.CastActionId);
			if (cast == null || h.CurrentCastTime < cast.Elapsed)
			{
				// How the plan takes it, read once for the instance: its aim is fixed when the cast begins.
				var row = Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(h.CastActionId);
				var aimedAt = Svc.Objects.SearchById(h.CastTargetObjectId) as Dalamud.Game.ClientState.Objects.SubKinds.IPlayerCharacter;
				var tankbuster = OtherConfiguration.HostileCastingTank.Contains(h.CastActionId) || TankbusterForecast.IsLearned(h.CastActionId);
				var helper = DataCenter.AreaCastHelperIds.Contains(h.GameObjectId);
				cast = new FollowedCast
				{
					Caster = h.GameObjectId,
					Action = h.CastActionId,
					Name = row is { } known ? NameOf(known) : string.Empty,
					AttackType = row?.AttackType.RowId ?? 0,
					TargetId = aimedAt?.GameObjectId ?? 0,
					Window = Math.Max(row?.CastSeconds() ?? 0f, least),
					Tankbuster = tankbuster,
					AtTank = !tankbuster && aimedAt != null && aimedAt.IsJobCategory(JobRole.Tank) && !helper,
					AtNonTank = aimedAt != null && !aimedAt.IsJobCategory(JobRole.Tank),
				};
				_casts.Add(cast);
			}

			// The fallback takes it within the flag's landing window, which a long cast reaches only later in its run.
			if (cast.AtTank && !cast.Aimed && DataCenter.IsHostileCastingTank(h))
			{
				cast.Aimed = true;
			}

			cast.EndsAt = now.AddSeconds(Math.Max(0f, h.TotalCastTime - h.CurrentCastTime));
			cast.Elapsed = h.CurrentCastTime;
		}

		Expire(now);
	}

	/// <summary>
	/// Stores the series still open - out of combat they are complete, but for a hit whose absorbed part is still to be
	/// known - and forgets the casts followed by
	/// <see cref="UpdateCasts"/>, with the rest of the target lists.
	/// </summary>
	internal static void ClearCasts()
	{
		for (var i = _series.Count - 1; i >= 0; i--)
		{
			if (_series[i].Waiting == 0)
			{
				Store(_series[i]);
				_series.RemoveAt(i);
			}
		}

		_casts.Clear();
	}

	/// <summary>
	/// The player the followed cast of this action by this caster is or was last aimed at; 0 where it is aimed at no player
	/// or is not followed - a raidwide, a cast out of combat, or none seen.
	/// </summary>
	internal static ulong AimedAtPlayer(ulong caster, uint action) => LatestCast(caster, action)?.TargetId ?? 0;

	// The newest instance of a caster's cast of an action.
	private static FollowedCast? LatestCast(ulong caster, uint action)
	{
		for (var i = _casts.Count - 1; i >= 0; i--)
		{
			if (_casts[i].Caster == caster && _casts[i].Action == action)
			{
				return _casts[i];
			}
		}

		return null;
	}

	// Casts whose window has passed explain no further hit; a series whose window has passed is complete and stored.
	private static void Expire(DateTime now)
	{
		for (var i = _series.Count - 1; i >= 0; i--)
		{
			if (_series[i].Waiting == 0 && !_series[i].Open(now))
			{
				Store(_series[i]);
				_series.RemoveAt(i);
			}
		}

		for (var i = _casts.Count - 1; i >= 0; i--)
		{
			if (!_casts[i].Open(now))
			{
				_casts.RemoveAt(i);
			}
		}
	}

	// An action's name, read once: every hit on a player compares it.
	private static string NameOf(Lumina.Excel.Sheets.Action action)
	{
		if (!_names.TryGetValue(action.RowId, out var name))
		{
			name = action.Name.ToString();
			_names[action.RowId] = name;
		}

		return name;
	}

	private static DamageKind KindOf(uint attackType)
	{
		return AttackTypeKind.IsPhysical(attackType) ? DamageKind.Physical
			: AttackTypeKind.IsMagic(attackType) ? DamageKind.Magical
			: DamageKind.Other;
	}

	// The followed cast a hit belongs to (concept 13, A454): its own id, else its name - a boss's visual cast and its hits
	// share it -, aimed at the struck player or at none, whose window is open; the caster's own before another's, which
	// counts only for a hit of an untargetable helper. Of several, the one whose bar ended last before the hit, else a
	// running one. A cast of a definite damage kind other than the hit's does not count: the forecast lays the mitigation
	// on by the cast's kind, and one without a kind takes the smaller. For a hit list or marker names that no cast of its
	// id or name explains (Void Meteor's comets, before the meteor), the open cast of a tankbuster on that player, of the
	// same kind or none.
	private static FollowedCast? CastOf(IBattleChara source, ulong targetId, Lumina.Excel.Sheets.Action hit, bool listedOrMarked,
		DateTime now)
	{
		FollowedCast? best = null;
		var bestMatch = Match.None;
		FollowedCast? tankbuster = null;
		var hitKind = KindOf(hit.AttackType.RowId);
		foreach (var cast in _casts)
		{
			var own = cast.Caster == source.GameObjectId;
			if ((cast.TargetId != 0 && cast.TargetId != targetId) || (!own && source.IsTargetable) || !cast.Open(now))
			{
				continue;
			}

			var match = cast.Action == hit.RowId ? own ? Match.OwnId : Match.OtherId
				: cast.Name.Length > 0 && cast.Name == NameOf(hit)
					&& (KindOf(cast.AttackType) == DamageKind.Other || KindOf(cast.AttackType) == hitKind)
					? own ? Match.OwnName : Match.OtherName
				: Match.None;
			if (match != Match.None && (best == null || match < bestMatch || (match == bestMatch && Later(cast, best, now))))
			{
				best = cast;
				bestMatch = match;
			}

			if (listedOrMarked && cast.Tankbuster && (KindOf(cast.AttackType) == DamageKind.Other || KindOf(cast.AttackType) == hitKind)
				&& (tankbuster == null || Later(cast, tankbuster, now)))
			{
				tankbuster = cast;
			}
		}

		return best ?? tankbuster;
	}

	// Whether cast a ended its bar later before the hit than b; one whose bar has ended before one still running.
	private static bool Later(FollowedCast a, FollowedCast b, DateTime now)
	{
		var aEnded = a.EndsAt <= now;
		var bEnded = b.EndsAt <= now;
		return aEnded != bEnded ? aEnded : aEnded ? a.EndsAt > b.EndsAt : a.EndsAt < b.EndsAt;
	}

	// The series a hit continues on the struck tank: its cast's, while open; without a cast, an open one of the hit's id
	// or name from the same source or a helper, or for a hit list or marker names, the open series of a tankbuster cast.
	private static Series? OpenSeries(ulong targetId, FollowedCast? cast, Lumina.Excel.Sheets.Action hit, IBattleChara source,
		bool listedOrMarked, DateTime now)
	{
		Series? ofTankbuster = null;
		foreach (var series in _series)
		{
			if (series.TargetId != targetId || !series.Open(now))
			{
				continue;
			}

			if (cast != null)
			{
				if (series.Cast == cast)
				{
					return series;
				}

				continue;
			}

			if ((series.Key == hit.RowId || series.Name == NameOf(hit))
				&& (series.SourceId == source.GameObjectId || !source.IsTargetable))
			{
				return series;
			}

			if (listedOrMarked && series.Cast is { Tankbuster: true })
			{
				ofTankbuster ??= series;
			}
		}

		return ofTankbuster;
	}

	/// <summary>
	/// Whether a hit from <paramref name="source"/> on <paramref name="targetId"/> can count as a tankbuster: list or marker
	/// name it, a followed cast explains it, or a series is open on that target. For the effect handler, before it looks
	/// the target up: every hit of the enemy side on a player passes here.
	/// </summary>
	internal static bool MayCount(IBattleChara source, ulong targetId, Lumina.Excel.Sheets.Action hit, bool listedOrMarked)
	{
		if (listedOrMarked)
		{
			return true;
		}

		var now = DateTime.UtcNow;
		var cast = CastOf(source, targetId, hit, false, now);
		_checked = (source.GameObjectId, targetId, hit.RowId, now, cast);
		if (cast != null)
		{
			return true;
		}

		foreach (var series in _series)
		{
			if (series.TargetId == targetId && series.Open(now))
			{
				return true;
			}
		}

		return false;
	}

	// What MayCount found for the hit it was last asked about, so Record does not search again.
	private static (ulong Source, ulong Target, uint Hit, DateTime At, FollowedCast? Cast) _checked;

	/// <summary>
	/// Counts an enemy hit on a player toward a hit series and returns the id it counts under, 0 when none: named by
	/// list or marker, from a cast taken for a tankbuster, or continuing a series. A cast aimed at a non-tank goes to
	/// the aimed-hit table; other hits on non-tanks return an id but are not stored. Stored when the series ends.
	/// </summary>
	public static uint Record(Lumina.Excel.Sheets.Action hit, IBattleChara target, IBattleChara source, float share,
		List<uint> appliedByHit, bool listedOrMarked, int reached, AbsorbedDamage.Hit? barrier, bool softened)
	{
		// MayCount was asked about this very hit just before, unless list or marker name it.
		var known = !listedOrMarked && _checked.Source == source.GameObjectId && _checked.Target == target.GameObjectId
			&& _checked.Hit == hit.RowId;
		var now = known ? _checked.At : DateTime.UtcNow;
		var cast = known ? _checked.Cast : CastOf(source, target.GameObjectId, hit, listedOrMarked, now);
		_checked = default;
		Expire(now);
		var name = NameOf(hit);
		var series = OpenSeries(target.GameObjectId, cast, hit, source, listedOrMarked, now);

		// A tankbuster reaches one target; one aimed only at its own target that reaches more is a cleave or a raidwide aimed
		// at the tank - counted over every target, other alliance groups' too - which the area list does not hold where its
		// intake is off or the party is small (A452). It spoils the series it would continue. So does a cast aimed at a
		// member who is no tank whose hit reaches more: two such casts landing on him together, a mechanic failed (A540).
		var tank = target.IsJobCategory(JobRole.Tank);
		var aimed = !listedOrMarked && cast is { Tankbuster: false, Aimed: true };
		var atNonTank = !tank && cast is { AtNonTank: true } && cast.TargetId == target.GameObjectId;
		if ((aimed || atNonTank) && reached > 1)
		{
			if (series != null)
			{
				series.Spoiled ??= "a hit reached more than one target";
			}

			return 0u;
		}

		if (!listedOrMarked && cast is not { Tankbuster: true } && !aimed && !atNonTank && series == null)
		{
			return 0u;
		}

		var key = series?.Key ?? cast?.Action ?? hit.RowId;

		// Every reader rates the hit for a tank - the player's plan and the tank swap. A member who is not a tank lacks the
		// tank trait's reduction, which no status carries, and has a smaller pool, so his share would raise the figure for
		// every tank, and a failed mechanic on him could take it past his whole health (A312, as A298 for the area table).
		// A cast aimed at him goes to the table of aimed hits instead, which only the defence of a non-tank reads (A540);
		// any other hit on him is not stored, and the line stays for the trace.
		if (!tank && !atNonTank && series is not { NonTank: true })
		{
			if (share > 0f)
			{
				DefenseTrace.Line($"tankbuster measured: {name} #{key} on {target.Name.TextValue} (not a tank) for {share:P0}"
					+ " of max HP - not stored, the table rates hits on tanks");
			}

			return key;
		}

		if (series == null)
		{
			series = new Series
			{
				TargetId = target.GameObjectId,
				TargetName = target.Name.TextValue,
				Key = key,
				Hit = hit.RowId,
				TankOnly = _onTanksAlone == hit.RowId,
				Name = cast is { Name.Length: > 0 } ? cast.Name : name,
				Cast = cast,
				SourceId = cast?.Caster ?? source.GameObjectId,
				Window = cast?.Window ?? Math.Max(hit.CastSeconds(), LeastSeriesWindow),
				Vulnerable = CarriedVulnerability(target, appliedByHit),
				First = now,
				AimedOnly = true,
				NonTank = !tank,
				Pool = HpPool(target),
			};
			MarkTankSwap(series);
			_series.Add(series);
		}

		// Aimed only while every hit came through a cast at its own target; one under list, marker or a known cast ends it.
		series.AimedOnly &= !listedOrMarked && cast is not { Tankbuster: true } && (aimed || series.Cast is { Aimed: true });
		series.Softened |= softened;
		series.Last = now;
		series.Hits++;
		if (cast != null)
		{
			cast.LastHit = now;
		}

		var via = series.NonTank ? ", aimed at a non-tank" : series.AimedOnly ? ", known only as a cast at its own target" : string.Empty;
		var measured = series.NonTank ? "aimed hit measured" : "tankbuster measured";
		var asKey = key != hit.RowId ? $" as #{key}" : string.Empty;

		// Nothing arrived: a hit turned away by invulnerability or evasion. Zero says that something stopped it, not that the
		// action is harmless; the series' sum would only be a lower bound, under which the plan holds back the rest of the
		// defence, so it is not stored. A zero on a member behind a barrier is a hit the barrier took (A1281).
		if (share <= 0f && barrier is not { HadBarrier: true })
		{
			series.Incomplete = true;
			return key;
		}

		// A strengthened attacker hits harder than the action does: stored, the figure would rate the action too high, and
		// the tankbuster plan would draw the invulnerability, or stack mitigation, where less would have done. The whole
		// series is unfit - the one error the table must not make (concept 09, "Gemessener Tankbuster: das geringste Mittel").
		if (source.CarriesDamageUp())
		{
			series.Spoiled ??= "the attacker carried a damage-up status";
			DefenseTrace.Line($"{measured}: {name} #{hit.RowId}{asKey} on {target.Name.TextValue} for {share:P0} of max HP{via}"
				+ " - not stored, the attacker carried a damage-up status");
			return key;
		}

		// Above the level the content syncs to or in an unrestricted party (A466), the hit is a smaller share than in sync: stored, it would rate the action
		// too small for the next synced run, where the plan reads it to spend less (A452).
		if (DataCenter.OutOfSyncReason(source) is { } outOfSync)
		{
			series.Spoiled ??= outOfSync;
			DefenseTrace.Line($"{measured}: {name} #{hit.RowId}{asKey} on {target.Name.TextValue} for {share:P0} of max HP{via}"
				+ $" - not stored, {outOfSync}");
			return key;
		}

		var factor = MitigationFactor(hit.RowId, target, source);
		if (factor <= 0f)
		{
			series.Incomplete = true;
			return key;
		}

		// A share of a raised maximum (Thrill of Battle, Great Nebula, Protraction) is a share of the larger pool; scaled
		// back to the unraised maximum, as every plan reads it (concept 13). Each hit is scaled back by what stood at it.
		var scale = (1f + MaxHpRaise(target)) / factor;
		var unmitigated = share * scale;
		series.Sum += unmitigated;
		if (barrier != null)
		{
			var open = series;
			open.Waiting++;
			barrier.Then(taken =>
			{
				open.Waiting--;
				open.Sum += taken.Share * scale;
				open.Incomplete |= !taken.Exact;
				DefenseTrace.Line($"{measured}: {name} #{hit.RowId}{asKey} on {open.TargetName}, {taken.Share:P0} of max HP absorbed"
					+ $" by a barrier{(taken.Exact ? string.Empty : ", not confirmed")}, together {open.Sum:P0} unmitigated");
			});
		}

		DefenseTrace.Line($"{measured}: {name} #{hit.RowId}{asKey} on {target.Name.TextValue} for {share:P0} of max HP{via},"
			+ $" mitigation factor {factor:F2}, unmitigated {unmitigated:P0}"
			+ (series.Hits > 1 ? $", hit {series.Hits} of its series, together {series.Sum:P0} over {(series.Last - series.First).TotalSeconds:F1} s" : string.Empty)
			+ (series.Vulnerable ? " under a vulnerability" : string.Empty));
		return key;
	}

	// One cast whose hits go to a second tank after they struck a first is split by a tank swap: each sum is only a part of
	// what a tank takes without one, and the plan would hold back the rest of the defence for it. A cast that strikes two
	// tanks at once strikes both in one frame, and each took his whole hit.
	private static void MarkTankSwap(Series begun)
	{
		if (begun.NonTank || begun.Cast == null)
		{
			return;
		}

		foreach (var other in _series)
		{
			if (other.Cast == begun.Cast && !other.NonTank && other.TargetId != begun.TargetId && other.FirstFrame != begun.FirstFrame)
			{
				other.Spoiled ??= "a tank swap split the series";
				begun.Spoiled ??= other.Spoiled;
			}
		}
	}

	// A series that has ended: its sum and span into the table, as highest values, when nothing made it unfit (concept 13,
	// A454). Stored once, when it ends: until then a later hit can still spoil it, and the table only rises.
	/// <summary>
	/// Stores an ended hit series: its sum, under vulnerability or without, its span and whether a listed area action
	/// hit tanks alone go into the tankbuster table's revisions, for a non-tank into the table of aimed hits. One under
	/// vulnerability, blocked, parried or cut short by a death or the fight's end raises the figure without confirming
	/// it. Discards one spoiled, incomplete or without damage, and traces the outcome.
	/// </summary>
	private static void Store(Series series)
	{
		var span = (float)(series.Last - series.First).TotalSeconds;
		var what = $"{(series.NonTank ? "aimed hit series" : "tankbuster series")}: {series.Name} #{series.Key} on {series.TargetName},"
			+ $" {series.Hits} hit(s) over {span:F1} s, together {series.Sum:P0} unmitigated{(series.Vulnerable ? " under a vulnerability" : string.Empty)}";
		if (series.Spoiled != null || series.Incomplete || series.Sum <= 0f)
		{
			if (series.Sum > 0f || series.Spoiled != null)
			{
				DefenseTrace.Line(what + " - not stored, " + (series.Spoiled ?? "a hit was turned away or its absorbed part not confirmed"));
			}

			return;
		}

		// Cut short by a death or the fight's end, or blocked or parried: possibly less than the cast takes, so it raises the
		// figure and confirms nothing.
		var cut = series.Open(DateTime.UtcNow) || Watcher.IsDead(series.TargetId) || Watcher.IsDead(series.SourceId);
		var clean = !series.Vulnerable && !series.Softened && !cut;
		what += (cut ? ", cut short" : string.Empty) + (series.Softened ? ", blocked or parried" : string.Empty);
		if (series.NonTank)
		{
			StoreAimedHit(series, span, what, clean);
			return;
		}

		bool raised;
		bool longer;
		bool changed;
		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			var known = OtherConfiguration.TankbusterPotential.TryGetValue(series.Key, out var reading);
			reading ??= new TankbusterReading();

			var aimedOnly = series.AimedOnly && (!known || reading.AimedOnly);
			var before = series.Vulnerable ? reading.UnderVulnerability : reading.Unmitigated;
			raised = series.Sum > before;
			longer = span > reading.Span;
			changed = raised || longer || (known && reading.AimedOnly != aimedOnly);
		}

		// Every stored series, not only one that raises the value: the revisions count it in its game version, and set the
		// table to the higher of what they hold - the value written here before (concept 13, "Stufe 1"). Outside the
		// readers' lock: the store takes it only to set the entry, and its save is prepared after that.
		OtherConfiguration.MeasureTankbuster(series.Key, new TankbusterReading
		{
			Unmitigated = series.Vulnerable ? 0f : series.Sum,
			UnderVulnerability = series.Vulnerable ? series.Sum : 0f,
			AimedOnly = series.AimedOnly,
			Span = span,
			TankOnly = series.TankOnly,
		}, clean);

		DefenseTrace.Line(what + (series.AimedOnly ? ", known only as a cast at its own target" : string.Empty)
			+ (series.TankOnly ? ", on the area list but hit tanks alone - a tankbuster for them from now on" : string.Empty)
			+ (raised ? " - stored" : longer ? " - not above the stored value, its span stored"
				: changed ? " - not above the stored value, known as a tankbuster from now on" : " - not above the stored value"));
	}

	// A series on a member who is no tank, into the table of aimed hits (A540): the same figures, under the same rules.
	/// <summary>
	/// Stores an ended series on a non-tank in the table of aimed hits, its sum scaled to White Mage's HP pool so that
	/// members of other jobs can read it, under vulnerability or without, with its span, and traces whether it raised
	/// the stored value.
	/// </summary>
	private static void StoreAimedHit(Series series, float span, string what, bool clean)
	{
		bool raised;
		lock (OtherConfiguration.AimedHitPotentialGate)
		{
			_ = OtherConfiguration.AimedHitPotential.TryGetValue(series.Key, out var reading);
			var before = reading == null ? 0f : series.Vulnerable ? reading.UnderVulnerability : reading.Unmitigated;
			raised = series.Sum * series.Pool > before;
		}

		OtherConfiguration.MeasureAimedHit(series.Key, new TankbusterReading
		{
			Unmitigated = series.Vulnerable ? 0f : series.Sum * series.Pool,
			UnderVulnerability = series.Vulnerable ? series.Sum * series.Pool : 0f,
			AimedOnly = true,
			Span = span,
		}, clean);

		DefenseTrace.Line(what + (raised ? " - stored" : " - not above the stored value"));
	}

	/// <summary>
	/// The share of target's maximum HP a cast aimed at him, a member who is no tank, is expected to take: the
	/// aimed-hit table's figure, the one under vulnerability when he carries one and it is known, times the mitigation
	/// standing now and in horizon seconds, as a share of the maximum HP he has then. Zero when the action is not
	/// measured or is on the area list.
	/// </summary>
	public static float PredictedAimedShare(uint actionId, IBattleChara target, IBattleChara? attacker, float horizon = 0f)
	{
		if (IsListedArea(actionId))
		{
			return 0f;
		}

		TankbusterReading? reading;
		lock (OtherConfiguration.AimedHitPotentialGate)
		{
			_ = OtherConfiguration.AimedHitPotential.TryGetValue(actionId, out reading);
		}

		if (reading == null)
		{
			return 0f;
		}

		return ShareOf(reading, actionId, target, attacker, horizon) / HpPool(target);
	}

	// The maximum HP modifier of the member's job against White Mage's, both from the job sheet: the same hit is a smaller
	// share of a Dragoon's pool than of a mage's. Aimed hits are stored for White Mage's pool and read for the member's own,
	// so one measured on a melee is not read too small for a healer (concept 13, "Auf einen Nicht-Tank gezielt", A1378).
	/// <summary>
	/// The maximum HP modifier of the member's job against White Mage's, both from the job sheet: the same hit is a
	/// smaller share of a Dragoon's pool than of a mage's. Aimed hits and area hits are stored for White Mage's pool;
	/// aimed hits are read for the member's own (concept 13, "Auf einen Nicht-Tank gezielt", A1378).
	/// </summary>
	internal static float HpPool(IBattleChara member)
	{
		var own = member.ClassJob.ValueNullable?.ModifierHitPoints ?? 0;
		var healer = Service.GetSheet<Lumina.Excel.Sheets.ClassJob>().GetRowOrDefault((uint)ECommons.ExcelServices.Job.WHM)?.ModifierHitPoints ?? 0;
		return own > 0 && healer > 0 ? own / (float)healer : 1f;
	}

	// The least window a series stays open: the unhastened global cooldown by the sheet of a plain weaponskill, or the
	// observer's own where it is longer. The gap between the hits belongs to the enemy, so a job with a short global
	// cooldown must not split a series the others see whole (concept 13, "Die Tankbuster-Tabelle", A1375).
	internal static float LeastSeriesWindow => Math.Max(DataCenter.DefaultGCDTotal, _plainRecast.Value);

	private static readonly Lazy<float> _plainRecast = new(static () =>
		(Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault((uint)ActionID.FastBladePvE)?.Recast100ms ?? 0) / 10f);

	/// <summary>
	/// The longest time from the first to the last hit of <paramref name="actionId"/>'s series on a tank, in seconds; zero
	/// for one hit or an action not measured. What mitigates it has to stand this much longer than its first hit (concept
	/// 09, "H_S, der Horizont der Serie", A454).
	/// </summary>
	public static float SeriesSpan(uint actionId)
	{
		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			return OtherConfiguration.TankbusterPotential.TryGetValue(actionId, out var reading) ? Math.Max(0f, reading.Span) : 0f;
		}
	}

	/// <summary>
	/// The share of <paramref name="target"/>'s maximum HP the tankbuster is expected to take: its
	/// stored unmitigated figure (the one under vulnerability when the target carries one and it is
	/// known) times the mitigation standing now and still standing in <paramref name="horizon"/>
	/// seconds - whoever put it there, the player, a co-tank's Reprisal, a healer - as a share of the
	/// maximum HP the target has now: a raise of the maximum that still stands then makes the same hit a
	/// smaller share. Zero when the action has not been measured.
	/// </summary>
	public static float PredictedShare(uint actionId, IBattleChara target, IBattleChara? attacker, float horizon = 0f)
	{
		if (IsPartyWide(actionId))
		{
			return 0f;
		}

		TankbusterReading? reading;
		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			_ = OtherConfiguration.TankbusterPotential.TryGetValue(actionId, out reading);
		}

		if (reading == null)
		{
			return 0f;
		}

		return ShareOf(reading, actionId, target, attacker, horizon);
	}

	/// <summary>
	/// What a cast aimed at <paramref name="target"/> is expected to take of his maximum HP, by the table of what he is:
	/// <see cref="PredictedShare"/> for a tank, <see cref="PredictedAimedShare"/> for everyone else. Zero when not measured.
	/// </summary>
	public static float PredictedShareOf(uint actionId, IBattleChara target, IBattleChara? attacker, float horizon)
		=> target.IsJobCategory(JobRole.Tank)
			? PredictedShare(actionId, target, attacker, horizon)
			: PredictedAimedShare(actionId, target, attacker, horizon);

	/// <summary>
	/// A stored figure as a share of the target's maximum HP at the horizon, under the mitigation that stands now and then;
	/// the figure under vulnerability when he carries one of the statuses that sorted the measurement and it is known.
	/// </summary>
	private static float ShareOf(TankbusterReading reading, uint actionId, IBattleChara target, IBattleChara? attacker, float horizon)
	{
		var unmitigated = target.CarriesTankbusterVulnerability() && reading.UnderVulnerability > 0f
			? reading.UnderVulnerability
			: reading.Unmitigated;
		return unmitigated * MitigationFactor(actionId, target, attacker, horizon) / (1f + MaxHpRaise(target, horizon));
	}

	/// <summary>
	/// Whether <paramref name="actionId"/> is measured only without a vulnerability on the one it struck: what it takes from
	/// a tank who carries one is then not known (concept 09, "Tankwechsel nach einem Tankbuster", A1612).
	/// </summary>
	internal static bool OnlyMeasuredWithoutVulnerability(uint actionId)
	{
		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			return OtherConfiguration.TankbusterPotential.TryGetValue(actionId, out var reading)
				&& reading is { Unmitigated: > 0f, UnderVulnerability: <= 0f };
		}
	}

	/// <summary>
	/// The hardest a vulnerability is known to make a tankbuster: the greatest ratio of a figure under one to the same
	/// action's without; 0 while no action has both. It compares highest figures of different fights and so reads high
	/// rather than low (concept 09, "Der zweite Treffer unter Verwundbarkeit", A1615). An action listed as an area since is
	/// left out: its figures are hits on the party (A1694).
	/// </summary>
	internal static float HardestVulnerabilityRatio()
	{
		var hardest = 0f;
		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			foreach (var pair in OtherConfiguration.TankbusterPotential)
			{
				if (pair.Value is { Unmitigated: > 0f, UnderVulnerability: > 0f } reading && !IsPartyWide(pair.Key))
				{
					hardest = Math.Max(hardest, Math.Max(1f, reading.UnderVulnerability / reading.Unmitigated));
				}
			}
		}

		return hardest;
	}

	/// <summary>How many tankbusters are measured; with it a list made from them knows when it is out of date.</summary>
	internal static int MeasuredCount
	{
		get
		{
			lock (OtherConfiguration.TankbusterPotentialGate)
			{
				return OtherConfiguration.TankbusterPotential.Count;
			}
		}
	}

	/// <summary>The actions of all measured tankbusters.</summary>
	internal static void CopyMeasured(List<uint> into)
	{
		into.Clear();
		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			into.AddRange(OtherConfiguration.TankbusterPotential.Keys);
		}
	}

	/// <summary>
	/// By how much the target's maximum HP is raised (0.2 for +20 %) by statuses standing now and, with a
	/// <paramref name="horizon"/>, still standing then - read from the effect texts of the actions that
	/// put them there (<see cref="DefensiveValue.MaxHp"/>). Raises multiply.
	/// </summary>
	public static float MaxHpRaise(IBattleChara target, float horizon = 0f)
	{
		var raised = 1f;
		foreach (var status in StatusesOf(target, horizon))
		{
			if (DefensiveValues.TryStatus(status, out var value) && value.MaxHp > 0f)
			{
				raised *= 1f + value.MaxHp;
			}
		}

		return raised - 1f;
	}

	/// <summary>
	/// The share of a hit that gets through the mitigation standing now: on the target, and on the
	/// attacker by the action's damage type, for a helper also on the enemy it belongs to (<see cref="DebuffCarrierOf"/>).
	/// Where the type is neither physical nor magical, the smaller
	/// of the attacker's two reductions counts - the reading errs low rather than high. With a
	/// <paramref name="horizon"/>, a status that runs out before it does not count.
	/// </summary>
	public static float MitigationFactor(uint actionId, IBattleChara target, IBattleChara? attacker, float horizon = 0f)
	{
		var attackType = Service.GetSheet<Lumina.Excel.Sheets.Action>().TryGetRow(actionId, out var row)
			? row.AttackType.RowId
			: 0u;

		// On the target: its own mitigation, together with a split one for this damage type (Dark Mind).
		var factor = 1f;
		foreach (var status in StatusesOf(target, horizon))
		{
			if (DefensiveValues.TryStatus(status, out var value))
			{
				var reduction = value.SelfAgainst(attackType);
				if (reduction > 0f)
				{
					factor *= 1f - reduction;
				}
			}
		}

		if (attacker != null)
		{
			var onEnemy = StatusesOf(attacker, horizon);
			if (DebuffCarrierOf(attacker) is { } carrier)
			{
				foreach (var status in StatusesOf(carrier, horizon))
				{
					if (!onEnemy.Contains(status))
					{
						onEnemy.Add(status);
					}
				}
			}

			foreach (var status in onEnemy)
			{
				if (!DefensiveValues.TryStatus(status, out var value))
				{
					continue;
				}

				var reduction = value.EnemyAgainst(attackType);
				if (reduction > 0f)
				{
					factor *= 1f - reduction;
				}
			}
		}

		return factor;
	}

	private static readonly Dictionary<ulong, IBattleChara?> _debuffCarrier = [];
	private static long _debuffCarrierFrame;

	/// <summary>
	/// The enemy whose debuffs reduce the hits of <paramref name="attacker"/> beside its own: for a figure nobody can target,
	/// the one enemy of its name that has been targetable in this area. Reprisal, Addle and Feint on a boss take the same off
	/// its helpers' hits as off its own - measured over 9,293 helper hits in 27 logs (concept 08, "Gegner-Debuffs am
	/// Tankbuster und am Raidwide", A1310). Null for a targetable attacker, and where no enemy or several carry the name:
	/// that is not measured, and counting a debuff that does not reach the hit would make it look smaller than it is.
	/// </summary>
	internal static IBattleChara? DebuffCarrierOf(IBattleChara attacker)
	{
		if (attacker.IsTargetable || attacker.NameId == 0)
		{
			return null;
		}

		if (_debuffCarrierFrame != DataCenter.Frame)
		{
			_debuffCarrierFrame = DataCenter.Frame;
			_debuffCarrier.Clear();
		}

		if (_debuffCarrier.TryGetValue(attacker.GameObjectId, out var known))
		{
			return known;
		}

		IBattleChara? carrier = null;
		foreach (var obj in ECommons.DalamudServices.Svc.Objects)
		{
			if (obj is not IBattleChara chara || chara.NameId != attacker.NameId || chara.GameObjectId == attacker.GameObjectId
				|| chara.IsDead || !KillOrder.SeenTargetable(chara.GameObjectId) || !chara.IsEnemySideFigure())
			{
				continue;
			}

			if (carrier != null)
			{
				carrier = null;
				break;
			}

			carrier = chara;
		}

		_debuffCarrier[attacker.GameObjectId] = carrier;
		return carrier;
	}

	/// <summary>
	/// True when the target carried a tankbuster vulnerability before this hit, leaving out the statuses the hit itself
	/// applied.
	/// </summary>
	private static bool CarriedVulnerability(IBattleChara target, List<uint> appliedByHit)
	{
		foreach (var status in StatusesOf(target))
		{
			if (StatusHelper.IsTankbusterVulnerability(status) && !appliedByHit.Contains(status))
			{
				return true;
			}
		}

		return false;
	}

	// A status without an end stands at any horizon, one that has counted out at none.
	/// <summary>
	/// Returns the ids of the character's statuses; with a horizon above 0 only those still standing then, where a
	/// status without an end always counts and one that has counted out never does. Without a horizon every status
	/// counts.
	/// </summary>
	private static List<uint> StatusesOf(IBattleChara battleChara, float horizon = 0f)
	{
		List<uint> ids = [];
		foreach (ref readonly var status in battleChara.GetStatuses())
		{
			if (status.StatusId != 0
				&& (horizon <= 0f || StatusHelper.LeftOrLasting(battleChara, in status) >= horizon))
			{
				ids.Add(status.StatusId);
			}
		}

		return ids;
	}
}
