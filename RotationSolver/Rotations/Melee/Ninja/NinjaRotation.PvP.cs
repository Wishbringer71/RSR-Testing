namespace RotationSolver.Rotations.Melee.Ninja;

// The ninjutsu of a Three Mudra and the stock of Fuma Shuriken in PvP (concept 25, "PvP: Jobs", A1505).
public partial class NinjaRotation
{
	/// <summary>
	/// One ninjutsu per Three Mudra, never the same twice in a row: Huton where the measured course of the player's HP brings
	/// him into the critical class within its duration, Meisui on himself below his threshold, then the damage - Hyosho
	/// Ranryu to finish, Goka Mekkyaku for its hit and its ticks, Hyosho Ranryu, and Forked Raiju with the least.
	/// </summary>
	private protected bool NinjutsuPvP(out IAction? act)
	{
		return (FallsWithin(ActionID.HutonPvP) && HutonPvP.CanUse(out act))
			|| (Player?.GetForecastHealthRatio() < Service.Config.HealthSingleSpell
				&& MeisuiPvP.CanUse(out act, targetOverride: TargetType.Self))
			|| (HyoshoRanryuPvP.CanUse(out act) && HyoshoRanryuPvP.Target.Target is { } target
				&& PvPDamageTaken.Kills((uint)ActionID.HyoshoRanryuPvP, target))
			|| GokaMekkyakuPvP.CanUse(out act)
			|| HyoshoRanryuPvP.CanUse(out act)
			|| ForkedRaijuPvP.CanUse(out act);
	}

	/// <summary>
	/// Fuma Shuriken hits little harder than the combo and is all that reaches a target at range: with someone in melee
	/// reach it goes only where a charge would be lost, or to finish.
	/// </summary>
	private protected bool FumaShurikenPays(out IAction? act)
	{
		return FumaShurikenPvP.CanUse(out act, usedUp: true)
			&& (FumaShurikenPvP.Cooldown.WillHaveXChargesGCD(FumaShurikenPvP.Cooldown.MaxCharges, 1)
				|| (FumaShurikenPvP.Target.Target is { } target && PvPDamageTaken.Kills((uint)ActionID.FumaShurikenPvP, target)));
	}
}
