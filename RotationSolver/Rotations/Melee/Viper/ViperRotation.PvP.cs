namespace RotationSolver.Rotations.Melee.Viper;

// Snake Scales, Backlash and Rattling Coil in PvP (concept 25, "PvP: Jobs", A1499).
public partial class ViperRotation
{
	/// <summary>
	/// Snake Scales halves the damage and strikes back around the player, and holds him in place for its 4 s: it goes while
	/// an enemy has him as his target and one stands where Backlash lands, or - with Guard gone - when his HP fall that far
	/// within its time. On the player's command at once.
	/// </summary>
	private protected bool SnakeScalesPays()
	{
		return DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle)
			|| (Player is { } player && player.EnemiesOn() > 0
				&& (EnemiesInBacklash > 0 || (GuardPvP.Cooldown.IsCoolingDown && FallsWithin(ActionID.SnakeScalesPvP))));
	}

	/// <summary>
	/// Backlash comes by itself when Snake Scales ends. Pressing it earlier pays only with an enemy in its reach and nothing
	/// left to wait for: the barrier is spent (its highest damage), nobody attacks the player any more, or it defeats one.
	/// </summary>
	private protected static bool BacklashPays()
	{
		if (EnemiesInBacklash == 0)
		{
			return false;
		}

		if (StatusHelper.PlayerHasStatus(true, StatusID.SnakesBane) || Player?.EnemiesOn() == 0)
		{
			return true;
		}

		var reach = EffectRangeOf((uint)ActionID.BacklashPvP);
		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy.DistanceToPlayer() <= reach && PvPDamageTaken.Kills((uint)ActionID.BacklashPvP, enemy))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Rattling Coil brings back Uncoiled Fury and Snake Scales: it goes with both spent, no charge left to overwrite.
	/// </summary>
	private protected bool RattlingCoilPays()
	{
		return !UncoiledFuryPvP.Cooldown.HasOneCharge && SnakeScalesPvP.Cooldown.IsCoolingDown
			&& !StatusHelper.PlayerHasStatus(true, StatusID.HardenedScales);
	}

	/// <summary>
	/// With Rattling Coil ready no charge of Uncoiled Fury is kept back for an enemy out of reach.
	/// </summary>
	private protected bool UncoiledFuryRefills => !RattlingCoilPvP.Cooldown.IsCoolingDown;

	private static int EnemiesInBacklash => NumberOfHostilesInRangeOf(EffectRangeOf((uint)ActionID.BacklashPvP));
}
