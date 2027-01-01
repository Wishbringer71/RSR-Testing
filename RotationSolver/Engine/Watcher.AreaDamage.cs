using Dalamud.Hooking;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Hooks;
using ECommons.Hooks.ActionEffectTypes;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using Lumina.Excel.Sheets;
using RotationSolver.Integrations.ActionTimeline;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine;

public static partial class Watcher
{
	// Stage 4a (concept 13): the marker locks that hold in the running game version; the rest are taken over.
	private static int MarkerLocksRunning()
	{
		var running = 0;
		foreach (var key in OtherConfiguration.TankbusterMarkerWithoutHit)
		{
			running += DataCenter.MarkerLockHolds(key, trace: false) ? 1 : 0;
		}

		return running;
	}

	// The commit this build was made from, so an uploaded trace can be matched to the code that wrote it:
	// the version is the same for every build on the branch, and a day carries several commits.
	// Embedded by Directory.Build.props; missing when the build had no git.
	private static string SourceCommit()
	{
		foreach (var attribute in typeof(Watcher).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
		{
			if (attribute.Key == "SourceCommit")
			{
				return attribute.Value ?? "unknown";
			}
		}
		return "unknown";
	}

	// Amounts are read in full, never from .value alone (ActionEffectReading.FullAmount).
	private static uint FullAmount(EffectEntry entry)
		=> ActionEffectReading.FullAmount(entry);

	// One landing of an area action, from its report until every part of it is known: what it took from each member, and what
	// it says about the action (FinishAreaLanding). Everything about caster and members is read when the report arrives.
	private sealed class AreaLanding(Lumina.Excel.Sheets.Action action, uint listed, IBattleChara? caster)
	{
		// The action that landed, and the listed one its reading goes to: another one for the follow-up of an empty landing.
		public uint ActionId { get; } = action.RowId;
		public string Name { get; } = action.Name.ToString();
		public uint Listed { get; } = listed;
		public bool IsFollowUp => Listed != ActionId;

		public ulong CasterId { get; } = caster?.GameObjectId ?? 0;
		public string CasterName { get; } = caster?.Name.TextValue ?? "?";
		public bool CasterTargetable { get; } = caster is { IsTargetable: true };
		public bool Strengthened { get; } = caster?.CarriesDamageUp() == true;
		public DateTime At { get; } = DateTime.UtcNow;
		public string? OutOfSyncReason { get; } = DataCenter.OutOfSyncReason(caster);
		public bool OutOfSync => OutOfSyncReason != null;

		public Dictionary<ulong, float> Shares { get; } = [];

		// Whose reading is no clean one - struck under a vulnerability, or the hit blocked or parried -, and which of those
		// struck are tanks: what the others took is the clean reading (SoundSum).
		public HashSet<ulong> Unsound { get; } = [];
		public HashSet<ulong> Tanks { get; } = [];
		public int BeyondHealth { get; set; }
		public float HardestBeyond { get; set; }

		// Damage entries, and those that took nothing from health or barrier.
		public int Entries { get; set; }
		public int WithoutLoss { get; set; }

		// Hits whose absorbed part is still to be known, how many were absorbed at least in part, the most a barrier took,
		// and how many stayed unconfirmed.
		public int Waiting { get; set; }
		public int Absorbed { get; set; }
		public float MostAbsorbed { get; set; }
		public int Unconfirmed { get; set; }

		public bool HurtPlayer { get; set; }
		public bool ReachedPlayer { get; set; }
		public int Damaged { get; set; }
	}

	private static readonly List<AreaLanding> _areaLandings = [];

	// What an area hit takes from one member, as a share of his maximum HP - or nothing, when the reported amount reaches his
	// whole health (A298): the report is what got through his barrier, so such a hit kills from full health and through it
	// whatever anyone does. It is the hit of a kill mechanic on the one who missed it (Megadeath on a member without the
	// zombie debuff, 941 % of max HP, while the same cast took 10 % from one who had it; Necrohazard near its centre, 588 %),
	// or a raidwide nothing in reach answers. Stored, it stood for good, because the table only rises, and every reader took
	// the cast for a raidwide that kills: the heal ahead went out whenever anyone missed health, the holds gave way, the
	// mitigation was spent, and the tankbuster plan counted the party dead. A cast nobody survives is left unrated, and
	// unrated is answered as before the table: the mitigation goes out.
	//
	// What his barrier took counts with the hit once it is known (AbsorbedDamage, A1281): a raidwide learned behind the
	// party's shields stood at half its size and looked like a clean reading. A hit he survived only behind his barrier
	// counts as his whole health, the most the table holds, so a load can tell an old reading from a measurement.
	//
	// The share is stored unmitigated (A441), as the tankbuster table stores its hits (UnmitigatedScale). Read raw, a raidwide
	// whose first landing the party took under three mitigations stood too low until a hit under less raised it
	// (Seelenüberfluss, 26.10.2026: 25 % measured, about 34 % unmitigated, A419).
	private static void NoteAreaHit(AreaLanding landing, ActionEffectSet set, IBattleChara member, EffectEntry entry, IBattleChara? caster)
	{
		var amount = FullAmount(entry);
		landing.Entries++;
		if (member.MaxHp == 0)
		{
			return;
		}

		// Read now: the absorbed part is known some frames later, and the object may be gone by then.
		var id = member.GameObjectId;
		var tank = member.IsJobCategory(JobRole.Tank);
		var reported = amount / (float)member.MaxHp;
		if (amount >= member.MaxHp)
		{
			landing.BeyondHealth++;
			landing.HardestBeyond = Math.Max(landing.HardestBeyond, reported);
			return;
		}

		// Stored for White Mage's pool, the smallest: the same hit is up to 9 % less of a melee's, so a party of melee would
		// otherwise read an unchanged hit as a weakened one (concept 13, rule 2).
		var scale = UnmitigatedScale(landing.ActionId, member, caster) * TankbusterTable.HpPool(member);
		var unsound = member.CarriesVulnerabilityUp() || IsSoftened(entry);
		if (AbsorbedDamage.Follow(set, member) is not { } hit)
		{
			AddAreaShare(landing, id, reported, scale, unsound, tank);
			return;
		}

		landing.Waiting++;
		hit.Then(taken =>
		{
			landing.Waiting--;
			landing.Unconfirmed += taken.Exact ? 0 : 1;
			landing.Absorbed += taken.Share > 0f ? 1 : 0;
			landing.MostAbsorbed = Math.Max(landing.MostAbsorbed, taken.Share);
			landing.WithoutLoss += amount == 0 && taken.Share <= 0f && taken.Exact ? 1 : 0;
			AddAreaShare(landing, id, reported + taken.Share, scale, unsound, tank);
			FinishAreaLandings();
		});
	}

	/// <summary>
	/// Enters what an area hit took from a member, scaled to an unmitigated hit and capped at his whole health; the
	/// highest value per member stays. Also marks him as giving no clean reading or as a tank. A share of zero is ignored.
	/// </summary>
	private static void AddAreaShare(AreaLanding landing, ulong member, float share, float scale, bool unsound, bool tank)
	{
		if (share <= 0f)
		{
			return;
		}

		landing.Shares[member] = Math.Max(landing.Shares.GetValueOrDefault(member), Math.Min(1f, Math.Min(1f, share) * scale));
		if (unsound)
		{
			_ = landing.Unsound.Add(member);
		}

		if (tank)
		{
			_ = landing.Tanks.Add(member);
		}
	}

	/// <summary>
	/// Queues a landing of an area action for measurement and processes every one whose absorbed damage is known by
	/// now.
	/// </summary>
	private static void SubmitAreaLanding(AreaLanding landing)
	{
		_areaLandings.Add(landing);
		FinishAreaLandings();
	}

	// Every landing whose hits are known, but none before an earlier one of the same action: a series adds them in order.
	private static void FinishAreaLandings()
	{
		for (var i = 0; i < _areaLandings.Count;)
		{
			var landing = _areaLandings[i];
			var ready = landing.Waiting == 0;
			for (var earlier = 0; ready && earlier < i; earlier++)
			{
				ready = _areaLandings[earlier].Listed != landing.Listed;
			}

			if (!ready)
			{
				i++;
				continue;
			}

			_areaLandings.RemoveAt(i);
			FinishAreaLanding(landing);
		}
	}

	// How hard a listed action hits, into its table: DataCenter.AreaCastIsWorthMitigating reads it, and the store carries it
	// past the session - without it every login would start from nothing, and a fight progged over several evenings would never
	// leave the unrated state. Every reading, not only an increase: the revisions count it in its game version and keep the
	// highest for the readers (concept 13, "Stufe 1"). Taken above the level the content syncs to or in an unrestricted party
	// (A466), a reading is smaller than in sync and would rate the action too small for the synced runs after it: none is
	// stored, a rating of 0 neither (A452).
	private static void FinishAreaLanding(AreaLanding landing)
	{
		var id = landing.Listed;
		var highest = SeriesShare(landing, out var span, out var sound);
		var from = landing.IsFollowUp ? $", from #{landing.ActionId}" : string.Empty;
		var clean = IsCleanAreaReading(landing);
		if (highest > 0f)
		{
			DataCenter.NotePartyHit(highest, landing.Shares.Keys);
		}

		if (highest > 0f && !landing.OutOfSync)
		{
			// The highest share protects the vulnerable member too, so it raises the figure whoever took it; the clean reading is
			// what the hardest hit of the others took (concept 13, "Stufe 1", A1569).
			var counts = NoteSeriesReading(id, sound, clean && sound > 0f);
			OtherConfiguration.MeasureAreaShare(id, highest, counts && sound >= highest);
			if (counts && sound < highest)
			{
				OtherConfiguration.MeasureAreaShare(id, sound, true);
				DefenseTrace.Line($"area cast {landing.Name} #{id}: {highest:P0} unmitigated under a vulnerability or on a tank, {sound:P0} on the others - the clean reading");
			}

			RecordAreaSeriesSpan(id, span);
			MarkMeasuredUnmitigated(id);
		}

		// A landing that took neither health nor barrier from anyone: an action without damage - Impakt (#36794, Eliminator) put
		// a damage entry of zero on all four, and unrated it drew Temperance at every cast (A366). Rated 0, it is a small cast;
		// a later landing with damage raises it, as any rating. From two members on, so one alone does not speak for the party.
		// Only once nothing followed within a global cooldown: the damage may come as a hit of its own (RateHarmlessLandings).
		if (highest <= 0f && !landing.IsFollowUp && !landing.OutOfSync && landing.BeyondHealth == 0 && landing.WithoutLoss > 1
			&& landing.WithoutLoss == landing.Entries && !OtherConfiguration.HostileCastingAreaPotential.ContainsKey(id))
		{
			_harmlessLandings.Add((landing, clean));
		}
		else if (highest > 0f && landing.OutOfSync)
		{
			DataCenter.RecordAreaMeasurementOutcome(id, $"not measured - {landing.OutOfSyncReason}",
				$" ({highest:P0} of max HP unmitigated){from}");
		}
		else if (highest > 0f)
		{
			DataCenter.RecordAreaMeasurementOutcome(id, "measured", $" at {highest:P0} of max HP unmitigated{from}");
		}
		else if (landing.BeyondHealth > 0)
		{
			DataCenter.RecordAreaMeasurementOutcome(id, "not measured - every hit beyond max HP", from);
		}
		else if (landing.HurtPlayer)
		{
			DataCenter.RecordAreaMeasurementOutcome(id, "not measured - no amount read from a party member");
		}

		var absorbed = landing.Absorbed == 0 && landing.Unconfirmed == 0 ? string.Empty
			: $", up to {landing.MostAbsorbed:P0} absorbed by a barrier on {landing.Absorbed}"
				+ (landing.Unconfirmed > 0 ? $", {landing.Unconfirmed} not confirmed" : string.Empty);
		if (landing.IsFollowUp)
		{
			DefenseTrace.Line($"follow-up of #{id}: {landing.Name} #{landing.ActionId}, reached you {landing.ReachedPlayer},"
				+ $" {landing.Damaged} party members damaged, highest {highest:P0} of max HP unmitigated{absorbed}"
				+ (landing.BeyondHealth > 0 ? $", {landing.BeyondHealth} hit beyond max HP not measured" : string.Empty)
				+ (highest > 0f && landing.OutOfSync ? $" - not stored, {landing.OutOfSyncReason}" : string.Empty));
		}
		else if (landing.BeyondHealth > 0 || absorbed.Length > 0)
		{
			// What the measurement left out or added, so a trace shows the kill mechanic and the barrier beside the reading.
			DefenseTrace.Line($"area cast {landing.Name} #{id}:"
				+ (landing.BeyondHealth > 0 ? $" {landing.BeyondHealth} hit beyond max HP (up to {landing.HardestBeyond:P0}) not measured," : string.Empty)
				+ $" measured {highest:P0} unmitigated{absorbed}");
		}
	}

	// A share of the member's maximum HP a hit took, unmitigated (A441, UnmitigatedScale), at most his whole health.
	private static float UnmitigatedShare(float share, uint actionId, IBattleChara member, IBattleChara? attacker)
		=> Math.Min(1f, share * UnmitigatedScale(actionId, member, attacker));

	// What scales a hit on a member back to an unmitigated one: divided by what the mitigation on him and on the attacker let
	// through when the effect arrived, by the figures of the effect texts, and scaled to his maximum without a raise. A
	// mitigation no text rates stays in, so the figure errs low, and a later hit can raise it. Read by the area table and by
	// the damage of a hit series (concept 08, "Die Menge der Serie").
	private static float UnmitigatedScale(uint actionId, IBattleChara member, IBattleChara? attacker)
	{
		var factor = TankbusterTable.MitigationFactor(actionId, member, attacker);
		return factor > 0f ? (1f + TankbusterTable.MaxHpRaise(member)) / factor : 1f;
	}

	// An action measured since the readings are stored unmitigated (A441). Until then its stored reading is of the earlier
	// form - the hit as it arrived, often under mitigation - and DataCenter.AreaShareNow reads it as it was read then,
	// without taking the mitigation standing now off it a second time (A446). A reading of the new form that does not
	// raise the stored one still marks it: the stored figure is then at least an unmitigated measurement.
	private static void MarkMeasuredUnmitigated(uint actionId)
	{
		if (OtherConfiguration.AreaPotentialUnmitigated.TryAdd(actionId, 1))
		{
			_ = OtherConfiguration.SaveAreaPotentialUnmitigated();
		}
	}

	// How long a listed area series hits after its first landing: DataCenter.AreaShareNow counts only the mitigation that
	// stands until its last hit (A460). Measured alongside the share, under the same conditions. The series is marked, so
	// its whole span goes in as a clean reading when it ends (SeriesShare); a span beyond the figure goes in now, unclean,
	// and raises it for the next cast (concept 13, "Stufe 6", A1047).
	private static void RecordAreaSeriesSpan(uint actionId, float span)
	{
		if (_areaSeries.TryGetValue(actionId, out var series))
		{
			series.Measured = true;
		}

		if (span <= 0f || (OtherConfiguration.AreaSeriesSpan.TryGetValue(actionId, out var known) && known >= span))
		{
			return;
		}

		OtherConfiguration.MeasureAreaSeriesSpan(actionId, span, false);
		var name = Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(actionId)?.Name.ToString() ?? "?";
		DefenseTrace.Line($"area series {name} #{actionId}: hits {span:F1} s after its first landing - stored");
	}

	// A landing that can give a clean reading: no damage up on the caster, and no hit whose absorbed part stayed open - the
	// mitigation divided out does not know it, and it raises the figure (concept 13, rule 2). A vulnerability raises it as
	// well, but only for the member who carries it, as a block or a parry lowers it only for his: SoundSum leaves both out.
	private static bool IsCleanAreaReading(AreaLanding landing)
		=> !landing.Strengthened && landing.Unconfirmed == 0;

	// The highest sum among the members no landing of the series struck under a vulnerability, blocked or parried; 0 where
	// only tanks are left, whose share of the same hit is smaller than the party's. A vulnerability the hit itself lays
	// counts where it already stands when the effect arrives: one clean reading too few, which only holds a later lowering
	// back.
	private static float SoundSum(AreaSeries series)
	{
		var sound = 0f;
		var party = false;
		foreach (var (member, sum) in series.Sums)
		{
			if (!series.Unsound.Contains(member))
			{
				sound = Math.Max(sound, sum);
				party |= !series.Tanks.Contains(member);
			}
		}

		return party ? sound : 0f;
	}

	// A listed cast that lands several times - a series of hits after one cast, Bodyweight Exorcism's four in three-second
	// steps - is rated by what the whole series takes from a member, not by its largest hit: one hit of it leaves
	// everybody above the area heal line, the series does not, and "Skip mitigation for small area casts" mitigates
	// in full a hit after which healing is called for (A349). A landing belongs to the series while it follows the
	// previous one sooner than the action's own cast time: the caster could not have cast it again in between, so it
	// is the same use, or another caster's - a mechanic's helpers, a pack -, and they reach the party together. A
	// member's sum stops at his whole health, the most the table holds (IsWithinWholeHealth).
	//
	// Whoever cast it, because the readers rate one announced cast at a time and would otherwise see a single hit of
	// the pack or the mechanic. Except a targetable enemy casting anew - it already landed in the series, and its
	// own previous landing lies at least a cast time back: the pack's round is over, and the landing starts a new
	// series. Without that, a big pull of like enemies kept one series running while any of them filled the gap, and
	// its sum grew with the pull, not the attack - three enemies recasting an 8 % area cast every 8 s stood at 64 %
	// instead of 24 % (area_series_model.py). Untargetable casters, the mechanic objects, keep the gap rule alone: a
	// helper casting twice in one mechanic would split it, and part of the towers would be rated (concept 13, A480).
	private sealed class AreaSeries
	{
		public DateTime First;
		public DateTime Last;
		public readonly Dictionary<ulong, float> Sums = [];
		public readonly Dictionary<ulong, DateTime> LandedBy = [];

		// Who gives no clean reading, and which of those struck are tanks (SoundSum).
		public readonly HashSet<ulong> Unsound = [];
		public readonly HashSet<ulong> Tanks = [];

		// Whether its landings were measured (RecordAreaSeriesSpan): only then is its whole span a reading when it ends.
		public bool Measured;

		// How far apart two landings of it lie at most: the action's cast time.
		public float CastSeconds;

		// The sum of the member without a vulnerability it took the most from, whether every landing measured so far was clean,
		// and whether that sum is still owed as a reading at its end (NoteSeriesReading).
		public float Sound;
		public bool Clean = true;
		public bool Owed;

		// The fight ended, the caster died or nobody in the party was left alive before it was over: its figures may be a part
		// (A1548).
		public bool Cut;
	}

	// Whether a landing goes in as a clean reading at once. A running sum of a series does not: it raises the figure, and
	// counted clean it would spread the readings so far that no rule could ever lower a weakened series. The whole series goes
	// in clean when it ends (CloseAreaSeries). A single landing of an action not known as a series is its own whole
	// (concept 13, "Stufe 3", Flächenserien, A1401).
	/// <summary>
	/// Returns whether a landing goes in as a clean reading at once: a single landing of an action not known as a
	/// series does, a running sum of a series does not, as the whole series goes in clean when it ends
	/// (CloseAreaSeries). Also stores the sum in the open series, whether all its landings were clean, and that the sum
	/// is owed.
	/// </summary>
	private static bool NoteSeriesReading(uint listed, float sound, bool clean)
	{
		if (!_areaSeries.TryGetValue(listed, out var series))
		{
			return clean;
		}

		series.Sound = sound;
		series.Clean &= clean;
		series.Owed |= series.Last > series.First || OtherConfiguration.AreaSeriesSpan.ContainsKey(listed);
		return clean && !series.Owed;
	}

	/// <summary>
	/// Stores what a finished series of area hits shows: its span in seconds and, if every landing was clean and it was
	/// not cut short, its summed damage as a clean reading. Does nothing for a series that was never measured.
	/// </summary>
	private static void CloseAreaSeries(uint listed, AreaSeries series)
	{
		if (!series.Measured)
		{
			return;
		}

		if (series.Last > series.First)
		{
			OtherConfiguration.MeasureAreaSeriesSpan(listed, (float)(series.Last - series.First).TotalSeconds, !series.Cut);
		}

		if (series.Owed && series.Clean && !series.Cut)
		{
			OtherConfiguration.MeasureAreaShare(listed, series.Sound, true);
			DefenseTrace.Line($"area series {DataCenter.ActionName(listed)} #{listed}: over, {series.Sound:P0} in all - one clean reading");
		}
	}

	/// <summary>
	/// Closes every area series whose last landing lies further back than the action's cast time: nothing can follow it
	/// any more. Asked every frame, so the last series of a fight is measured too. One with a landing whose absorbed
	/// part is still open waits for it. Before that, marks as cut short each one during which the fight ended, a caster
	/// died or nobody in the party was left alive.
	/// </summary>
	internal static void CloseEndedAreaSeries()
	{
		if (_areaSeries.Count == 0)
		{
			return;
		}

		var now = DateTime.UtcNow;
		var cut = !DataCenter.InCombat || !DataCenter.PartyMembers.Exists(static member => member is { IsDead: false });
		foreach (var (listed, series) in _areaSeries)
		{
			series.Cut |= (cut || AnyDead(series.LandedBy.Keys)) && (now - series.Last).TotalSeconds <= series.CastSeconds;
			if ((now - series.Last).TotalSeconds > series.CastSeconds && !HasOpenLanding(listed))
			{
				_ = _areaSeries.Remove(listed);
				CloseAreaSeries(listed, series);
			}
		}
	}

	/// <summary>Returns whether the object table shows any of these casters dead.</summary>
	private static bool AnyDead(Dictionary<ulong, DateTime>.KeyCollection casters)
	{
		foreach (var caster in casters)
		{
			if (IsDead(caster))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the object table shows this figure dead; one that is gone from it is not known to be.</summary>
	internal static bool IsDead(ulong id) => id != 0 && Svc.Objects.SearchById(id) is IBattleChara { IsDead: true };

	/// <summary>
	/// True while a landing of this listed action still waits for its measurement, so its series must not be closed
	/// yet.
	/// </summary>
	private static bool HasOpenLanding(uint listed)
	{
		foreach (var landing in _areaLandings)
		{
			if (landing.Listed == listed)
			{
				return true;
			}
		}

		return false;
	}

	// The span is the time from the series' first landing to this one: how long after its first hit the series still hits.
	// Sound: the highest sum on a member without a vulnerability, 0 without one.
	/// <summary>
	/// Adds the landing to its running series, or closes that and starts a new one, and returns the highest damage sum
	/// on any member, at most 1. span: seconds from the series' first landing to this one. sound: the highest sum on a
	/// member without a vulnerability, 0 without one.
	/// </summary>
	private static float SeriesShare(AreaLanding landing, out float span, out float sound)
	{
		var listed = landing.Listed;
		var now = landing.At;
		var castSeconds = Service.GetSheet<Lumina.Excel.Sheets.Action>().TryGetRow(listed, out var row)
			? row.CastSeconds() : 0f;
		var fresh = !_areaSeries.TryGetValue(listed, out var series) || (now - series.Last).TotalSeconds > castSeconds;
		if (!fresh && landing.CasterTargetable && series!.LandedBy.TryGetValue(landing.CasterId, out var own)
			&& (now - own).TotalSeconds >= castSeconds)
		{
			fresh = true;
			DefenseTrace.Line($"area series #{listed}: {landing.CasterName} cast it anew, {(now - own).TotalSeconds:F1} s"
				+ $" after its landing in the series {(now - series.First).TotalSeconds:F1} s long - a new series");
		}

		if (fresh)
		{
			// The series before is whole: its span and its sum are one clean reading each (concept 13, "Stufe 6", A1047).
			if (series != null)
			{
				CloseAreaSeries(listed, series);
			}

			series = new AreaSeries { First = now, CastSeconds = castSeconds };
			_areaSeries[listed] = series;
		}

		series!.Last = now;
		series.LandedBy[landing.CasterId] = now;

		span = (float)(series.Last - series.First).TotalSeconds;
		var highest = 0f;
		foreach (var (member, share) in landing.Shares)
		{
			var sum = Math.Min(1f, series.Sums.GetValueOrDefault(member) + share);
			series.Sums[member] = sum;
			highest = Math.Max(highest, sum);
		}

		series.Unsound.UnionWith(landing.Unsound);
		series.Tanks.UnionWith(landing.Tanks);
		sound = SoundSum(series);
		return highest;
	}

	private static readonly List<(ulong Target, uint Amount, bool Critical)> _ownHeals = [];

	// The last landing of each listed area cast that reached at least two party members, by name: whom it reached, and when
	// its last part landed. Game thread only, like the landings themselves.
	private sealed class FirstPart
	{
		public uint Listed;
		public DateTime Last;
		public float CastSeconds;
		public readonly HashSet<ulong> Members = [];
	}

	private static readonly Dictionary<string, FirstPart> _firstPartByName = [];

	/// <summary>
	/// Forgets, at the end of a fight, the casts that wait for a hit of their own or another name, the group hits noted by
	/// name and the landings without damage that still wait for one: a hit that wipes the party ends the fight itself.
	/// </summary>
	internal static void ClearLandings()
	{
		lock (_emptyLandingByName)
		{
			_emptyLandingByName.Clear();
			_lastEmptyLanding = null;
			_firstPartByName.Clear();
			_lastGroupHitByName.Clear();
			_harmlessLandings.Clear();
		}
	}

	/// <summary>
	/// Remembers which party members a listed area cast has just reached, under its name, so that a later action of the
	/// same name can be recognised as its next part. Forgets the name when it reached fewer than two.
	/// </summary>
	private static void NoteFirstPart(ActionEffectSet set, Lumina.Excel.Sheets.Action action)
	{
		var name = action.Name.ToString();
		if (DamagedPartyMembers(set) < 2)
		{
			_ = _firstPartByName.Remove(name);
			return;
		}

		if (!_firstPartByName.TryGetValue(name, out var part))
		{
			_firstPartByName[name] = part = new FirstPart();
		}

		part.Listed = action.RowId;
		part.Last = DateTime.UtcNow;
		part.CastSeconds = action.CastSeconds();
		part.Members.Clear();
		foreach (var effect in set.TargetEffects)
		{
			if (ReachedTarget(effect) && DataCenter.PartyMembers.Exists(m => m?.GameObjectId == effect.TargetID))
			{
				_ = part.Members.Add(effect.TargetID);
			}
		}
	}

	/// <summary>
	/// Returns whether this hit is the second part of a listed area cast that has just hit, and that cast's id: same
	/// name, sooner after the last part than the cast takes, on every living member the cast reached, two at least; a
	/// namesake on one or two is a missed mechanic's penalty. A match restarts the time for a further part.
	/// </summary>
	private static bool IsSecondPart(ActionEffectSet set, string name, out uint listed)
	{
		listed = 0;
		if (!_firstPartByName.TryGetValue(name, out var part) || (DateTime.UtcNow - part.Last).TotalSeconds > part.CastSeconds)
		{
			return false;
		}

		var again = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || !part.Members.Contains(member.GameObjectId))
			{
				continue;
			}

			var reached = false;
			foreach (var effect in set.TargetEffects)
			{
				reached |= effect.TargetID == member.GameObjectId && ReachedTarget(effect);
			}

			if (reached)
			{
				again++;
			}
			else if (!member.IsDead)
			{
				return false;
			}
		}

		if (again < 2)
		{
			return false;
		}

		part.Last = DateTime.UtcNow;
		listed = part.Listed;
		return true;
	}

	// Whether a landing that missed the player hit at least two others - more than a single target, as in
	// DataCenter.AreaCastReachesParty.
	/// <summary>
	/// Records for an area action that its landing missed the player and hit at least two others, more than a single
	/// target, as in DataCenter.AreaCastReachesParty; any other landing removes the record.
	/// </summary>
	private static void NoteReachedOthers(uint actionId, bool reachedPlayer, int damagedMembers)
	{
		if (!reachedPlayer && damagedMembers >= 2)
		{
			DataCenter.AreaCastReachedOthers[actionId] = 0;
		}
		else
		{
			_ = DataCenter.AreaCastReachedOthers.TryRemove(actionId, out _);
		}
	}

	/// <summary>
	/// Reads a hit after an empty landing as that landing, under the same name or, within a global cooldown and without
	/// a cast of its own, under another: whether it reached the player, for "Skip area defence for casts that missed
	/// you", and how hard it hit, for the damage table. Counts from two party members on, or the player when alone.
	/// </summary>
	private static void RecordFollowUpOfEmptyLanding(ActionEffectSet set, Lumina.Excel.Sheets.Action action,
		IBattleChara player, bool hitPlayer)
	{
		uint listed;
		int damaged;
		lock (_emptyLandingByName)
		{
			if (!DataCenter.InCombat)
			{
				return;
			}

			// A listed action records its own landing.
			if (OtherConfiguration.HostileCastingArea.Contains(action.RowId))
			{
				return;
			}

			// On one of several it is the penalty of a missed mechanic and says nothing about the party.
			damaged = DamagedPartyMembers(set);
			if (damaged < 2 && !(hitPlayer && DataCenter.PartyMembers.Count <= 1))
			{
				return;
			}

			var name = action.Name.ToString();
			if (_emptyLandingByName.TryGetValue(name, out listed))
			{
				_lastEmptyLanding?.NoteNamesake(listed);
			}
			else if (!IsSecondPart(set, name, out listed) && !IsHitOfOtherName(action, name, damaged, out listed))
			{
				return;
			}
		}

		// Reached once is reached: a mechanic resolved in several sets need not hit him in the first.
		if (hitPlayer && !player.IsDead)
		{
			DataCenter.AreaCastReachedPlayer[listed] = true;
		}

		if (damaged >= 2)
		{
			NoteReachedOthers(listed, hitPlayer, damaged);
		}

		var landing = new AreaLanding(action, listed, set.Source as IBattleChara) { ReachedPlayer = hitPlayer, Damaged = damaged };
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null)
			{
				continue;
			}

			foreach (var effect in set.TargetEffects)
			{
				if (effect.TargetID == member.GameObjectId && TryGetDamageEntry(effect, out var entry))
				{
					NoteAreaHit(landing, set, member, entry, set.Source as IBattleChara);
				}
			}
		}

