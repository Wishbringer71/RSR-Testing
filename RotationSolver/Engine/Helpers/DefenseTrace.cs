using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using System.Text;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// A plain-text record of why the defensive chain fired, written to <c>DefenseTrace.log</c> in the
/// plugin's config folder.
/// </summary>
/// <remarks>
/// Radiant Aegis was spent on tankbusters aimed at the tank while the player stood far away. Five sources can open a player's defence - an area marker, a listed area
/// cast, a large interruptible one, a BossModReborn raidwide or tankbuster, a tankbuster aimed at him -
/// and which of them fired in a fight cannot be read from the code. Each line names the action the
/// chain chose and every source standing at that moment; each enemy hit on the player is listed
/// beside it, so the file shows whether the hit the defence was spent on arrived.
///
/// The file is kept across loads and builds: a branch rebuilt before playing may be reloaded several
/// times before the file is read, and replacing the file at each load lost every session but
/// the last. Each session opens with its date, time and the commit the plugin was built from, so the
/// sections can be told apart and matched to their code. Deleting the file starts it over. Written
/// through one open writer under a lock: the dispatch writes from the framework thread, the effect
/// handler from the game thread.
/// </remarks>
internal static class DefenseTrace
{
	private static readonly object _lock = new();
	private static StreamWriter? _writer;

