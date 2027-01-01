namespace RotationSolver.Rotations.Melee.Ninja;

public partial class NinjaRotation
{
	/// <summary>
	/// Whether Armor Crush would run over the five Kazematoi while Aeolian Edge still spends them. With Aeolian Edge switched
	/// off it is the only finisher left and what runs over serves nothing
	/// (concept 14, "Alle Jobs: warten auf eine Aktion, die RSR nicht drückt", A1858).
	/// </summary>
	private static bool KazematoiFullForAeolianEdge => Kazematoi > 4
		&& DataCenter.CurrentRotation is NinjaRotation ninja && Presses(ninja.AeolianEdgePvE);

	/// <summary>
	/// Whether the 40 Ninki of Dokumori would run over a gauge Bhavacakra spends, Hellfrog Medium before Bhavacakra is learned (A1866).
	/// With the spender switched off it goes at any Ninki.
	/// </summary>
	private static bool DokumoriRunsOver => Ninki > 60
		&& (DataCenter.CurrentRotation is not NinjaRotation ninja || Presses(ninja.BhavacakraPvE.EnoughLevel ? ninja.BhavacakraPvE : ninja.HellfrogMediumPvE));
}
