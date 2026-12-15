using ECommons.ExcelServices;
using System.Diagnostics;

namespace RotationSolver.Updaters;

internal static partial class RotationUpdater
{
	/// <summary>
	/// The rotation that runs when none of <paramref name="rotations"/> is the chosen one: the first that is no extra
	/// rotation, else the first.
	/// </summary>
	private static ICustomRotation Fallback(List<ICustomRotation> rotations)
	{
		foreach (var rotation in rotations)
		{
			if (!rotation.IsExtra())
			{
				return rotation;
			}
		}

		return rotations[0];
	}

	/// <summary>
	/// Whether <paramref name="rotation"/> is the one that runs for the player's job and its combat type when nothing is
	/// chosen - the rotation whose settings a player who never chose one has stored under the empty choice (concept 03,
	/// "Jede Rotation ihre eigenen Werte", A1057).
	/// </summary>
	internal static bool IsFallback(ICustomRotation rotation, CombatType combatType)
		=> CustomRotationsLookup.TryGetValue(DataCenter.Job, out var byType)
			&& byType.TryGetValue(combatType, out var rotations)
			&& rotations.Count > 0
			&& Fallback(rotations).GetType() == rotation.GetType();

	/// <summary>
	/// Whether the game's thread may build the rotations of <paramref name="job"/> now (concept 24, "Der erste Aufbau der
	/// Rotationen eines Jobs", A1071): once their group is compiled on a background thread, or in a fight after waiting one
	/// GCD - longer, and the rotation loses more GCDs than the stood frame it avoids (0.45 to 1.1 s measured).
	/// </summary>
	/// <param name="compiledAhead">Whether the build finds the group compiled.</param>
	private static bool CompiledAhead(Job job, out bool compiledAhead)
	{
		compiledAhead = true;
		var waitedLongest = TimeSpan.Zero;
		foreach (var group in CustomRotations)
		{
			if (Array.IndexOf(group.ClassJobIds, job) < 0)
			{
				continue;
			}

			if (!WarmUp.Group(group.JobId.ToString(), group.Rotations, out var since))
			{
				compiledAhead = false;
				var waited = TimeSpan.FromMilliseconds(Environment.TickCount64 - since);
				if (waited > waitedLongest)
				{
					waitedLongest = waited;
				}
			}
		}

		return compiledAhead
			|| (DataCenter.InCombat && waitedLongest >= TimeSpan.FromSeconds(DataCenter.DefaultGCDTotal));
	}

	/// <summary>
	/// One build of a job's rotations on the game's thread, for the line that names what it cost there and how much of it
	/// was compiling (concept 24, "Der erste Aufbau der Rotationen eines Jobs", A1071).
	/// </summary>
	private sealed class RotationBuild(Job job, bool compiledAhead)
	{
		private readonly long _start = Stopwatch.GetTimestamp();
		private readonly TimeSpan _jit = System.Runtime.JitInfo.GetCompilationTime(currentThread: true);
		private readonly long _methods = System.Runtime.JitInfo.GetCompiledMethodCount(currentThread: true);

		public void Report(int forCombatType)
		{
			var built = 0;
			if (CustomRotationsLookup.TryGetValue(job, out var byType))
			{
				foreach (var rotations in byType.Values)
				{
					built += rotations.Count;
				}
			}

			var jit = System.Runtime.JitInfo.GetCompilationTime(currentThread: true) - _jit;
			var methods = System.Runtime.JitInfo.GetCompiledMethodCount(currentThread: true) - _methods;
			DefenseTrace.Line($"rotations of {job} built on the game thread: {built} ({forCombatType} for this combat type)"
				+ $" in {Stopwatch.GetElapsedTime(_start).TotalMilliseconds:F1} ms, JIT {jit.TotalMilliseconds:F1} ms for"
				+ $" {methods} method(s), {(compiledAhead ? "compiled ahead" : "not compiled ahead")}"
				+ $"{(DataCenter.InCombat ? ", in combat" : string.Empty)}");
		}
	}
}
