using ECommons.GameHelpers;
using ECommons.Hooks.ActionEffectTypes;
using RotationSolver.Rotations.Limited.Beastmaster;

namespace RotationSolver.Engine.Actions;

// Concept 03, "Gegner, die keine Fläche treffen darf" (A1708): actions the sheet types as aimed at one enemy, on which a
// figure of the player's side - a familiar, a demi, a primal, a shadow - makes an area of its own.
public partial struct ActionTargetInfo
{
	// The areas ActionID has no name for: rows of the Action sheet the primals and the shadow execute.
	private const uint InfernoOfIfrit = 25852;
	private const uint EarthenFuryOfTitan = 25853;
	private const uint AerialBlastOfGaruda = 25854;
	private const uint KamaitachiOfShadow = 25775;
	private const uint AethericBurst = 44934;

	// The order last written to the trace with the enemy it spares, so that one wait is one line.
	private static (uint Action, ulong Enemy) _orderTraced;

	// Executed actions whose area hit an enemy it was to spare although the order was let go: from then on their area counts
	// as a full circle around the figure and around the target.
	private static readonly HashSet<uint> _missedShapes = [];

	/// <summary>
	/// The action a figure executes on this order, 0 for every action the player makes himself. For Trick and Tempered
	/// Release it is the action of the familiar out.
	/// </summary>
	private readonly uint OrderedActionId => (ActionID)action.ID switch
	{
		ActionID.EnkindleBahamutPvE => (uint)ActionID.AkhMornPvE,
		ActionID.EnkindlePhoenixPvE => (uint)ActionID.RevelationPvE,
		ActionID.EnkindleSolarBahamutPvE => (uint)ActionID.ExodusPvE,
		ActionID.SummonIfritIiPvE => InfernoOfIfrit,
		ActionID.SummonTitanIiPvE => EarthenFuryOfTitan,
		ActionID.SummonGarudaIiPvE => AerialBlastOfGaruda,
		ActionID.PhantomKamaitachiPvE => KamaitachiOfShadow,
		ActionID.PartingBlowPvE => AethericBurst,
		ActionID.TrickPvE => BeastmasterRotation.FamiliarOf(BeastmasterRotation.CurrentPet)?.TrickId ?? 0,
		ActionID.TemperedReleasePvE or ActionID.TemperedReleasePvE_47092
			=> BeastmasterRotation.FamiliarOf(BeastmasterRotation.CurrentPet)?.ReleaseId ?? 0,
		_ => 0,
	};

	/// <summary>
	/// Whether the area a figure makes on this order, given at <paramref name="centre"/>, would catch an enemy no attack may
	/// hit, or one not fighting yet that the settings spare. False for every action the player makes himself.
	/// </summary>
	internal readonly bool OrderHitsSpared(IBattleChara? centre)
	{
		if (centre == null || (DataCenter.UntouchableHostiles.Count == 0 && !DataCenter.AreaMaySparePull(false))
			|| OrderedActionId == 0 || OrderSavesYou())
		{
			return false;
		}

		return HitsUntouchable(centre) || PullsAround(centre, false);
	}

	/// <summary>
	/// Whether this order cannot go from anywhere now: around the figure, or at every enemy in reach, its area would catch
	/// an enemy it has to spare.
	/// </summary>
	internal readonly bool OrderHeldEverywhere()
	{
		if (OrderedActionId == 0)
		{
			return false;
		}

		if (Range == 0)
		{
			return OrderHitsSpared(Player.Object);
		}

		var held = false;
		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy == null || enemy.IsDead || enemy.DistanceToPlayer() > Range)
			{
				continue;
			}

			if (!OrderHitsSpared(enemy))
			{
				return false;
			}

