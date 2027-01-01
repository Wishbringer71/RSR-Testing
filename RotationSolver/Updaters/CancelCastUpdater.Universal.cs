using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
namespace RotationSolver.Updaters;

internal static partial class CancelCastUpdater
{
	// The raise last broken off because another lands first, so the trace names it once.
	private static (uint Action, ulong Target, float Total) _raiseStopTraced;

	// The last attack spell broken off for an emergency heal ability: the ability, the spell, how far it was, and when.
	private static (uint Ability, uint Cast, float Elapsed, DateTime At) _emergencyCancel;

	/// <summary>
	/// The heal ability the running attack spell is broken off for, or null (concept 07, "Ein Angriffszauber weicht der
	/// Notfallheilung", A1649). An ability that did not go out after the last such cancel breaks off no further spell until
	/// it has been used or the fight is over: the game would not take it then, and each further cancel would only cost damage.
	/// </summary>
	private static IBaseAction? EmergencyHealOverCast(IPlayerCharacter player)
	{
		var heal = CustomRotation.EmergencyHealOverCast();
		if (heal == null)
		{
			return null;
		}

		var id = heal.AdjustedID;
		var last = _emergencyCancel;
		var sameCast = last.Cast == player.CastActionId && player.CurrentCastTime >= last.Elapsed
			&& (DateTime.UtcNow - last.At).TotalSeconds < player.TotalCastTime;
		if (last.Ability == id && !sameCast && (DateTime.UtcNow - last.At).TotalSeconds < DataCenter.CombatTimeRaw)
		{
			return null;
		}

		_emergencyCancel = (id, player.CastActionId, player.CurrentCastTime, sameCast ? last.At : DateTime.UtcNow);
		return heal;
	}

	// Forgets the cancel once its ability has gone out, asked each frame: the record of own actions holds only the latest.
	private static void SettleEmergencyCancel()
	{
		if (_emergencyCancel.Ability != 0 && DataCenter.AnyRecordedActionSince(_emergencyCancel.At, [(ActionID)_emergencyCancel.Ability]))
		{
			_emergencyCancel = default;
		}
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

		var ownLandsAt = DateTime.UtcNow.AddSeconds(Math.Max(0f, player.TotalCastTime - player.CurrentCastTime));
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