		SubmitAreaLanding(landing);
	}

	// What an enemy action took from the party member it hit hardest, for the hold on a small cast (concept 08, "Die
	// Zurückhaltung muss sich selbst bewerten").
	private static void ScoreSmallCastHold(ActionEffectSet set, Lumina.Excel.Sheets.Action action)
	{
		if (!DataCenter.SmallCastHeld)
		{
			return;
		}

		var most = 0f;
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { MaxHp: > 0 } member)
			{
				most = Math.Max(most, DamageShareOn(set, member.GameObjectId, member.MaxHp));
			}
		}

		DataCenter.ScoreSmallCastHold(action, most, DamagedPartyMembers(set));
	}

	/// <summary>
	/// Returns the damage an action did to one target as a share of the given maximum HP, all its hits summed; barriers
	/// are not included. 0 when it was not hit; can exceed 1.
	/// </summary>
	private static float DamageShareOn(ActionEffectSet set, ulong targetId, uint denom)
	{
		float share = 0;
		foreach (var effect in set.TargetEffects)
		{
			if (effect.TargetID == targetId)
			{
				effect.ForEach(entry =>
				{
					if (IsDamageEntry(entry.type))
					{
						share += (float)FullAmount(entry) / denom;
					}
				});
			}
		}

		return share;
	}

	// A block or a parry takes part of the hit off, and no status carries it: the reading is smaller than the hit.
	private static bool IsSoftened(EffectEntry entry)
		=> entry.type is ActionEffectType.BlockedDamage or ActionEffectType.ParriedDamage;

	/// <summary>Whether any damage an action did to one target was blocked or parried.</summary>
	private static bool IsSoftenedOn(ActionEffectSet set, ulong targetId)
	{
		var softened = false;
		foreach (var effect in set.TargetEffects)
		{
			if (effect.TargetID == targetId)
			{
				effect.ForEach(entry => softened |= IsSoftened(entry));
			}
		}

		return softened;
	}

	// The statuses an effect set puts on one target: the entry's value is the status id.
	private static List<uint> StatusesAppliedTo(ActionEffectSet set, ulong targetId)
	{
		List<uint> statuses = [];
		foreach (var effect in set.TargetEffects)
		{
			if (effect.TargetID != targetId)
			{
				continue;
			}

			effect.ForEach(entry =>
			{
				if (entry.type == ActionEffectType.ApplyStatusEffectTarget && entry.value != 0)
				{
					statuses.Add(entry.value);
				}
			});
		}

		return statuses;
	}

	// What an own action did, for OwnHitWatch: the damage on its main target, against the potency its text states; and for
	// the Blue Mage, whether a spell of the fixed-or-lethal class did anything and which states the targets resisted (A507).
	/// <summary>
	/// Hands what an own action did to its watchers: damage on the main target against its stated potency
	/// (OwnHitWatch), PvP hits, parries, for a tank outside PvP the enemies hit (LoosePack); for the Blue Mage also
	/// whether a fixed-or-lethal spell did anything, which states were resisted, and interrupts in the Masked
	/// Carnivale.
	/// </summary>
	private static void ObserveOwnHits(ActionEffectSet set, Lumina.Excel.Sheets.Action action)
	{
		var mainId = set.Target?.GameObjectId ?? 0;
		foreach (var effect in set.TargetEffects)
		{
			PvPDamageTaken.NoteOwnHit(action.RowId, effect.TargetID);
		}

		if (ParryWatch.Watching)
		{
			foreach (var effect in set.TargetEffects)
			{
				if (TryGetDamageEntry(effect, out var landed))
				{
					ParryWatch.NoteHit(effect.TargetID, landed.type == ActionEffectType.ParriedDamage, FullAmount(landed));
				}
			}
		}

		if (DataCenter.Role == JobRole.Tank && !DataCenter.IsPvP)
		{
			List<IBattleChara> hit = [];
			foreach (var effect in set.TargetEffects)
			{
				if (HasDamage(effect) && Svc.Objects.SearchById(effect.TargetID) is IBattleChara enemy)
				{
					hit.Add(enemy);
				}
			}

			LoosePack.NoteHits(hit);
			if (action.EffectRange > 0 && action.IsRealGCD())
			{
				LoosePack.NoteArea(hit);
			}
		}

		foreach (var effect in set.TargetEffects)
		{
			if (effect.TargetID == mainId && TryGetDamageEntry(effect, out var entry))
			{
				OwnHitWatch.Hit(action.RowId, FullAmount(entry), set.Target as IBattleChara);
				break;
			}
		}

		if (DataCenter.Job != ECommons.ExcelServices.Job.BLU || action.ClassJob.RowId != (uint)ECommons.ExcelServices.Job.BLU)
		{
			return;
		}

		OwnHitWatch.StunChain(action.RowId, set);

		// The class's immunity is learned from the spells that take health (Missile, Launcher, Dimensional Shift, Tail Screw):
		// they answer a failed chance with a miss. Doom, Level 5 Death and Petrify, Ultravibration put on a status or kill,
		// and how the game answers their failed chance is not known, so they teach nothing.
		var lowerLevelOnly = ActionTooltip.IgnoresHigherLevel(action.RowId)
			&& ActionTooltip.Text(action.RowId).Contains(" HP", StringComparison.Ordinal);
		// A status that wears off with repeated use says nothing about the enemy's kind when it does not land.
		var diminishes = ActionTooltip.StatusDiminishes(action.RowId);
		var promised = diminishes ? new List<uint>() : PromisedTargetStatuses(action.RowId);
		var againstUndead = ActionTooltip.TryUndeadPotency(action.RowId, out var undeadPotency)
			& ActionTooltip.TryPotencyOn(action.RowId, 1, out var basePotency);
		foreach (var effect in set.TargetEffects)
		{
			IBattleChara? target = null;
			foreach (var hostile in DataCenter.AllHostileTargets)
			{
				if (hostile.GameObjectId == effect.TargetID)
				{
					target = hostile;
					break;
				}
			}

			if (target == null)
			{
				continue;
			}

			bool damaged = false, applied = false, missed = false, invulnerable = false;
			List<uint>? resisted = null;
			var kinds = new List<byte>();
			effect.ForEach(e =>
			{
				kinds.Add((byte)e.type);
				if (IsDamageEntry(e.type))
				{
					damaged |= FullAmount(e) > 0;
				}
				else if (e.type == ActionEffectType.ApplyStatusEffectTarget)
				{
					applied = true;
				}
				else if (e.type == ActionEffectType.Miss)
				{
					missed = true;
				}
				// "Invulnerable" is a phase only while the target carries an invincibility status; without one it is how the
				// game answers a spell its kind is immune to, and that is learned (OwnHitWatch).
				else if (e.type == ActionEffectType.Invulnerable)
				{
					invulnerable = target.HasInvincibleStatus();
				}
				// A fully resisted status (52, 55), as the sleep and stun watches read it.
				else if (e.type is ActionEffectType.FullResistStatus or ActionEffectType.FullResistStatus2)
				{
					(resisted ??= []).Add(e.value);
				}
			});

			MaskedCarnivaleHelper.NoteInterrupt(target, action, kinds);
			OwnHitWatch.Landed(target.GameObjectId, action.RowId, applied);
			// Level 5 Death has a recast of its own, which bounds its tries.
			if (!invulnerable && action.AdditionalCooldownGroup == 0 && ActionTooltip.HasLowChance(action.RowId))
			{
				OwnHitWatch.Tried(action.RowId, target, damaged || applied);
			}

			if (againstUndead && TryGetDamageEntry(effect, out var undeadEntry) && ActionEffectReading.IsPlainHit(undeadEntry))
			{
				OwnHitWatch.UndeadHit(action.RowId, target, FullAmount(undeadEntry), basePotency, undeadPotency);
			}

			if (lowerLevelOnly || (resisted != null && !diminishes) || promised.Count > 0)
			{
				OwnHitWatch.Outcome(action.RowId, target, lowerLevelOnly, damaged, applied, missed, invulnerable,
					diminishes || resisted == null ? new List<uint>() : resisted, promised);
			}
		}
	}

	// The statuses an own action puts on its target by the rotation's setting, where its effect text names no chance for
	// them: a hit without them did not land them (OwnHitWatch).
	private static List<uint> PromisedTargetStatuses(uint actionId)
	{
		List<uint> promised = [];
		var actions = DataCenter.CurrentRotation?.AllBaseActions;
		if (actions == null || ActionTooltip.Text(actionId).Contains("chance", StringComparison.OrdinalIgnoreCase))
		{
			return promised;
		}

		foreach (var candidate in actions)
		{
			if (candidate?.ID != actionId || candidate.Setting.TargetStatusProvide is not { } provides)
			{
				continue;
			}

			foreach (var status in provides)
			{
				promised.Add((uint)status);
			}

			break;
		}

		return promised;
	}
}
