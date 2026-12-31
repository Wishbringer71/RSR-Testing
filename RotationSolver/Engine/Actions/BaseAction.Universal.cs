using ECommons.DalamudServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.Actions;

public partial class BaseAction : IBaseAction
{
	// A1036: the last outcome written by UseAheadOfQueue, so a press the game keeps refusing writes one line, not one a frame.
	private static uint _aheadTracedId;
	private static bool _aheadTracedUsed;
	private static bool _aheadWaitTraced;

	/// <summary>
	/// The action RSR's last press left in the game's queue, or 0; cleared by the circle check in ActionUpdater as soon as
	/// the queue holds something else. A circle the player opens takes it out of the queue (concept 03, "Zielkreis von
	/// Hand: RSR drückt nicht dazwischen", A1204).
	/// </summary>
	internal static uint OwnQueuedPress { get; set; }

	/// <summary>
	/// Records an own press when it leaves: remembers it as RSR's queued press when the game queued it, and tells the
	/// tankbuster plan (which counts it before the server confirms), the sleep watch and the deep dungeon crowd watch.
	/// Its round trip is measured on the request itself in ActionManagerEx.
	/// </summary>
	private unsafe void RecordOwnPress(uint adjustId, ulong targetId)
	{
		var actionManager = ActionManager.Instance();
		if (actionManager != null && actionManager->ActionQueued && actionManager->QueuedActionType == ActionType.Action
			&& actionManager->QueuedActionId == adjustId)
		{
			OwnQueuedPress = adjustId;
		}

		TankbusterForecast.RecordOwnPress(adjustId, targetId);
		SleepInterruptWatch.RecordPress(adjustId, Info.CastTime);
		DeepDungeonCrowd.RecordPress(adjustId, targetId, Info.CastTime);
	}

	/// <summary>
	/// Runs the emergency heal ability now (concept 07, "Hinter dem eingereihten GCD", A1036). UseAction would queue it
	/// or meet the GCD RSR has already given the game's queue; UseActionLocation executes it at once if the game allows
	/// and leaves the queue as it is, so the queued GCD follows after this ability's animation lock. Each outcome is
	/// written with the queue before and after, which measures the one assumption the source does not state.
	/// </summary>
	internal unsafe bool UseAheadOfQueue()
	{
		var player = Player.Object;
		var actionManager = ActionManager.Instance();
		if (player == null || actionManager == null)
		{
			return false;
		}

		var target = Target;
		var adjustId = AdjustedID;
		ulong targetId;
		Vector3 location;
		if (TargetInfo.IsTargetArea)
		{
			if (!target.Position.HasValue)
			{
				return false;
			}

			targetId = player.GameObjectId;
			location = target.Position.Value;
		}
		else
		{
			targetId = target.Target?.GameObjectId ?? player.GameObjectId;
			if (targetId == 0 || Svc.Objects.SearchById(targetId) is not { } targetObject)
			{
				return false;
			}

			location = targetObject.Position;
		}

		var gcdLeft = DataCenter.DefaultGCDRemain;

		// A1058: CanUse lets an ability through whose charge returns within the GCD left, for the queue to hold until then;
		// UseActionLocation holds nothing, and the server refused such a press as "Not yet ready." (582). It waits for the
		// charge here and is asked again next frame, leaving the queued GCD as it is.
		if (!Cooldown.HasOneCharge)
		{
			if (_aheadTracedId != adjustId || !_aheadWaitTraced)
			{
				DefenseTrace.Line($"emergency heal ahead of the queue: {Name} #{adjustId} waits for its charge, back in "
					+ $"{Cooldown.RecastTimeRemainOneChargeRaw:F2} s, GCD left {gcdLeft:F2} s");
			}

			_aheadTracedId = adjustId;
			_aheadTracedUsed = false;
			_aheadWaitTraced = true;
			return false;
		}

		_aheadWaitTraced = false;
		var queuedBefore = actionManager->ActionQueued ? actionManager->QueuedActionId : 0u;
		var used = actionManager->UseActionLocation(ActionType.Action, adjustId, targetId, &location);
		var queuedAfter = actionManager->ActionQueued ? actionManager->QueuedActionId : 0u;
		if (used)
		{
			RecordOwnPress(adjustId, targetId);
		}

		if (used || _aheadTracedId != adjustId || _aheadTracedUsed)
		{
			DefenseTrace.Line($"emergency heal ahead of the queue: {Name} #{adjustId} {(used ? "executed" : "refused")}, "
				+ $"GCD left {gcdLeft:F2} s, game queue {DescribeQueued(queuedBefore)} -> {DescribeQueued(queuedAfter)}");
		}

		_aheadTracedId = adjustId;
		_aheadTracedUsed = used;
		return used;
	}

	private static string DescribeQueued(uint actionId) => actionId == 0 ? "none" : $"#{actionId}";

	private ActionConfig? _defaultConfig;

	/// <summary>
	/// The rotation's own defaults for this action, built once. <see cref="Config"/> compares against
	/// them on every read to carry default changes over into stored user configs, and it is read
	/// several times per <see cref="CanUse"/> for every action the rotation evaluates each frame -
	/// rebuilding them per read allocated an <see cref="ActionConfig"/> that was thrown away again.
	/// Safe to keep: every <c>CreateConfig</c> in this repository returns literal values, and
	/// <see cref="Setting"/> is assigned once during construction.
	/// </summary>
	private ActionConfig DefaultConfig => _defaultConfig ??= BuildDefaultConfig();

	// Concept 03, "Ein Gruppen-Schadensbuff wartet, bis der laufende ganz abgelaufen ist": a second copy replaces the first, so
	// every second the first still had is lost. Where the rotation leaves the lead at the general default, a buff on the group's
	// damage that also counts the copies of others waits until theirs has run out. A GCD keeps the lead: it holds its status
	// without a gap, and waiting would tear one.
	private ActionConfig BuildDefaultConfig()
	{
		var config = Setting.CreateConfig?.Invoke() ?? new ActionConfig();
		if (config.StatusRefreshGcdCount == new ActionConfig().StatusRefreshGcdCount && !Setting.StatusFromSelf && !Info.IsRealGCD
			&& ActionBasicInfo.GivesDamageBuff(Setting))
		{
			config.StatusRefreshGcdCount = 0;
		}

		return config;
	}

	// A929 (concept 07, "Der Heil-GCD für ein Mitglied der kritischen Klasse"): the target is one of them, or an area heal
	// covers one.
	private static bool ReachesAny(TargetResult result, List<IBattleChara> members)
	{
		foreach (var member in members)
		{
			if (result.Target?.GameObjectId == member.GameObjectId)
			{
				return true;
			}

			if (result.AffectedTargets == null)
			{
				continue;
			}

			foreach (var affected in result.AffectedTargets)
			{
				if (affected?.GameObjectId == member.GameObjectId)
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	/// Whether the action, by the game data, has no cast time - so it does not spend a running Swiftcast - and is no heal over
	/// time alone, which would heal only with its ticks (concept 11, "Die Regel", A1610).
	/// </summary>
	private bool LeavesSwiftcastAndHealsNow
		=> Service.GetSheet<Action>()?.GetRowOrDefault(AdjustedID) is { Cast100ms: 0 }
			&& (!TargetInfo.GrantsSingleHot() || ActionTooltip.TryStatedDirectHeal(AdjustedID, out _));
}
