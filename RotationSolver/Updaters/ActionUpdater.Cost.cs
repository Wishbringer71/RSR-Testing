using ECommons.GameHelpers;

namespace RotationSolver.Updaters;

internal static partial class ActionUpdater
{
	/// <summary>
	/// Whether the cast or the animation lock keeps the next action from being pressed (A744, concept 24): more of the
	/// running cast left than the lead, or the lock still running. <see cref="CanDoAction"/> refuses on it, and the
	/// cost line and the Beastmaster's relief count it, so the measurement cannot drift from the press.
	/// </summary>
	internal static bool GateClosedByCastOrLock()
	{
		var player = Player.Object;
		return player != null
			&& ((player.IsCasting && player.TotalCastTime - player.CurrentCastTime > DataCenter.CalculatedActionAhead)
				|| DataCenter.AnimationLock > 0f);
	}
}
