using System.Text.RegularExpressions;

namespace RotationSolver.Rotations.Melee.Monk;

public sealed partial class MNK_Reborn
{
	// The least factor a critical hit has in the game, at any level and without critical hit rate on the gear.
	private const float LeastCriticalFactor = 1.4f;

	private static readonly Regex GuaranteedCritical = new("Form Bonus: Guarantees a critical hit", RegexOptions.Compiled);
	private static readonly Regex FormPotency = new(@"Form Potency: (?<value>\d[\d,]*)", RegexOptions.Compiled);

	/// <summary>
	/// True while the opo-opo single-target weaponskills (mean of Dragon Kick and its Fury spender) deal more than Arm
	/// of the Destroyer on the enemies it would hit now; false when a potency is not stated or no single-target one can
	/// go.
	/// </summary>
	private bool OpoOpoSinglesBeatArea => SinglesBeat(ArmOfTheDestroyerPvE,
		LeapingOpoPvE.EnoughLevel ? LeapingOpoPvE : BootshinePvE, DragonKickPvE, OpoOpoFury, EnemyPositional.None, EnemyPositional.None);

	/// <summary>
	/// True while the raptor single-target weaponskills (mean of Twin Snakes and its Fury spender) deal more than
	/// Four-point Fury on the enemies it would hit now; false when a potency is not stated or no single-target one can
	/// go.
	/// </summary>
	private bool RaptorSinglesBeatArea => SinglesBeat(FourpointFuryPvE,
		RisingRaptorPvE.EnoughLevel ? RisingRaptorPvE : TrueStrikePvE, TwinSnakesPvE, RaptorFury, EnemyPositional.None, EnemyPositional.None);

	/// <summary>
	/// True while the coeurl single-target weaponskills (mean of Demolish and its Fury spender, flank or rear
	/// considered) deal more than Rockbreaker on the enemies it would hit now; false when a potency is not stated or
	/// none can go.
	/// </summary>
	private bool CoeurlSinglesBeatArea => SinglesBeat(RockbreakerPvE,
		PouncingCoeurlPvE.EnoughLevel ? PouncingCoeurlPvE : SnapPunchPvE, DemolishPvE, CoeurlFury, EnemyPositional.Flank, EnemyPositional.Rear);

	/// <summary>
	/// Concept 01, MNK, "Perfect Balance in der Fläche" (A1439): whether the single-target weaponskills of a form deal more
	/// than its area one on the enemies it would hit now. Fury does not run out, so the area stands against the mean of the
	/// weaponskill that grants it and the one that spends it, whichever is next. Without a stated potency, or where no
	/// single-target weaponskill can go, the area keeps its place.
	/// </summary>
	private static bool SinglesBeat(IBaseAction area, IBaseAction spender, IBaseAction builder, int fury,
		EnemyPositional spenderSide, EnemyPositional builderSide)
	{
		var spends = fury > 0 || !builder.EnoughLevel;
		var next = spends ? spender : builder;
		if (!next.CanUse(out _, skipComboCheck: true) || next.Target.Target is not { } enemy)
		{
			return false;
		}

		var side = spends ? spenderSide : builderSide;
		var sideMet = side == EnemyPositional.None || CanHitPositional(side, enemy);
		if (!FormHit(spender, builder.EnoughLevel, sideMet, out var single)
			|| !FormHit(area, false, true, out var each))
		{
			return false;
		}

		if (builder.EnoughLevel)
		{
			if (!FormHit(builder, false, sideMet, out var built))
			{
				return false;
			}

			single = (single + built) / 2;
		}

		return single > each * (area.Target.AffectedTargets?.Length ?? 1);
	}

	/// <summary>
	/// Reads the potency one hit of the action has in its form from the tooltip, taking the higher Form Potency if
	/// stated and multiplying by the least critical factor where the form guarantees a critical hit. False when no
	/// potency is stated.
	/// </summary>
	private static bool FormHit(IBaseAction action, bool fury, bool sideMet, out float potency)
	{
		var id = action.AdjustedID;
		if (!ActionTooltip.TryHitPotency(id, fury, sideMet, out potency))
		{
			return false;
		}

		if (ActionTooltip.TryStated(id, FormPotency, out var inForm) && inForm > potency)
		{
			potency = inForm;
		}

		if (GuaranteedCritical.IsMatch(ActionTooltip.Text(id)))
		{
			potency *= LeastCriticalFactor;
		}

		return true;
	}
}
