using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Engine.State;

/// <summary>
/// The signs that a mechanic needs the player's feet although nothing marks the spot he stands on: a spread, a stack, a
/// debuff to carry away (concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", A1338). They say when the
/// movement lock must not hold him, not that a step is due: a spell may begin under them while he stands.
/// </summary>
internal static partial class DataCenter
{
	// Whether a head marker came upon the player that no hit on him has followed yet.
	private static bool _ownMarkerPending;

	/// <summary>A tracked effect appeared: a head marker on the player waits for its hit from now on.</summary>
	internal static void NoteOwnMarker(VfxNewData vfx)
	{
		if (Player.Object is { } player && vfx.ObjectId == player.GameObjectId)
		{
			_ownMarkerPending = true;
		}
	}

	/// <summary>
	/// The marker before it has resolved: an enemy's action other than an auto-attack hit the player, or the fight is over.
	/// </summary>
	internal static void NoteOwnMarkerHit() => _ownMarkerPending = false;

	/// <summary>
	/// True in combat when a mechanic may need the player to walk: a head marker on him whose hit has not come; any
	/// marker but a tankbuster's still queued on another party member; or a harmful status on him that runs out within
	/// the window in seconds. reason names which.
	/// </summary>
	internal static bool MechanicNeedsFeet(float window, out string reason)
	{
		reason = string.Empty;
		var player = Player.Object;
		if (player == null)
		{
			return false;
		}

		if (!InCombat)
		{
			return false;
		}

		if (_ownMarkerPending)
		{
			reason = "a marker stands on you";
			return true;
		}

		foreach (var vfx in VfxDataQueue)
		{
			if (!string.IsNullOrEmpty(vfx.Path) && !IsTankbusterMarkerPath(vfx.Path) && vfx.ObjectId != player.GameObjectId && IsOwnPartyMarker(vfx.ObjectId))
			{
				reason = "a marker stands on the party";
				return true;
			}
		}

		foreach (ref readonly var status in player.GetStatuses())
		{
			if (status.StatusId != 0 && status.RemainingTime > 0f && StatusCountdown.Left(in status) <= window
				&& Service.GetSheet<Lumina.Excel.Sheets.Status>().GetRowOrDefault(status.StatusId) is { StatusCategory: (byte)StatusCategory.Detrimental })
			{
				reason = $"status {status.StatusId} on you runs out in {StatusCountdown.Left(in status):F1} s";
				return true;
			}
		}

		return false;
	}
}
