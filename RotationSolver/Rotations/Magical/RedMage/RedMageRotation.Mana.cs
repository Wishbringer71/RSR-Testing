namespace RotationSolver.Rotations.Magical.RedMage;

public partial class RedMageRotation
{
	// The most mana a gauge holds.
	private const float ManaCap = 100f;

	/// <summary>
	/// The mana the combo waits for before Embolden (concept 01, "Mana vor Embolden", A1478): it goes once both
	/// gauges would run over until Embolden returns, at its cost at the earliest. A GCD brings half of what the strong spell states, since every second
	/// one is the weak spell; the running GCD counts. redmage_balance_model.py: too much gain costs next to nothing, too little lets
	/// mana run over.
	/// </summary>
	private int ManaHeldForEmbolden(int comboCost)
	{
		var gcd = ActionManagerHelper.GetDefaultAdjustedRecastTime();
		if (gcd <= 0f || !ActionTooltip.TryStatedManaGain(VeraeroPvE.Info.AdjustedID, out var strong))
		{
			return comboCost;
		}

		var until = EmboldenPvE.Cooldown.IsCoolingDown ? Math.Max(0f, EmboldenPvE.Cooldown.RecastTimeRemain) : 0f;
		var limit = (int)Math.Ceiling(ManaCap - (strong / 2f * ((until / gcd) + 1f)));
		return Math.Max(comboCost, limit);
	}
}
