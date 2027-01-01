namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Stands for one step of the ability choice that answers with an action or false; lets the late-buff rule ask the
	/// same step a second time without the held buff.
	/// </summary>
	private delegate bool AbilityStep(IAction nextGCD, out IAction? act);

	/// <summary>
	/// A step of the rotation's own abilities with the buff that goes late (concept 03, "Der eigene Verstärker spät im GCD",
	/// A1475): when the step answers with a buff that covers one GCD more later in this GCD, it is asked again without it, and
	/// what it names then goes while its lock ends before the buff's last press.
	/// </summary>
	private static bool WithLateBuff(AbilityStep step, IAction nextGCD, ref IAction? act)
	{
		if (!LateBuff.Waits(act))
		{
			return !LateBuff.Crowds(act);
		}

		LateBuff.Held = act!.ID;
		try
		{
			return step(nextGCD, out act) && !LateBuff.Crowds(act);
		}
		finally
		{
			LateBuff.Held = 0;
		}
	}
}
