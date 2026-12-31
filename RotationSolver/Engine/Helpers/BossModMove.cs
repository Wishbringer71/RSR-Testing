using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Tödlicher Zähler" (A990): what RSR's moves through BossMod share - the move into a positional's
/// side (<see cref="PositionalMove"/>) and the move to end a death counter (<see cref="DeathCounterMove"/>).
/// </summary>
internal static partial class BossModMove
{
	internal const string PositionalPreset = "RSR Positionals";
	internal const string DeathCounterPreset = "RSR Death Counter";

	private static bool _aiWalkedInFight;
	private static bool _ownGoalLingers;

	/// <summary>
	/// BossMod's AI has walked the player in this fight. BossMod only says whether its AI has a target right now
	/// (<c>AI.IsNavigating</c>), and only an enabled AI has one; between two targets it says no. Read alone, the positional
	/// move opened in every such gap and closed 20 to 50 ms later. Once seen, it counts until
	/// the fight ends. A goal the AI has while one of RSR's presets is BossMod's active one is RSR's: from BossModReborn
	/// 7.5.8.16 the AI runs presets and switches itself on for one (concept 03, A1054).
	/// </summary>
	internal static bool AiWalks()
	{
		// Without presets BossMod says whether its AI is on; nothing has to be concluded from its goals (A1614).
		if (!BossModIpc.HasPresets)
		{
			_aiWalkedInFight = _ownGoalLingers = false;
			return ForeignAiRuns;
		}

		// A1396: BossMod may still show the goal of RSR's preset the frame after RSR switched it off.
		_ownGoalLingers &= DataCenter.BMRIsNavigating;
		var walks = DataCenter.BMRIsNavigating && !_ownGoalLingers && !OwnPresetRuns();
		if (!DataCenter.InCombat)
		{
			_aiWalkedInFight = false;
			return walks;
		}

		_aiWalkedInFight |= walks;
		return _aiWalkedInFight;
	}

	// Asked of BossMod, not of RSR's flags: up to 7.5.8.15 an enabled AI puts its own preset in place once it has a goal.
	private static bool OwnPresetRuns()
	{
		return BossModIpc.HasPresets && (PositionalMove.Active || DeathCounterMove.Active)
			&& BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() is PositionalPreset or DeathCounterPreset;
	}

	/// <summary>
	/// Switches RSR's <paramref name="preset"/> off while it is BossMod's active one. From BossModReborn 7.5.8.16 clearing
	/// also lifts BossMod's plan suspension, which it sets at the player's death in combat so its plan does not kill him
	/// right after a raise; one set while RSR's preset ran is set again (concept 03, A1054). Up to 7.5.8.15 the force
	/// disable replaces RSR's preset, and nothing is cleared.
	/// </summary>
	internal static void Clear(string preset, string move)
	{
		if (_aiHeldFor == preset)
		{
			GiveAiBack();
			return;
		}

		if (!BossModIpc.HasPresets || BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() != preset)
		{
			return;
		}

		_ownGoalLingers = true;
		var suspended = BMRInfo_IPCSubscriber.PresetsGetForceDisabled?.Invoke() == true;
		_ = BMRInfo_IPCSubscriber.PresetsClearActive?.Invoke();
		if (suspended && BMRInfo_IPCSubscriber.PresetsGetForceDisabled?.Invoke() == false)
		{
			_ = BMRInfo_IPCSubscriber.PresetsSetForceDisabled?.Invoke();
			DefenseTrace.Line($"{move}: BossMod's plan suspension kept");
		}
	}

	/// <summary>Movement is paused in BossMod's settings, by the player or another plugin: its AI would not walk.</summary>
	internal static bool MovementPaused => !BossModIpc.HasPresets && BMRInfo_IPCSubscriber.AiIsMovementPaused?.Invoke() == true;

	/// <summary>
	/// The active BossMod preset when it is not one of RSR's own - the player's, which RSR does not touch - or BossMod's
	/// force disable: up to 7.5.8.15 the empty preset (<c>RotationModuleManager.ForceDisable</c>), from 7.5.8.16 the plan
	/// suspension (<c>Presets.GetForceDisabled</c>); activating a preset over it would lift it (review A990, A1054).
	/// Without presets there is none.
	/// </summary>
	internal static string? ForeignPreset()
	{
		if (!BossModIpc.HasPresets)
		{
			return null;
		}

		if (BMRInfo_IPCSubscriber.PresetsGetForceDisabled?.Invoke() == true)
		{
			return "force disable";
		}

		var active = BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke();
		return active is null or PositionalPreset or DeathCounterPreset ? null : active.Length == 0 ? "force disable" : active;
	}
}
