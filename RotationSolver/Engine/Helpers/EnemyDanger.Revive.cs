using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Zielart ohne Tank und Heiler", *Wer einen anderen zurückholt* (A1443): an enemy casting at a fallen enemy
/// brings it back, and with it the damage of a second life. Killing the caster first prevents that.
/// </summary>
internal static partial class EnemyDanger
{
	// The damage of the fallen one's second life - its danger per second, measured or its kind's, over the time its full HP
	// take to go down - spread over the cast time left (at least a GCD). Full HP are an assumption: no sheet states with how
	// many it rises. Zero while the enemy casts at no fallen enemy.
	private static float ReviveRate(IBattleChara enemy)
	{
		if (!enemy.IsCasting || enemy.CastTargetObjectId == enemy.GameObjectId
			|| Svc.Objects.SearchById(enemy.CastTargetObjectId) is not IBattleChara { IsDead: true } fallen || !fallen.IsEnemySideFigure())
		{
			return 0f;
		}

		var loss = _enemyLoss.Value;
		var danger = MeasuredRate(fallen, out _);
		if (loss <= 0f || (danger <= 0f && !KindRate(fallen, out danger, out _)))
		{
			return 0f;
		}

		var left = Math.Max(enemy.TotalCastTime - enemy.CurrentCastTime, DataCenter.DefaultGCDTotal);
		return danger * (fallen.MaxHp / loss) / left;
	}

	private static string ReviveNote(IBattleChara lead)
	{
		return CanFallBeforeCastEnds(lead) && ReviveRate(lead) > 0f ? "; it is raising a fallen enemy and can fall before that" : string.Empty;
	}
}
