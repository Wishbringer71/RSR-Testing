namespace RotationSolver.Rotations.Magical.RedMage;

public sealed partial class RDM_Reborn : RedMageRotation
{
	protected override bool BurstMedicineWindow => HasEmbolden;

	/// <inheritdoc/>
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
