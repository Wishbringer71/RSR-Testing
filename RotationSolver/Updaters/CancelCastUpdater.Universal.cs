using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
namespace RotationSolver.Updaters;

internal static partial class CancelCastUpdater
{
	// The raise last broken off because another lands first, so the trace names it once.
	private static (uint Action, ulong Target, float Total) _raiseStopTraced;

	// The single-target heal being cast: whether its target needed it, the target's HP and the time when it began, and
	// whether the trace has named it.
	private static (uint Action, ulong Target, float Elapsed, bool NeededAtStart, uint HpAtStart, DateTime Start, bool Traced,
		bool Kept, uint FromOthersAtStart, bool Downtime) _singleHealCast;

	// Whether the target calls for the heal being cast: under the healing threshold, or for a downtime heal under that
	// heal's own line - its line may lie above the threshold, and by the threshold alone every such cast would be needless
	// from its start (A1406). `without` is a share of the maximum HP to leave out.
	private static bool NeedsHeal(IBattleChara target, bool downtime, float without = 0f)
	{
		if (StateUpdater.NeedsSingleHealSpell(target, without))
		{
			return true;
		}

		var actual = target.GetHealthRatio();
		return downtime && actual > 0f
			&& target.GetForecastHealthRatio(false) * Math.Max(0f, actual - without) / actual < Service.Config.HealWhenNothingTodoBelow;
	}

	// Whether the target would still need the heal without what others brought it since the cast began - at most its whole
	// rise, as a heal beyond the maximum raises nothing (concept 07, "Einen Heilzauber abbrechen, den andere überflüssig
	// gemacht haben", A1318). A rise natural regeneration carries over the threshold alone is no reason to stop: the target
	// would stand just above it, without the heal.
	private static bool OthersMadeItNeedless(IBattleChara target)
	{
		var landed = HealFromOthers.LandedTotal(target.GameObjectId) - _singleHealCast.FromOthersAtStart;
		var rise = target.CurrentHp - _singleHealCast.HpAtStart;
		return target.MaxHp > 0 && NeedsHeal(target, _singleHealCast.Downtime, Math.Min(landed, rise) / (float)target.MaxHp);
	}

	private static (uint Action, DateTime At) _cancelTraced = (0, DateTime.MinValue);

	/// <summary>When RSR last cancelled the player's spell itself: a spell it ended is no break by walking (concept 03, A880).</summary>
	internal static DateTime OwnCancelAt { get; private set; } = DateTime.MinValue;

	/// <summary>
	/// Whether the player is casting a raise on a body another player's raise lands on first.
	/// </summary>
	/// <remarks>
	/// Equal times keep the cast: the other caster's cast reaches this client later than it started, so
	/// it reads as landing later than it does, and two clients that each wait for the other would leave the
	/// body lying. Should the other cast be broken off after ours, the body is a raise candidate again at the
	/// next target update (TargetUpdater.UpdateCastsByOthers).
	/// </remarks>
	private static bool RaiseLandsFirstElsewhere(IPlayerCharacter player, IBattleChara? castTarget)
	{
		if (castTarget == null || !castTarget.IsDead
			|| !DataCenter.RaisedByOthers.TryGetValue(castTarget.GameObjectId, out var other)
			|| player.CastActionType != (byte)FFXIVClientStructs.FFXIV.Client.Game.ActionType.Action
			|| Service.GetSheet<Lumina.Excel.Sheets.Action>().GetRowOrDefault(player.CastActionId) is not { DeadTargetBehaviour: 1 })
		{
			return false;
		}

		var ownLandsAt = DateTime.Now.AddSeconds(Math.Max(0f, player.TotalCastTime - player.CurrentCastTime));
		if (other.LandsAt >= ownLandsAt)
		{
			return false;
		}

		var cast = (player.CastActionId, castTarget.GameObjectId, player.TotalCastTime);
		if (cast != _raiseStopTraced)
		{
			_raiseStopTraced = cast;
			DefenseTrace.Line($"raise stopped: {other.Caster} lands it on {castTarget.Name.TextValue} "
				+ $"{(ownLandsAt - other.LandsAt).TotalSeconds:F1} s before yours");
		}

		return true;
	}
}
