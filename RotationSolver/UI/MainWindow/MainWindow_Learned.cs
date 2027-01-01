using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using GAction = Lumina.Excel.Sheets.Action;
using Status = Lumina.Excel.Sheets.Status;
using TerritoryType = Lumina.Excel.Sheets.TerritoryType;

namespace RotationSolver.UI;

/// <summary>
/// Is RSR's settings window. This file holds its read-only tabs of the learned tables, one per store, with the value
/// the readers see and its state under the game version; the other tabs stand in the other files of the class.
/// </summary>
public partial class MainWindow
{
	// One tab: its column headers and its rows, built off the draw path.
	private sealed record LearnedTab(string Name, string[] Columns, List<string[]> Rows);

	// Enemy and area stand after the action in every tab of enemy actions (A1350).
	private static string[] SourceColumns => [Loc.Text("Enemy"), Loc.Text("Area")];

	private static List<LearnedTab>? _learnedTabs;
	private static DateTime _learnedBuilt = DateTime.MinValue;
	private static string _learnedSearching = string.Empty;
	private static readonly Dictionary<uint, string> _learnedActionNames = [];
	private static readonly Dictionary<uint, string> _learnedStatusNames = [];
	private static readonly Dictionary<uint, string> _learnedAreaNames = [];

	/// <summary>
	/// Draws the read-only learned tables, one tab each, with a search field, row counts and a button that copies the
	/// shown rows. Rebuilds the table copies at most once a second, only while the section is drawn.
	/// </summary>
	private static void DrawListLearned()
	{
		// Rebuilt from copies of the stores at most once a second, and only while this section is drawn.
		var now = DateTime.UtcNow;
		if (_learnedTabs == null || (now - _learnedBuilt).TotalSeconds >= 1)
		{
			_learnedTabs = BuildLearnedTabs();
			_learnedBuilt = now;
		}

		var game = OtherConfiguration.GameVersion;
		ImGui.TextColored(game == null ? ImGuiColors.DalamudYellow : ImGuiColors.DalamudGrey, game == null
			? Loc.Text("Game version not readable: no figure counts as confirmed, and every lock taken over from an earlier version holds.")
			: Loc.Text("Game version {0}. As the rules read them; nothing here can be changed - a table is reset by deleting its file with the game closed.", game));

		ImGui.SetNextItemWidth(ImGui.GetWindowWidth());
		_ = ImGui.InputTextWithHint("##Searching the learned tables", Loc.Text("Name or ID"), ref _learnedSearching, 50);

		using var bar = ImRaii.TabBar("Rotation Solver Learned Tables");
		if (!bar)
		{
			return;
		}

		foreach (var tab in _learnedTabs)
		{
			using var item = ImRaii.TabItem($"{tab.Name} ({tab.Rows.Count})###{tab.Name}");
			if (!item)
			{
				continue;
			}

			var rows = FilterLearnedRows(tab);
			if (ImGui.Button($"{Loc.Text("Copy")}##learned"))
			{
				ImGui.SetClipboardText(LearnedRowsAsText(tab.Columns, rows));
			}

			ImguiTooltips.HoveredTooltip(Loc.Text("Copies the rows shown, tab-separated, header first."));
			DrawLearnedTable(tab, rows);
		}
	}

	/// <summary>
	/// Returns the rows whose first cell contains the search text, ignoring case; in tabs of enemy actions the enemy
	/// and area cells are searched too. Returns the tab's own row list when the search is blank.
	/// </summary>
	private static List<string[]> FilterLearnedRows(LearnedTab tab)
	{
		if (string.IsNullOrWhiteSpace(_learnedSearching))
		{
			return tab.Rows;
		}

		// The first cell names what the row is about; in a tab of enemy actions so do enemy and area.
		var enemy = Loc.Text("Enemy");
		var named = tab.Columns.Length > SourceColumns.Length && tab.Columns[1] == enemy ? 1 + SourceColumns.Length : 1;
		var filtered = new List<string[]>();
		foreach (var row in tab.Rows)
		{
			for (var i = 0; i < named && i < row.Length; i++)
			{
				if (row[i].Contains(_learnedSearching, StringComparison.OrdinalIgnoreCase))
				{
					filtered.Add(row);
					break;
				}
			}
		}

		return filtered;
	}

	/// <summary>Joins the headers and rows into tab-separated text, one line each, for the clipboard.</summary>
	private static string LearnedRowsAsText(string[] columns, List<string[]> rows)
	{
		var text = new System.Text.StringBuilder();
		_ = text.AppendJoin('\t', columns).Append('\n');
		foreach (var row in rows)
		{
			_ = text.AppendJoin('\t', row).Append('\n');
		}

		return text.ToString();
	}

	// Only the rows in view are drawn (ImGuiListClipper, as BossModReborn's replay lists use it).
	private static void DrawLearnedTable(LearnedTab tab, List<string[]> rows)
	{
		using var table = ImRaii.Table($"##learned {tab.Name}", tab.Columns.Length,
			ImGuiTableFlags.BordersInner | ImGuiTableFlags.Resizable | ImGuiTableFlags.RowBg | ImGuiTableFlags.ScrollY,
			new Vector2(0f, ImGui.GetContentRegionAvail().Y));
		if (!table)
		{
			return;
		}

		ImGui.TableSetupScrollFreeze(0, 1);
		foreach (var column in tab.Columns)
		{
			ImGui.TableSetupColumn(column);
		}

		ImGui.TableHeadersRow();
		var clipper = new ImGuiListClipper();
		clipper.Begin(rows.Count, ImGui.GetTextLineHeightWithSpacing());
		while (clipper.Step())
		{
			for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
			{
				ImGui.TableNextRow();
				foreach (var cell in rows[i])
				{
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(cell);
				}
			}
		}

		clipper.End();
	}

