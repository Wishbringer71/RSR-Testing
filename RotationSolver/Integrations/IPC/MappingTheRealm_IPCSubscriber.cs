using ECommons.EzIpcManager;

#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value

namespace RotationSolver.Integrations.IPC;

// Concept 03, "Arenagrenzen ohne BossMod-Modul" (A1670): MappingTheRealm replaces vnavmesh. Its bridge for vnavmesh's
// channels leaves out Query.Mesh.IsPointOnMesh, so its own channels are asked (PunishXIV/MappingTheRealm ef0706ecf,
// TravelHost.NavigationEndpoints).
internal static class MappingTheRealm_IPCSubscriber
{
	private static readonly EzIPCDisposalToken[] _disposalTokens =
		EzIPC.Init(typeof(MappingTheRealm_IPCSubscriber), "MappingTheRealm", SafeWrapper.AnyException);

	internal static bool IsEnabled => IPCSubscriber_Common.IsReady("MappingTheRealm");

	[EzIPC("IsReady", true)]
	internal static readonly Func<bool>? IsReady;

	// Point, whether ground unreachable from the arrival counts, half extent of the search square: the highest floor not
	// above the point, straight below it where there is one, else the closest edge inside the square. Null without mesh in
	// the square and where the arena has changed since the mesh was built.
	[EzIPC("GetFloor", true)]
	internal static readonly Func<Vector3, bool, float, Vector3?>? GetFloor;

	internal static void Dispose() => IPCSubscriber_Common.DisposeAll(_disposalTokens);
}
