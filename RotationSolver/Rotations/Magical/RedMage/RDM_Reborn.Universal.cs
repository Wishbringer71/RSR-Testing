namespace RotationSolver.Rotations.Magical.RedMage;

public sealed partial class RDM_Reborn : RedMageRotation
{
	protected override bool BurstMedicineWindow => HasEmbolden;

	/// <summary>
	/// The game's Verfire Ready, where RSR casts Verfire. Switched off, the status stands its whole time and would keep Jolt
	/// back (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private new bool CanVerFire => RedMageRotation.CanVerFire && Presses(VerfirePvE);

	/// <summary>The game's Verstone Ready, where RSR casts Verstone; see <see cref="CanVerFire"/>.</summary>
	private new bool CanVerStone => RedMageRotation.CanVerStone && Presses(VerstonePvE);

	/// <summary>Both procs stand for a spell RSR casts.</summary>
	private new bool CanVerBoth => CanVerStone && CanVerFire;

	/// <summary>One of the two procs stands for a spell RSR casts.</summary>
	private new bool CanVerEither => CanVerFire || CanVerStone;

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
