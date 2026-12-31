namespace RotationSolver.Rotations.Healer.Sage;

public partial class SageRotation
{
	/// <summary>Physis, later Physis II (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371).</summary>
	internal override bool GroupHealOverTimeAnswers(int bearers, float left)
	{
		return AbilityHotAnswers(PhysisIiPvE.EnoughLevel ? PhysisIiPvE : PhysisPvE, bearers, left);
	}
}
