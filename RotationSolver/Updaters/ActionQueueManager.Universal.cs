using ECommons.DalamudServices;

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
}
