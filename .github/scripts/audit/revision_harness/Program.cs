// The driver of run.sh: the runs of learned_store_model.py, played against the revision store's C# code (concept 13,
// "Stufe 1"). The old file is handled as LearnedFile handles it - read with its backup, written as the highest valid value
// merged with the file, copied as the backup after reading back -, and the checks read the revision file the store wrote.
using RotationSolver.Configuration;

var runs = args.Length > 0 ? int.Parse(args[0]) : 300;
return OtherConfiguration.RoundTrip() && OtherConfiguration.RunHarness(runs) == 0 && LockHarness.Run(runs) == 0
	&& DotHarness.Run(runs) == 0 && MarkerHarness.Run(runs) == 0 && OtherConfiguration.RunPassthrough() == 0
	&& OtherConfiguration.RunHeld() == 0 && OtherConfiguration.RunVersions() == 0 ? 0 : 1;

namespace RotationSolver.Configuration
{
	internal partial class OtherConfiguration
	{
		const string Name = "HostileCastingAreaPotential";
		static readonly uint[] Ids = [1, 2, 3];

		sealed class Truth
		{
			public Dictionary<uint, List<float>> Values = [];
			public Dictionary<uint, int> Stored = new() { [1] = 0, [2] = 0, [3] = 0 };
			public Dictionary<uint, int> BroughtIn = new() { [1] = 0, [2] = 0, [3] = 0 };
			public Dictionary<(uint, string, int), int> ByRevision = [];
			public Dictionary<(uint, string, int), int> CleanByRevision = [];
			public bool CountsLost;
			public float? Highest(uint id, IEnumerable<float> extra)
			{
				var all = (Values.TryGetValue(id, out var v) ? v : []).Concat(extra).ToList();
				return all.Count > 0 ? all.Max() : null;
			}
		}

		static string P(string suffix = "") => Path.Combine(Harness.Dir, Name + suffix);

		static Dictionary<uint, float> LoadOld()
		{
			var path = P(".json");
			var existed = File.Exists(path);
			var value = ReadFile<Dictionary<uint, float>>(path);
			if (value == null && existed && !File.Exists(path))
			{
				value = ReadFile<Dictionary<uint, float>>(path + ".bak");
			}
			return value ?? [];
		}

		static void SaveOld(Dictionary<uint, float> snapshot)
		{
			var path = P(".json");
			Dictionary<uint, float>? disk = null;
			if (File.Exists(path))
			{
				try { disk = JsonConvert.DeserializeObject<Dictionary<uint, float>>(File.ReadAllText(path)); }
				catch { return; }
				if (disk == null) return;
			}
			foreach (var (id, v) in disk ?? [])
			{
				if (!IsValidAreaShare(v)) continue;
				snapshot[id] = snapshot.TryGetValue(id, out var m) ? Math.Max(m, v) : v;
			}
			WriteFile(path, JsonConvert.SerializeObject(snapshot, Formatting.Indented, SerializerSettings));
			var back = JsonConvert.DeserializeObject<Dictionary<uint, float>>(File.ReadAllText(path));
			if (back?.Count == snapshot.Count) File.Copy(path, path + ".bak", true);
		}

		static RevisionFile<float>? DiskRev()
		{
			var path = P(".rev.json");
			if (!File.Exists(path)) return null;
			return JsonConvert.DeserializeObject<RevisionFile<float>>(File.ReadAllText(path), DeserializerSettings);
		}

		// The tankbuster table's file through the JSON reader and back, and an invalid value as quarantine text: a field
		// the reader drops, or a value that does not come back, would lose a layer at every load.
		internal static bool RoundTrip()
		{
			var layer = new RevisionLayer<TankbusterReading>
			{
				Game = "2026.10.14.0000.0000/2026.10.14.0000.0000", Method = 1, Count = 3, Clean = 2, Low = 0.4f, High = 1.7f,
				Value = new TankbusterReading { Unmitigated = 1.7f, UnderVulnerability = 2.1f, AimedOnly = true, Span = 4.5f },
			};
			var file = new RevisionFile<TankbusterReading>
			{
				Entries = { [42] = new RevisionEntry<TankbusterReading> { Current = layer, Inherited = layer.Copy(),
					Quarantined = new RevisionQuarantine { Value = JsonConvert.SerializeObject(float.NaN, SerializerSettings), Count = 1 } } },
			};
			var text = JsonConvert.SerializeObject(file, Formatting.Indented, SerializerSettings);
			var back = JsonConvert.DeserializeObject<RevisionFile<TankbusterReading>>(text, DeserializerSettings);
			var again = JsonConvert.SerializeObject(back, Formatting.Indented, SerializerSettings);
			if (text != again)
			{
				Console.WriteLine("ROUND TRIP FAILED:\n" + text + "\n---\n" + again);
				return false;
			}

			Console.WriteLine("round trip ok: a tankbuster entry with both layers and a quarantined NaN comes back as written");
			return true;
		}