	/// <summary>
	/// Builds all tabs of the learned tables window from the current stores, in display order, for the running game
	/// version.
	/// </summary>
	private static List<LearnedTab> BuildLearnedTabs()
	{
		var game = OtherConfiguration.GameVersion;
		return
		[
			AreaTab(game),
			TankbusterTab(game),
			AimedHitTab(game),
			SimpleActionTab(Loc.Text("Area series"), Loc.Text("Series span"), CopyAreaSeriesSpan(), span => $"{span:F1} s"),
			HitSeriesTab(),
			SimpleActionTab(Loc.Text("Hit series gap"), Loc.Text("Longest gap between hits"), CopyHitSeriesGaps(),
				gap => $"{TimeSpan.FromMilliseconds(gap).TotalSeconds:F1} s"),
			SleepOutcomeTab(game),
			SleepKindTab(game),
			HarmfulCastTab(game),
			InterruptibleKindTab(),
			DangerousAreaTab(),
			CrucibleFightLoadTab(),
			CrucibleFamiliarHitsTab(),
			CrucibleFamiliarLossTab(),
			CrucibleFightNetTab(),
			CrucibleCampPoolTab(),
			CrucibleFamiliarRunsTab(),
			CrucibleFamiliarRankTab(),
			CrucibleSpoilsYieldTab(),
			CrucibleHpPointsTab(),
			SleepLimitTab(game),
			DotTab(game),
			PenaltyTab(game),
			MarkerTab(game),
			RefutedGazeTab(),
		];
	}

