namespace RotationSolver.Rotations.Tank.Gunbreaker;

public sealed partial class GNB_Reborn
{
	/// <summary>
	/// Heart of Corundum as a heal: below half health Catharsis of Corundum restores HP at once, so a member in the
	/// critical class gets it without a tankbuster, under "Full target usage" alone. While the gunbreaker needs it himself,
	/// another only by winning the triage (concept 09, "Hilfe für das Ziel eines Tankbusters", A1372, A1636).
	/// </summary>
	private bool HeartForCriticalMember(out IAction? act)
	{
		act = null;
		if (HeartOfStoneUsage != HeartOfStoneStrategy.Fullusage || !HeartOfCorundumPvE.EnoughLevel)
		{
			return false;
		}

		var playerId = Player?.GameObjectId ?? 0;
		var ownNeed = NeedsHelpHimself(HeartOfCorundumPvE, HeartOfCorundumPvE);
		return HeartOfCorundumPvE.CanUse(out act, targetOverride: TargetType.Heal,
			targetFilter: t => t.IsInCriticalClass() && !t.HealingDoesNothing()
				&& (t.GameObjectId == playerId || !ownNeed || HelpWinsTriage(t)));
	}
}
