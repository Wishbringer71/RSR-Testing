namespace RotationSolver.Rotations.Magical.BlackMage;

public sealed partial class BLM_Reborn
{
	private long _outsideLeyLinesSinceMs;

	/// <summary>
	/// Retrace is due once you stand a whole GCD outside your Ley Lines: after a short dodge you walk back into the circle,
	/// and one moved to the place you dodged to would be lost by that (concept 01, "Laufen, Retrace und Ley Lines im Kampf").
	/// </summary>
	private bool RetraceDue => _outsideLeyLinesSinceMs != 0
		&& TimeSpan.FromMilliseconds(Environment.TickCount64 - _outsideLeyLinesSinceMs).TotalSeconds >= DataCenter.DefaultGCDTotal;

	/// <summary>Keeps since when you stand still outside your running Ley Lines; moving or entering the circle starts it anew.</summary>
	private void NoteStandOutsideLeyLines()
	{
		if (!HasLeyLines || IsMoving || StatusHelper.PlayerHasStatus(true, StatusID.CircleOfPower))
		{
			_outsideLeyLinesSinceMs = 0;
		}
		else if (_outsideLeyLinesSinceMs == 0)
		{
			_outsideLeyLinesSinceMs = Environment.TickCount64;
		}
	}
}
