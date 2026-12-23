namespace RotationSolver.Rotations.Healer.Sage;

public partial class SageRotation
{
	/// <summary>Physis, later Physis II (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371).</summary>
	internal override bool GroupHealOverTimeAnswers(float window)
	{
		return AbilityHotAnswers(PhysisIiPvE.EnoughLevel ? PhysisIiPvE : PhysisPvE, window);
	}
}
