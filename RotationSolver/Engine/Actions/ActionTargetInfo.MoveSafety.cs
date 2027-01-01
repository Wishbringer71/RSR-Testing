using Player = ECommons.GameHelpers.Player;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// The movement safety check as the combat path makes it, without recording a refusal: whether the move is safe, why
	/// not, and whether a landing point was measured at all. The action window shows this (A465), so what it shows is what
	/// decides in combat.
	/// </summary>
	/// <param name="destination">Where the move ends, for a move to a placed object; otherwise the player's position.</param>
	/// <param name="target">The target a dash or a backstep is measured against.</param>
	/// <returns>Safe, the reason when it is not, and whether a landing point was measured.</returns>
	internal readonly (bool Safe, string Reason, bool Measured) MovementSafety(Vector3 destination, IBattleChara? target = null)
	{
		if (Player.Object == null)
		{
			return (false, "the player is not available", false);
		}

		var playerPos = Player.Object.Position;
		var specialType = action.Setting.SpecialType;

		switch (specialType)
		{
			case SpecialActionType.FixedDistanceMoveForward:
			case SpecialActionType.FixedDistanceMoveBackward:
			{
				// The game moves the character along its facing by the distance the effect text states ("Quickly
				// dash 15 yalms forward"). BossModReborn's Hints.IsFixedDashSafe takes that distance and the
				// direction and computes the landing point from its own copy of the player's position and facing
				// (A313, A971); RSR computes the same point for its own floor check. Without a known distance there
				// is nothing to measure: refused while BossModReborn could answer, allowed without it.
				var distance = action.Setting.BackstepDistance;
				if (distance <= 0f)
				{
					return (DataCenter.BMRIsFixedDashSafe == null,
						"the action's distance is not known, so its landing point is not either", false);
				}

				var backwards = specialType == SpecialActionType.FixedDistanceMoveBackward;
				var landingPoint = DashLanding.Of(Player.Object, backwards ? -distance : distance);
				return WithoutFloor(landingPoint, distance) ?? IntoCast(landingPoint)
					?? (DataCenter.IsFixedDashSafe(distance, backwards), "the landing point is in a danger zone", true);
			}

			case SpecialActionType.HostileMovingForward:
			case SpecialActionType.FriendlyMovingForward:
			case SpecialActionType.HostileFriendlyMovingForward:
			case SpecialActionType.HostileMovingAttack:
				if (target == null)
				{
					return (false, "no target to measure the dash against", false);
				}

				// Standing at the target, the dash does not move the player, and there is nothing
				// for this check to decide: a Summoner already at the boss (0 yalms) gains only damage
				// from the gap closer and runs no risk.
				// Asking about a landing point there would test the spot he already stands on, and an
				// area under the boss withheld the ability from a player already standing in it. Where
				// he stands is a different question, and refusing the action does not answer it: he is
				// already there.
				//
				// 0 yalms means hitbox to hitbox, the distance the game shows (StandsAtTarget). This
				// used to exempt only a player whose centre was inside the target's ring, and kept
				// measuring a path shorter than his own hitbox when the rings merely touched. The
				// Summoner's fallback block reads the same measure. As soon as any distance remains,
				// the landing point at the hitbox edge is measured (BossModReborn tests the end point,
				// not the way there; concept 03, "Sicherheit des Landepunkts"); how far a player may run
				// up at all is the rotation's own setting (for the Summoner AddCrimsonCyclone and
				// CrimsonCycloneDistance).
				if (StandsAtTarget(target))
				{
					return (true, string.Empty, true);
				}

				var toTarget = target.Position - playerPos;
				var direction = toTarget / toTarget.Length();
				var finalDestination = target.Position - direction * target.HitboxRadius;
				return WithoutGround(finalDestination, toTarget.Length()) ?? IntoCast(finalDestination, target)
					?? (DataCenter.IsDashSafe(playerPos, finalDestination)
						? (true, string.Empty, true)
						: (false, $"the dash to {target.Name} ends in a danger zone ({target.DistanceToPlayer():F1} y)", true));

			case SpecialActionType.ObjectBasedMovement:
				// The place carried the player when he laid it, but a platform can have broken away since; the navmesh knows
				// only the floor before the fight and is not asked (concept 03, "Sicherheit des Landepunkts").
				return WithoutGround(destination, Vector3.Distance(playerPos, destination)) ?? IntoCast(destination)
					?? (DataCenter.IsDashSafe(playerPos, destination), "the placed object lies in a danger zone", true);

			case SpecialActionType.GroundTargetMove:
				// The spot the area-move logic placed (FindTargetAreaMove) is where the move ends.
				return WithoutFloor(destination, Vector3.Distance(playerPos, destination)) ?? IntoCast(destination)
					?? (DataCenter.IsDashSafe(playerPos, destination), "the chosen spot lies in a danger zone", true);

			case SpecialActionType.HostileAttackBackstep:
				// The attack itself does not move the player towards the target; the backstep carries
				// him away from it, and that landing point is what can put him into an area. The
				// target is the reference for the direction: facing it is how the attack is made.
				if (target == null)
				{
					return (false, "no target to measure the backstep against", false);
				}

				var away = playerPos - target.Position;
				away.Y = 0;
				var length = away.Length();
				if (length <= 0f)
				{
					return (false, "standing on the target, the backstep has no direction", false);
				}

				var landing = playerPos + (away / length * action.Setting.BackstepDistance);
				return WithoutFloor(landing, action.Setting.BackstepDistance) ?? IntoCast(landing)
					?? (DataCenter.IsDashSafe(playerPos, landing)
						? (true, string.Empty, true)
						: (false, $"the backstep from {target.Name} lands in a danger zone", true));

			default:
				return (true, string.Empty, false);
		}
	}

	/// <summary>
	/// Without BossModReborn, whose zones answer this otherwise: refuses a landing point that an enemy cast running now covers while
	/// the place the player stands on is outside it, until the cast has landed (concept 03, "Sicherheit des Landepunkts", A1757).
	/// Null when nothing speaks against it. A cast aimed at the very member he leaps to does not count: the sheet does not
	/// say whether the party shares it there.
	/// </summary>
	private static (bool Safe, string Reason, bool Measured)? IntoCast(Vector3 landing, IBattleChara? target = null)
		=> DataCenter.BMRIsDashSafe == null && DataCenter.CastCoversOnly(landing, target) is { } cast
			? (false, $"it lands in {cast}", true)
			: null;
}
