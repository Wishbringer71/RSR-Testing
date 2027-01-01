using ECommons.GameHelpers;
using RotationSolver.Engine.Helpers;

namespace RotationSolver.Engine.Actions;

// The width of the player's own cones (concept 03, C3, "Der Winkel eines Kegels", A1412).
public partial struct ActionTargetInfo
{
	// Half the width of the cone <actionId> hits. No sheet and no action text names it: measured on where the enemies stood
	// that each cone hit, and checked against BossMod's rotations. Too wide, an area goes on enemies it misses; too narrow, it
	// wakes or strikes one beside the pack that was not seen.
	private static float ConeHalfAngle(uint actionId) => (ActionID)actionId switch
	{
		ActionID.QuickNockPvE or ActionID.LadonsbitePvE or ActionID.FlamethrowerPvE => MathF.PI / 4,
		ActionID.GrimSwathePvE or ActionID.GuillotinePvE or ActionID.ExecutionersGuillotinePvE or ActionID.GrimReapingPvE
			or ActionID.LemuresScythePvE => MathF.PI / 2,
		_ => MathF.PI / 3,
	};

	// Whether the cone of <actionId> along <axis> (unit length) touches a hitbox of <radius> at <toEnemy>: the apex moves
	// back until the edge of the cone lies one radius further out.
	private static bool InCone(uint actionId, Vector3 axis, Vector3 toEnemy, float radius)
	{
		var (sin, cos) = MathF.SinCos(ConeHalfAngle(actionId));
		var fromApex = toEnemy + (axis * (radius / sin));
		var length = fromApex.Length();
		return length <= 0f || Vector3.Dot(axis, fromApex) / length >= cos;
	}

	/// <summary>
	/// Whether a hostile stands within <paramref name="range"/> of the player and in the cone of
	/// <paramref name="actionId"/> before him, as the targeting of a cone cast from the player counts it - for a running
	/// channel that still reaches someone (A380).
	/// </summary>
	internal static bool HostileInFacingCone(uint actionId, float range)
	{
		if (Player.Object is not { } player)
		{
			return false;
		}

		var facing = player.GetFaceVector();
		facing.Y = 0;
		facing = Vector3.Normalize(facing);
		var hostiles = DataCenter.AllHostileTargets;
		for (var i = 0; i < hostiles.Count; i++)
		{
			if (hostiles[i] is not { } h || h.DistanceToPlayer() > range)
			{
				continue;
			}

			var toEnemy = h.Position - player.Position;
			toEnemy.Y = 0;
			if (InCone(actionId, facing, toEnemy, h.HitboxRadius))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the effect text lets this line reach "before and behind you" (Eventide, concept 25, A1497).</summary>
	private readonly bool LineReachesBehind => ActionTooltip.Text(action.ID).Contains("before and behind you", StringComparison.Ordinal);
}
