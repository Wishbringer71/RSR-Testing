namespace RotationSolver.Rotations.Healer.Sage;

public sealed partial class SGE_Reborn : SageRotation
{
	/// <summary>
	/// Kerachole for the third stack of Addersgall instead of Druochole (concept 01, "Druochole bei drei Stapeln Addersgall"):
	/// at least two hurt members in its reach, where it heals, or a pack on the tank, where its mitigation counts - as many
	/// enemies as Dyskrasia asks for. Not while an area hit is expected within its recast: it is kept for that one.
	/// </summary>
	private bool KeracholeForFullGauge(out IAction? act)
	{
		act = null;
		return !AreaHitExpectedWithin(KeracholePvE.Cooldown.RecastTimeOneChargeRaw)
			&& ((KeracholePvEHealOption && EnhancedKeracholeTrait.EnoughLevel && SeveralHurtInReach()) || PackOnTankInReach())
			&& KeracholePvE.CanUse(out act);
	}

	/// <summary>Whether Kerachole would reach at least two living members below full health that heals reach.</summary>
	private bool SeveralHurtInReach()
	{
		var hurt = 0;
		foreach (var member in PartyMembers)
		{
			if (member is { IsDead: false } && member.GetForecastHealthRatio(true) < 1f && member.IsUnprotectedForHealing()
				&& member.DistanceToPlayer() <= KeracholePvE.Info.EffectRange && ++hurt > 1)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the party's tank stands in Kerachole's reach under as many enemies as Dyskrasia asks for.</summary>
	private bool PackOnTankInReach()
		=> PartyTank is { IsDead: false } tank && tank.DistanceToPlayer() <= KeracholePvE.Info.EffectRange
			&& EnemiesAttacking(tank) >= DyskrasiaPvE.Config.AoeCount;
}
