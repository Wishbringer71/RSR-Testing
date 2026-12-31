using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using ECommons.Logging;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 24, "Ursachen, nicht nur Symptome" (A798): a caught exception prevents only the crash, it treats the symptom,
/// and the cause still has to be found. Every .NET exception that arises in
/// RSR's code - caught later or not - is reported the first time per place and session, in the defence trace
/// and with its stack as an error in the Dalamud log, which shows at every log level. A catch keeps the game alive; this
/// keeps the cause visible.
/// </summary>
internal static class ExceptionTrace
{
	private static readonly Assembly _own = typeof(ExceptionTrace).Assembly;
	private static readonly AssemblyLoadContext? _ownContext = AssemblyLoadContext.GetLoadContext(_own);
	private static readonly object _lock = new();
	private static readonly HashSet<string> _reported = [];
	private static bool _enabled;

	[ThreadStatic]
	private static bool _inside;

	/// <summary>
	/// Starts reporting every exception that arises in RSR's code, caught or not, once per place and session; does
	/// nothing if it already runs.
	/// </summary>
	internal static void Enable()
	{
		if (!_enabled)
		{
			_enabled = true;
			AppDomain.CurrentDomain.FirstChanceException += OnFirstChance;
		}
	}

	/// <summary>Stops reporting exceptions; what was already reported stays known for the session.</summary>
	internal static void Disable()
	{
		if (_enabled)
		{
			_enabled = false;
			AppDomain.CurrentDomain.FirstChanceException -= OnFirstChance;
		}
	}

	// Runs on the throwing thread before the stack unwinds, for every exception of the process (all plugins share it): it
	// must never throw, and an exception inside it must not report itself.
	private static void OnFirstChance(object? sender, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs args)
	{
		if (_inside)
		{
			return;
		}

		_inside = true;
		try
		{
			var stack = new StackTrace(1, false);
			MethodBase? place = null;
			for (var i = 0; i < stack.FrameCount && place == null; i++)
			{
				var method = stack.GetFrame(i)?.GetMethod();
				if (method?.DeclaringType is not { } type)
				{
					continue;
				}

				if (type.Assembly == _own)
				{
					if (type != typeof(ExceptionTrace))
					{
						place = method;
					}

					continue;
				}

				// A987: a frame of another plugin between the throw and RSR's first frame makes it that plugin's exception -
				// RSR's hook on UseAction calls the next plugin's detour, and NoSillyReborn's own failure was reported as
				// RSR's. Dalamud loads each plugin into its own load context and what they share into the default one.
				var context = AssemblyLoadContext.GetLoadContext(type.Assembly);
				if (context != null && context != _ownContext && context != AssemblyLoadContext.Default)
				{
					return;
				}
			}

			if (place == null)
			{
				return;
			}

			var ex = args.Exception;
			var where = $"{place.DeclaringType?.FullName}.{place.Name}";
			lock (_lock)
			{
				if (!_reported.Add($"{ex.GetType().FullName}|{where}"))
				{
					return;
				}
			}

			var thrownIn = ex.TargetSite is { } site && site != place ? $" (thrown in {site.DeclaringType?.Name}.{site.Name})" : string.Empty;
			DefenseTrace.Line($"exception: {ex.GetType().Name} in {where}{thrownIn}: {ex.Message} (first of this place in the session)");
			PluginLog.Error($"[ExceptionTrace] {ex.GetType().FullName} in {where}{thrownIn}: {ex.Message}\n{stack}");
		}
		catch
		{
			// A report that fails must not become the fault it reports.
		}
		finally
		{
			_inside = false;
		}
	}
}
