using ECommons.EzIpcManager;

#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value

namespace RotationSolver.Integrations.IPC;

// Concept 03, "Tödlicher Zähler" (A1530): the movement mode BossMod's AI goes by, its override by a plugin included. An
// older BossMod answers none of these; its mode is then read and set through Configuration.
internal static partial class BMRInfo_IPCSubscriber
{
	// "Full" or "PositionalOnly", as the AI walks now.
	[EzIPC("AI.GetMovementMode", true)]
	internal static readonly Func<string?>? AiGetMovementMode;

	[EzIPC("AI.IsMovementModeOverridden", true)]
	internal static readonly Func<bool>? AiIsMovementModeOverridden;

	// Goes before the player's setting until cleared, never saved; false for an unknown mode.
	[EzIPC("AI.SetMovementModeOverride", true)]
	internal static readonly Func<string, bool>? AiSetMovementModeOverride;

	[EzIPC("AI.ClearMovementModeOverride", true)]
	internal static readonly Func<bool>? AiClearMovementModeOverride;
}
