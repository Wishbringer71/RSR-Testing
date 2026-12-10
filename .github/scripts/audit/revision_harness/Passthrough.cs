// The keys a revision does not revise (concept 13, "Stufe 7", A1050): the run counts beside the values in the Crucible's
// stores by rank pass from the old file to the table as they are, and get no layer; the values beside them revise as in
// every store. Fixed cases on the plugin's own declaration of CrucibleFightLoadsRankRevision; the key filter is the stub's
// (Stubs.cs), the encoding of the plugin (CrucibleBoard.RankKey: value even, runs odd).

namespace RotationSolver.Configuration
{
	internal partial class OtherConfiguration
	{
		internal static int RunPassthrough()
		{
			var found = new List<string>();
			Harness.Dir = Directory.CreateTempSubdirectory("passthrough").FullName;
			Harness.Game = "2026.01.01";
			ForgetGameVersion();
			try
			{
				// The old file: two values and the runs counted beside them.
				var old = new Dictionary<uint, int> { [0] = 40, [1] = 3, [2] = 25, [3] = 1 };
				lock (CrucibleFightLoadsGate)
				{
					CrucibleFightLoadsByRank = CrucibleFightLoadsRankRevision.Load(old);
				}

				if (CrucibleFightLoadsByRank.GetValueOrDefault(1u) != 3 || CrucibleFightLoadsByRank.GetValueOrDefault(3u) != 1)
				{
					found.Add("RUNS LOST: a run count did not pass to the table on load");
				}

				if (CrucibleFightLoadsByRank.GetValueOrDefault(0u) != 40 || CrucibleFightLoadsByRank.GetValueOrDefault(2u) != 25)
				{
					found.Add("VALUES LOST: a value of the old file is not in the table after the load");
				}

				// A lower clean reading of a value: the taken-over value still shows; the run counts are untouched.
				CrucibleFightLoadsRankRevision.Measure(0u, 30, true);
				var (entries, _) = CrucibleFightLoadsRankRevision.Snapshot();
				if (entries.ContainsKey(1u) || entries.ContainsKey(3u))
				{
					found.Add("RUNS REVISED: a run count got a layer, and a version change could refute it");
				}

				if (!entries.ContainsKey(0u) || !entries.ContainsKey(2u))
				{
					found.Add("VALUES NOT REVISED: a value got no layer");
				}

				if (CrucibleFightLoadsByRank.GetValueOrDefault(0u) != 40 || CrucibleFightLoadsByRank.GetValueOrDefault(1u) != 3)
				{
					found.Add("READING: a lower reading lowered a taken-over value at once, or touched a run count");
				}
			}
			finally
			{
				Directory.Delete(Harness.Dir, true);
			}

			if (found.Count > 0)
			{
				Console.WriteLine("passthrough FAILED: " + string.Join("; ", found));
				return 1;
			}

			Console.WriteLine("passthrough: run counts pass through the load without a layer, values revise beside them");
			return 0;
		}
	}
}
