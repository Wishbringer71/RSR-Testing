using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Tödlicher Zähler" (A990): what RSR's moves through BossMod's presets share - the move into a positional's
/// side (<see cref="PositionalMove"/>) and the move to end a death counter (<see cref="DeathCounterMove"/>).
/// </summary>
internal static class BossModMove
{
	internal const string PositionalPreset = "RSR Positionals";
	internal const string DeathCounterPreset = "RSR Death Counter";

	private static bool _aiWalkedInFight;

	/// <summary>
	/// BossMod's AI has walked the player in this fight. BossMod only says whether its AI has a target right now
	/// (<c>AI.IsNavigating</c>), and only an enabled AI has one; between two targets it says no. Read alone, the positional
	/// move opened in every such gap and closed 20 to 50 ms later (his trace of 23.11.2026). Once seen, it counts until
	/// the fight ends.
	/// </summary>
	internal static bool AiWalks()
	{
		if (!DataCenter.InCombat)
		{
			_aiWalkedInFight = false;
			return DataCenter.BMRIsNavigating;
		}

		_aiWalkedInFight |= DataCenter.BMRIsNavigating;
		return _aiWalkedInFight;
	}

	/// <summary>
	/// The active BossMod preset when it is not one of RSR's own - the player's, which RSR does not touch. An empty name is
	/// BossMod's forced disable (<c>RotationModuleManager.ForceDisable</c>, set at a pull without countdown); activating a
	/// preset over it would lift it (review A990).
	/// </summary>
	internal static string? ForeignPreset()
	{
		var active = BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke();
		return active is null or PositionalPreset or DeathCounterPreset ? null : active.Length == 0 ? "force disable" : active;
	}
}
