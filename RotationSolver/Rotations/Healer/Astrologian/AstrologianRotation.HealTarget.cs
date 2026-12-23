namespace RotationSolver.Rotations.Healer.Astrologian;

public partial class AstrologianRotation
{
	/// <summary>Aspected Helios, later Helios Conjunction (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371).</summary>
	internal override bool GroupHealOverTimeAnswers(float window)
	{
		return GcdHotAnswers(HeliosConjunctionPvE.EnoughLevel ? HeliosConjunctionPvE : AspectedHeliosPvE);
	}
}
