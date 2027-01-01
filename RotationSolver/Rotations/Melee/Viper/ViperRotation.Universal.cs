namespace RotationSolver.Rotations.Melee.Viper;

public partial class ViperRotation
{
	/// <summary>
	/// Whether the two coils behind Vicewinder or Vicepit, 5 Serpent Offerings each, would run over a gauge RSR spends. With
	/// Reawaken switched off or the burst held the full gauge serves nothing and holds nothing back
	/// (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private static bool CoilsOverflowOffering => SerpentOffering > 90
		&& DataCenter.CurrentRotation is ViperRotation viper && Presses(viper.ReawakenPvE, inBurst: true);

	/// <summary>Whether another Rattling Coil would run over the stacks Uncoiled Fury spends; with Uncoiled Fury switched off they hold nothing back.</summary>
	private static bool RattlingCoilRunsOver => RattlingCoilStacks >= MaxRattling
		&& (DataCenter.CurrentRotation is not ViperRotation viper || Presses(viper.UncoiledFuryPvE));
}
