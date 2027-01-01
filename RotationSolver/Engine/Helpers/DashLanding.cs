using ECommons.GameHelpers;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Where a dash of a fixed distance along the facing ends, and whether the last action left the player at an enemy
/// (concept 03, "Nach einem Sprung zum Ziel kein Fernangriff", A1448, A1757).
/// </summary>
internal static class DashLanding
{
	// The last dash forward of a fixed distance that left for the server, and the place it ends at.
	private static (uint Action, Vector3 Spot) _pressed;

	/// <summary>The place <paramref name="distance"/> yalms along the facing of <paramref name="player"/>; negative for a dash backwards.</summary>
	internal static Vector3 Of(ICharacter player, float distance)
	{
		var (sin, cos) = MathF.SinCos(player.Rotation);
		return new Vector3(player.Position.X + (sin * distance), player.Position.Y, player.Position.Z + (cos * distance));
	}

	/// <summary>
	/// An action left for the server (<c>ActionManagerEx.UseActionLocationDetour</c>), RSR's press or the player's own: for
	/// a dash forward of a fixed distance, keeps where it ends, read before the figure moves.
	/// </summary>
	internal static void Pressed(uint actionId)
	{
		if (Player.Object is { } player && Find(actionId) is { } dash
			&& dash.Setting is { SpecialType: SpecialActionType.FixedDistanceMoveForward, BackstepDistance: > 0f and var distance })
		{
			_pressed = (actionId, Of(player, distance));
		}
	}

	/// <summary>
	/// Whether the last action carried the player to an enemy within the last GCD, read from that action's movement type.
	/// The client shows the own figure there about 0.7 s after the press, the next press comes from 0.6 s on: until then the
	/// target still reads as far away, and a ranged attack would go in place of the melee GCD. After a GCD the player stands
	/// there or the target is gone. A dash of a fixed distance counts only where it ends in melee reach of an enemy: Hell's
	/// Ingress grants the very Harpe that follows it from farther away.
	/// </summary>
	internal static bool CarriedToTarget()
	{
		var last = (uint)DataCenter.LastAction;
		return last != 0 && DataCenter.TimeSinceLastAction.TotalSeconds < DataCenter.DefaultGCDTotal
			&& Find(last) is { } action && ActionTargetInfo.IsForwardMovingSpecialType(action.Setting.SpecialType)
			&& (action.Setting.SpecialType != SpecialActionType.FixedDistanceMoveForward || EndsAtEnemy(last));
	}

	/// <summary>Whether the last dash forward was this action and ends within the job's range of a living enemy, both hitboxes counted.</summary>
	private static bool EndsAtEnemy(uint actionId)
	{
		if (_pressed.Action != actionId || Player.Object is not { } player)
		{
			return false;
		}

		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy != null && enemy.IsValid() && !enemy.IsDead
				&& Vector3.Distance(enemy.Position, _pressed.Spot) - enemy.HitboxRadius - player.HitboxRadius <= DataCenter.JobRange)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The rotation's action with this id, its own or the one its button shows now; null without one.</summary>
	private static IBaseAction? Find(uint actionId)
	{
		foreach (var action in DataCenter.CurrentRotation?.AllBaseActions ?? [])
		{
			if (action.ID == actionId || action.AdjustedID == actionId)
			{
				return action;
			}
		}

		return null;
	}
}
