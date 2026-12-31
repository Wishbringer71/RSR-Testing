namespace RotationSolver.Rotations.Healer.Scholar;

public partial class ScholarRotation
{
	/// <summary>Whispering Dawn, while the fairy is out (concept 07, "Wann der Gruppen-HoT des Jobs die Reinigung ersetzt", A1371).</summary>
	internal override bool GroupHealOverTimeAnswers(int bearers, float left)
	{
		return DataCenter.HasPet() && AbilityHotAnswers(WhisperingDawnPvE, bearers, left);
	}
}
