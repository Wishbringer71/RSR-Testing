namespace RotationSolver.Engine.Helpers;

// K7 of the Crucible (concept 21, "Score mit Risiko", Z29, A1062): each run of a board kept one by one - the last runs per
// board, so a team's chance can be counted over whole runs instead of over the heaviest use of every run at once.
internal static partial class CrucibleBoard
{
	/// <summary>
	/// A1062: the runs kept per board. Odd, so a majority never ties; the smallest odd count above twice
	/// <see cref="SpreadRuns"/>, so a majority stands on more runs than the spread threshold and one run with a fallen
	/// familiar moves the chance by a fifth. More would hold an earlier game version longer (concept 13, Stufe 7).
	/// </summary>
	private const int RunsKept = 5;

	// A1062: the room of one run in the store - as many entries as a board's uses (FamiliarKeyStride), an encoding.
	private const uint RunStride = FamiliarKeyStride;

	/// <summary>A1062: the values of one run in CrucibleFamiliarRuns, each at its run's key plus the field.</summary>
	private enum RunField : uint
	{
		/// <summary>The order the runs were written in, from 1; 0 or missing for a slot never written.</summary>
		Sequence,

		/// <summary>The team's rank step (<see cref="TeamRank"/>); 0 unknown.</summary>
		RankStep,

		/// <summary>The familiars of the team.</summary>
		TeamSize,

		/// <summary>The familiars that fell in the run.</summary>
		Falls,

		/// <summary>1 when the final fight ended, 0 when the run ended before (lost, left, or more entries than kept).</summary>
		Finished,

		/// <summary>The entries that follow.</summary>
		EntryCount,

		/// <summary>The first entry: a use's loss in HP, or a campsite as the complement of the familiars that may rest
		/// there (0 unknown).</summary>
		FirstEntry,
	}

	/// <summary>
	/// A1062: one run of a board as kept - <paramref name="Entries"/> in the order of the run, a use as its loss in HP (above
	/// 0), a campsite as the complement of how many may rest there (<see cref="CampsiteLimitOf"/>).
	/// </summary>
	internal readonly record struct FamiliarRun(int Sequence, int RankStep, int TeamSize, int Falls, bool Finished, List<int> Entries);

	/// <summary>A1062: the familiars that may rest at a campsite entry of <see cref="FamiliarRun.Entries"/>; 0 unknown.</summary>
	internal static int CampsiteLimitOf(int entry) => ~entry;

	/// <summary>A1062: the fewest runs at a team's rank step or below that give it a chance - the spread threshold (A729).</summary>
	internal static int RunsForChance => SpreadRuns;

	// A1062: the run in progress - its board, entries, falls and team size, and the slot it was written to.
	private static uint _runBoard;
	private static bool _runWhole;
	private static readonly List<int> _runEntries = [];
	private static bool _runEntriesFull;
	private static int _runFalls;
	private static int _runTeamSize;
	private static int _runRecordedRun = -1;
	private static int _runSlot;
	private static int _runSequence;

	// A1062: the writes of runs so far - what the runs read last were read at.
	private static int _runsWritten;

	// A1062: the key of a run's field; null where it leaves a uint.
	private static uint? RunKey(uint board, int slot, uint field)
	{
		var wide = ((((ulong)board * RunsKept) + (ulong)slot) * RunStride) + field;
		return field < RunStride && wide <= uint.MaxValue ? (uint)wide : null;
	}

	// A1062: whether RSR has followed the player outside a board since it loaded - only then did a run begin at the board's
	// entry. Loaded on a board, the run so far is missing its first uses, and it never counts as finished.
	private static bool _outsideSeen;

	// A1062: outside a board.
	private static void NoteOutsideBoard() => _outsideSeen = true;

	// A1062: a new run on a board - called where the run counter moves on.
	private static void StartRunRecord(uint board)
	{
		_runBoard = board;
		_runWhole = _outsideSeen;
		_runEntries.Clear();
		_runEntriesFull = false;
		_runFalls = 0;
		_runTeamSize = 0;
	}

	// A1062: an entry of the run; past the room of a run the run stops being finished, so it never counts as carried.
	private static void AddRunEntry(int entry)
	{
		// The board is resolved from the territory's content row, which the first frame in it can still lack.
		if (_runBoard == 0)
		{
			_runBoard = CurrentBoard;
		}

		if (_runEntries.Count >= RunStride - (uint)RunField.FirstEntry)
		{
			_runEntriesFull = true;
			return;
		}

		_runEntries.Add(entry);
	}

	// A1062: a use's loss, in the run's order; a run already written (the final fight over) is written again with it.
	private static void NoteRunUse(uint loss)
	{
		AddRunEntry((int)Math.Min(int.MaxValue, loss));
		if (_runRecordedRun == _run)
		{
			RecordRun(true);
		}
	}

	// A1062: a campsite reached - one entry, none before the first use (nothing to heal) or right after another campsite.
	private static void NoteRunCampsite()
	{
		if (_runEntries.Count == 0 || _runEntries[^1] < 0)
		{
			return;
		}

		AddRunEntry(~(CrucibleRoute.CampsiteLimit() ?? 0));
	}

	// A1062: a run that ends without its final fight's end - lost or left - written as not finished, once; nothing without
	// a use.
	private static void CloseRunRecord()
	{
		if (_runRecordedRun != _run && _runEntries.Count > 0)
		{
			RecordRun(false);
		}
	}

	// A1062: a run counts as finished only where its final fight ended, it was followed from the board's entry and every
	// entry was kept.
	private static bool Whole(bool finished) => finished && _runWhole && !_runEntriesFull;

