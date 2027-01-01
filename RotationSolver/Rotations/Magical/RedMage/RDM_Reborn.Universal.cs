namespace RotationSolver.Rotations.Magical.RedMage;

public sealed partial class RDM_Reborn : RedMageRotation
{
	protected override bool BurstMedicineWindow => HasEmbolden;

	/// <inheritdoc/>
	/// <summary>
	/// What a Manafication needs of the target's life: the GCD under way, the three strikes and with them the first finisher,
	/// by their recasts (concept 01, "Manafication wartet auf Embolden nur, wo das keinen Einsatz kostet").
	/// </summary>
	private float ManaficationComboSeconds => DataCenter.DefaultGCDTotal
		+ EnchantedRipostePvE.Cooldown.RecastTimeOneChargeRaw
		+ EnchantedZwerchhauPvE.Cooldown.RecastTimeOneChargeRaw
		+ EnchantedRedoublementPvE.Cooldown.RecastTimeOneChargeRaw;

	protected override bool SwiftcastForDamage => (SwiftcastDamage && !SwiftcastWaitsForRaise) || base.SwiftcastForDamage;

	[RotationDesc(ActionID.AddlePvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (UseAddle(out act))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	public override bool CanHealSingleSpell => base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal);
}
