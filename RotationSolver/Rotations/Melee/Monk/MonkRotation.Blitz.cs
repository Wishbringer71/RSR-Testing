namespace RotationSolver.Rotations.Melee.Monk;

public partial class MonkRotation
{
	/// <summary>
	/// Seconds until the three beast chakras run out, and the Masterful Blitz they carry; 0 while it is not ready.
	/// </summary>
	private protected static float BlitzTimeLeft => (float)TimeSpan.FromMilliseconds(JobGauge.BlitzTimeRemaining).TotalSeconds;
}
