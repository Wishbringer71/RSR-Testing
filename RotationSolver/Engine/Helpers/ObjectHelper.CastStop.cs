namespace RotationSolver.Engine.Helpers;

public static partial class ObjectHelper
{
	/// <summary>
	/// Whether an instant interrupt or stun pressed now stops this enemy's cast: more of the cast is left than
	/// a press takes to the server and back, as measured (concept 03, "Unterbrechen, Betäuben, Provozieren: welcher Gegner",
	/// A1667), and for a stun than it takes to hold after that (concept 08, "Wann eine Kontrolle greift", A1686).
	/// </summary>
	/// <param name="enemy">The casting enemy.</param>
	/// <param name="stun">The instant stun pressed, or none for an interrupt, which puts on no status to wait for.</param>
	/// <returns>True while a press can still stop the cast.</returns>
	internal static bool CanStillBeStopped(this IBattleChara enemy, ActionID stun = ActionID.None)
		=> enemy.TotalCastTime - enemy.CurrentCastTime > Math.Max(0f, TankbusterForecast.RoundTrip)
			+ (stun == ActionID.None ? 0f : SleepInterruptWatch.RestNeededAtHit((uint)stun));
}
