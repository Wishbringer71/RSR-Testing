namespace RotationSolver.Engine.Actions;

public partial class BaseAction
{
	// Set while a call that skips the "Time to kill" check looks for its target: the check of the single target rests with it.
	private bool _skipsTimeToKill;

	/// <summary>The "Time to kill" the single target is asked for now; zero where the caller skips the check.</summary>
	internal float TimeToKillAsked => _skipsTimeToKill ? 0f : Config.TimeToKill;

	/// <summary>
	/// Whether the action waits for the next fight because the enemies - or <paramref name="target"/> - fall before its
	/// effect pays (concept 03, "Das Ende der Gruppe", A1292). Unknown while no loss is measured: then it does not wait.
	/// </summary>
	internal bool HeldForTheNextFight(IBattleChara? target)
	{
		var needed = Config.TimeToKill;
		return needed > 0f
			&& ((DataCenter.IsPackTimeToKillKnown && DataCenter.PackTimeToKill < needed && !NoFightFollows(null))
				|| (target?.GetTTK() < needed && !NoFightFollows(target)));
	}

	/// <summary>
	/// No fight follows this one, so there is nothing to keep a cooldown for: <paramref name="target"/>, or without one any
	/// enemy, is the last boss of the duty (<see cref="DataCenter.NoFightFollowsInThisDuty"/>). Only with the action's own default: a value the player chose
	/// holds everywhere.
	/// </summary>
	internal bool NoFightFollows(IBattleChara? target)
	{
		if (Config.TimeToKill != DefaultConfig.TimeToKill || !DataCenter.NoFightFollowsInThisDuty)
		{
			return false;
		}

		if (target != null)
		{
			return target.IsBossFromIcon();
		}

		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile.IsBossFromIcon())
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>A stored value follows a changed default only while it is the old default, or none was recorded yet.</summary>
	private static bool FollowsDefault(byte stored, byte? applied) => applied is not { } old || stored == old;

	/// <summary>
	/// Carries the default "Time to kill" into the stored setting. A zero stored before defaults were recorded comes from
	/// the reset of every action that gives its target a status and takes the default once; one of an action that got its
	/// threshold later is held against the default it had (<see cref="ActionSetting.TimeToKillBefore"/>).
	/// </summary>
	private bool SyncTimeToKill(ActionConfig stored)
	{
		var current = DefaultConfig.TimeToKill;
		if (stored.AppliedDefaultTimeToKill == current)
		{
			return false;
		}

		if ((stored.AppliedDefaultTimeToKill ?? Setting.TimeToKillBefore) is { } old ? stored.TimeToKill == old : stored.TimeToKill == 0f && Setting.TargetStatusProvide != null)
		{
			stored.TimeToKill = current;
		}

		stored.AppliedDefaultTimeToKill = current;
		return true;
	}
}
