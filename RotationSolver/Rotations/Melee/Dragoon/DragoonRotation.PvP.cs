namespace RotationSolver.Rotations.Melee.Dragoon;

// Nastrond and Horrid Roar in PvP (concept 25, "PvP: Jobs", A1502).
public partial class DragoonRotation
{
	/// <summary>
	/// Nastrond ends Life of the Dragon and its quarter more damage: it goes in the last GCD of that effect, earlier when it
	/// defeats its target or the player in the critical class sheds the extra damage he takes under it.
	/// </summary>
	private protected bool NastrondPays()
	{
		return StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.LifeOfTheDragon)
			|| Player?.IsInCriticalClass() == true
			|| (NastrondPvP.Target.Target is { } target && PvPDamageTaken.Kills((uint)ActionID.NastrondPvP, target));
	}

	/// <summary>
	/// Horrid Roar halves what the enemies it strikes deal to the player: it goes with one of them on him, on the player's
	/// command at once.
	/// </summary>
	private protected static bool HorridRoarPays()
	{
		return DataCenter.CommandStatus.HasFlag(AutoStatus.DefenseSingle)
			|| AttackedFromWithin(EffectRangeOf((uint)ActionID.HorridRoarPvP));
	}
}
