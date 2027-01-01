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
	/// Tells whether BossMod's AI walks the player. With BossMod's presets: once its AI had a target of its own in this
	/// fight, not one of RSR's preset, true until the fight ends; out of combat only while it has one. Without presets:
	/// true while its AI is on and RSR did not switch it on, whether it has walked or not.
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
	/// <summary>
	/// Tells whether the active BossMod preset is one of RSR's. Only asks BossMod while PositionalMove or
	/// DeathCounterMove is active, since an enabled AI may put its own preset in place; false otherwise and without
	/// BossMod's presets.
	/// </summary>
	private static bool OwnPresetRuns()
	{
		return BossModIpc.HasPresets && (PositionalMove.Active || DeathCounterMove.Active)
			&& BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() is PositionalPreset or DeathCounterPreset;
	}

	/// <summary>
	/// Ends RSR's hold on BossMod: gives the AI back where RSR had switched it on for preset, else switches preset off
	/// while it is BossMod's active one. A plan suspension BossMod set while the preset ran is set again if clearing
	/// lifted it; a force disable that replaced the preset is left alone.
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

	/// <summary>
	/// Tells whether movement is paused in BossMod's settings, by the player or another plugin, so its AI would not
	/// walk. Asked only of a BossMod without presets; always false for one with presets, paused or not.
	/// </summary>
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