	// UTF-8 that writes a character it cannot encode as U+FFFD instead of throwing. StreamWriter's default throws, and the
	// characters it could not encode stay in its buffer, so every later line and the close throw as well: one failed
	// write silenced the rest of a session - a trace held its header and nothing after it through two fights (A418).
	private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false);
	// This session's trace was started and not yet stopped: a missing writer then is a failure, not the end (A417).
	private static bool _started;
	private static uint _lastDecision;
	// The id the game casts for the last choice: Raw Intuition goes out as Bloodwhetting.
	private static uint _lastDecisionCast;
	private static DateTime _lastDecisionWritten = DateTime.MinValue;
	private static readonly Dictionary<string, DateTime> _lastNothingChosen = [];

	// What the defence path refused on its way to the choice, and why (BaseAction.CanUse through ActionTracer.Reject).
	// A choice and an "open, nothing chosen" both said what stood, never what was turned down: the trace of 14.10.2026
	// holds Temperance chosen while Plenary Indulgence, off its recast for minutes, was passed over, and nothing in the
	// file says why (A284). Collected only between BeginPath and the line that ends the path.
	private static readonly List<string> _refused = [];
	private static bool _collecting;
	private static uint _lastPotion;
	private static DateTime _lastPotionWritten = DateTime.MinValue;

	/// <summary>The trace file's full path.</summary>
	public static string FilePath => Path.Combine(Svc.PluginInterface.ConfigDirectory.FullName, "DefenseTrace.log");

	/// <summary>Starts this session's section of the trace, after whatever earlier sessions wrote.</summary>
	public static void Start(string header)
	{
		lock (_lock)
		{
			CloseQuietly();
			try
			{
				_started = true;
				_writer = Open();
				_writer.WriteLine();
				_writer.WriteLine($"==== {LocalClock.Now:yyyy-MM-dd HH:mm:ss} trace started");
				_writer.WriteLine(header);
			}
			catch (Exception ex)
			{
				CloseQuietly();
				PluginLog.Warning($"Could not start the defence trace: {ex.Message}");
			}
		}
	}

	/// <summary>
	/// The defensive chain chose <paramref name="act"/> on the way named by <paramref name="path"/>.
	/// </summary>
	/// <remarks>
	/// The chain returns the same choice every frame until the action goes out, so a choice is
	/// written again only when it changes or once a GCD has passed - enough to follow it, not a line
	/// per frame.
	/// </remarks>
	public static void Decision(string path, IAction? act)
	{
		if (act == null || _writer == null)
		{
			return;
		}

		// Ended before the throttle, so a choice that is not written does not carry its refusals into another line.
		var tail = EndPath();

		// Checked and set under the lock: the trace of 30.09.2026 holds the same choice twice, 21 ms apart.
		var now = DateTime.UtcNow;
		lock (_lock)
		{
			if (act.ID == _lastDecision && (now - _lastDecisionWritten).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}

			_lastDecision = act.ID;
			_lastDecisionCast = act.AdjustedID;
			_lastDecisionWritten = now;
		}

		Line($"{path} -> {act.Name} #{act.ID}{ChosenTarget(act)}{GameStatus(act)} | {DataCenter.DescribeDefenseSources()}{tail}");
	}

	// Whom the choice goes to, when that is someone else: the single defence picks a member, and a line without the
	// member left the trace of 18.-22.10.2026 unable to say who got Divine Benison or Aquaveil (A334).
	private static string ChosenTarget(IAction act)
	{
		return act is IBaseAction { Target.Target: { } target } && target.GameObjectId != Player.Object?.GameObjectId
			? $" on {target.Name}"
			: string.Empty;
	}

	/// <summary>
	/// Starts collecting what the defence path about to run refuses; <see cref="Decision"/> or
	/// <see cref="NothingChosen"/> writes it and ends the collection.
	/// </summary>
	public static void BeginPath()
	{
		if (_writer == null)
		{
			return;
		}

		lock (_lock)
		{
			_refused.Clear();
			_collecting = true;
		}
	}

	/// <summary>
	/// An action the running defence path asked for was refused, with the reason <c>CanUse</c> gave.
	/// </summary>
	internal static void NoteRefused(IAction action, string reason)
	{
		if (!_collecting)
		{
			return;
		}

		var entry = $"{action.Name} ({reason})";
		lock (_lock)
		{
			if (_collecting && !_refused.Contains(entry))
			{
				_refused.Add(entry);
			}
		}
	}

	// The refusals of the path and the holds standing now, as the tail of its line; ends the collection.
	private static string EndPath()
	{
		string refused;
		lock (_lock)
		{
			refused = _collecting && _refused.Count > 0 ? $" | refused before: {string.Join(", ", _refused)}" : string.Empty;
			_refused.Clear();
			_collecting = false;
		}

		var now = DateTime.UtcNow;
		List<string> held = [];
		foreach (var hold in DataCenter.DefenseHolds.Values)
		{
			if (hold.Held && (now - hold.At).TotalSeconds <= DataCenter.DefaultGCDTotal)
			{
				held.Add(hold.Rule);
			}
		}

		return held.Count > 0 ? $"{refused} | holding: {string.Join(", ", held)}" : refused;
	}

	/// <summary>
	/// An HP potion goes out, with the path that let it: its own threshold, or the emergency of a tankbuster that
	/// reaches the player (A284).
	/// </summary>
	public static void Potion(IAction potion, bool emergency)
	{
		if (_writer == null)
		{
			return;
		}

		var now = DateTime.UtcNow;
		lock (_lock)
		{
			if (potion.ID == _lastPotion && (now - _lastPotionWritten).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}

			_lastPotion = potion.ID;
			_lastPotionWritten = now;
		}

		var source = !emergency ? "below its HP threshold"
			: DataCenter.IsHostileCastingTankBusterAtMe ? "emergency: a tankbuster cast at you"
			: "emergency: a BossModReborn tankbuster that reaches you";
		Line($"HP potion -> {potion.Name} #{potion.ID}, {source}, HP {ObjectHelper.GetPlayerHealthRatio():P0} | {DataCenter.DescribeDefenseSources()}");
	}

	// What the game says to the chosen action right now (ActionManager.GetActionStatus, the id of the message it
	// would show, LogMessage sheet): 0 usable, 580 casting, 582 recast. Written because a choice that never goes
	// out cannot otherwise be told from one the game refused (A277).
	private static unsafe string GameStatus(IAction act)
	{
		var manager = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance();
		return act is IBaseAction action && manager != null
			? $", game status {manager->GetActionStatus(FFXIVClientStructs.FFXIV.Client.Game.ActionType.Action, action.AdjustedID)}"
			: string.Empty;
	}

	/// <summary>
	/// The player's own action <paramref name="id"/> landed. Written only for the action the defence chose last.
	/// </summary>
	/// <remarks>
	/// A choice is written when it is made, not when it goes out. The trace of 02.10.2026 holds Radiant Aegis
	/// chosen three times within seven seconds before one raidwide: two charges spent, or one choice the game
	/// did not carry out - the decision lines alone cannot tell the two apart. After this line the same action
	/// chosen again is written at once, so a second use reads as its own choice.
	/// </remarks>
	public static void Executed(uint id, string name)
	{
		if (_writer == null)
		{
			return;
		}
		uint chosen;
		lock (_lock)
		{
			if (id == 0 || (id != _lastDecision && id != _lastDecisionCast))
			{
				return;
			}
			chosen = _lastDecision;
			_lastDecision = 0;
			_lastDecisionCast = 0;
		}
		// The game carried out another action than the one chosen: a follow-up or an upgrade on the same button
		// (concept 03, "Folgeaktion auf demselben Knopf").
		Line(chosen == id ? $"used {name} #{id}" : $"used {name} #{id}, chosen as #{chosen}");
	}

	/// <summary>
	/// The defensive path <paramref name="path"/> was open and chose nothing - every action it asked was
	/// refused or none was there to ask. Without this line an open path that came out empty and a path
	/// that never opened look the same in the file, and a report that a job "never uses" its mitigation
	/// cannot be told apart (concept 13). At most once a GCD per path, with the sources standing.
	/// </summary>
	public static void NothingChosen(string path)
	{
		if (_writer == null)
		{
			return;
		}

		var tail = EndPath();
		var now = DateTime.UtcNow;
		lock (_lock)
		{
			if (_lastNothingChosen.TryGetValue(path, out var last) && (now - last).TotalSeconds < DataCenter.DefaultGCDTotal)
			{
				return;
			}

			_lastNothingChosen[path] = now;
		}

		Line($"{path} open, nothing chosen | {DataCenter.DescribeDefenseSources()}{tail}");
	}

	/// <summary>Adds one line with the time of day in front.</summary>
	/// <remarks>
	/// A write that fails reopens the file, says in it what failed, and writes the line again. Before, a failure was only
	/// a warning in the Dalamud log and the file stayed silent for the rest of the session - a trace held its header and
	/// nothing else (A417, A418). A second failure gives the line up and leaves the file
	/// closed until the next area; it never reaches the caller, which may be the effect handler or the update cycle.
	/// </remarks>
	public static void Line(string text)
	{
		lock (_lock)
		{
			var line = $"{LocalClock.Now:HH:mm:ss.fff} {text}";
			try
			{
				_writer?.WriteLine(line);
			}
			catch (Exception ex)
			{
				PluginLog.Warning($"Could not write the defence trace: {ex.Message}");
				if (!Reopen($"a write failed ({ex.GetType().Name}: {ex.Message})"))
				{
					return;
				}

				try
				{
					_writer!.WriteLine(line);
				}
				catch (Exception again)
				{
					PluginLog.Warning($"Could not write the defence trace after reopening it: {again.Message}");
					CloseQuietly();
				}
			}
		}
	}

	/// <summary>
	/// Opens the file again if this session's trace was started and has no writer any more, and says so in it (A417).
	/// </summary>
	public static void EnsureOpen(string reason)
	{
		lock (_lock)
		{
			if (_started && _writer == null)
			{
				_ = Reopen(reason);
			}
		}
	}

	// Under the lock. True when the file is open again.
	private static bool Reopen(string reason)
	{
		CloseQuietly();
		try
		{
			_writer = Open();
			_writer.WriteLine($"{LocalClock.Now:HH:mm:ss.fff} trace reopened: {reason}");
			return true;
		}
		catch (Exception ex)
		{
			CloseQuietly();
			PluginLog.Warning($"Could not reopen the defence trace: {ex.Message}");
			return false;
		}
	}

	// Under the lock.
	private static StreamWriter Open()
	{
		return new StreamWriter(FilePath, true, Utf8) { AutoFlush = true };
	}

	// Under the lock. A writer whose write failed fails to close as well - closing flushes what it could not write - and
	// that must not keep the next one from opening: the reopen of A417 closed first and so stayed shut (A418). The file
	// handle is released either way.
	private static void CloseQuietly()
	{
		try
		{
			_writer?.Dispose();
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Could not close the defence trace: {ex.Message}");
		}

		_writer = null;
	}

	/// <summary>Writes a last line and closes the file.</summary>
	public static void Stop(string footer)
	{
		lock (_lock)
		{
			try
			{
				_writer?.WriteLine($"{LocalClock.Now:HH:mm:ss.fff} {footer}");
				_writer?.WriteLine($"{LocalClock.Now:yyyy-MM-dd HH:mm:ss} trace ended");
			}
			catch (Exception ex)
			{
				PluginLog.Warning($"Could not finish the defence trace: {ex.Message}");
			}
			finally
			{
				CloseQuietly();
				_started = false;
			}
		}
	}
}
