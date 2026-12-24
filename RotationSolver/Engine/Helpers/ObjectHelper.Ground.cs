using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

// Concept 03, "Fehlender Boden" (A1408): what the client says about the floor at a point.
public static partial class ObjectHelper
{
	private static FrameCached<bool>? _groundReadable;

	/// <summary>
	/// Whether the ray that looks for the floor describes this arena: it finds the floor the player stands on. Without that
	/// its answer about any other point is worth nothing.
	/// </summary>
	internal static bool GroundReadable => (_groundReadable ??= new(ReadsOwnGround)).Value;

	private static bool ReadsOwnGround()
	{
		return Player.Object is { } player && TrySnapToGround(player.Position, out _);
	}

	/// <summary>
	/// Whether floor that is not switched off lies at <paramref name="point"/>, up to <paramref name="reach"/> above or below
	/// it. Null when the ray does not describe this arena (<see cref="GroundReadable"/>).
	/// </summary>
	internal static bool? GroundAt(Vector3 point, float reach)
	{
		if (!GroundReadable)
		{
			return null;
		}

		if (TrySnapToGround(point, out var ground, below: reach))
		{
			return true;
		}

		// Moved: the ray hit a floor that is switched off. Unmoved: nothing below; on a slope the floor may lie higher.
		return ground == point && TrySnapToGround(point, out _, reach, reach);
	}
}
