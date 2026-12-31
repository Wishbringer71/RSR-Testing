using ECommons.Logging;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace RotationSolver.Updaters;

/// <summary>
/// Compiles methods ahead of their first call, on a background thread (A739, concept 24, "Der erste Pull").
/// </summary>
/// <remarks>
/// .NET compiles a method on its first call. The first fight of a session calls hundreds of rules for the first time on the
/// game's thread, and the frame waits: the stalls of 21 to 64 ms in the traces fell into the first fight or onto a new
/// path, never with a garbage collection. Here the core - everything but the windows and the rotations - is compiled once
/// the plugin has loaded, and a rotation with its base classes when it is chosen; the game's thread then finds them
/// compiled. The cost line after each fight names the compile time that was left on the game's thread.
/// </remarks>
internal static class WarmUp
{
	private static readonly object _lock = new();
	private static readonly HashSet<Type> _prepared = [];
	private static readonly List<Thread> _threads = [];
	private static readonly Dictionary<string, (long Since, bool Done)> _groups = [];
	private static CancellationTokenSource _cancel = new();

	/// <summary>The core: every type of this library outside the windows and the rotations.</summary>
	public static void Core()
	{
		var assembly = typeof(WarmUp).Assembly;
		Start("the core", () =>
		{
			List<Type> types = [];
			foreach (var type in TypesOf(assembly))
			{
				var space = type.Namespace ?? string.Empty;
				// A rotation is what implements ICustomRotation, not a namespace: the job namespaces also hold helper
				// types (FamiliarProfile, CarnivalePick) that the first fight would otherwise compile. A type nested in a
				// rotation (its lambdas' closures) goes with that rotation, not with every job's (concept 24).
				var outer = type;
				while (outer.DeclaringType != null)
				{
					outer = outer.DeclaringType;
				}

				if (!space.StartsWith("RotationSolver.UI", StringComparison.Ordinal)
					&& !typeof(ICustomRotation).IsAssignableFrom(outer))
				{
					types.Add(type);
				}
			}

			return types;
		});
	}

	/// <summary>A rotation when it is chosen: its class and the classes it derives from, with their nested types.</summary>
	public static void Rotation(Type rotation)
	{
		lock (_lock)
		{
			if (_prepared.Contains(rotation))
			{
				return;
			}
		}

		Start(rotation.Name, () =>
		{
			List<Type> types = [];
			for (var type = rotation; type != null && type != typeof(object); type = type.BaseType)
			{
				types.Add(type);
			}

			return types;
		});
	}

	/// <summary>
	/// The rotations of a job before the game's thread builds them: every rotation of the group with the classes it derives
	/// from (concept 24, "Der erste Aufbau der Rotationen eines Jobs", A1071). The build reads their options and actions and
	/// so runs nearly every method of the base classes for the first time; on the game's thread that stood the frame for
	/// 0.45 s after a login and 1.1 s in a fight.
	/// </summary>
	/// <returns>Whether the group is compiled; <paramref name="since"/> is when its compile started.</returns>
	public static bool Group(string what, Type[] rotations, out long since)
	{
		lock (_lock)
		{
			if (_groups.TryGetValue(what, out var state))
			{
				since = state.Since;
				return state.Done;
			}

			since = Environment.TickCount64;
			_groups[what] = (since, false);
		}

		Start($"the rotations of {what}", () =>
		{
			List<Type> types = [];
			foreach (var rotation in rotations)
			{
				for (var type = rotation; type != null && type != typeof(object); type = type.BaseType)
				{
					types.Add(type);
				}
			}

			return types;
		}, () =>
		{
			lock (_lock)
			{
				if (_groups.TryGetValue(what, out var state))
				{
					_groups[what] = (state.Since, true);
				}
			}
		});
		return false;
	}

	/// <summary>Stops the threads still compiling; called when the plugin unloads.</summary>
	public static void Dispose()
	{
		List<Thread> threads;
		lock (_lock)
		{
			_cancel.Cancel();
			threads = [.. _threads];
			_threads.Clear();
		}

		foreach (var thread in threads)
		{
			_ = thread.Join(TimeSpan.FromSeconds(1));
		}

		lock (_lock)
		{
			_cancel.Dispose();
			_cancel = new CancellationTokenSource();
			_prepared.Clear();
			_groups.Clear();
		}
	}

