namespace RotationSolver.Rotations.Tank.Gunbreaker;

public sealed partial class GNB_Reborn
{
	/// <summary>
	/// Heart of Corundum as a heal: below half health Catharsis of Corundum restores HP at once, so another member in the
	/// critical class gets it without a tankbuster, under "Full target usage" alone. With a tankbuster on the gunbreaker
	/// before the heart is back, only by winning the triage (concept 09, "Hilfe für das Ziel eines Tankbusters", A1372).
	/// </summary>
	private bool HeartForCriticalMember(out IAction? act)
	{
		act = null;
		if (HeartOfStoneUsage != HeartOfStoneStrategy.Fullusage || !HeartOfCorundumPvE.EnoughLevel)
		{
			return false;
		}

		var playerId = Player?.GameObjectId ?? 0;
		var ownNeed = TankbusterOnMeWithin(HeartOfCorundumPvE.Cooldown.RecastTimeOneChargeRaw);
		return HeartOfCorundumPvE.CanUse(out act, targetOverride: TargetType.Heal,
			targetFilter: t => t.GameObjectId != playerId && t.IsInCriticalClass() && !t.HealingDoesNothing()
				&& (!ownNeed || HelpWinsTriage(t)));
	}
}