			held = true;
		}

		return held;
	}

	// The familiar's orders that keep the player alive go whatever they hit while he is in the critical class: a Trick or
	// Release that heals, protects or stops the attackers, and Parting Blow, which makes room for the next familiar.
	private readonly bool OrderSavesYou()
	{
		if ((ActionID)action.ID is not (ActionID.PartingBlowPvE or ActionID.TrickPvE or ActionID.TemperedReleasePvE
				or ActionID.TemperedReleasePvE_47092)
			|| Player.Object is not { } player || !player.IsInCriticalClass())
		{
			return false;
		}

		return (ActionID)action.ID switch
		{
			ActionID.PartingBlowPvE => true,
			ActionID.TrickPvE => BeastmasterRotation.FamiliarOf(BeastmasterRotation.CurrentPet) is { TrickHeals: true } or { TrickStops: true },
			_ => BeastmasterRotation.FamiliarOf(BeastmasterRotation.CurrentPet)
				is { ReleaseHeals: true } or { ReleaseProtects: true } or { ReleaseStops: true },
		};
	}

	/// <summary>
	/// Whether this action, used at <paramref name="centre"/>, reaches <paramref name="enemy"/>: by its own shape, or by the
	/// shape of what a figure executes on it.
	/// </summary>
	private readonly bool Reaches(IBattleChara centre, IBattleChara enemy)
	{
		var executed = OrderedActionId;
		return executed == 0 ? GetCanTarget(centre, enemy) : OrderReaches(executed, centre, enemy);
	}

	// By the sheet row of the executed action. Around the target for a circle aimed at an enemy; around the figure for one it
	// makes around itself, when its text names enemies; a cone or a line from the figure towards the target, from the edge of
	// its range where the figure stands further off, because it runs that far first.
	private static bool OrderReaches(uint executed, IBattleChara centre, IBattleChara enemy)
	{
		if (Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(executed) is not { EffectRange: > 0 } row)
		{
			return false;
		}

		var figure = BeastmasterRotation.Familiar;
		if (_missedShapes.Contains(executed)
			&& (InCircle(centre) || (figure != null && InCircle(figure))))
		{
			return true;
		}

		var circle = (CastType)row.CastType == CastType.Circle;
		if (circle && row.CanTargetHostile)
		{
			return InCircle(centre);
		}

		if (figure == null)
		{
			return false;
		}

		if (circle)
		{
			return ActionTooltip.Text(executed).Contains("enemies", StringComparison.Ordinal) && InCircle(figure);
		}

		var way = centre.Position - figure.Position;
		way.Y = 0;
		var length = way.Length();
		if (length <= 0f)
		{
			return false;
		}

		var axis = way / length;
		var runs = Math.Max(0f, length - figure.HitboxRadius - centre.HitboxRadius - row.Range);
		var toEnemy = enemy.Position - (figure.Position + (axis * runs));
		toEnemy.Y = 0;
		if (toEnemy.Length() - enemy.HitboxRadius > row.EffectRange)
		{
			return false;
		}

		if (DataCenter.IsConeCastType(row.CastType))
		{
			// No sheet gives the angle of a familiar's cone; hits up to 90 degrees off the target are measured in most kinds, so
			// everything not behind the figure counts.
			return Vector3.Dot(axis, toEnemy) >= -enemy.HitboxRadius;
		}

		return DataCenter.IsLineCastType(row.CastType) && Vector3.Dot(axis, toEnemy) >= 0f
			&& Vector3.Cross(axis, toEnemy).Length() - enemy.HitboxRadius <= row.XAxisModifier / 2f;

		bool InCircle(IBattleChara around)
			=> Vector3.Distance(around.Position, enemy.Position) - enemy.HitboxRadius <= row.EffectRange;
	}

	/// <summary>
	/// Notes when an area a familiar or another figure of the player made on an order hit an enemy it was to spare: the trace
	/// says so, and unless the player was in the critical class its shape counts as a full circle for the rest of the
	/// session. Called by the effect handler with every set.
	/// </summary>
	internal static void ObserveOrder(ActionEffectSet set, ulong playerId)
	{
		if (DataCenter.UntouchableHostiles.Count == 0 || set.Action is not { EffectRange: > 0 } action
			|| set.Source is not { } source || source.OwnerId != playerId || !IsExecutedOnOrder(action.RowId))
		{
			return;
		}

		foreach (var effect in set.TargetEffects)
		{
			foreach (var enemy in DataCenter.UntouchableHostiles)
			{
				if (enemy == null || enemy.GameObjectId != effect.TargetID)
				{
					continue;
				}

				var learns = Player.Object is { } player && !player.IsInCriticalClass() && _missedShapes.Add(action.RowId);
				DefenseTrace.Line($"order missed: {action.Name.ToString()} ({action.RowId}) hit {enemy.Name.TextValue} (kind {enemy.BaseId}), "
					+ $"which no attack may hit{(learns ? " - its area counts as a full circle from now on" : string.Empty)}");
				return;
			}
		}
	}

	/// <summary>
	/// True for an action a figure of the player executes on an order: Akh Morn, Revelation, Exodus, the
	/// primals' areas, the shadow's Phantom Kamaitachi, Aetheric Burst, or the Trick or Release of the familiar out.
	/// </summary>
	private static bool IsExecutedOnOrder(uint actionId)
	{
		return actionId is InfernoOfIfrit or EarthenFuryOfTitan or AerialBlastOfGaruda or KamaitachiOfShadow or AethericBurst
				or (uint)ActionID.AkhMornPvE or (uint)ActionID.RevelationPvE or (uint)ActionID.ExodusPvE
			|| (BeastmasterRotation.FamiliarOf(BeastmasterRotation.CurrentPet) is { } familiar
				&& (actionId == familiar.TrickId || actionId == familiar.ReleaseId));
	}

	/// <summary>
	/// Writes one trace line that this order waits or goes to another enemy because its area would reach enemy, once
	/// until another action or enemy comes up.
	/// </summary>
	private readonly void TraceOrderHeld(IBattleChara enemy)
	{
		if (_orderTraced == (action.ID, enemy.GameObjectId))
		{
			return;
		}

		_orderTraced = (action.ID, enemy.GameObjectId);
		DefenseTrace.Line($"order held: {(ActionID)action.ID} waits or goes to another enemy - its area ({OrderedActionId}) would reach "
			+ $"{enemy.Name.TextValue} (kind {enemy.BaseId}), which no attack may hit");
	}
}