	/// <summary>
	/// Starts a background thread of low priority that compiles the types the selector returns; done runs when it ends,
	/// also after a failure or cancellation.
	/// </summary>
	private static void Start(string what, Func<List<Type>> select, Action? done = null)
	{
		CancellationToken token;
		lock (_lock)
		{
			token = _cancel.Token;
		}

		var thread = new Thread(() => Run(what, select, token, done))
		{
			IsBackground = true,
			Priority = ThreadPriority.BelowNormal,
			Name = "RSR warm-up",
		};

		lock (_lock)
		{
			_ = _threads.RemoveAll(t => !t.IsAlive);
			_threads.Add(thread);
		}

		thread.Start();
	}

	/// <summary>
	/// Compiles the methods of the selected types and their nested types, each type only once per session, until done
	/// or cancelled, and writes the count and time to the trace. Calls done in every case.
	/// </summary>
	private static void Run(string what, Func<List<Type>> select, CancellationToken token, Action? done)
	{
		try
		{
			var start = Stopwatch.GetTimestamp();
			var jitBefore = System.Runtime.JitInfo.GetCompilationTime(currentThread: true);
			int methods = 0, refused = 0;
			Stack<Type> pending = new(select());
			while (pending.Count > 0)
			{
				if (token.IsCancellationRequested)
				{
					return;
				}

				var type = pending.Pop();
				lock (_lock)
				{
					if (!_prepared.Add(type))
					{
						continue;
					}
				}

				// Lambdas and iterators live in nested types the compiler generates; they are the bodies of the rules.
				foreach (var nested in type.GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic))
				{
					pending.Push(nested);
				}

				if (type.ContainsGenericParameters)
				{
					continue;
				}

				const BindingFlags members = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static
					| BindingFlags.Public | BindingFlags.NonPublic;
				foreach (var method in type.GetMethods(members))
				{
					if (token.IsCancellationRequested)
					{
						return;
					}

					Prepare(method, ref methods, ref refused);
				}

				foreach (var constructor in type.GetConstructors(members))
				{
					Prepare(constructor, ref methods, ref refused);
				}
			}

			var jit = System.Runtime.JitInfo.GetCompilationTime(currentThread: true) - jitBefore;
			DefenseTrace.Line($"warm-up of {what}: {methods} method(s) compiled ahead in"
				+ $" {Stopwatch.GetElapsedTime(start).TotalMilliseconds:F0} ms on a background thread (JIT {jit.TotalMilliseconds:F0} ms),"
				+ $" {refused} refused");
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Warm-up of {what} stopped: {ex.Message}");
		}
		finally
		{
			// Also when it stopped: a build that waits on it then runs, compiling on the game's thread as before.
			done?.Invoke();
		}
	}

	/// <summary>
	/// Compiles one method ahead of its first call and counts it as compiled or refused. Abstract, open generic and
	/// native methods are skipped uncounted.
	/// </summary>
	private static void Prepare(MethodBase method, ref int methods, ref int refused)
	{
		if (method.IsAbstract || method.ContainsGenericParameters
			|| (method.Attributes & MethodAttributes.PinvokeImpl) != 0
			|| (method.MethodImplementationFlags & (MethodImplAttributes.InternalCall | MethodImplAttributes.Runtime)) != 0)
		{
			return;
		}

		try
		{
			RuntimeHelpers.PrepareMethod(method.MethodHandle);
			methods++;
		}
		catch (Exception)
		{
			// A method the runtime cannot compile ahead (a missing dependency, a special signature) is compiled on its
			// first call as before.
			refused++;
		}
	}

	/// <summary>Returns the types of an assembly; when some cannot be loaded, those that can.</summary>
	private static Type[] TypesOf(Assembly assembly)
	{
		try
		{
			return assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			List<Type> loaded = [];
			foreach (var type in ex.Types)
			{
				if (type != null)
				{
					loaded.Add(type);
				}
			}

			return [.. loaded];
		}
	}
}
