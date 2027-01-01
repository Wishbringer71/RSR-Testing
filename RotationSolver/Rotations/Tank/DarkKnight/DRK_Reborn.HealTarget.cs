using System.ComponentModel;

namespace RotationSolver.Rotations.Tank.DarkKnight;

public sealed partial class DRK_Reborn : DarkKnightRotation
{
	// "Use ... on lowest HP party member" with its health threshold: the lowest by points among the members under the
	// threshold. The threshold comes before the pick: after it, the member with the fewest points could stand above
	// the threshold - a damage dealer with a small pool, barely hurt - and the barrier would go to nobody, although another
	// member is under it (A283). The points measure stays: against one hit, a hit is an absolute number (concept 07).
	// The threshold goes in as this call's target filter, on top of the action's own CanTarget (concept 24, A971).
	// A member under the raise protection counts like any other: it ends with his first action, which another player
	// chooses, and both the barrier (7 s) and Oblation (10 s) outlast its 5 s
	// (concept 10, "Der Party-Zweig und der Wiederbelebte", A1044).
	private static bool CanUseOnLowestBelow(IBaseAction action, float ratio, bool usedUp, out IAction? act)
		=> action.CanUse(out act, usedUp: usedUp, targetOverride: TargetType.LowHP,
			targetFilter: t => t.GetActualHealthRatio() <= ratio);
}
