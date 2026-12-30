using ECommons.EzIpcManager;

#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value

namespace RotationSolver.Integrations.IPC;

// Concept 03, "BossModReborn nach 7.5.8.39: RSR schaltet die KI für das Fenster ein" (A1614): BossMod's AI as a switch, and its
// settings for a while. Only the interface without presets has these; asked only there (BossModIpc.HasPresets).
internal static partial class BMRInfo_IPCSubscriber
{
	[EzIPC("AI.IsEnabled", true)]
	internal static Func<bool>? AiIsEnabled;

	// False when the AI already stood that way.
	[EzIPC("AI.SetEnabled", true)]
	internal static Func<bool, bool>? AiSetEnabled;

	// The player's or a plugin's pause of all movement.
	[EzIPC("AI.IsMovementPaused", true)]
	internal static Func<bool>? AiIsMovementPaused;

	// Plugin that sets it, setting ("ai.MovementMode"), value: never saved, one value per plugin, dropped when that plugin
	// unloads; false for an unknown setting or value.
	[EzIPC("Config.SetTemporary", true)]
	internal static Func<string, string, string, bool>? ConfigSetTemporary;

	[EzIPC("Config.ClearTemporarySetting", true)]
	internal static Func<string, string, bool>? ConfigClearTemporarySetting;
}
