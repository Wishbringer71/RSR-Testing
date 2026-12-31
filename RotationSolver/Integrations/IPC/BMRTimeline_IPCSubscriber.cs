using ECommons.EzIpcManager;

#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value

namespace RotationSolver.Integrations.IPC;

internal static partial class BMRTimeline_IPCSubscriber
{
	private static readonly EzIPCDisposalToken[] _disposalTokens =
		BossModIpc.Bind(typeof(BMRTimeline_IPCSubscriber), SafeWrapper.None);

	internal static bool IsEnabled => IPCSubscriber_Common.IsReady("BossModReborn");

	[EzIPC("HasActiveModule", true)]
	internal static Func<bool>? HasActiveModule;

	[EzIPC("ActiveModuleName", true)]
	internal static Func<string?>? ActiveModuleName;

	[EzIPC("Timeline.NextRaidwideIn", true)]
	internal static Func<float>? NextRaidwideIn;

	[EzIPC("Timeline.NextTankbusterIn", true)]
	internal static Func<float>? NextTankbusterIn;

	[EzIPC("Timeline.NextKnockbackIn", true)]
	internal static Func<float>? NextKnockbackIn;

	[EzIPC("Timeline.NextDowntimeIn", true)]
	internal static Func<float>? NextDowntimeIn;

	[EzIPC("Timeline.NextDowntimeEndIn", true)]
	internal static Func<float>? NextDowntimeEndIn;

	[EzIPC("Timeline.NextVulnerableIn", true)]
	internal static Func<float>? NextVulnerableIn;

	[EzIPC("Timeline.NextVulnerableEndIn", true)]
	internal static Func<float>? NextVulnerableEndIn;

	[EzIPC("Hints.NextDamageIn", true)]
	internal static Func<float>? NextDamageIn;

	[EzIPC("Hints.NextDamageType", true)]
	internal static Func<int>? NextDamageType;

	// The bitmask of who the next predicted damage event hits. Belongs with the two above and only
	// with them: all three read PredictedDamage[0], the entry BossMod sorts to the front by
	// activation time. The type-specific endpoints below search for the first entry OF THEIR TYPE,
	// which can be a different one, so this mask must not be paired with those.
	//
	// Bit 0 is the player: BossMod's PartyState declares PlayerSlot = 0, so the position is fixed
	// and does not move with the party list. Bits 1..7 are the rest of the party, 8..23 the
	// alliance, 24..63 other allies - a mapping this fork does not need and therefore does not make.
	[EzIPC("Hints.PredictedDamagePlayers", true)]
	internal static Func<ulong>? PredictedDamagePlayers;

	[EzIPC("Hints.NextRaidwideDamageIn", true)]
	internal static Func<float>? NextRaidwideDamageIn;

	[EzIPC("Hints.NextTankbusterDamageIn", true)]
	internal static Func<float>? NextTankbusterDamageIn;

	[EzIPC("Hints.SpecialModeIn", true)]
	internal static Func<float>? SpecialModeIn;

	[EzIPC("Hints.SpecialModeType", true)]
	internal static Func<int>? SpecialModeType;

	[EzIPC("Hints.IsPositionSafe", true)]
	internal static Func<Vector3, bool>? IsPositionSafe;

	[EzIPC("Hints.IsDashSafe", true)]
	internal static Func<Vector3, Vector3, bool>? IsDashSafe;

	[EzIPC("Hints.IsFixedDashSafe", true)]
	internal static Func<float, bool, bool>? IsFixedDashSafe;

	internal static void Dispose() => IPCSubscriber_Common.DisposeAll(_disposalTokens);
}