		// A revision file held by another program while the store loads (concept 13, "Die Werte und ihr Schutz"): the readers
		// get its backup, the trace says LOAD FAILED, and the session's saves leave the file as it is - written over, it
		// would carry the readings of a store that never saw the file's own.
		internal static int RunHeld()
		{
			Harness.Dir = Path.Combine(Path.GetTempPath(), "revtest", "held");
			if (Directory.Exists(Harness.Dir)) Directory.Delete(Harness.Dir, true);
			Directory.CreateDirectory(Harness.Dir);
			Harness.Game = "1";
			RevisedStore<float> Store() => new(Name, 1, Math.Max, IsValidAreaShare, share => share,
				() => HostileCastingAreaPotential, null, "area table");

			var first = Store();
			HostileCastingAreaPotential = first.Load(LoadOld());
			first.Measure(1, 0.3f, true);
			first.Save(first.Snapshot());
			var before = File.ReadAllBytes(P(".rev.json"));
			if (!File.Exists(P(".rev.json.bak")))
			{
				Console.WriteLine("HELD: no backup after the first save");
				return 1;
			}

			var second = Store();
			Harness.Log.Clear();
			using (new FileStream(P(".rev.json"), FileMode.Open, FileAccess.Read, FileShare.None))
			{
				HostileCastingAreaPotential = second.Load(LoadOld());
			}

			var failures = new List<string>();
			if (!HostileCastingAreaPotential.TryGetValue(1u, out var seen) || seen != 0.3f) failures.Add("the readers did not get the backup");
			if (!Harness.Log.Any(line => line.Contains("LOAD FAILED"))) failures.Add("the trace does not say LOAD FAILED");
			second.Measure(1, 0.5f, true);
			second.Save(second.Snapshot());
			if (!File.ReadAllBytes(P(".rev.json")).SequenceEqual(before)) failures.Add("the held file was written over");
			Harness.Log.Clear();
			if (failures.Count > 0)
			{
				Console.WriteLine("HELD: " + string.Join("; ", failures));
				return 1;
			}

			Console.WriteLine("held file ok: read from its backup, LOAD FAILED in the trace, not written over that session");
			return 0;
		}

		// The evidence across versions (concept 13, rule 2), each version a session of its own on the same files: a weakened
		// varying hit is refuted by what several versions measured together, its begun evidence still read where it is the
		// higher; one confirming reading does not make a varying hit look fixed.
		internal static int RunVersions()
		{
			var failures = new List<string>();
			float Play(string name, params float[][] versions)
			{
				Harness.Dir = Path.Combine(Path.GetTempPath(), "revtest", name);
				if (Directory.Exists(Harness.Dir)) Directory.Delete(Harness.Dir, true);
				Directory.CreateDirectory(Harness.Dir);
				var game = 0;
				foreach (var readings in versions)
				{
					Harness.Game = $"{++game}";
					var store = new RevisedStore<float>(Name, 1, Math.Max, IsValidAreaShare, share => share,
						() => HostileCastingAreaPotential, null, "area table");
					HostileCastingAreaPotential = store.Load([]);
					foreach (var reading in readings) store.Measure(1, reading, true);
					store.Save(store.Snapshot());
				}

				Harness.Log.Clear();
				return HostileCastingAreaPotential[1];
			}

			// Three readings that vary stand against one low reading per version; the third version refutes them, and the
			// highest of what the versions began is read, not the last reading alone.
			if (Play("weakened", [0.5f, 0.25f, 0.5f], [0.2f], [0.1f]) != 0.5f) failures.Add("two readings refuted three");
			if (Play("weakened3", [0.5f, 0.25f, 0.5f], [0.2f], [0.1f], [0.1f]) != 0.2f) failures.Add("the evidence begun was not counted or not read");
			if (Play("varying", [0.5f, 0.25f, 0.5f], [0.5f], [0.25f, 0.25f]) != 0.5f) failures.Add("one confirming reading made a varying hit look fixed");
			if (Play("relearned", [0.5f, 0.25f, 0.5f], [0.5f, 0.5f, 0.5f], [0.25f]) != 0.25f) failures.Add("a version that knows as much did not become the evidence");
			if (failures.Count > 0)
			{
				Console.WriteLine("VERSIONS: " + string.Join("; ", failures));
				return 1;
			}

			Console.WriteLine("versions ok: readings of several versions refute together, one confirming reading keeps the spread");
			return 0;
		}

