using System.ComponentModel;

namespace RotationSolver.Rotations.Tank.Warrior;

public sealed partial class WAR_Reborn : WarriorRotation
{
	/// <summary>
	/// Whether Shake It Off waits in the single-target heal: a party tool spent for one member below the
	/// heal threshold (concept 09, "Krieger: die übrige Abwehr", rule 6). It waits while it would take Damnation,
	/// Bloodwhetting or, below level 82, Raw Intuition off the warrior - up to 40 % mitigation for a 2 % larger barrier - and while BossModReborn
	/// announces a raidwide after its barrier would have run out and before it is back. The universal hold
	/// yields when any member is in the critical class (A245).
	/// </summary>
	private bool HoldShakeItOffInHeal()
		=> ShakeItOffTakesNeeded()
			|| HoldAreaDefense(
				StatusHelper.PlayerHasStatus(true, ShakeItOffStrips)
					|| RaidwideAfterEffectBeforeRecast(ShakeItOffPvE, DefensiveValues.DurationOf((uint)ActionID.ShakeItOffPvE)),
				"Warrior: Shake It Off kept from the single heal");

	/// <summary>
	/// Whether Shake It Off would dispel what the tankbuster plan cannot do without - Damnation, Vengeance,
	/// Bloodwhetting, Raw Intuition or Thrill of Battle, standing or pressed and still on its way (concept 09,
	/// K1). It then waits even while the party is in danger: without it the measured tankbuster kills the
	/// warrior by the figures. It goes when the measured raidwide costs the group more than that one tank -
	/// a healer, or more than one member, by the figures: the measure is the best result for the group.
	/// </summary>
	private bool ShakeItOffTakesNeeded()
		=> (TankbusterPlanNeeds(DamnationPvE) || TankbusterPlanNeeds(VengeancePvE) || TankbusterPlanNeeds(BloodwhettingPvE)
				|| TankbusterPlanNeeds(RawIntuitionPvE) || TankbusterPlanNeeds(ThrillOfBattlePvE))
			&& !AnnouncedAreaHitCostsMoreThanATank;

	/// <summary>
	/// Whether Shake It Off waits at a raidwide: while Damnation (Vengeance) runs for a tankbuster on the
	/// warrior that lands before it ends - dispelled now, the tankbuster would meet him without it -, and in a pull while
	/// one of the mitigations it dispels runs for longer than a GCD: it stands there because the pull needs it, and every
	/// enemy on him would hit without it (A1639). Otherwise
	/// the raidwide gets it, Damnation or not: the party gains the barrier, he loses the rest of his own
	/// mitigation. The universal hold yields when the announced, measured raidwide would put a member into the
	/// critical class (A245).
	/// </summary>
	private bool HoldShakeItOffForTankbuster()
	{
		if (ShakeItOffTakesNeeded())
		{
			return true;
		}

		var bigLeft = StatusHelper.PlayerStatusTime(true, StatusID.Damnation, StatusID.Vengeance);
		return HoldAreaDefense(bigLeft > 0f && TankbusterOnMeWithin(bigLeft),
				"Warrior: Shake It Off kept for the tankbuster under Damnation")
			|| HoldAreaDefense(DataCenter.TankPullOnPlayer && !DataCenter.BossInFight
					&& Math.Max(bigLeft, StatusHelper.PlayerStatusTime(true, StatusID.Bloodwhetting, StatusID.RawIntuition)) > DataCenter.DefaultGCDTotal,
				"Warrior: Shake It Off kept while his mitigation carries the pull");
	}

	/// <summary>
	/// Whether the warrior needs Bloodwhetting himself, which Nascent Flash on someone else would put on
	/// its shared cooldown (concept 09, "Krieger: Urimpuls für sich oder Urflackern für andere"). The healing is not what he
	/// keeps - Nascent Flash heals him with every weaponskill as Bloodwhetting does (effect text) - but the damage reduction
	/// and the barrier.
	/// </summary>
	private bool NeedsBloodwhettingHimself()
		=> NeedsHelpHimself(NascentFlashPvE, BloodwhettingPvE, BloodwhettingForDefense);

	// Nascent Flash on another member a tankbuster is aimed at, after his own defence and Bloodwhetting, with which it shares
	// the cooldown (concept 09, "Hilfe für das Ziel eines Tankbusters"). The Balance: "Most often on the co-tank".
	private bool NascentFlashForOther(out IAction? act)
	{
		act = null;
		return NascentFlashOnTankbusterTarget && (!NeverscentFlash || !StatusHelper.PlayerHasStatus(true, StatusID.Defiance))
			&& NascentFlashForTankbuster(out act);
	}

	// Nascent Flash on another member a tankbuster is aimed at: while he needs Bloodwhetting himself, only on a
	// member who wins the triage, as for the heal path.
	private bool NascentFlashForTankbuster(out IAction? act)
	{
		var held = HoldNascentFlashForOwnNeed && NeedsBloodwhettingHimself();
		return HelpTankbusterTarget(NascentFlashPvE, out act, alsoTakes: t => !held || HelpWinsTriage(t));
	}

	protected override bool HasOwnArmsLengthPullRule => true;

	// Whether the single-target defence casts Bloodwhetting (Raw Intuition before level 82): the one
	// condition, read by that path and by the Nascent Flash hold, so the two cannot disagree (A226).
	private bool BloodwhettingForDefense => SoloIntuition || NumberOfHostilesInRange > 2;
}