	/// <summary>
	/// Builds the tab of learned area hits: per enemy action its share of maximum HP in percent, whether that figure is
	/// confirmed in this game version, and the readings behind it.
	/// </summary>
	private static LearnedTab AreaTab(string? game)
	{
		var (entries, _) = OtherConfiguration.AreaRevisionSnapshot();
		var rows = new List<string[]>();
		foreach (var (id, share) in new Dictionary<uint, float>(OtherConfiguration.HostileCastingAreaPotential))
		{
			entries.TryGetValue(id, out var entry);
			rows.Add([ActionLabel(id), .. SourceCells(id), $"{share * 100f:F0}%", RevisionState(entry, OtherConfiguration.AreaShareConfirmed(id), game,
				v => $"{v * 100f:F0}%"), RunningReadings(entry, game)]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Area hits"), [Loc.Text("Action"), .. SourceColumns, Loc.Text("Share of max HP"), Loc.Text("State"), Loc.Text("Readings in this version")], rows);
	}

	/// <summary>
	/// Builds the tab of learned tankbusters: per action the share of maximum HP unmitigated and under a vulnerability
	/// debuff, the span of a hit series in seconds, and its state, with a note when the action is also in the AoE list.
	/// </summary>
	private static LearnedTab TankbusterTab(string? game)
	{
		var (entries, _) = OtherConfiguration.TankbusterRevisionSnapshot();
		var readings = new Dictionary<uint, TankbusterReading>();
		lock (OtherConfiguration.TankbusterPotentialGate)
		{
			foreach (var (id, reading) in OtherConfiguration.TankbusterPotential)
			{
				readings[id] = reading;
			}
		}

		var rows = new List<string[]>();
		foreach (var (id, reading) in readings)
		{
			entries.TryGetValue(id, out var entry);
			var state = RevisionState(entry, OtherConfiguration.TankbusterConfirmed(id), game, v => $"{v.Unmitigated * 100f:F0}%");
			if (OtherConfiguration.HostileCastingArea.Contains(id))
			{
				state += Loc.Text("; in the AoE list");
			}

			rows.Add([ActionLabel(id), .. SourceCells(id), $"{reading.Unmitigated * 100f:F0}%", $"{reading.UnderVulnerability * 100f:F0}%",
				reading.Span > 0f ? $"{reading.Span:F1} s" : "-", reading.AimedOnly ? Loc.Text("yes") : Loc.Text("no"), state, RunningReadings(entry, game)]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Tankbusters"),
			[Loc.Text("Action"), .. SourceColumns, Loc.Text("Unmitigated"), Loc.Text("Under vulnerability"), Loc.Text("Series span"), Loc.Text("Aimed only"), Loc.Text("State"), Loc.Text("Readings in this version")], rows);
	}

	/// <summary>
	/// Builds the tab of learned hits aimed at players who are no tank: share of maximum HP unmitigated and under
	/// vulnerability, series span in seconds, and the state of the figure in this game version.
	/// </summary>
	private static LearnedTab AimedHitTab(string? game)
	{
		var (entries, _) = OtherConfiguration.AimedHitRevisionSnapshot();
		var readings = new Dictionary<uint, TankbusterReading>();
		lock (OtherConfiguration.AimedHitPotentialGate)
		{
			foreach (var (id, reading) in OtherConfiguration.AimedHitPotential)
			{
				readings[id] = reading;
			}
		}

		var rows = new List<string[]>();
		foreach (var (id, reading) in readings)
		{
			entries.TryGetValue(id, out var entry);
			rows.Add([ActionLabel(id), .. SourceCells(id), $"{reading.Unmitigated * 100f:F0}%", $"{reading.UnderVulnerability * 100f:F0}%",
				reading.Span > 0f ? $"{reading.Span:F1} s" : "-",
				RevisionState(entry, OtherConfiguration.AimedHitConfirmed(id), game, v => $"{v.Unmitigated * 100f:F0}%"),
				RunningReadings(entry, game)]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Aimed hits on non-tanks"),
			[Loc.Text("Action"), .. SourceColumns, Loc.Text("Unmitigated"), Loc.Text("Under vulnerability"), Loc.Text("Series span"), Loc.Text("State"), Loc.Text("Readings in this version")], rows);
	}

	// What a revised entry is in the running game version (concept 13, rules 4 and 7, stage 3).
	private static string RevisionState<T>(RevisionEntry<T>? entry, bool confirmed, string? game, Func<T, string> show)
	{
		if (entry == null)
		{
			return Loc.Text("no revision yet");
		}

		var state = confirmed ? Loc.Text("confirmed in this game version")
			: entry.Current is { } current && game != null && current.Game == game ? Loc.Text("measured in this version, not cleanly yet")
			: entry.Inherited is { } inherited ? inherited.OldFile ? Loc.Text("taken over from the file before the revisions")
				: Loc.Text("taken over from game version {0}", inherited.Game.Length > 0 ? inherited.Game : Loc.Text("unknown"))
			: Loc.Text("taken over");
		if (entry.Refuted is { Value: { } refuted })
		{
			state += Loc.Text("; refuted: was {0}", show(refuted));
		}

		if (entry.Quarantined != null)
		{
			state += Loc.Text("; quarantined: {0}", entry.Quarantined.Value);
		}

		return state;
	}

	/// <summary>
	/// Returns the readings of the running game version as text: how many were clean, how many there are and, from two
	/// clean ones on, their range in percent. "-" when there are none or the version is unreadable.
	/// </summary>
	private static string RunningReadings<T>(RevisionEntry<T>? entry, string? game)
	{
		return entry?.Current is { } current && game != null && current.Game == game
			? Loc.Text("{0} clean of {1}{2}", current.Clean, current.Count, current.Clean > 1 ? $", {current.Low * 100f:F0}-{current.High * 100f:F0}%" : string.Empty)
			: "-";
	}

	/// <summary>
	/// Builds a tab of enemy actions with a single value column, each value turned into text by the given function.
	/// </summary>
	private static LearnedTab SimpleActionTab<T>(string name, string column, Dictionary<uint, T> store, Func<T, string> show)
	{
		var rows = new List<string[]>();
		foreach (var (id, value) in store)
		{
			rows.Add([ActionLabel(id), .. SourceCells(id), show(value)]);
		}

		Sort(rows);
		return new LearnedTab(name, [Loc.Text("Action"), .. SourceColumns, column], rows);
	}

	private static Dictionary<uint, float> CopyAreaSeriesSpan() => new(OtherConfiguration.AreaSeriesSpan);

	// A732: the longest gap between two counted hits of a series, per action.
	/// <summary>
	/// Returns a copy, taken under the store's lock, of the longest gap in milliseconds between two counted hits of a
	/// series on the player, per action.
	/// </summary>
	private static Dictionary<uint, int> CopyHitSeriesGaps()
	{
		lock (OtherConfiguration.HitSeriesGate)
		{
			return new Dictionary<uint, int>(OtherConfiguration.HitSeriesGapOnPlayer);
		}
	}

	// The hits in a row per action, with the damage of a whole series to the player, unmitigated (concept 08,
	// "Die Menge der Serie"); "-" where no series of the action has been measured for it yet.
	private static LearnedTab HitSeriesTab()
	{
		Dictionary<uint, int> counts;
		Dictionary<uint, float> shares;
		lock (OtherConfiguration.HitSeriesGate)
		{
			counts = new Dictionary<uint, int>(OtherConfiguration.HitSeriesOnPlayer);
			shares = new Dictionary<uint, float>(OtherConfiguration.HitSeriesShareOnPlayer);
		}

		var rows = new List<string[]>();
		foreach (var (id, hits) in counts)
		{
			rows.Add([ActionLabel(id), .. SourceCells(id), hits.ToString(), shares.TryGetValue(id, out var share) ? $"{share * 100f:F0}%" : "-"]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Hit series"), [Loc.Text("Action"), .. SourceColumns, Loc.Text("Hits in a row"), Loc.Text("Damage of a whole series to you, unmitigated")], rows);
	}

	/// <summary>
	/// Builds the tab of what sleeps did to enemy casts: how often an action was stopped, how often it went off anyway,
	/// and whether it counts as one that a sleep does not stop.
	/// </summary>
	private static LearnedTab SleepOutcomeTab(string? game)
	{
		var rows = new List<string[]>();
		Dictionary<uint, SleepReading> outcomes;
		SleepLockMarks marks;
		lock (OtherConfiguration.SleepStoreGate)
		{
			outcomes = new Dictionary<uint, SleepReading>(OtherConfiguration.SleepOutcomes);
			marks = OtherConfiguration.SleepLocks.Copy();
		}

		foreach (var (id, reading) in outcomes)
		{
			var unstoppable = SleepInterruptWatch.IsUnstoppable(id);
			var lockState = unstoppable
				? LockText(SleepLockRules.ActionState(true, marks, id, game), marks.Actions.GetValueOrDefault(id), game)
				: reading.Stopped > 0 ? Loc.Text("stoppable") : "-";
			rows.Add([ActionLabel(id), .. SourceCells(id), reading.Stopped > 0 ? Loc.Text("{0} (within {1:F1} s)", reading.Stopped, reading.LongestStop) : "0",
				reading.WentOff > 0 ? Loc.Text("{0} ({1:F1} s left at most)", reading.WentOff, reading.LatestWentOff) : "0",
				unstoppable ? Loc.Text("a sleep does not stop it: {0}", lockState) : lockState]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Sleep outcomes"), [Loc.Text("Action"), .. SourceColumns, Loc.Text("Stopped"), Loc.Text("Went off"), Loc.Text("Lock")], rows);
	}

	/// <summary>
	/// Builds the tab of enemy kinds that resisted a sleep: how often, and whether the resulting lock holds, is carried
	/// over from an earlier game version or was refuted by a sleep that landed.
	/// </summary>
	private static LearnedTab SleepKindTab(string? game)
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> resistant;
		SleepLockMarks marks;
		lock (OtherConfiguration.SleepStoreGate)
		{
			resistant = new Dictionary<uint, int>(OtherConfiguration.SleepResistantKinds);
			marks = OtherConfiguration.SleepLocks.Copy();
		}

		foreach (var (kind, count) in resistant)
		{
			var state = SleepLockRules.KindState(resistant, marks, kind, game);
			rows.Add([KindLabel(kind), count.ToString(), state == LockState.None ? Loc.Text("refuted: a sleep landed since")
				: LockText(state, marks.Kinds.GetValueOrDefault(kind), game)]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Sleep kinds"), [Loc.Text("Enemy kind"), Loc.Text("Resisted"), Loc.Text("Lock")], rows);
	}

	// Concept 08, "Andere schädliche Wirkungen" (A995): enemy actions whose landing harmed beyond the hit, so their casts are
	// stopped; with their sightings over game versions (concept 13, "Stufe 7", A1049).
	private static LearnedTab HarmfulCastTab(string? game)
	{
		var rows = new List<string[]>();
		lock (OtherConfiguration.HarmfulCastsGate)
		{
			foreach (var (id, value) in OtherConfiguration.HarmfulEnemyCasts)
			{
				var marks = (HarmfulCast)value;
				var sighting = OtherConfiguration.HarmfulCastSightings.GetValueOrDefault(id);
				var here = sighting != null && game != null && sighting.Game == game;
				var before = sighting == null ? 1 : sighting.Before + (here ? 0 : sighting.With);
				rows.Add([ActionLabel(id), .. SourceCells(id), marks.HasFlag(HarmfulCast.HarmsMember) ? Loc.Text("yes") : "-",
					marks.HasFlag(HarmfulCast.AidsEnemy) ? Loc.Text("yes") : "-", sighting is { Refuted: true } ? Loc.Text("refuted: not stopped") : Loc.Text("stopped"),
					here ? Loc.Text("{0} with, {1} without", sighting!.With, sighting.Without) : "-", before.ToString()]);
			}
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Harmful casts"), [Loc.Text("Action"), .. SourceColumns, Loc.Text("Harmful status on a member"), Loc.Text("Strengthened or healed an enemy"), Loc.Text("State"),
			Loc.Text("Landings in this version"), Loc.Text("With it before")], rows);
	}

	// K4 of the Crucible (concept 21, A587): enemy kinds seen casting interruptibly on a board, by name.
	private static LearnedTab InterruptibleKindTab()
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> kinds;
		lock (OtherConfiguration.InterruptibleKindsGate)
		{
			kinds = new Dictionary<uint, int>(OtherConfiguration.InterruptibleCasterKinds);
		}

		var names = ECommons.DalamudServices.Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.BNpcName>();
		foreach (var (kind, fights) in kinds)
		{
			var name = names?.GetRowOrDefault(kind) is { } row ? EnemyNames.Shown(row) : string.Empty;
			rows.Add([name.Length > 0 ? $"{name} ({kind})" : Loc.Text("name {0}", kind), fights.ToString()]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Interruptible casters"), [Loc.Text("Enemy (name id)"), Loc.Text("Fights")], rows);
	}

	// B5 of the beastmaster (concept 01, A638): areas where a danger came, with the highest level of the player then.
	private static LearnedTab DangerousAreaTab()
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> areas;
		lock (OtherConfiguration.DangerousAreasGate)
		{
			areas = new Dictionary<uint, int>(OtherConfiguration.DangerousAreas);
		}

		var sheet = ECommons.DalamudServices.Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.TerritoryType>();
		foreach (var (area, level) in areas)
		{
			var name = sheet?.GetRowOrDefault(area) is { } row ? row.PlaceName.ValueNullable?.Name.ToString() ?? string.Empty : string.Empty;
			rows.Add([name.Length > 0 ? $"{name} ({area})" : Loc.Text("area {0}", area), level.ToString()]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Dangerous areas"), [Loc.Text("Area (territory id)"), Loc.Text("Up to level")], rows);
	}

	// A729: the column of the Crucible tables that names the runs a value comes from - all of them, or those at a rank.
	/// <summary>
	/// Returns the cell text for a value of the Crucible tables that comes from all runs; a value measured at one rank
	/// is labelled by RankRuns instead.
	/// </summary>
	private static string AllRuns => Loc.Text("all runs");

	private static string RankRuns(int rank, int runs) => runs == 1 ? Loc.Text("{0} (1 run)", rank) : Loc.Text("{0} ({1} runs)", rank, runs);

	/// <summary>
	/// Returns a label for a Crucible fight: its first enemy's name with the fight number, or only the number when the
	/// fight is unknown.
	/// </summary>
	private static string CrucibleFightName(uint fight)
	{
		var enemies = CrucibleBoard.EnemiesOf(fight);
		var name = enemies.Length > 0 ? CrucibleBoard.EnemyName(enemies[0].NameId) : string.Empty;
		return name.Length > 0 ? Loc.Text("{0} (fight {1})", name, fight) : Loc.Text("fight {0}", fight);
	}

	// K10 of the Crucible (concept 21, Campsite, A661): per fight, the heaviest damage the player took in it, in percent of
	// his maximum HP without his Crucible gear; the fight by its first enemy.
	private static LearnedTab CrucibleFightLoadTab()
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> loads;
		Dictionary<uint, int> byRank;
		lock (OtherConfiguration.CrucibleFightLoadsGate)
		{
			loads = new Dictionary<uint, int>(OtherConfiguration.CrucibleFightLoads);
			byRank = new Dictionary<uint, int>(OtherConfiguration.CrucibleFightLoadsByRank);
		}

		foreach (var (fight, percent) in loads)
		{
			rows.Add([CrucibleFightName(fight), AllRuns, $"{percent} %"]);
		}

		// A729: the same per rank step of the team.
		foreach (var (fight, rank, percent, runs) in CrucibleBoard.ByRankEntries(byRank))
		{
			rows.Add([CrucibleFightName(fight), RankRuns(rank, runs), $"{percent} %"]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Crucible fights"), [Loc.Text("Fight (first enemy)"), Loc.Text("Team rank"), Loc.Text("Heaviest, of HP without gear")], rows);
	}

	// K16 of the Crucible (concept 21, A711): per fight and familiar, the damage per potency of its Trick and Release hits,
	// summed over the sessions; the horn choice weighs a familiar by it against the others measured in the same fight.
	private static LearnedTab CrucibleFamiliarHitsTab()
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> measured;
		Dictionary<uint, int> byRank;
		lock (OtherConfiguration.CrucibleFamiliarHitsGate)
		{
			measured = new Dictionary<uint, int>(OtherConfiguration.CrucibleFamiliarHits);
			byRank = new Dictionary<uint, int>(OtherConfiguration.CrucibleFamiliarHitsByRank);
		}

		foreach (var (key, damage) in measured)
		{
			var (fight, pet, slot) = CrucibleBoard.HitOf(key);
			if (slot != CrucibleBoard.HitSlot.Damage || !measured.TryGetValue(key + (uint)CrucibleBoard.HitSlot.Potency, out var potency)
				|| potency <= 0)
			{
				continue;
			}

			rows.Add([CrucibleFightName(fight), BeastmasterRotation.FamiliarName(pet), Loc.Text("all ranks"),
				$"{damage / (double)potency:F2}", potency.ToString()]);
		}

		// A729: the same per rank of the familiar.
		foreach (var (code, damage) in byRank)
		{
			var (key, rank) = CrucibleBoard.HitRankOf(code);
			var (fight, pet, slot) = CrucibleBoard.HitOf(key);
			if (slot != CrucibleBoard.HitSlot.Damage
				|| !byRank.TryGetValue(code + ((uint)CrucibleBoard.HitSlot.Potency * CrucibleBoard.RankStride), out var potency) || potency <= 0)
			{
				continue;
			}

			rows.Add([CrucibleFightName(fight), BeastmasterRotation.FamiliarName(pet), rank.ToString(),
				$"{damage / (double)potency:F2}", potency.ToString()]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Crucible familiars"), [Loc.Text("Fight (first enemy)"), Loc.Text("Familiar"), Loc.Text("Familiar rank"), Loc.Text("Damage per potency"), Loc.Text("Potency measured")], rows);
	}

	// K7 of the Crucible (concept 21, team size, A698): per board, the most HP the familiars lost together in one run; the team
	// recommendation holds fewer familiars where the rest of them carry it.
	/// <summary>
	/// Builds the tab of the HP the familiars lost in the Crucible: per board the most in one run, per fight the most
	/// in a single use, and per board each use by size, over all runs and per team rank. The team recommendation holds
	/// fewer familiars where the rest carry it.
	/// </summary>
	private static LearnedTab CrucibleFamiliarLossTab()
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> losses;
		Dictionary<uint, int> byRank;
		lock (OtherConfiguration.CrucibleFamiliarLossGate)
		{
			losses = new Dictionary<uint, int>(OtherConfiguration.CrucibleFamiliarLoss);
			byRank = new Dictionary<uint, int>(OtherConfiguration.CrucibleFamiliarLossByRank);
		}

		foreach (var (key, loss) in losses)
		{
			rows.Add(FamiliarLossRow(key, AllRuns, loss));
		}

		// A729: the same per rank step of the team.
		foreach (var (key, rank, loss, runs) in CrucibleBoard.ByRankEntries(byRank))
		{
			rows.Add(FamiliarLossRow(key, RankRuns(rank, runs), loss));
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Crucible familiar loss"), [Loc.Text("Board or fight"), Loc.Text("Measure"), Loc.Text("Team rank"), Loc.Text("Most lost")], rows);
	}

	/// <summary>
	/// Builds the row for one entry of the familiar HP loss store. The key decides what it is: the largest loss of a
	/// single use in a fight, the total loss of a run on a board, or one use of a board by its size rank.
	/// </summary>
	private static string[] FamiliarLossRow(uint key, string runs, int loss)
	{
		return CrucibleBoard.IsUseLossKey(key, out var fight)
			? [Loc.Text("fight {0}", fight), Loc.Text("a use, most"), runs, Loc.Text("{0} HP", loss)]
			: key < CrucibleBoard.FamiliarKeyStride
				? [Loc.Text("board {0}", key), Loc.Text("all uses of a run"), runs, Loc.Text("{0} HP", loss)]
				: [Loc.Text("board {0}", key / CrucibleBoard.FamiliarKeyStride), Loc.Text("use {0} by size", key % CrucibleBoard.FamiliarKeyStride), runs, Loc.Text("{0} HP", loss)];
	}

	// K15 of the Crucible (concept 21, A706, A709): per fight, the most the player lost and the deepest he fell below its
	// start, both without his own healing; whether the way ahead is easy rests on them.
	private static LearnedTab CrucibleFightNetTab()
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> measured;
		Dictionary<uint, int> byRank;
		lock (OtherConfiguration.CrucibleFightNetGate)
		{
			measured = new Dictionary<uint, int>(OtherConfiguration.CrucibleFightNet);
			byRank = new Dictionary<uint, int>(OtherConfiguration.CrucibleFightNetByRank);
		}

		foreach (var (key, percent) in measured)
		{
			rows.Add(FightNetRow(key, AllRuns, percent));
		}

		// A729: the same per rank step of the team; the runs are counted with the net loss.
		foreach (var (key, rank, percent, runs) in CrucibleBoard.ByRankEntries(byRank))
		{
			rows.Add(FightNetRow(key, key >= CrucibleBoard.FamiliarKeyStride ? rank.ToString() : RankRuns(rank, runs), percent));
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Crucible net loss"), [Loc.Text("Fight (first enemy)"), Loc.Text("Measure"), Loc.Text("Team rank"), Loc.Text("Most, of your HP without gear")], rows);
	}

	/// <summary>
	/// Builds the row for one entry of the Crucible net loss store, in percent of the player's HP. Keys from the stride
	/// upward are a fight's deepest dip, smaller ones its net loss.
	/// </summary>
	private static string[] FightNetRow(uint key, string runs, int percent)
	{
		var dip = key >= CrucibleBoard.FamiliarKeyStride;
		var fight = dip ? key / CrucibleBoard.FamiliarKeyStride : key;
		return [CrucibleFightName(fight), dip ? Loc.Text("deepest dip") : Loc.Text("net loss"), runs, $"{percent} %"];
	}

	// K10 of the Crucible (concept 21, Campsite, A667): per board, the whole a campsite rest shares among the player and the
	// familiars resting, the smallest read.
	private static LearnedTab CrucibleCampPoolTab()
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> pools;
		lock (OtherConfiguration.CrucibleCampPoolsGate)
		{
			pools = new Dictionary<uint, int>(OtherConfiguration.CrucibleCampPools);
		}

		foreach (var (board, percent) in pools)
		{
			rows.Add([Loc.Text("board {0}", board), $"{percent} %"]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Crucible campsites"), [Loc.Text("Board"), Loc.Text("A rest shares, smallest read")], rows);
	}

	// K7 of the Crucible (concept 21, "Score mit Risiko", Z29, A1062): per board its runs kept, newest first - what Score's
	// odds and Safe win's measured size are counted over.
	private static LearnedTab CrucibleFamiliarRunsTab()
	{
		var rows = new List<string[]>();
		foreach (var board in CrucibleBoard.BoardsWithRuns())
		{
			var newest = 0;
			foreach (var run in CrucibleBoard.FamiliarRunsOf(board))
			{
				newest++;
				long loss = 0;
				var largest = 0;
				foreach (var use in run.Uses)
				{
					loss += use;
					largest = Math.Max(largest, use);
				}

				rows.Add([Loc.Text("board {0}", board), newest.ToString(), run.RankStep.ToString(), run.TeamSize.ToString(), run.Falls.ToString(),
					run.Won ? Loc.Text("won") : Loc.Text("lost"), run.Complete ? Loc.Text("yes") : Loc.Text("no"), Loc.Text("{0} ({1} HP, largest {2})", run.Uses.Count, loss, largest)]);
			}
		}

		return new LearnedTab(Loc.Text("Crucible runs"), [Loc.Text("Board"), Loc.Text("Run, newest 1"), Loc.Text("Rank step"), Loc.Text("Familiars"), Loc.Text("Fell"), Loc.Text("Outcome"), Loc.Text("Every use kept"),
			Loc.Text("Uses")], rows);
	}

	// K7 of the Crucible (concept 21, "Leveln", A799): this character's familiars with the true rank the last board's result
	// window showed.
	private static LearnedTab CrucibleFamiliarRankTab()
	{
		var rows = new List<string[]>();
		foreach (var pet in Enum.GetValues<BeastmasterPet>())
		{
			if (pet != BeastmasterPet.None && CrucibleBoard.KnownRank(pet) is var rank and > 0)
			{
				rows.Add([pet.ToString(), rank.ToString()]);
			}
		}

		int stored;
		lock (OtherConfiguration.CrucibleFamiliarRankGate)
		{
			stored = OtherConfiguration.CrucibleFamiliarRank.Count;
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Crucible familiar ranks"), [Loc.Text("Familiar"), Loc.Text("True rank, last result ({0} kept for every character)", stored)], rows);
	}

	// K13 of the Crucible (concept 21, "Plätze über das Brett", A1009): what the spoils of a fight brought on average, over every
	// run - the shop keeps item slots for it and counts its healing.
	private static LearnedTab CrucibleSpoilsYieldTab()
	{
		var rows = new List<string[]>();
		if (BeastmasterRotation.SpoilsYield() is { } mean)
		{
			rows.Add([mean.Windows.ToString(), $"{mean.Items:0.00}", $"{mean.Gear:0.00}", $"{mean.Heal:P0}"]);
		}

		return new LearnedTab(Loc.Text("Crucible spoils"), [Loc.Text("Spoils counted"), Loc.Text("Items a fight"), Loc.Text("Gear a fight"), Loc.Text("Healing a fight")], rows);
	}

	// A1011 of the Crucible (concept 21, "Gerade der LP-Punkte"): what a board's result gave for the HP at the end, and
	// the points one more HP brings there - the last shop weighs gear that raises maximum HP by it.
	private static LearnedTab CrucibleHpPointsTab()
	{
		var counts = new Dictionary<uint, int>();
		lock (OtherConfiguration.CrucibleHpPointsGate)
		{
			foreach (var key in OtherConfiguration.CrucibleHpPoints.Keys)
			{
				counts[key >> 16] = counts.GetValueOrDefault(key >> 16) + 1;
			}
		}

		var rows = new List<string[]>();
		foreach (var (board, results) in counts)
		{
			rows.Add([board.ToString(), results.ToString(),
				CrucibleBoard.HpPointsPerHp(board) is { } slope ? slope.ToString("0.000") : "-"]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Crucible HP points"), [Loc.Text("Board"), Loc.Text("Results kept"), Loc.Text("Points a HP at the end")], rows);
	}

	/// <summary>
	/// Builds the tab of how many sleeps an enemy kind takes in a fight before it resists: the stored limit, the one
	/// that applies now (possibly borrowed from another kind) and the state of the lock.
	/// </summary>
	private static LearnedTab SleepLimitTab(string? game)
	{
		var rows = new List<string[]>();
		Dictionary<uint, int> diminishing;
		SleepLockMarks marks;
		lock (OtherConfiguration.SleepStoreGate)
		{
			diminishing = new Dictionary<uint, int>(OtherConfiguration.SleepDiminishing);
			marks = OtherConfiguration.SleepLocks.Copy();
		}

		var kinds = new HashSet<uint>(diminishing.Keys);
		kinds.UnionWith(marks.Limits.Keys);
		foreach (var kind in kinds)
		{
			var mark = marks.Limits.GetValueOrDefault(kind);
			var limit = SleepLockRules.LimitFor(diminishing, marks, kind, game, out var state);
			var lockText = mark is { Refuted: true }
				? Loc.Text("refuted: above {0}{1}", mark.Value, limit is { } other ? Loc.Text("; another kind's {0} applies", other) : string.Empty)
				: LockText(state, mark, game);
			rows.Add([KindLabel(kind), diminishing.TryGetValue(kind, out var file) ? file.ToString() : "-",
				limit?.ToString() ?? "-", lockText]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Sleep limits"), [Loc.Text("Enemy kind"), Loc.Text("In the file"), Loc.Text("Applies"), Loc.Text("Lock")], rows);
	}

	// A sleep lock's state in words (concept 13, "Stufe 4", 4b).
	private static string LockText(LockState state, SleepLockMark? mark, string? game)
	{
		return state switch
		{
			LockState.None => Loc.Text("none"),
			LockState.TakenOver => Loc.Text("taken over from an earlier version, one try left"),
			_ when game == null => Loc.Text("holds: game version not readable"),
			_ when mark is { Refuted: false } && mark.Game == game => Loc.Text("holds in this game version"),
			_ => Loc.Text("taken over, its try in this version spent"),
		};
	}

	// Marks a figure learned in an earlier game version than the running one (A1043); nothing while that cannot be read.
	private static string DotOrigin(int readings, string learnedIn, string? game)
	{
		return readings == 0 || game == null || learnedIn == game ? string.Empty : Loc.Text(" (earlier version)");
	}

	/// <summary>
	/// Builds the tab of damage over time measured on the party, per area and status: ticks and their strength, seen
	/// ends and the lifetime in seconds. Shows this game version's figures, or an earlier version's marked as such.
	/// </summary>
	private static LearnedTab DotTab(string? game)
	{
		var rows = new List<string[]>();
		lock (OtherConfiguration.DotStoreGate)
		{
			foreach (var (area, readings) in OtherConfiguration.DotOnParty)
			{
				foreach (var (status, reading) in readings.Statuses)
				{
					// What the rule reads: this version's figure once measured, else the version before's (A1043).
					var (ticks, amount, tickGame) = reading.TickRead();
					var (ends, lifetime, endGame) = reading.EndRead();
					rows.Add([$"{AreaName(area)} ({area})", StatusLabel(status), ticks.ToString(),
						$"{amount:F0}{DotOrigin(ticks, tickGame, game)}", ends.ToString(), $"{lifetime:F1} s{DotOrigin(ends, endGame, game)}"]);
				}
			}
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Damage over time"), [Loc.Text("Area"), Loc.Text("Status effect"), Loc.Text("Ticks"), Loc.Text("Per tick"), Loc.Text("Ends"), Loc.Text("Lifetime")], rows);
	}

	/// <summary>
	/// Builds the tab of enemy casts that lay a status punishing the player's actions: the status, whether spells are
	/// held for it or that was refuted, and the landings seen with and without it.
	/// </summary>
	private static LearnedTab PenaltyTab(string? game)
	{
		var rows = new List<string[]>();
		lock (OtherConfiguration.ActionPenaltyGate)
		{
			foreach (var (id, status) in OtherConfiguration.ActionPenaltyCasts)
			{
				var sighting = OtherConfiguration.ActionPenaltySightings.GetValueOrDefault(id);
				var here = sighting != null && game != null && sighting.Game == game;
				var before = sighting == null ? 1 : sighting.Before + (here ? 0 : sighting.With);
				rows.Add([ActionLabel(id), .. SourceCells(id), StatusLabel(status), sighting is { Refuted: true } ? Loc.Text("refuted: holds no spells") : Loc.Text("holds spells"),
					here ? Loc.Text("{0} with, {1} without", sighting!.With, sighting.Without) : "-", before.ToString()]);
			}
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Penalty casts"),
			[Loc.Text("Action"), .. SourceColumns, Loc.Text("Status laid"), Loc.Text("State"), Loc.Text("Landings in this version"), Loc.Text("With the status before")], rows);
	}

	/// <summary>
	/// Builds the tab of head markers judged as tankbusters: per area and marker, whether a lock says it announces none
	/// in this game version, and which hit followed it after how many seconds.
	/// </summary>
	private static LearnedTab MarkerTab(string? game)
	{
		var rows = new List<string[]>();
		var keys = new HashSet<string>(OtherConfiguration.TankbusterMarkerWithoutHit);
		keys.UnionWith(OtherConfiguration.TankbusterMarkerHits.Keys);
		foreach (var key in keys)
		{
			var split = key.IndexOf(':');
			var area = split > 0 && uint.TryParse(key[..split], out var territory) ? $"{AreaName(territory)} ({territory})" : Loc.Text("any (old entry, passed over)");
			var path = split > 0 ? key[(split + 1)..] : key;
			var mark = path.LastIndexOf(DataCenter.MarkerBossMark);
			var boss = mark > 0 && uint.TryParse(path[(mark + 1)..], out var nameId) ? CrucibleBoard.EnemyName(nameId) : string.Empty;
			path = mark > 0 ? $"{path[..mark]} - {boss}" : path;
			var locked = !OtherConfiguration.TankbusterMarkerWithoutHit.Contains(key) ? "-"
				: DataCenter.MarkerLockHolds(key, trace: false) ? Loc.Text("no tankbuster: holds in this game version")
				: game == null ? Loc.Text("taken over: game version not readable, counts as a tankbuster")
				: Loc.Text("taken over from an earlier version: counts as a tankbuster");
			var hit = OtherConfiguration.TankbusterMarkerHits.TryGetValue(key, out var after)
				? Loc.Text("{0} after {1:F1} s", ActionLabel(after.ActionId), after.Delay) : "-";
			rows.Add([$"{area} {path}", locked, hit]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Tankbuster markers"), [Loc.Text("Area and marker"), Loc.Text("Lock"), Loc.Text("Hit after it")], rows);
	}

	/// <summary>
	/// Builds the tab of the gazes whose own packet refuted how RSR reads them: per action whether RSR leaves it to the
	/// player in this game version, or turns for it again after an update.
	/// </summary>
	private static LearnedTab RefutedGazeTab()
	{
		var rows = new List<string[]>();
		foreach (var (id, refuted) in OtherConfiguration.RefutedGazes)
		{
			rows.Add([ActionLabel(id), .. SourceCells(id), OtherConfiguration.IsGazeRefuted(id, refuted.Inverted)
				? Loc.Text("refuted: RSR leaves it to you") : Loc.Text("from an earlier version: RSR turns for it again")]);
		}

		Sort(rows);
		return new LearnedTab(Loc.Text("Gazes left to you"), [Loc.Text("Action"), .. SourceColumns, Loc.Text("State")], rows);
	}

	private static void Sort(List<string[]> rows) => rows.Sort((a, b) => string.CompareOrdinal(a[0], b[0]));

	/// <summary>
	/// Returns an action as "name (id)" in the client's language, or "#id" when the sheet has no name. Names are
	/// cached.
	/// </summary>
	private static string ActionLabel(uint id)
	{
		if (!_learnedActionNames.TryGetValue(id, out var name))
		{
			name = Service.GetSheet<GAction>().GetRowOrDefault(id)?.Name.ToString() ?? string.Empty;
			_learnedActionNames[id] = name;
		}

		return name.Length > 0 ? $"{name} ({id})" : $"#{id}";
	}

	// Who used an enemy action last, and where; "-" until it comes again after a table from before A1350.
	private static string[] SourceCells(uint id)
	{
		if (LearnedSources.Of(id) is not { } source)
		{
			return ["-", "-"];
		}

		var enemy = source.Enemy != 0 ? CrucibleBoard.EnemyName(source.Enemy) : string.Empty;
		return [enemy.Length > 0 ? enemy : "-", $"{AreaName(source.Area)} ({source.Area})"];
	}

	/// <summary>
	/// Returns a status as "name (id)" in the client's language, or "#id" when the sheet has no name. Names are cached.
	/// </summary>
	private static string StatusLabel(uint id)
	{
		if (!_learnedStatusNames.TryGetValue(id, out var name))
		{
			name = Service.GetSheet<Status>().GetRowOrDefault(id)?.Name.ToString() ?? string.Empty;
			_learnedStatusNames[id] = name;
		}

		return name.Length > 0 ? $"{name} ({id})" : $"#{id}";
	}

	/// <summary>
	/// Returns the place name of a territory id in the client's language, or "?" when there is none. Names are cached.
	/// </summary>
	private static string AreaName(uint id)
	{
		if (!_learnedAreaNames.TryGetValue(id, out var name))
		{
			name = Service.GetSheet<TerritoryType>().GetRowOrDefault(id)?.PlaceName.ValueNullable?.Name.ToString() ?? string.Empty;
			_learnedAreaNames[id] = name;
		}

		return name.Length > 0 ? name : "?";
	}

	// The game names no enemy kind; a fighter of that kind in view lends its name.
	private static string KindLabel(uint kind)
	{
		foreach (var obj in ECommons.DalamudServices.Svc.Objects)
		{
			if (obj is IBattleChara chara && chara.BaseId == kind)
			{
				return $"{chara.Name.TextValue} ({kind})";
			}
		}

		return Loc.Text("kind {0}", kind);
	}
}
