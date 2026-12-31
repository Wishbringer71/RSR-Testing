namespace RotationSolver.Rotations.Magical.BlackMage;

public partial class BlackMageRotation
{
	// "Only one Thunder spell-induced damage over time effect per caster can be inflicted upon a single target" (effect
	// text of every Thunder): each of them finds any of them in place, or an area one would cut a single one short (A1294).
	private static readonly StatusID[] _thunderFamily =
	[
		StatusID.Thunder,
		StatusID.ThunderIi,
		StatusID.ThunderIii,
		StatusID.ThunderIv,
		StatusID.HighThunder,
		StatusID.HighThunder_3872,
	];

	private static (int Level, float Potency) _lineMean;

	/// <summary>
	/// Returns the potency of the mean GCD of the fire and ice line that a single Thunder replaces: six Fire IV under
	/// Astral Fire III, Fire III and Blizzard III each under the other element, and Blizzard IV. Before Fire IV, or
	/// when one of those texts states no potency, a Fire under Astral Fire III; 0 when Fire states none.
	/// </summary>
	private static float SpellLineMean()
	{
		var level = Player?.Level ?? 0;
		if (_lineMean.Level != level)
		{
			_lineMean = (level, Read(level));
		}

		return _lineMean.Potency;

		static float Read(int level)
		{
			// Aspect Mastery III: fire potency +80 % under Astral Fire III; the opposite element -30 %.
			const float SameElement = 1.8f;
			const float OtherElement = 0.7f;
			const int FireIvs = 6;

			if (!Stated(ActionID.FirePvE, out var fire))
			{
				return 0f;
			}

			if (level < DataCenter.LevelOf(ActionID.FireIvPvE) || !Stated(ActionID.FireIvPvE, out var fireIv)
				|| !Stated(ActionID.FireIiiPvE, out var fireIii) || !Stated(ActionID.BlizzardIiiPvE, out var blizzardIii)
				|| !Stated(ActionID.BlizzardIvPvE, out var blizzardIv))
			{
				return fire * SameElement;
			}

			return ((FireIvs * fireIv * SameElement) + ((fireIii + blizzardIii) * OtherElement) + blizzardIv) / (FireIvs + 3);
		}

		static bool Stated(ActionID id, out float potency)
		{
			return ActionTooltip.TryStatedPotency((uint)id, out potency);
		}
	}
}
