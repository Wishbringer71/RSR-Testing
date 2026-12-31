namespace RotationSolver.Rotations.Healer.Astrologian;

public partial class AstrologianRotation
{
	/// <summary>Aspected Helios, later Helios Conjunction (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371).</summary>
	internal override bool GroupHealOverTimeAnswers(int bearers, float left)
	{
		return GcdHotAnswers(HeliosConjunctionPvE.EnoughLevel ? HeliosConjunctionPvE : AspectedHeliosPvE, bearers, left);
	}
}
