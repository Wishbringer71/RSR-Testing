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

	/// <summary>
	/// Aurora on whom the chosen usage names. The last charge stays for a member in the critical class and goes to them at
	/// once: the recast runs from the first charge on, so the reserve costs no use over the fight (concept 09, "Auroras
	/// letzte Ladung", A1854). On the gunbreaker alone it goes only while he is hurt: a hurt member opens the heal as well (A1865).
	/// </summary>
	private bool AuroraHeal(TargetType type, out IAction? act)
	{
		return AuroraPvE.CanUse(out act, targetOverride: type, targetFilter: type == TargetType.Self ? static t => t.CurrentHp < t.MaxHp : null)
			|| AuroraPvE.CanUse(out act, usedUp: true, targetOverride: type, targetFilter: static t => t.IsInCriticalClass() && !t.HealingDoesNothing());
	}
}
