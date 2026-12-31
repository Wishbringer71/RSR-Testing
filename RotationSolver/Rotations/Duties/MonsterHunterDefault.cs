namespace RotationSolver.Rotations.Duties;

[Rotation("Monster Hunter", CombatType.PvE)]

internal partial class MonsterHunterDefault : MonsterHunterRotation
{
	[RotationConfig(CombatType.PvE, Name = "Use Rathalos MegaPotion")]
	public static bool RathalosMegaPotionBool { get; set; } = false;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Player HP percent needed to use Rathalos MegaPotion", Parent = nameof(RathalosMegaPotionBool))]
	public float RathalosMegaPotion { get; set; } = 0.66f;

	[RotationConfig(CombatType.PvE, Name = "Use Arkveld MegaPotion")]
	public static bool ArkveldMegaPotionBool { get; set; } = false;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "Player HP percent needed to use Arkveld MegaPotion", Parent = nameof(ArkveldMegaPotionBool))]
	public float ArkveldMegaPotion { get; set; } = 0.66f;
}