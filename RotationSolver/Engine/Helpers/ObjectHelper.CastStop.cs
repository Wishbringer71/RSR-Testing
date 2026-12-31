namespace RotationSolver.Engine.Helpers;

public static partial class ObjectHelper
{
	/// <summary>
	/// Whether an instant interrupt or stun pressed now arrives before this enemy's cast ends: more of the cast is left than
	/// a press takes to the server and back, as measured (concept 03, "Unterbrechen, Betäuben, Provozieren: welcher Gegner",
	/// A1667).
	/// </summary>
	/// <param name="enemy">The casting enemy.</param>
	/// <returns>True while a press can still stop the cast.</returns>
	internal static bool CanStillBeStopped(this IBattleChara enemy)
		=> enemy.TotalCastTime - enemy.CurrentCastTime > Math.Max(0f, TankbusterForecast.RoundTrip);
}
