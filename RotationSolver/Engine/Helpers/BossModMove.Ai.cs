using ECommons.DalamudServices;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "BossModReborn nach 7.5.8.39: RSR schaltet die KI für das Fenster ein" (A1614): without presets RSR switches
/// BossMod's AI on for one of its moves, with its own values for a while, and off again at the end. One move holds it at a
/// time. An AI that already runs is the player's or another plugin's: RSR never switches it, and lends it values only for a
/// death counter.
/// </summary>
internal static partial class BossModMove
{
	private static string? _aiHeldFor;
	private static readonly List<string> _aiSettings = [];

	private static bool ForeignAiRuns => _aiHeldFor == null && BMRInfo_IPCSubscriber.AiIsEnabled?.Invoke() == true;

	/// <summary>
	/// Switches BossMod's AI on for move with these settings; ends the hold of another RSR move first, and for a move
	/// that holds it already changes only the settings. False when BossMod refuses the AI or one of needed; then the AI
	/// RSR held goes off and its settings are cleared. A refused one of wished only goes into the trace.
	/// </summary>
	internal static bool TakeAi(string move, ReadOnlySpan<(string Name, string Value)> needed, ReadOnlySpan<(string Name, string Value)> wished)
	{
		if (_aiHeldFor != null && _aiHeldFor != move)
		{
			GiveAiBack();
		}

		var taken = SetForMove(move, needed);
		_ = taken && SetForMove(move, wished);
		if (!taken || (_aiHeldFor == null && BMRInfo_IPCSubscriber.AiSetEnabled?.Invoke(true) != true))
		{
			GiveAiBack();
			return false;
		}

		_aiHeldFor = move;
		return true;
	}

	/// <summary>
	/// Lends a running AI that is not RSR's these values for <paramref name="move"/> until <see cref="GiveAiBack"/>, its switch
	/// untouched. False when BossMod refuses one of <paramref name="needed"/>; then none stays. A refused one of
	/// <paramref name="wished"/> only goes into the trace.
	/// </summary>
	internal static bool LendToAi(string move, ReadOnlySpan<(string Name, string Value)> needed, ReadOnlySpan<(string Name, string Value)> wished)
	{
		if (!SetForMove(move, needed))
		{
			GiveAiBack();
			return false;
		}

		_ = SetForMove(move, wished);
		return true;
	}

	/// <summary>
	/// Sets the given BossMod AI settings temporarily under RSR's name and remembers each accepted one for giving back.
	/// False when any was refused, which is traced; the accepted ones stay set.
	/// </summary>
	private static bool SetForMove(string move, ReadOnlySpan<(string Name, string Value)> settings)
	{
		var all = true;
		foreach (var (name, value) in settings)
		{
			var path = "ai." + name;
			if (BMRInfo_IPCSubscriber.ConfigSetTemporary?.Invoke(Svc.PluginInterface.InternalName, path, value) != true)
			{
				DefenseTrace.Line($"{move}: BossMod refused {path} = {value}");
				all = false;
			}
			else if (!_aiSettings.Contains(path))
			{
				_aiSettings.Add(path);
			}
		}

		return all;
	}

	/// <summary>
	/// Switches BossMod's AI off if a move of RSR had taken it, and clears every temporary AI setting RSR had made.
	/// </summary>
	internal static void GiveAiBack()
	{
		if (_aiHeldFor != null)
		{
			_aiHeldFor = null;
			_ = BMRInfo_IPCSubscriber.AiSetEnabled?.Invoke(false);
		}

		foreach (var path in _aiSettings)
		{
			_ = BMRInfo_IPCSubscriber.ConfigClearTemporarySetting?.Invoke(Svc.PluginInterface.InternalName, path);
		}

		_aiSettings.Clear();
	}
}
