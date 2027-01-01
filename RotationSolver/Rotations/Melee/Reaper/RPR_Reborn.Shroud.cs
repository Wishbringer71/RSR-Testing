namespace RotationSolver.Rotations.Melee.Reaper;

public sealed partial class RPR_Reborn
{
	/// <summary>
	/// Whether at least <paramref name="shroud"/> Shroud stands for an Enshroud RSR presses. With Enshroud switched off the
	/// gauge runs full and holds nothing back: what runs over serves no action (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1840).
	/// </summary>
	private bool ShroudKeptForEnshroud(int shroud) => Shroud >= shroud && Presses(EnshroudPvE);
}
