namespace RotationSolver.Rotations.Limited.BlueMage;

public sealed partial class BLU_Reborn
{
	/// <summary>
	/// Apokalypsis where it deals more than what it holds back (concept 01, "Kanäle: Phantomhast und Apokalypsis", A1683): in
	/// Waxing Nocturne only as its last action. Not while an area hit is announced or the enemies move out of its line.
	/// </summary>
	private bool UseApokalypsisNow(out IAction? act)
	{
		act = null;
		return UseApokalypsis && ApokalypsisPvE.Info.IsOnSlot && !WaitsForFlute(ApokalypsisPvE) && (!HasWaxingNocturne || WaxingIsClosing)
			&& !DataCenter.AreaHitAnnounced && ApokalypsisPvE.CanUse(out act) && DamageAreaSettled(ApokalypsisPvE) && ApokalypsisPays();
	}

	// In Waxing it leaves the recast they share to Apokalypsis until the last action; where that cannot go then, it does.
	private bool UseBeingMortal(out IAction? act)
	{
		act = null;
		return !WaitsForFlute(BeingMortalPvE) && (!HasWaxingNocturne || WaxingIsClosing || !ApokalypsisClosesWaxing)
			&& BeingMortalPvE.CanUse(out act);
	}

	// Last of the abilities, since it holds every other one back for its length; in Waxing only where its second use still
	// falls into it and nothing stronger comes ready.
	private bool UsePhantomFlurry(out IAction? act)
	{
		act = null;
		return !WaitsForFlute(PhantomFlurryPvE) && (!HasWaxingNocturne || FlurryFitsInWaxing(ApokalypsisClosesWaxing))
			&& PhantomFlurryPvE.CanUse(out act);
	}

	/// <summary>Whether Apokalypsis is ready and, on the enemies now in its line, stronger than Being Mortal.</summary>
	private bool ApokalypsisClosesWaxing
		=> UseApokalypsis && ApokalypsisPvE.Info.IsOnSlot && Presses(ApokalypsisPvE) && ApokalypsisPvE.Cooldown.HasOneCharge
			&& ChannelPotency(ApokalypsisPvE) * Math.Max(1, ApokalypsisPvE.CanUse(out _) ? ApokalypsisPvE.Target.AffectedTargets?.Length ?? 1 : 1)
				> BeingMortalPotency();
}
