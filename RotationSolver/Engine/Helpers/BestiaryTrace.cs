using RotationSolver.Rotations.Limited.Beastmaster;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Game.Agent;
using Dalamud.Game.Agent.AgentArgTypes;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Hooking;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;
using System.Reflection;
using System.Text;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Writes what the game does while the Master's Bestiary is open to <c>BestiaryTrace.log</c> in the plugin's config
/// folder: every event an agent receives, every click on the Bestiary and the context menu, every context menu with its
/// entries, every server command the client sends through GameMain.ExecuteCommand, and the three battlehorn slots as they
/// change (concept 01, "Aufzeichnung des Bestienbuchs", A488, A505).
/// </summary>
/// <remarks>
/// Records how the player assigns familiars to the battlehorns, starting when the Bestiary opens and stopping when it
/// closes. Daedalus assigns them through the Bestiary's own callbacks out of combat; whether the same values and menu run
/// on a German client, and whether the game allows it in combat, only a client in play can show. The recorder only listens - it fires no callback and changes nothing.
/// </remarks>
internal static class BestiaryTrace
{
	private const string Bestiary = "XBMMonsterNotebook";
	private const string ContextMenu = "ContextMenu";
	private static readonly string[] Watched = [Bestiary, ContextMenu];

	private static readonly object _lock = new();
	private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: false);
	private static StreamWriter? _writer;
	// The listeners of an open Bestiary are registered: kept apart from the writer, which a failed write closes early.
	private static bool _listening;
	private static bool _openedThisSession;
	private static string _horns = string.Empty;
	private static bool _inCombat;

	// GameMain.ExecuteCommand is the client's general server command. Whether a horn assignment goes through it decides
	// whether RSR could set the horns directly, as BOCCHI sets the phantom job with ChangeSupportJob (A505). The hook is
	// created on the first open of the Bestiary, enabled only while it is open, and passes every call on unchanged.
	private delegate byte ExecuteCommandDelegate(int command, int param1, int param2, int param3, int param4);
	private static Hook<ExecuteCommandDelegate>? _executeCommandHook;
	private static int _commands;

	/// <summary>The trace file's full path.</summary>
	public static string FilePath => Path.Combine(Svc.PluginInterface.ConfigDirectory.FullName, "BestiaryTrace.log");

	/// <summary>Listens for the Bestiary to open and close; nothing is written until it opens.</summary>
	public static void Enable()
	{
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PostSetup, Bestiary, OnBestiaryOpened);
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PostShow, Bestiary, OnBestiaryOpened);
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PreFinalize, Bestiary, OnBestiaryClosed);
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PostHide, Bestiary, OnBestiaryClosed);
	}

	/// <summary>
	/// Stops listening for the Bestiary, ends a running recording and disposes the hook on the client's server
	/// commands.
	/// </summary>
	public static void Disable()
	{
		Svc.AddonLifecycle.UnregisterListener(OnBestiaryOpened, OnBestiaryClosed);
		Stop("plugin unloaded");
		_executeCommandHook?.Dispose();
		_executeCommandHook = null;
	}

	/// <summary>
	/// Starts a recording when the Bestiary opens, unless one runs: opens the log file, anew on the first opening after
	/// loading and appending later, writes a header and registers the listeners. If the file cannot be opened, nothing
	/// is recorded.
	/// </summary>
	private static void OnBestiaryOpened(AddonEvent type, AddonArgs args)
	{
		lock (_lock)
		{
			if (_listening)
			{
				return;
			}

			try
			{
				// A1260: the first opening after the plugin loaded begins the file anew, so it holds one session.
				_writer = new StreamWriter(FilePath, _openedThisSession, Utf8) { AutoFlush = true };
				_openedThisSession = true;
			}
			catch (Exception ex)
			{
				_writer = null;
				PluginLog.Warning($"Could not open the bestiary trace: {ex.Message}");
				return;
			}
		}

		_horns = Horns();
		_inCombat = Svc.Condition[ConditionFlag.InCombat];
		Write(string.Empty);
		Write($"==== {LocalClock.Now:yyyy-MM-dd HH:mm:ss} bestiary opened ({type}) | version {Version()} | commit {SourceCommit()}"
			+ $" | level {Player.Level} | territory {Svc.ClientState.TerritoryType}");
		Line($"horns {_horns}");

		Svc.AddonLifecycle.RegisterListener(AddonEvent.PreReceiveEvent, Watched, OnAddonClick);
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PostSetup, ContextMenu, OnMenu);
		Svc.AddonLifecycle.RegisterListener(AddonEvent.PostRefresh, ContextMenu, OnMenu);
		Svc.AgentLifecycle.RegisterListener(AgentEvent.PreReceiveEvent, OnAgentEvent);
		Svc.Framework.Update += OnFrame;
		_listening = true;
		ListenToCommands();
	}

	/// <summary>
	/// Enables the hook on GameMain.ExecuteCommand, creating it on first use, and resets the command count; when the
	/// address is unknown or hooking fails, only a line in the log says so.
	/// </summary>
	private static unsafe void ListenToCommands()
	{
		_commands = 0;
		if (GameMain.Addresses.ExecuteCommand.Value == 0)
		{
			Line("execute command listener unavailable: address not resolved");
			return;
		}

		try
		{
			_executeCommandHook ??=Svc.Hook.HookFromAddress<ExecuteCommandDelegate>(GameMain.Addresses.ExecuteCommand.Value, ExecuteCommandDetour);
			_executeCommandHook.Enable();
			Line("execute command listener on");
		}
		catch (Exception ex)
		{
			Line($"execute command listener unavailable: {ex.GetType().Name} {ex.Message}");
		}
	}

	/// <summary>
	/// Passes a server command on to the game unchanged and, while a recording runs, counts it and writes its values
	/// and result to the log.
	/// </summary>
	private static byte ExecuteCommandDetour(int command, int param1, int param2, int param3, int param4)
	{
		var result = _executeCommandHook!.Original(command, param1, param2, param3, param4);
		if (_listening)
		{
			try
			{
				_commands++;
				Line($"execute command {command}: {param1}, {param2}, {param3}, {param4} -> {result}");
			}
			catch (Exception ex)
			{
				PluginLog.Warning($"Could not record a command in the bestiary trace: {ex.Message}");
			}
		}

		return result;
	}

	private static void OnBestiaryClosed(AddonEvent type, AddonArgs args)
	{
		Stop($"bestiary closed ({type})");
	}

	/// <summary>
	/// Ends the running recording: disables the command hook, removes the listeners, writes the final battlehorn slots,
	/// the command count and the reason, and closes the file. Does nothing when none runs.
	/// </summary>
	private static void Stop(string why)
	{
		if (!_listening)
		{
			return;
		}

		_listening = false;
		_executeCommandHook?.Disable();
		Svc.Framework.Update -= OnFrame;
		Svc.AgentLifecycle.UnregisterListener(OnAgentEvent);
		Svc.AddonLifecycle.UnregisterListener(OnAddonClick, OnMenu);
		Line($"horns {Horns()}");
		Line($"execute commands while open: {_commands}");
		Write($"==== {LocalClock.Now:yyyy-MM-dd HH:mm:ss} {why}");

		lock (_lock)
		{
			try
			{
				_writer?.Dispose();
			}
			catch (Exception ex)
			{
				PluginLog.Warning($"Could not close the bestiary trace: {ex.Message}");
			}

			_writer = null;
		}
	}

	// The assignment goes through the server; the slots change about a second after the menu entry is picked.
	/// <summary>
	/// Writes a line each frame combat has started or ended or the battlehorn slots have changed since the last one. An
	/// assignment goes through the server, so the slots change about a second after the menu entry is picked.
	/// </summary>
	private static void OnFrame(Dalamud.Plugin.Services.IFramework framework)
	{
		var combat = Svc.Condition[ConditionFlag.InCombat];
		if (combat != _inCombat)
		{
			_inCombat = combat;
			Line(combat ? "combat started" : "combat ended");
		}

		var horns = Horns();
		if (horns != _horns)
		{
			Line($"horns changed: {_horns} -> {horns}");
			_horns = horns;
		}
	}

	// The callback a click in the Bestiary or the menu sends arrives here as the values the agent receives.
	/// <summary>
	/// Writes a line with agent, event kind and values for every event any agent receives while the Bestiary is open;
	/// the callback a click in the Bestiary or the menu sends arrives here that way.
	/// </summary>
	private static unsafe void OnAgentEvent(AgentEvent type, AgentArgs args)
	{
		if (args is not AgentReceiveEventArgs receive)
		{
			return;
		}

		Line($"agent {args.AgentId} event kind {receive.EventKind}: {Values((AtkValue*)receive.AtkValues, receive.ValueCount)}");
	}

	/// <summary>
	/// True for events of the pointer moving over a window or a list item, of the mouse wheel and of the focus coming
	/// or going: no click, and they come by themselves in great number.
	/// </summary>
	internal static bool PointerOnly(AtkEventType type)
		=> type is AtkEventType.MouseOver or AtkEventType.MouseOut or AtkEventType.MouseMove or AtkEventType.MouseWheel
			or AtkEventType.FocusStart or AtkEventType.FocusStop or AtkEventType.ListItemRollOver or AtkEventType.ListItemRollOut;

	/// <summary>
	/// Writes each input event of the Bestiary or the context menu to the log, leaving out events that only come from
	/// the pointer or the focus moving.
	/// </summary>
	private static void OnAddonClick(AddonEvent type, AddonArgs args)
	{
		if (args is AddonReceiveEventArgs click && !PointerOnly((AtkEventType)click.AtkEventType))
		{
			Line($"click {args.AddonName}: {click.AtkEventType} param {click.EventParam}");
		}
	}

	/// <summary>Writes the values of a context menu to the log when it is set up or refreshed.</summary>
	private static unsafe void OnMenu(AddonEvent type, AddonArgs args)
	{
		var (count, values) = args switch
		{
			AddonSetupArgs setup => (setup.AtkValueCount, setup.AtkValues),
			AddonRefreshArgs refresh => (refresh.AtkValueCount, refresh.AtkValues),
			_ => (0u, nint.Zero),
		};
		Line($"menu {args.AddonName} {type}: {Values((AtkValue*)values, count)}");
	}

	/// <summary>
	/// Returns the current battlehorn slots as text, number and familiar name each, or a note with the exception type
	/// when they cannot be read.
	/// </summary>
	private static string Horns()
	{
		try
		{
			var pets = BeastmasterRotation.CurrentPets;
			var text = new StringBuilder();
			for (var i = 0; i < pets.Length; i++)
			{
				text.Append(i == 0 ? "[" : ", ").Append(pets[i]).Append(' ').Append((BeastmasterPet)pets[i]);
			}

			return text.Append(']').ToString();
		}
		catch (Exception ex)
		{
			return $"unreadable ({ex.GetType().Name})";
		}
	}

	/// <summary>
	/// Reads one window value through Dalamud.SafeMemory as Values does; false when there are no values, the index lies
	/// outside the count, the value cannot be read or its type is none the game knows. A value without a type still
	/// gives true. A text value's pointer is not followed.
	/// </summary>
	internal static unsafe bool TryReadValue(AtkValue* values, uint count, int index, out AtkValue value)
	{
		value = default;
		if (values == null || index < 0 || index >= count
			|| !Dalamud.SafeMemory.ReadBytes((nint)(values + index), sizeof(AtkValue), out var raw))
		{
			return false;
		}

		fixed (byte* copy = raw)
		{
			value = *(AtkValue*)copy;
		}

		return Enum.IsDefined(value.Type);
	}

	/// <summary>
	/// Returns a window's values as one line of numbered entries, read through SafeMemory so a bad pointer cannot crash
	/// the game. Values without a type are only counted, and the text ends at the first one that is unreadable or of an
	/// unknown type.
	/// </summary>
	internal static unsafe string Values(AtkValue* values, uint count)
	{
		if (values == null || count == 0)
		{
			return "no values";
		}

		// A787: the values themselves are read through SafeMemory as well. The window's array or its count may point past
		// what the game maps; read directly, that closed the game on 14.11.2026 although the texts were already read safely
		// (A764). The line ends at the first value that cannot be read or carries a type the game does not know, so a wrong
		// count writes no endless line.
		// A989: a value without a type is left out, each other one keeps its number, and the end says how many were left
		// out - the board choice holds 40,059 values with three typed, and its lines were nine tenths of a trace.
		var text = new StringBuilder();
		var size = sizeof(AtkValue);
		var undefined = 0;
		for (var i = 0; i < count; i++)
		{
			if (!Dalamud.SafeMemory.ReadBytes((nint)(values + i), size, out var raw))
			{
				return Separate(text).Append(i).Append(" unreadable").Append(UndefinedNote(undefined)).ToString();
			}

			AtkValue value;
			fixed (byte* copy = raw)
			{
				value = *(AtkValue*)copy;
			}

			if (value.Type == AtkValueType.Undefined)
			{
				undefined++;
				continue;
			}

			_ = Separate(text).Append(i).Append(' ');
			if (!Enum.IsDefined(value.Type))
			{
				return text.Append("type ").Append((int)value.Type).Append(", not one the game knows").Append(UndefinedNote(undefined)).ToString();
			}

			_ = value.Type switch
			{
				AtkValueType.Int => text.Append("int ").Append(value.Int),
				AtkValueType.UInt => text.Append("uint ").Append(value.UInt),
				AtkValueType.Bool => text.Append("bool ").Append(value.Bool),
				AtkValueType.Float => text.Append("float ").Append(value.Float),
				AtkValueType.Int64 => text.Append("int64 ").Append(value.Int64),
				AtkValueType.UInt64 => text.Append("uint64 ").Append(value.UInt64),
				AtkValueType.String or AtkValueType.ConstString or AtkValueType.ManagedString => text.Append("text \"")
					.Append(Text(value.String.Value))
					.Append('"'),
				_ => text.Append(value.Type),
			};
		}

		return text.Append(UndefinedNote(undefined)).ToString();
	}

	private static StringBuilder Separate(StringBuilder text) => text.Length == 0 ? text : text.Append(" | ");

	private static string UndefinedNote(int undefined) => undefined == 0 ? string.Empty : $" ({undefined} without a type left out)";

	/// <summary>
	/// The text a window value points to, read through Dalamud's <see cref="Dalamud.SafeMemory"/> one page at a time up to
	/// its null byte; "unreadable" where a page cannot be read. A window's values may hold a text pointer into memory the
	/// game no longer maps: read directly, that raised an <see cref="AccessViolationException"/>, which .NET cannot catch,
	/// and the game closed when a Crucible window opened (13.11.2026, A764; concept 21, "K15 – Punkte der Bewertung").
	/// </summary>
	private static unsafe string Text(byte* pointer)
	{
		if (pointer == null)
		{
			return string.Empty;
		}

		var page = Environment.SystemPageSize;
		var bytes = new List<byte>();
		var address = (nint)pointer;
		while (true)
		{
			var chunk = page - (int)(address % page);
			if (!Dalamud.SafeMemory.ReadBytes(address, chunk, out var read))
			{
				return bytes.Count == 0 ? "unreadable" : $"{Decoded(bytes)}... unreadable";
			}

			var end = Array.IndexOf(read, (byte)0);
			bytes.AddRange(end < 0 ? read : read.AsSpan(0, end).ToArray());
			if (end >= 0)
			{
				return Decoded(bytes);
			}

			address += chunk;
		}
	}

	// A787: bytes from memory the game may have reused need not be a valid SeString; the parser's error stays a word in
	// the line.
	private static string Decoded(List<byte> bytes)
	{
		try
		{
			return new ReadOnlySeStringSpan(bytes.ToArray()).ToString();
		}
		catch (Exception ex)
		{
			return $"unparsable ({ex.GetType().Name})";
		}
	}

	private static void Line(string text)
	{
		Write($"{LocalClock.Now:HH:mm:ss.fff} {(_inCombat ? "combat" : "peace")} {text}");
	}

	/// <summary>
	/// Appends a line to the open log; does nothing without one. If writing fails, it logs a warning and closes the
	/// file for the rest of the recording.
	/// </summary>
	private static void Write(string text)
	{
		lock (_lock)
		{
			if (_writer == null)
			{
				return;
			}

			try
			{
				_writer.WriteLine(text);
			}
			catch (Exception ex)
			{
				PluginLog.Warning($"Could not write the bestiary trace: {ex.Message}");
				try
				{
					_writer.Dispose();
				}
				catch
				{
					// A writer whose write failed fails to close as well; the handle is released either way.
				}

				_writer = null;
			}
		}
	}

	private static string Version() => typeof(BestiaryTrace).Assembly.GetName().Version?.ToString() ?? "unknown";

	/// <summary>
	/// Returns the commit the plugin was built from, taken from the assembly metadata, or "unknown" when it is not
	/// there.
	/// </summary>
	private static string SourceCommit()
	{
		foreach (var attribute in typeof(BestiaryTrace).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
		{
			if (attribute.Key == "SourceCommit")
			{
				return attribute.Value ?? "unknown";
			}
		}

		return "unknown";
	}
}
