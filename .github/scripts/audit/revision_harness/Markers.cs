// The hits after a tankbuster marker per game version (concept 13, "Stufe 6", Markertreffer, A1047) against an oracle
// that keeps only the history of readings: random runs of hits in versions that move forward or cannot be read, another
// action now and then, outliers, and the JSON round trip between sessions. The code under test is
// OtherConfiguration.MeasureMarkerHit as the plugin has it; the oracle restates the concept in its own words. Assumptions
// of the test, not claims about the game: four versions, one marker, two actions.
using Newtonsoft.Json;
using RotationSolver.Configuration;

static class MarkerHarness
{
	const string Key = "1:vfx/lockon/eff/tank_lockon01i.avfx";
	// Seconds a delay scatters by at the same place of a fight (concept 13, "Toleranz des Verzugs", A1262).
	const float Tolerance = 0.2f;
	static readonly string[] Versions = ["2026.01.01", "2026.02.01", "2026.03.01", "2026.04.01"];

	// The oracle: what the concept says the entry holds after these readings.
	sealed class Oracle
	{
		public uint Action;
		public float Delay;
		public float Longest;
		public string? Confirmed;
		// The later readings of one other version in a row, since the last one that confirmed.
		public string? LaterIn;
		public List<float> Later = [];
		public int Refutations;
		// Every reading of the action per version that could be read; two of one version apart beyond the tolerance, and the
		// marker stands before hits at several times.
		readonly Dictionary<string, List<float>> _byVersion = [];
		public bool Scatters => _byVersion.Values.Any(r => r.Max() > r.Min() + Tolerance);

		public void Read(uint action, float delay, string? game)
		{
			if (Action != action)
			{
				// Another action: the marker announced something else; it starts over.
				Action = action;
				Delay = delay;
				Longest = delay;
				Confirmed = game;
				LaterIn = null;
				Later = [];
				_byVersion.Clear();
				Keep(delay, game);
				return;
			}

			Keep(delay, game);
			Longest = Math.Max(Longest, delay);
			var later = delay > Delay + Tolerance;
			if (!later)
			{
				Delay = Math.Min(Delay, delay);
				Confirmed = game ?? Confirmed;
				LaterIn = null;
				Later = [];
				return;
			}

			if (game == null || game == Confirmed)
			{
				return;
			}

			if (LaterIn != game)
			{
				LaterIn = game;
				Later = [];
			}

			Later.Add(delay);
			if (!Scatters && Later.Count >= 3 && Later.Max() <= Later.Min() + Tolerance)
			{
				Delay = Later.Min();
				Confirmed = game;
				LaterIn = null;
				Later = [];
				Refutations++;
			}
		}

		void Keep(float delay, string? game)
		{
			if (game == null)
			{
				return;
			}

			if (!_byVersion.TryGetValue(game, out var readings))
			{
				_byVersion[game] = readings = [];
			}

			readings.Add(delay);
		}

		// Seconds after the delay in which the hit can still come.
		public float Wait => Scatters || Later.Count > 0 ? Longest - Delay : 0f;
	}

	// Fixed sequences for the cases random runs reach seldom: (readings as action, delay, game), the delay and version the
	// entry must hold after them.
	static readonly (string Name, (uint Action, float Delay, string? Game)[] Readings, float Delay, string? Game)[] Cases =
	[
		("three later in a new version refute, the shortest stays", [(10, 6f, "a"), (10, 9.1f, "b"), (10, 9f, "b"), (10, 9.15f, "b")], 9f, "b"),
		("a hit laid 0.4 s later refutes", [(10, 5f, "a"), (10, 5.4f, "b"), (10, 5.42f, "b"), (10, 5.41f, "b")], 5.4f, "b"),
		("network scatter confirms", [(10, 5f, "a"), (10, 5.14f, "b"), (10, 5.14f, "b"), (10, 5.14f, "b")], 5f, "b"),
		("later readings half a second apart refute nothing", [(10, 6f, "a"), (10, 9f, "b"), (10, 9.5f, "b"), (10, 9.2f, "b")], 6f, "a"),
		("one later reading refutes nothing", [(10, 6f, "a"), (10, 9f, "b")], 6f, "a"),
		("later readings in the confirmed version refute nothing", [(10, 6f, "a"), (10, 9f, "a"), (10, 9f, "a"), (10, 9f, "a")], 6f, "a"),
		("scattered later readings refute nothing", [(10, 6f, "a"), (10, 9f, "b"), (10, 12f, "b"), (10, 9f, "b")], 6f, "a"),
		("a confirming hit in an unreadable version drops the later ones", [(10, 6f, "a"), (10, 9f, "b"), (10, 9f, "b"), (10, 6f, null), (10, 9f, "b")], 6f, "a"),
		("a marker once seen before hits at two times in one version refutes nothing", [(10, 6f, "a"), (10, 9f, "a"), (10, 9f, "b"), (10, 9f, "b"), (10, 9f, "b")], 6f, "a"),
		("an early and then three late hits in the new version refute nothing", [(10, 6f, "a"), (10, 6f, "b"), (10, 9f, "c"), (10, 6f, "c"), (10, 9f, "d"), (10, 9f, "d"), (10, 9f, "d")], 6f, "c"),
		("another action replaces", [(10, 6f, "a"), (11, 9f, "b")], 9f, "b"),
	];

