namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 01, "Was gilt beim Anfreunden" (A487, A1259): Capture on a familiar you lack, and once more before it falls.</summary>
public sealed partial class BST_Reborn
{
	// Capture on an enemy without your mark, one mark at a time; else once more on the one that carries it.
	private bool CaptureOwed(out IAction? act)
	{
		return CapturePvE.CanUse(out act)
			|| (HasCapturingInterest && CapturePvE.CanUse(out act, skipStatusProvideCheck: true,
				targetFilter: static t => t.HasStatus(true, StatusID.InterestCaptured)));
	}
}
