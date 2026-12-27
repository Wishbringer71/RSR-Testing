using ECommons.EzIpcManager;

#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value

namespace RotationSolver.Integrations.IPC;

internal static partial class BMRInfo_IPCSubscriber
{
	private static readonly EzIPCDisposalToken[] _disposalTokens =
		BossModIpc.Bind(typeof(BMRInfo_IPCSubscriber), SafeWrapper.AnyException);

	internal static bool IsEnabled => IPCSubscriber_Common.IsReady("BossModReborn");

	[EzIPC("Hints.ForceCancelCastMechanic", true)]
	internal static Func<bool>? ForceCancelCast;

	[EzIPC("Hints.ForceCancelCastMechanicAI", true)]
	internal static Func<bool>? ForceCancelCastAI;

	[EzIPC("AI.IsNavigating", true)]
	internal static Func<bool>? IsNavigating;

	[EzIPC("Movement.IsMoving", true)]
	internal static Func<bool>? IsMoving;

	internal static void Dispose() => IPCSubscriber_Common.DisposeAll(_disposalTokens);
}
