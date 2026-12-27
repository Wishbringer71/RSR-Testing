using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine.Helpers;

internal static partial class GroupBurstWatch
{
	/// <summary>
	/// The player's own action: where it lays a raid buff, how much of the same buff of another it goes over (concept 03, "Ein
	/// Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist", A1581). The effect arrives before its status, so the
	/// list still shows the other's copy. Anything but nothing is a press by hand or a defect.
	/// </summary>
	internal static void TraceOwn(ActionEffectSet set, IBattleChara player)
	{
		if (set.Action is not { } action || !LaysRaidBuff(set, player.GameObjectId, out var status, out _, out var onEnemy))
		{
			return;
		}

		var holder = onEnemy ? set.Target as IBattleChara : player;
		var left = 0f;
		foreach (ref readonly var standing in holder.GetStatuses())
		{
			if (standing.StatusId == status && standing.SourceObject.ObjectId != player.GameObjectId)
			{
				left = Math.Max(left, standing.RemainingTime);
			}
		}

		var arrives = holder != null && ArrivingStatuses.Arrives(holder, (StatusID)status);
		DefenseTrace.Line($"own group buff: {action.Name.ExtractText()}, status #{status} - "
			+ (arrives ? "another's on its way" : left > 0f ? $"another's had {left:F1} s left" : "no other standing"));
	}
}
