using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Updaters;

public static partial class ActionQueueManager
{
	/// <summary>
	/// The party member the game was given with a press of a friendly action (concept 03, "Ein abgefangener Tastendruck auf
	/// einen Verbündeten behält sein Ziel"); null where RSR picks: a hostile action, no member, or - under "Hard target for
	/// all actions" - the hard target, which RSR may have set itself for its last heal.
	/// </summary>
	private static CommandTarget? PressedFriendlyTarget(IAction action, ulong targetObjectId)
	{
		if (action is not IBaseAction { Setting.IsFriendly: true }
			|| !DataCenter.PartyMembers.Exists(member => member.GameObjectId == targetObjectId)
			|| (Service.Config.SwitchTargetFriendly2 && Svc.Targets.Target?.GameObjectId == targetObjectId))
		{
			return null;
		}

		return CommandTarget.FromObject(targetObjectId);
	}

	/// <summary>
	/// Whether "Check intercepted movement actions with BossModReborn" keeps this press from going anywhere: the action moves
	/// the player, and the landing point measured now - against the target it goes to (<see cref="PressedMoveTarget"/>), or at the
	/// placed object - is unsafe. What cannot be measured without a target is not held here; RSR measures again before it uses
	/// the action (<see cref="ActionTargetInfo.ShouldCheckMoveSafety"/>).
	/// </summary>
	private static bool PressedMoveIsUnsafe(IBaseAction pressed, ulong targetObjectId)
	{
		if (!Service.Config.BmrSafetyCheckIntercept || pressed.Config.SkipPositionSafetyCheck
			|| !ActionTargetInfo.IsMovingSpecialType(pressed.Setting.SpecialType) || Player.Object == null)
		{
			return false;
		}

		var destination = Player.Object.Position;
		if (pressed.Setting.ObjectBasedMovementObjectOID != 0
			&& !ObjectHelper.TryGetOwnedObjectPosition(pressed.Setting.ObjectBasedMovementObjectOID, out destination))
		{
			return false;
		}

		var target = PressedMoveTarget(pressed, targetObjectId);
		if (target == null && pressed.Setting.SpecialType == SpecialActionType.FriendlyMovingForward)
		{
			return false;
		}

		var (safe, reason, measured) = pressed.TargetInfo.MovementSafety(destination, target);
		if (safe || !measured)
		{
			return false;
		}

		DefenseTrace.Line($"press: {pressed.Name} held, {reason}");
		return true;
	}

	/// <summary>
	/// The figure a pressed move goes to: the pressed target, else the hard target. A move to allies only takes a party
	/// member, this one or the focus target, and gives null without one: the enemy selected is not where it lands. A move to
	/// enemies and allies takes the focused member first while only RSR gets the press, as RSR chooses its target.
	/// </summary>
	private static IBattleChara? PressedMoveTarget(IBaseAction pressed, ulong targetObjectId)
	{
		var given = (Svc.Objects.SearchById(targetObjectId) ?? Svc.Targets.Target) as IBattleChara;
		var focused = Svc.Targets.FocusTarget is IBattleChara focus && focus.IsParty() ? focus : null;
		return pressed.Setting.SpecialType switch
		{
			SpecialActionType.FriendlyMovingForward => given != null && given.IsParty() ? given : focused,
			SpecialActionType.HostileFriendlyMovingForward when !Service.Config.InterceptPassing => focused ?? given,
			_ => given,
		};
	}
}