	public static int Run(int runs)
	{
		var failures = new Dictionary<string, int>();
		var first = new Dictionary<string, int>();
		foreach (var (name, readings, delay, game) in Cases)
		{
			OtherConfiguration.TankbusterMarkerHits = [];
			foreach (var (action, at, version) in readings)
			{
				Harness.Game = version;
				OtherConfiguration.ForgetGameVersion();
				OtherConfiguration.MeasureMarkerHit(Key, action, at, out _);
			}

			var entry = OtherConfiguration.TankbusterMarkerHits[Key];
			if (entry.Delay != delay || entry.Game != game)
			{
				failures[$"CASE {name}: {entry.Delay} s in {entry.Game ?? "none"}, not {delay} s in {game ?? "none"}"] = 1;
				first.TryAdd($"CASE {name}: {entry.Delay} s in {entry.Game ?? "none"}, not {delay} s in {game ?? "none"}", 0);
			}
		}

		var refuted = 0;
		for (var seed = 0; seed < runs; seed++)
		{
			foreach (var failure in OneRun(seed, ref refuted))
			{
				failures[failure] = failures.GetValueOrDefault(failure) + 1;
				first.TryAdd(failure, seed);
			}
		}

		if (refuted == 0)
		{
			failures["NO REFUTATION in any run - the runs do not reach the rule"] = 1;
			first.TryAdd("NO REFUTATION in any run - the runs do not reach the rule", 0);
		}

		if (failures.Count == 0)
		{
			Console.WriteLine($"{Cases.Length} marker cases and {runs} marker runs ({refuted} refutations): ACTION, DELAY, LONGEST, SCATTER, MISSED, VERSION, LATER, ROUND TRIP hold on the C# store");
			return 0;
		}

		foreach (var (f, n) in failures) Console.WriteLine($"{f}: {n} marker runs, first seed {first[f]}");
		return 1;
	}

	static IEnumerable<string> OneRun(int seed, ref int refuted)
	{
		var rng = new Random(seed);
		OtherConfiguration.TankbusterMarkerHits = [];
		var oracle = new Oracle();
		var found = new List<string>();
		var version = 0;
		var baseDelay = 4f + (float)rng.NextDouble() * 6f;
		var steps = 10 + rng.Next(40);
		// Some runs lay the hit late often within one version - a marker before hits at two times -, so later readings in
		// the version that confirmed the delay come in a row and must not refute it.
		var lateShare = rng.NextDouble() < 0.3 ? 0.5 : 0.08;
		// Some runs cannot read the version often: a confirming hit then still drops the gathered later readings.
		var unreadableShare = rng.NextDouble() < 0.3 ? 0.4 : 0.1;
		for (var step = 0; step < steps; step++)
		{
			if (rng.NextDouble() < 0.15 && version < Versions.Length - 1)
			{
				version++;
				// A patch may lay the hit later, earlier or leave it.
				var move = rng.Next(3);
				baseDelay *= move == 0 ? 1.3f + (float)rng.NextDouble() : move == 1 ? 0.7f : 1f;
			}

			var game = rng.NextDouble() < unreadableShare ? null : Versions[version];
			Harness.Game = game;
			OtherConfiguration.ForgetGameVersion();
			var action = rng.NextDouble() < 0.08 ? 11u : 10u;
			// The scatter measured where the hit follows at a set time, and a little beyond it.
			var jitter = ((float)rng.NextDouble() - 0.5f) * 0.24f;
			var outlier = rng.NextDouble() < lateShare ? 1.4f : 1f;
			var delay = (baseDelay * outlier) + jitter;
			// A miss before this hit: any hit, whatever its action or delay, clears it.
			if (rng.NextDouble() < 0.2 && OtherConfiguration.TankbusterMarkerHits.TryGetValue(Key, out var missed))
			{
				missed.Missed = true;
			}

			OtherConfiguration.MeasureMarkerHit(Key, action, delay, out var line);
			var before = oracle.Refutations;
			oracle.Read(action, delay, game);
			if ((line != null) != (oracle.Refutations > before))
			{
				found.Add(line != null ? "LATER: refuted where the concept keeps the delay" : "LATER: kept where the concept refutes");
			}

			if (rng.NextDouble() < 0.2)
			{
				// A new session: the file written and read again.
				var text = JsonConvert.SerializeObject(OtherConfiguration.TankbusterMarkerHits);
				OtherConfiguration.TankbusterMarkerHits = JsonConvert.DeserializeObject<Dictionary<string, TankbusterMarkerHit>>(text) ?? [];
				if (!OtherConfiguration.TankbusterMarkerHits.ContainsKey(Key))
				{
					found.Add("ROUND TRIP: the entry was lost");
					break;
				}
			}

			var entry = OtherConfiguration.TankbusterMarkerHits[Key];
			if (entry.ActionId != oracle.Action)
			{
				found.Add("ACTION: another action does not replace the entry");
			}
			else if (entry.Delay != oracle.Delay)
			{
				found.Add("DELAY: the entry's delay differs from the concept");
			}
			else if (entry.Missed)
			{
				found.Add("MISSED: a hit leaves the note of a miss standing");
			}
			else if (entry.Latest != oracle.Longest)
			{
				found.Add("LONGEST: the entry does not keep the longest delay of its action");
			}
			else if (entry.IsScattered != oracle.Scatters || entry.Scatter != oracle.Wait)
			{
				found.Add("SCATTER: the entry tells hits at several times, or how long one can still come, otherwise than the concept");
			}
			else if (entry.Game != oracle.Confirmed)
			{
				found.Add("VERSION: the entry's game version differs from the concept");
			}

			if (found.Count > 0)
			{
				break;
			}
		}

		refuted += oracle.Refutations;
		return found;
	}
}
