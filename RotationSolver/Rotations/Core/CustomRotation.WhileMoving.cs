namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// The same question as <c>CanUse</c> for a call whose own option says it goes while the player moves: "Use them while
	/// moving", the switch for every beneficial area on the ground, does not hold it (concept 07, "Bodenflächen dort, wo die
	/// Gruppe steht", A1564).
	/// </summary>
	/// <param name="action">The area on the ground.</param>
	/// <param name="act">The action when it can go.</param>
	/// <returns>Whether it can go now.</returns>
	private protected static bool CanUseWhileMoving(IBaseAction action, out IAction? act)
	{
		IBaseAction.PlacesWhileMoving = true;
		try
		{
			return action.CanUse(out act);
		}
		finally
		{
			IBaseAction.PlacesWhileMoving = false;
		}
	}

	// Whether a leap in the GCD slot on the command is worth that GCD: one that hits always; any other only where it carries
	// farther than the player runs while it is cast (concept 03, "Bewegung zu einem Ort am Boden", A1757). Without a measured
	// speed it goes.
	private static bool LeapIsWorthGcd(IBaseAction leap)
		=> ActionTooltip.StatesDamage(leap.AdjustedID) || LeapDistance(leap) > leap.Info.CastTime * KillOrder.OwnSpeed;

	// How far the leap carries the player. One onto the ground is measured to its spot: with nobody in the cone its target is
	// the player himself (A1564).
	private static float LeapDistance(IBaseAction leap)
		=> leap.Setting.SpecialType == SpecialActionType.GroundTargetMove && leap.Target.Position is { } spot && Player is { } player
			? Vector3.Distance(player.Position, spot)
			: ObjectHelper.DistanceToPlayer(leap.Target.Target);
}
