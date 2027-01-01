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

	// Aspect Mastery III: fire potency +80 % under Astral Fire III; the opposite element -30 %.
	private const float SameElement = 1.8f;
	private const float OtherElement = 0.7f;

	private static ((int Job, int Level) Text, float Potency) _lineMean;
	private static ((int Job, int Level) Text, float First, float Further) _areaLineMean;

	/// <summary>
	/// The enemies the next area spell hits and whether the rotation plays its area line on them, or the single-target line;
	/// 0 from a rotation that does not say.
	/// </summary>
	private protected static (int Enemies, bool AreaLine) ThunderPack { get; set; }

	/// <summary>
	/// What an area Thunder displaces on each enemy: the mean GCD of the line the rotation plays on the pack, over all its
	/// enemies, divided by their number (concept 14, "Blitz: welches Ziel, wann, und wann nicht mehr", A1739). A further
	/// enemy's share of the area line where the rotation names no pack.
	/// </summary>
	private static float AreaThunderFiller()
	{
		var (first, further) = AreaLineMean();
		var (enemies, areaLine) = ThunderPack;
		return enemies <= 0 ? further : (areaLine ? first + (further * (enemies - 1)) : SpellLineMean()) / enemies;
	}

	/// <summary>
	/// The potency of the mean GCD of the area line on the first and on every further enemy: Freeze, the Flares one set of
	/// Umbral Hearts pays for, and Flare Star; before Flare, a Fire II under Astral Fire III. 0 where a text states none.
	/// </summary>
	private static (float First, float Further) AreaLineMean()
	{
		var text = ActionTooltip.TextState();
		if (_areaLineMean.Text != text)
		{
			var (first, further) = Read(text.Level);
			_areaLineMean = (text, first, further);
		}

		return (_areaLineMean.First, _areaLineMean.Further);

		static (float First, float Further) Read(int level)
		{
			if (level < DataCenter.LevelOf(ActionID.FlarePvE))
			{
				return ActionTooltip.TryStepPotency((uint)ActionID.FireIiPvE, out var hit, out var rest)
					? (hit * SameElement, rest * SameElement)
					: default;
			}

			if (!ActionTooltip.TryStepPotency((uint)ActionID.FreezePvE, out var first, out var further)
				|| !ActionTooltip.TryStepPotency((uint)ActionID.FlarePvE, out var flare, out var flareRest))
			{
				return default;
			}

			// Without Umbral Hearts the first Flare takes all MP; with them it leaves enough for a second.
			var flares = UmbralHeartTrait.EnoughLevel ? 2 : 1;
			var gcds = 1 + flares;
			first += flares * flare * SameElement;
			further += flares * flareRest * SameElement;
			if (level >= DataCenter.LevelOf(ActionID.FlareStarPvE)
				&& ActionTooltip.TryStepPotency((uint)ActionID.FlareStarPvE, out var star, out var starRest))
			{
				first += star * SameElement;
				further += starRest * SameElement;
				gcds++;
			}

			return (first / gcds, further / gcds);
		}
	}

	/// <summary>
	/// Returns the potency of the mean GCD of the fire and ice line that a single Thunder replaces: six Fire IV under
	/// Astral Fire III, Fire III and Blizzard III each under the other element, and Blizzard IV. Before Fire IV, or
	/// when one of those texts states no potency, a Fire under Astral Fire III; 0 when Fire states none.
	/// </summary>
	private static float SpellLineMean()
	{
		var text = ActionTooltip.TextState();
		if (_lineMean.Text != text)
		{
			_lineMean = (text, Read(text.Level));
		}

		return _lineMean.Potency;

		static float Read(int level)
		{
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