	// A1062: the run into its slot - on its first write the oldest slot of the board, after that the same one. A finished
	// run without a loss counts too: it is the run every team carries.
	private static void RecordRun(bool finished)
	{
		if (_runBoard == 0)
		{
			_runBoard = CurrentBoard;
		}

		var board = _runBoard;
		if (board == 0 || (!finished && _runEntries.Count == 0))
		{
			return;
		}

		var loss = 0L;
		var largest = 0;
		var camps = 0;
		lock (OtherConfiguration.CrucibleFamiliarRunsGate)
		{
			var store = OtherConfiguration.CrucibleFamiliarRuns;
			if (_runRecordedRun != _run)
			{
				var newest = 0;
				var oldest = int.MaxValue;
				for (var slot = 0; slot < RunsKept; slot++)
				{
					var sequence = RunKey(board, slot, (uint)RunField.Sequence) is { } key ? store.GetValueOrDefault(key) : 0;
					newest = Math.Max(newest, sequence);
					if (sequence < oldest)
					{
						oldest = sequence;
						_runSlot = slot;
					}
				}

				_runSequence = newest + 1;
				_runRecordedRun = _run;
			}

			if (RunKey(board, _runSlot, (uint)RunField.EntryCount) is not { } countKey)
			{
				return;
			}

			// The entries of the run this slot held before, past the new count, go.
			var before = store.GetValueOrDefault(countKey);
			for (var i = _runEntries.Count; i < before; i++)
			{
				if (RunKey(board, _runSlot, (uint)RunField.FirstEntry + (uint)i) is { } stale)
				{
					_ = store.Remove(stale);
				}
			}

			Set(RunField.Sequence, _runSequence);
			Set(RunField.RankStep, _teamRank);
			Set(RunField.TeamSize, _runTeamSize);
			Set(RunField.Falls, _runFalls);
			Set(RunField.Finished, Whole(finished) ? 1 : 0);
			Set(RunField.EntryCount, _runEntries.Count);
			for (var i = 0; i < _runEntries.Count; i++)
			{
				var entry = _runEntries[i];
				if (RunKey(board, _runSlot, (uint)RunField.FirstEntry + (uint)i) is { } at)
				{
					store[at] = entry;
				}

				if (entry > 0)
				{
					loss += entry;
					largest = Math.Max(largest, entry);
				}
				else
				{
					camps++;
				}
			}

			void Set(RunField field, int value)
			{
				if (RunKey(board, _runSlot, (uint)field) is { } key)
				{
					store[key] = value;
				}
			}
		}

		_runsWritten++;
		DefenseTrace.Line($"crucible board {board}: run recorded - rank step {_teamRank}, {_runTeamSize} familiars, {_runFalls} fell, "
			+ (Whole(finished) ? "the final fight ended" : !finished ? "ended before the final fight's end"
				: _runWhole ? "more entries than kept" : "followed from the middle of the board")
			+ $", {_runEntries.Count - camps} uses ({loss} HP, the largest {largest}), {camps} campsites; slot {_runSlot + 1} of {RunsKept}");
		_ = OtherConfiguration.SaveCrucibleFamiliarRuns();
	}

	// A1062: the runs read per board, each held while the store is the same dictionary and nothing was written since - the
	// team window and the learned tables read different boards in the same frame.
	private sealed class RunsRead
	{
		public Dictionary<uint, int>? Store;
		public int At = -1;
		public readonly List<FamiliarRun> Runs = [];
	}

	private static readonly Dictionary<uint, RunsRead> _runsRead = [];

	/// <summary>A1062: the boards with runs kept, for the learned tables.</summary>
	internal static SortedSet<uint> BoardsWithRuns()
	{
		var boards = new SortedSet<uint>();
		lock (OtherConfiguration.CrucibleFamiliarRunsGate)
		{
			foreach (var key in OtherConfiguration.CrucibleFamiliarRuns.Keys)
			{
				_ = boards.Add(key / RunStride / RunsKept);
			}
		}

		return boards;
	}

	/// <summary>
	/// A1062: the runs kept for <paramref name="board"/>, newest first; empty before one was written. The list is reused -
	/// read it before the next call for the same board after a run is written.
	/// </summary>
	internal static List<FamiliarRun> FamiliarRunsOf(uint board)
	{
		lock (OtherConfiguration.CrucibleFamiliarRunsGate)
		{
			var store = OtherConfiguration.CrucibleFamiliarRuns;
			if (!_runsRead.TryGetValue(board, out var read))
			{
				read = new RunsRead();
				_runsRead[board] = read;
			}

			if (ReferenceEquals(store, read.Store) && _runsWritten == read.At)
			{
				return read.Runs;
			}

			read.Store = store;
			read.At = _runsWritten;
			read.Runs.Clear();
			for (var slot = 0; slot < RunsKept; slot++)
			{
				var sequence = Value(slot, RunField.Sequence) ?? 0;
				if (sequence <= 0)
				{
					continue;
				}

				var count = Value(slot, RunField.EntryCount) ?? 0;
				var entries = new List<int>(count);
				for (var i = 0; i < count; i++)
				{
					if (RunKey(board, slot, (uint)RunField.FirstEntry + (uint)i) is { } at && store.TryGetValue(at, out var entry))
					{
						entries.Add(entry);
					}
				}

				read.Runs.Add(new FamiliarRun(sequence, Value(slot, RunField.RankStep) ?? 0, Value(slot, RunField.TeamSize) ?? 0,
					Value(slot, RunField.Falls) ?? 0, Value(slot, RunField.Finished) == 1 && entries.Count == count, entries));
			}

			read.Runs.Sort((a, b) => b.Sequence.CompareTo(a.Sequence));
			return read.Runs;

			int? Value(int slot, RunField field)
				=> RunKey(board, slot, (uint)field) is { } key && store.TryGetValue(key, out var value) ? value : null;
		}
	}
}
