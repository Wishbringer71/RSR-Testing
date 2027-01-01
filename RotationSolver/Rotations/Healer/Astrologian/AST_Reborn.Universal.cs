using System.ComponentModel;

namespace RotationSolver.Rotations.Healer.Astrologian;

public sealed partial class AST_Reborn : AstrologianRotation
{
	// Under Divination, not ahead of it: the party's buff does not wait for the own tincture.
	/// <summary>
	/// True while Divination is on the player, or in the group's burst window when RSR does not press Divination at
	/// all. The own tincture comes under Divination, not ahead of it: the party's buff does not wait for it.
	/// </summary>
	protected override bool BurstMedicineWindow => HasDivination || (!Presses(DivinationPvE) && GroupBurstWindow);

	/// <summary>
	/// Whether Lightspeed may go for walking: a charge stays, the next one is there when Divination is, or a heal is wanted that
	/// could not start on the move. In the burst it opens the weave windows for Divination and the cards (concept 03,
	/// "C6 · Zaubernde, wenn kein Zauber startbar ist", A1740).
	/// </summary>
	private bool LightspeedToSpare
	{
		get
		{
			var charges = LightspeedPvE.Cooldown;
			if (charges.CurrentCharges > 1 || !DivinationPvE.EnoughLevel || !Presses(DivinationPvE) || HealWanted)
			{
				return true;
			}

			var back = charges.CurrentCharges >= charges.MaxCharges ? charges.RecastTimeOneChargeRaw : charges.RecastTimeRemainOneCharge;
			return back <= DivinationPvE.Cooldown.RecastTimeRemain;
		}
	}

	/// <summary>No GCD method spends the Swiftcast kept for a raise, while the option for it is on.</summary>
	private bool SwiftRaisePending => SwiftLogic && RunningSwiftKeptForRaise;

	/// <summary>
	/// Proactive wall-to-wall sustain: keep Aspected Benefic up on the tank as they commit to a pull.
	/// Called from GeneralGCD, HealSingleGCD and HealAreaGCD alike - the outer dispatch reaches the two
	/// heal methods first, so a raised heal-need flag would otherwise starve the check in GeneralGCD
	/// for a whole pull. Never fires at or below <see cref="AspectedBeneficHeal"/>, leaving a genuine
	/// emergency to Benefic II / Benefic. The rule itself is the healers' shared one, TryPullUpkeepOnTank.
	/// </summary>
	private bool TrySustainAspectedBeneficOnTank(out IAction? act)
	{
		act = null;
		return UsePreAspectedBenefic
			&& TryPullUpkeepOnTank(AspectedBeneficPvE, PreAspectedBeneficMinHostiles, PreAspectedBeneficMinWallToWallHostiles,
				AspectedBeneficHeal, AscendPvE, null, out act);
	}

	public override bool CanHealSingleSpell => base.CanHealSingleSpell && GcdHealsAllowed(GCDHeal);

	public override bool CanHealAreaSpell => base.CanHealAreaSpell && GcdHealsAllowed(GCDHeal);
}
