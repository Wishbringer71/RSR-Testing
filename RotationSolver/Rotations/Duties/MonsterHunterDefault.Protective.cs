namespace RotationSolver.Rotations.Duties;

internal partial class MonsterHunterDefault
{
	// Ahead of the attack abilities (concept 03, "Schutz und Eigenheilung nach eigener Schwelle gehen vor den Schaden").
	/// <summary>
	/// Offers the Mega Potion of the Rathalos or Arkveld fight ahead of the attack abilities when the player's forecast
	/// health is at or below its threshold. Does nothing for a potion whose option is off, as both are by default, or
	/// while HasSequenceStatus.
	/// </summary>
	public override bool ProtectiveAbility(IAction nextGCD, out IAction? act)
	{
		if (HasSequenceStatus)
		{
			return base.ProtectiveAbility(nextGCD, out act);
		}

		if (RathalosMegaPotionBool)
		{
			if (Player?.GetForecastHealthRatio(true) <= RathalosMegaPotion)
			{
				if (MegaPotionPvE.Cooldown.CurrentCharges > 0 && MegaPotionPvE.Info.IsOnSlot)
				{
					if (MegaPotionPvE.CanUse(out act))
					{
						return true;
					}
				}
			}
		}

		if (ArkveldMegaPotionBool)
		{
			if (Player?.GetForecastHealthRatio(true) <= ArkveldMegaPotion)
			{
				if (MegaPotionPvE_44247.Cooldown.CurrentCharges > 0 && MegaPotionPvE_44247.Info.IsOnSlot)
				{
					if (MegaPotionPvE_44247.CanUse(out act))
					{
						return true;
					}
				}
			}
		}

		return base.ProtectiveAbility(nextGCD, out act);
	}
}
