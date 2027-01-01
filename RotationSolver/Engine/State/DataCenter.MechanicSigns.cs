using System.Collections.Concurrent;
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
	// The party members, the player included, with a head marker no hit on them has followed yet.
	private static readonly ConcurrentDictionary<ulong, byte> _markersPending = new();

	/// <summary>
	/// A tracked effect appeared: a head marker on the player waits for his next hit from now on, one on another member for
	/// that member's, unless it announces a tankbuster - that one is not the player's to solve.
	/// </summary>
	internal static void NoteMarker(VfxNewData vfx)
	{
		if (IsOwnPartyMarker(vfx.ObjectId) && (vfx.ObjectId == Player.Object?.GameObjectId || !IsTankbusterMarkerPath(vfx.Path)))
		{
			_markersPending[vfx.ObjectId] = 0;
		}
	}

	/// <summary>
	/// The marker on this member has resolved: an enemy's action other than an auto-attack resolved it (Watcher.NoteMarkerHits).
	/// </summary>
	internal static void NoteMarkerHit(ulong member) => _ = _markersPending.TryRemove(member, out _);

	/// <summary>The fight is over, and every marker with it.</summary>
	internal static void ClearMarkers() => _markersPending.Clear();

	/// <summary>Whether a marker on any member still waits for its hit.</summary>
	internal static bool AnyMarkerPending => !_markersPending.IsEmpty;

	/// <summary>
	/// True in combat when a mechanic may need the player to walk: a head marker on him whose hit has not come, one but a
	/// tankbuster's on another living party member whose hit has not come, or a harmful status on him that runs out
	/// within the window in seconds. reason names which.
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

		if (AnyMarkerPending)
		{
			if (_markersPending.ContainsKey(player.GameObjectId))
			{
				reason = "a marker stands on you";
				return true;
			}

			foreach (var (member, _) in _markersPending)
			{
				// A dead member's marker, or that of one who left, resolves no more.
				if (Svc.Objects.SearchById(member) is IBattleChara { IsDead: false })
				{
					reason = "a marker stands on the party";
					return true;
				}

				NoteMarkerHit(member);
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
