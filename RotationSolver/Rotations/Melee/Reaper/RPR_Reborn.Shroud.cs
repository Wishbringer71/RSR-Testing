namespace RotationSolver.Rotations.Melee.Reaper;

public sealed partial class RPR_Reborn
{
	/// <summary>
	/// Whether at least <paramref name="shroud"/> Shroud stands for an Enshroud RSR presses. With Enshroud switched off the
	/// gauge runs full and holds nothing back: what runs over serves no action (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1840).
	/// </summary>
	private bool ShroudKeptForEnshroud(int shroud) => Shroud >= shroud && Presses(EnshroudPvE);

	/// <summary>The game's Immortal Sacrifice, where RSR presses Plentiful Harvest: switched off, it stands its whole time and would keep Blood Stalk back (A1858).</summary>
	private new bool HasImmortalSacrifice => ReaperRotation.HasImmortalSacrifice && Presses(PlentifulHarvestPvE);

	/// <summary>The game's Executioner, where RSR presses one of its strikes: switched off, it stands its whole time and would keep the combo back (A1858).</summary>
	private new bool HasExecutioner => ReaperRotation.HasExecutioner
		&& (Presses(ExecutionersGibbetPvE) || Presses(ExecutionersGallowsPvE) || Presses(ExecutionersGuillotinePvE));
}
