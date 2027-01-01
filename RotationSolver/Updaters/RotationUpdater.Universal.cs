using ECommons.ExcelServices;
using System.Diagnostics;

namespace RotationSolver.Updaters;

internal static partial class RotationUpdater
{
	// A duty rotation whose constructor failed, until the duty or the choice changes: built again every cycle it would fail
	// and warn every cycle (A1694).
	private static Type? _failedDutyRotation;

	/// <summary>
	/// Reads the stored options into the rotations that run now. A rotation keeps them in its own properties and takes them over
	/// when it is chosen, so settings replaced as a whole acted on it only after a change of job (A1562).
	/// </summary>
	internal static void ApplyStoredOptions()
	{
		Apply(DataCenter.CurrentRotation?.Configs);
		Apply(DataCenter.CurrentDutyRotation?.Configs);

		static void Apply(IRotationConfigSet? set)
		{
			if (set == null)
			{
				return;
			}

			foreach (var config in set.Configs)
			{
				(config as RotationConfigBase)?.ApplyStoredValue();
			}
		}
	}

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

	// The answers of OwnsUnchosenValues for the rotations registered; the settings window asks for each option per frame.
	private static readonly Dictionary<(Job, CombatType), Type?> _unchosenOwners = [];
	private static CustomRotationGroup[]? _unchosenOwnersOf;

	/// <summary>
	/// Whether the values a player who never chose a rotation stored under the empty choice belong to
	/// <paramref name="rotation"/>: the first registered for the player's job and the combat type that is no extra rotation.
	/// Registered, not loaded - while it cannot be built another one runs in its place, and that one must not take its
	/// values (concept 03, "Jede Rotation ihre eigenen Werte", A1057, A1459).
	/// </summary>
	internal static bool OwnsUnchosenValues(ICustomRotation rotation, CombatType combatType)
	{
		if (!ReferenceEquals(_unchosenOwnersOf, CustomRotations))
		{
			_unchosenOwners.Clear();
			_unchosenOwnersOf = CustomRotations;
		}

		var job = DataCenter.Job;
		if (!_unchosenOwners.TryGetValue((job, combatType), out var owner))
		{
			_unchosenOwners[(job, combatType)] = owner = UnchosenOwner(job, combatType);
		}

		return owner == rotation.GetType();
	}

	/// <summary>
	/// Returns the first registered rotation type of the job for this combat type that is neither disabled, nor of a
	/// type not allowed for the job, nor an extra rotation; null if there is none. Creates no rotation.
	/// </summary>
	private static Type? UnchosenOwner(Job job, CombatType combatType)
	{
		foreach (var group in CustomRotations)
		{
			if (Array.IndexOf(group.ClassJobIds, job) < 0)
			{
				continue;
			}

			foreach (var type in group.Rotations)
			{
				if (type.GetCustomAttribute<RotationAttribute>() is { Disabled: false } attribute
					&& attribute.Type == combatType
					&& DataCenter.IsRotationTypeAllowed(job, attribute.RotationType)
					&& type.GetCustomAttribute<ExtraRotationAttribute>() == null)
				{
					return type;
				}
			}
		}

		return null;
	}

	// Names a rotation was stored under that its class name does not give. "WHM_Reborn" of the former ExtraRotations would
	// otherwise name the rotation RSR ships.
	private static readonly Dictionary<string, Type> _renamedRotations = new()
	{
		["RotationSolver.ExtraRotations.Healer.WHM_Reborn"] = typeof(Rotations.Healer.WhiteMage.BeirutaWHM),
		["DefaultRotations.Duty.BozjaDefault"] = typeof(Rotations.Duties.BozjaReborn),
	};

	/// <summary>
	/// The value of the setting <paramref name="name"/> stored under a name <paramref name="type"/> had before, or null:
	/// the same class in another namespace, a listed former name, and with <paramref name="unchosen"/> the empty choice
	/// (concept 03, "Jede Rotation ihre eigenen Werte", A1296).
	/// </summary>
	internal static string? FormerlyNamed<TSettings>(IEnumerable<KeyValuePair<string, TSettings>> stored, Type type, bool unchosen, string name)
		where TSettings : class, IDictionary<string, string>
	{
		string? formerKey = null, value = null;
		foreach (var (key, settings) in stored)
		{
			// Of several former names the last in order: "RotationSolver.…" came after "RebornRotations.…".
			if ((key.Length == 0 ? unchosen : MatchesRotationName(type, key))
				&& (formerKey == null || string.CompareOrdinal(key, formerKey) > 0))
			{
				lock (settings)
				{
					if (settings.TryGetValue(name, out var found))
					{
						(formerKey, value) = (key, found);
					}
				}
			}
		}

		return value;
	}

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

		/// <summary>
		/// Writes one line to DefenseTrace.log: how many rotations the build created, how many fit the combat type, its
		/// time in ms, the share spent compiling and whether they were compiled ahead.
		/// </summary>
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
