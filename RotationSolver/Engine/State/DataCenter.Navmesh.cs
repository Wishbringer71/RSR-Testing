using ECommons.GameHelpers;
using RotationSolver.Engine.Data;
using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.State;

internal static partial class DataCenter
{
	// Whether vnavmesh can answer for this frame: running, its mesh ready, and the player himself standing on it - read
	// once a frame, since several movement actions may ask in the same frame (concept 24). Built on first use: a static
	// initializer's order across the partial files is not fixed.
	private static FrameCached<bool>? _navmeshDescribesArena;

	/// <summary>
	/// True when vnavmesh is ready and the player himself stands on its mesh, so its answers can be trusted for this
	/// arena. False when the plugin is missing or the call fails.
	/// </summary>
	private static bool NavmeshDescribesArena()
	{
		try
		{
			return Navmesh_IPCSubscriber.IsEnabled && Navmesh_IPCSubscriber.IsReady?.Invoke() == true
				&& Player.Object is { } player
				&& Navmesh_IPCSubscriber.IsPointOnMesh?.Invoke(player.Position, player.HitboxRadius, true) == true;
		}
		catch
		{
			return false;
		}
	}

	private static FrameCached<bool>? _realmDescribesArena;

	// The same for MappingTheRealm, which replaces vnavmesh (A1670).
	private static bool RealmDescribesArena()
	{
		return MappingTheRealm_IPCSubscriber.IsEnabled && MappingTheRealm_IPCSubscriber.IsReady?.Invoke() == true
			&& Player.Object is { } player && RealmFloorBelow(player.Position, player.HitboxRadius, 0) == true;
	}

	// Whether floor lies straight below the point, up to reach above or below it. False only where floor was found
	// elsewhere in the square of half the given width: with nothing in it MappingTheRealm cannot say.
	private static bool? RealmFloorBelow(Vector3 point, float reach, float width)
	{
		try
		{
			return MappingTheRealm_IPCSubscriber.GetFloor?.Invoke(point with { Y = point.Y + reach }, true, width) is { } floor
				? floor.X == point.X && floor.Z == point.Z && floor.Y >= point.Y - reach
				: null;
		}
		catch
		{
			return null;
		}
	}

	// The square reaches back to the player, who stands on the mesh: an answer without floor below the point then means an
	// abyss or a hole there, no answer that the arena has changed in between.
	private static bool? RealmFloorAt(Vector3 point, float reach)
	{
		if (!(_realmDescribesArena ??= new(RealmDescribesArena)).Value || Player.Object is not { } player)
		{
			return null;
		}

		var away = Vector3.Abs(point - player.Position);
		return RealmFloorBelow(point, reach, 0) ?? RealmFloorBelow(point, reach, MathF.Max(away.X, away.Z));
	}

	/// <summary>
	/// Returns whether vnavmesh has floor at the point within the given reach in yalms; null when it does not describe
	/// the arena, is missing or fails, so the caller has to ask elsewhere.
	/// </summary>
	private static bool? NavmeshFloorAt(Vector3 point, float reach)
	{
		if (!(_navmeshDescribesArena ??= new(NavmeshDescribesArena)).Value || Navmesh_IPCSubscriber.IsPointOnMesh is not { } onMesh)
		{
			return null;
		}

		try
		{
			return onMesh(point, reach, true);
		}
		catch
		{
			return null;
		}
	}

	/// <summary>
	/// Concept 03, "Arenagrenzen ohne BossMod-Modul" (A934, A1408, A1670): whether floor lies under <paramref name="point"/>,
	/// not an abyss or a hole in the arena. The client is asked first: it also knows a floor that broke away in the fight, up
	/// to the edge. Then the mesh of vnavmesh, or of MappingTheRealm where vnavmesh cannot say. Null when none can: no such
	/// plugin is running or has a mesh for this zone, or the player himself does not stand on the mesh, which then does not
	/// describe this arena (a platform a phase brings). Floor farther below the point than <paramref name="heightReach"/>
	/// counts as none.
	/// </summary>
	internal static bool? FloorAt(Vector3 point, float heightReach)
	{
		var ground = ObjectHelper.GroundAt(point, heightReach);
		return ground == false ? false : NavmeshFloorAt(point, heightReach) ?? RealmFloorAt(point, heightReach) ?? ground;
	}
}
