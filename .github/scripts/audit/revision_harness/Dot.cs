// The learned damage over time per game version (concept 08, "Spielversion", A1043) against an oracle that knows only the
// history of readings: random runs of ticks and ends in moving and unreadable versions, saves merged with the file and
// loads, and the JSON round trip. The code under test is DotReading.cs as the plugin has it; the oracle restates the
// concept in its own words. Assumptions of the test, not claims about the game: four versions that only move forward,
// one entry.
using RotationSolver.Configuration;

static class DotHarness
{
	// One figure's history: each reading with the layer it belongs to - its version, or while that is unreadable the
	// version of the latest reading before (empty before any).
	sealed class FigureHistory
	{
		public List<(string Layer, float Value)> Readings = [];

		public List<(string Layer, float Value)> Saved = [];

		public void Add(float value, string? game)
		{
			var layer = game ?? (Readings.Count > 0 ? Readings[^1].Layer : string.Empty);
			Readings.Add((layer, value));
		}

		// Running: the newest layer with readings. Before: the newest older one with readings.
		public (string Game, int Count, float Value) Running() => Layer(Readings.Count == 0 ? null : Readings[^1].Layer);

		public (string Game, int Count, float Value) Before()
		{
			if (Readings.Count == 0)
			{
				return (string.Empty, 0, 0f);
			}

			var running = Readings[^1].Layer;
			string? before = null;
			foreach (var (layer, _) in Readings)
			{
				if (string.CompareOrdinal(layer, running) < 0 && (before == null || string.CompareOrdinal(layer, before) > 0))
				{
					before = layer;
				}
			}

			return Layer(before);
		}

		// What the rule reads: the running layer once it holds a reading, else the one before.
		public (int Count, float Value) Read()
		{
			var running = Running();
			if (running.Count > 0)
			{
				return (running.Count, running.Value);
			}

			var before = Before();
			return (before.Count, before.Value);
		}

		(string Game, int Count, float Value) Layer(string? game)
		{
			if (game == null)
			{
				return (string.Empty, 0, 0f);
			}

			var count = 0;
			var value = 0f;
			foreach (var (layer, v) in Readings)
			{
				if (layer == game)
				{
					count++;
					value = Math.Max(value, v);
				}
			}

			return (game, count, value);
		}
	}

	static readonly string[] Versions = ["2026.01.10.0000.0000", "2026.03.02.0000.0000", "2026.03.09.0000.0000/2026.03.01.0000.0000",
		"2026.06.20.0000.0000/2026.06.18.0000.0000"];

	public static int Run(int runs)
	{
		var failures = new Dictionary<string, int>();
		var first = new Dictionary<string, int>();
		foreach (var failure in Fixed())
		{
			failures[failure] = failures.GetValueOrDefault(failure) + 1;
			first.TryAdd(failure, -1);
		}

		for (var seed = 0; seed < runs; seed++)
		{
			foreach (var failure in OneRun(seed))
			{
				failures[failure] = failures.GetValueOrDefault(failure) + 1;
				first.TryAdd(failure, seed);
			}
		}

		if (failures.Count == 0)
		{
			Console.WriteLine($"{runs} damage over time runs: READ, LAYERS, SAVE, NO RETURN, ROUND TRIP hold on DotReading");
			return 0;
		}

		foreach (var (f, n) in failures) Console.WriteLine($"{f}: {n} damage over time runs, first seed {first[f]}");
		return 1;
	}

	// The case the design was corrected for: weakened twice, then a save must not bring the first version's strength back to
	// the place before, and a version without a tick yet reads the version before's.
	static IEnumerable<string> Fixed()
	{
		var reading = new DotReading();
		reading.AddTick(1000f, Versions[0]);
		reading.AddTick(500f, Versions[1]);
		var file = reading.Copy();
		reading.AddTick(300f, Versions[2]);
		reading = DotReading.Higher(file, reading);
		if (reading.TickRead().Amount != 300f || reading.PreviousTickAmount != 500f)
		{
			yield return "NO RETURN: a save brought a strength from two versions back";
		}

		reading.AddEnd(20f, Versions[2]);
		reading.AddEnd(12f, Versions[3]);
		if (reading.TickRead().Amount != 300f || reading.EndRead().Lifetime != 12f)
		{
			yield return "READ: one figure's new version moved the other";
		}
	}

	static IEnumerable<string> OneRun(int seed)
	{
		var rng = new Random(seed);
		var found = new HashSet<string>();
		var tick = new FigureHistory();
		var end = new FigureHistory();
		var memory = new DotReading();
		DotReading? file = null;
		var version = 0;
		for (var step = 0; step < 40; step++)
		{
			var roll = rng.Next(100);
			string? game = rng.Next(8) == 0 ? null : Versions[version];
			if (roll < 8 && version < Versions.Length - 1)
			{
				version++;
			}
			else if (roll < 50)
			{
				var value = rng.Next(1, 50) * 100f;
				memory.AddTick(value, game);
				tick.Add(value, game);
			}
			else if (roll < 75)
			{
				var value = rng.Next(1, 30);
				memory.AddEnd(value, game);
				end.Add(value, game);
			}
			else if (roll < 90)
			{
				// A save: merged with the file and written; what the readers see is the merge.
				file = file == null ? memory.Copy() : DotReading.Higher(file, memory);
				memory = file.Copy();
				tick.Saved = [.. tick.Readings];
				end.Saved = [.. end.Readings];
			}
			else if (file != null)
			{
				// A new session: the file, through its JSON; what was not saved is gone.
				memory = JsonConvert.DeserializeObject<DotReading>(JsonConvert.SerializeObject(file))!;
				tick.Readings = [.. tick.Saved];
				end.Readings = [.. end.Saved];
				if (Differs(memory, file))
				{
					found.Add("ROUND TRIP: a field of DotReading does not survive its JSON");
				}
			}

			Check(found, "tick", memory.TickRead(), (memory.TickGame, memory.Ticks, memory.TickAmount),
				(memory.PreviousTickGame, memory.PreviousTicks, memory.PreviousTickAmount), tick);
			Check(found, "end", memory.EndRead(), (memory.EndGame, memory.Ends, memory.Lifetime),
				(memory.PreviousEndGame, memory.PreviousEnds, memory.PreviousLifetime), end);
		}

		return found;
	}

	static void Check(HashSet<string> found, string figure, (int Count, float Value, string Game) read,
		(string Game, int Count, float Value) running, (string Game, int Count, float Value) before, FigureHistory truth)
	{
		var (count, value) = truth.Read();
		if (read.Count != count || read.Value != value)
		{
			found.Add($"READ: the {figure} read is not the running layer's, or the one before's while it is empty");
		}

		if (running != truth.Running())
		{
			found.Add($"LAYERS: the running {figure} layer is not the newest version's readings");
		}

		if (before != truth.Before() && !(before.Count == 0 && truth.Before().Count == 0))
		{
			found.Add($"SAVE: the {figure} layer before is not the newest older version's readings");
		}
	}

	static bool Differs(DotReading a, DotReading b) =>
		a.TickGame != b.TickGame || a.Ticks != b.Ticks || a.TickAmount != b.TickAmount || a.PreviousTickGame != b.PreviousTickGame
		|| a.PreviousTicks != b.PreviousTicks || a.PreviousTickAmount != b.PreviousTickAmount || a.EndGame != b.EndGame
		|| a.Ends != b.Ends || a.Lifetime != b.Lifetime || a.PreviousEndGame != b.PreviousEndGame || a.PreviousEnds != b.PreviousEnds
		|| a.PreviousLifetime != b.PreviousLifetime;
}
