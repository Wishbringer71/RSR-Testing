namespace RotationSolver.Rotations.Healer.Sage;

public sealed partial class SGE_Reborn : SageRotation
{
	/// <summary>The gauge holds three; the barrier that breaks while it is full grants nothing.</summary>
	private const byte AdderstingMax = 3;

	/// <summary>
	/// Puts Toxikon in the place of the filler that is about to go, where it deals more: against a pack it always does,
	/// and kept for movement alone it stayed on a full gauge while Dyskrasia, instant itself, took every GCD. A tie goes to
	/// Toxikon only when a full gauge would waste the next one (concept 01, "Toxikon, wo es mehr bringt als der
	/// Füllzauber", A1302).
	/// </summary>
	/// <param name="filler">The attack that would take the GCD, already found usable.</param>
	/// <param name="act">That attack; replaced by Toxikon where Toxikon is the better one.</param>
	/// <returns>Always true: one of the two goes.</returns>
	private bool ToxikonOver(IBaseAction filler, ref IAction? act)
	{
		if (HasEukrasia || !ToxikonPvE.CanUse(out var toxikon)
			|| !ActionTooltip.TryPotencyOn(ToxikonPvE.AdjustedID, TargetsHit(ToxikonPvE), out var gain)
			|| !ActionTooltip.TryPotencyOn(filler.AdjustedID, TargetsHit(filler), out var given))
		{
			return true;
		}

		if (gain > given || (gain >= given && Addersting >= AdderstingMax && OwnBarriers() > 0))
		{
			act = toxikon;
		}

		return true;
	}

	/// <summary>A single-target action lists no affected enemies and hits its target.</summary>
	private static int TargetsHit(IBaseAction action) =>
		action.Target.AffectedTargets is { Length: > 0 } hit ? hit.Length : 1;

	/// <summary>
	/// Counts the barriers whose breaking grants Addersting: the player's Eukrasian Diagnosis on any party member, his
	/// Eukrasian Prognosis on himself alone (trait Addersting).
	/// </summary>
	private static int OwnBarriers()
	{
		var standing = StatusHelper.PlayerHasStatus(true, StatusID.EukrasianPrognosis) ? 1 : 0;
		foreach (var member in PartyMembers)
		{
			if (member.HasStatus(true, StatusID.EukrasianDiagnosis))
			{
				standing++;
			}
		}

		return standing;
	}
}