		internal static int RunHarness(int runs)
		{
			var failures = new Dictionary<string, int>();
			var firstSeed = new Dictionary<string, int>();
			for (var seed = 0; seed < runs; seed++)
			{
				foreach (var f in Run(seed))
				{
					failures[f] = failures.GetValueOrDefault(f) + 1;
					firstSeed.TryAdd(f, seed);
				}
			}
			if (failures.Count == 0)
			{
				Console.WriteLine($"{runs} runs: READ, LOST, DOUBLED, CURRENT, DELETED, CONFIRMED, REVIVED hold on the C# store"
					+ $" ({Refutations} refutation(s) seen)");
				return 0;
			}
			foreach (var (f, n) in failures) Console.WriteLine($"{f}: {n} runs, first seed {firstSeed[f]}");
			return 1;
		}

		// Stage 3: refutations the runs reached - the self-test needs some for its stage 3 mutants.
		static int Refutations;

		static HashSet<string> Run(int seed)
		{
			var rng = new Random(seed);
			// A fixed hit a patch weakens: entry 1 lands within a roll of 0.45 in game 1 and of 0.12 from game 2 on, so that
			// the lowering rules of stage 3 run (concept 13, "Stufe 3").
			var weakened = rng.NextDouble() < 0.6;
			Harness.Dir = Path.Combine(Path.GetTempPath(), "revtest", seed.ToString());
			if (Directory.Exists(Harness.Dir)) Directory.Delete(Harness.Dir, true);
			Directory.CreateDirectory(Harness.Dir);
			var found = new HashSet<string>();
			var legacy = new Dictionary<uint, float>();
			foreach (var id in Ids) if (rng.NextDouble() < 0.7) legacy[id] = (float)Math.Round(0.05 + rng.NextDouble() * 0.55, 3);
			if (rng.NextDouble() < 0.3) legacy[Ids[rng.Next(3)]] = rng.NextDouble() < 0.5 ? 9.41f : -0.2f;
			File.WriteAllText(P(".json"), JsonConvert.SerializeObject(legacy));
			var truth = NewTruth(legacy);
			int game = 1, method = 1;
			for (var s = 0; s < 14; s++)
			{
				var between = rng.NextDouble();
				if (between < 0.15) game++;
				else if (between < 0.2) method++;
				else if (between < 0.25 && File.Exists(P(".rev.json")))
				{
					File.WriteAllText(P(".rev.json"), "garbage{");
					if (rng.NextDouble() < 0.3) { File.WriteAllText(P(".rev.json.bak"), "garbage{"); truth.CountsLost = true; }
				}
				else if (between < 0.28 && File.Exists(P(".json")) && File.Exists(P(".json.bak"))
					&& File.ReadAllText(P(".json")) == File.ReadAllText(P(".json.bak")))
				{
					File.WriteAllText(P(".json"), "garbage{");
				}
				else if (between < 0.31)
				{
					File.Delete(P(".rev.json"));
					File.Delete(P(".json"));
					truth = NewTruth([]);
				}
				else if (between < 0.36)
				{
					Dictionary<uint, float> old = [];
					try { if (File.Exists(P(".json"))) old = JsonConvert.DeserializeObject<Dictionary<uint, float>>(File.ReadAllText(P(".json"))) ?? []; }
					catch { old = []; }
					old = old.Where(p => IsValidAreaShare(p.Value)).ToDictionary(p => p.Key, p => p.Value);
					for (var r = 0; r < 6; r++)
					{
						var id = Ids[rng.Next(3)];
						var v = (float)Math.Round(0.05 + rng.NextDouble() * 0.75, 3);
						if (v > old.GetValueOrDefault(id, -1f))
						{
							if (v > (truth.Highest(id, []) ?? -1f)) truth.BroughtIn[id]++;
							old[id] = v;
							truth.Values.TryAdd(id, []);
							truth.Values[id].Add(v);
						}
					}
					File.WriteAllText(P(".json"), JsonConvert.SerializeObject(old));
					continue;
				}

				var readable = rng.NextDouble();
				var knownFrom = readable < 0.8 ? 0 : readable < 0.9 ? rng.Next(1, 7) : 7;
				var finishes = rng.NextDouble() > 0.05;
				var store = new RevisedStore<float>(Name, method, Math.Max, IsValidAreaShare, share => share,
					() => HostileCastingAreaPotential, null, "area table");
				var running = $"{game}";
				Harness.Game = knownFrom == 0 ? running : null;
				HostileCastingAreaPotential = [];
				if (finishes)
				{
					HostileCastingAreaPotential = store.Load(LoadOld());
					Check(truth, [], found, "load", knownFrom == 0 ? running : null, method, store.Confirmed, store.Snapshot().Entries);
				}
				var session = new List<(uint Id, float Value, string? Running, bool Clean)>();
				for (var r = 0; r < 6; r++)
				{
					Harness.Game = r + 1 >= knownFrom ? running : null;
					var id = Ids[rng.Next(3)];
					float v = rng.NextDouble() < 0.08 ? new[] { float.NaN, 1.7f, -0.1f }[rng.Next(3)] : (float)Math.Round(0.05 + rng.NextDouble() * 0.75, 3);
					if (weakened && id == 1 && IsValidAreaShare(v))
					{
						v = (float)Math.Round((game == 1 ? 0.45 : 0.12) * (0.95 + rng.NextDouble() * 0.1), 4);
					}
					var clean = rng.NextDouble() > 0.2;
					store.Measure(id, v, clean);
					if (IsValidAreaShare(v)) session.Add((id, v, Harness.Game, clean));
					// A clean reading taken in the running version confirms its entry at once (concept 13, "Stufe 2").
					if (finishes && clean && IsValidAreaShare(v) && Harness.Game == running && !store.Confirmed(id)) found.Add("CONFIRMED");
					if (finishes)
					{
						var layers = store.Snapshot();
						// As LearnedFile.PrepareWrite: the old file's snapshot raised to everything the store knows.
						var forOld = new Dictionary<uint, float>(HostileCastingAreaPotential);
						store.RaiseToKnown(forOld);
						SaveOld(forOld);
						store.Save(layers);
						foreach (var (sid, sv, srun, sclean) in session)
						{
							truth.Values.TryAdd(sid, []);
							truth.Values[sid].Add(sv);
							truth.Stored[sid]++;
							if (srun != null) truth.ByRevision[(sid, srun, method)] = truth.ByRevision.GetValueOrDefault((sid, srun, method)) + 1;
							if (srun != null && sclean) truth.CleanByRevision[(sid, srun, method)] = truth.CleanByRevision.GetValueOrDefault((sid, srun, method)) + 1;
						}
						session.Clear();
						Check(truth, [], found, "reading", Harness.Game, method, null, store.Snapshot().Entries);
					}
					else
					{
						store.Save(store.Snapshot());
					}
				}
			}
			Refutations += Harness.Log.Count(line => line.Contains("refuted ("));
			Harness.Log.Clear();
			return found;
		}

		static Truth NewTruth(Dictionary<uint, float> legacy)
		{
			var t = new Truth();
			foreach (var (id, v) in legacy)
			{
				t.BroughtIn[id] = 1;
				if (IsValidAreaShare(v)) t.Values[id] = [v];
			}
			return t;
		}

		static void Check(Truth truth, List<(uint, float, string?)> pending, HashSet<string> found, string where, string? running, int method,
			Func<uint, bool>? confirmed, Dictionary<uint, RevisionEntry<float>> memory)
		{
			var disk = DiskRev();
			foreach (var id in Ids)
			{
				var expected = truth.Highest(id, []);
				var seen = HostileCastingAreaPotential.TryGetValue(id, out var s) ? s : (float?)null;
				memory.TryGetValue(id, out var mem);
				if (seen is { } sv && !IsValidAreaShare(sv)) found.Add("READ");
				// Stage 3: the readers see the highest reading not refuted; the refuted place holds the rest.
				var refuted = mem?.Refuted?.Value;
				if (expected != seen && !(expected != null && refuted != null && Math.Max(seen ?? -1f, refuted.Value) == expected))
				{
					found.Add(expected == null ? "DELETED" : "READ");
				}

				// A refuted value never comes back to be read: not from the old file, not from the file's taken-over layer.
				if (mem?.Refuted is { } gone && mem.Inherited is { } back
					&& ((back.Method == 0 && back.Game.Length == 0 && back.Value <= gone.Value)
						|| (back.Game.Length > 0 && back.Game == gone.Game && back.Method == gone.Method)))
				{
					found.Add("REVIVED");
				}
				// Loaded in a readable version: confirmed exactly where that version has a clean reading.
				if (confirmed != null && running != null && !truth.CountsLost
					&& confirmed(id) != truth.CleanByRevision.GetValueOrDefault((id, running, method)) > 0) found.Add("CONFIRMED");
				if (where != "reading" || disk == null) continue;
				disk.Entries.TryGetValue(id, out var e);
				var counted = (e?.Current?.Count ?? 0) + (e?.Inherited?.Count ?? 0) + (e?.Refuted?.Count ?? 0);
				if (!truth.CountsLost && counted < truth.Stored[id]) found.Add("LOST");
				if (counted > truth.Stored[id] + truth.BroughtIn[id]) found.Add("DOUBLED");
				if (running != null && !truth.CountsLost)
				{
					var under = truth.ByRevision.GetValueOrDefault((id, running, method));
					var cur = e?.Current;
					if (under > 0 && (cur == null || cur.Game != running || cur.Method != method || cur.Count != under)) found.Add("CURRENT");
				}
			}
		}
	}
}
