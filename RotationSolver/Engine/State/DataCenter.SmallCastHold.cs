using ECommons.DalamudServices;
using Lumina.Excel.Sheets;
using RotationSolver.Engine.Helpers;
using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.State;

// Concept 08, "Eine Vorhersage, die mit einem kleinen Cast kam, öffnet die Flächenabwehr nicht" and "Die Zurückhaltung muss
// sich selbst bewerten": a mitigation waits out the small cast a BossModReborn prediction came with, and what lands answers
// whether the prediction meant that cast.
internal static partial class DataCenter
{
	// The casts a mitigation is waiting on or last waited on, when it last did, and the share the first of them landed at.
	private static IReadOnlyList<BmrRaidwideCast> _heldCasts = [];

	private static DateTime _smallCastHeldAt = DateTime.MinValue;

	private static float _heldLandedAt = float.NaN;

	private static uint _heldTracedAction;

	private static DateTime _bmrRaidwideHeldTracedFor = DateTime.MinValue;

	private static DateTime _proactiveHeldTracedFor = DateTime.MinValue;

	/// <summary>
	/// The small area actions a hold was wrong about since loading: a larger hit landed while the mitigation waited on them.
	/// A prediction that comes with one of them is followed from then on, in the next attempt too.
	/// </summary>
	internal static HashSet<uint> SmallCastHoldRefuted { get; } = [];

	/// <summary>
	/// Whether one of the BMR*In values is the raidwide <see cref="BMRRaidwideCasts"/> describes. A tankbuster at the same
	/// moment takes precedence: its prediction says itself that the heavy hit is now.
	/// </summary>
	internal static bool IsBmrRaidwide(float predictedIn)
	{
		var frame = (float)Svc.Framework.UpdateDelta.TotalSeconds;
		return predictedIn is > 0f and < float.MaxValue && Math.Abs(predictedIn - BMRNextRaidwideIn) <= frame
			&& Math.Abs(predictedIn - BMRNextTankbusterIn) > frame;
	}

	/// <summary>
	/// Whether the current BossModReborn raidwide is the landing of listed area casts that are still being cast
	/// and that the size rule of <c>Skip mitigation for small area casts</c> leaves unmitigated, taken together (A301).
	/// <paramref name="largest"/> gives what they take from the member they hit hardest and <paramref name="actionId"/>
	/// the action with the largest share.
	/// </summary>
	/// <remarks>
	/// False whenever anything is unknown: no cast came with the prediction, one of them is not listed or not
	/// measured, one has ended - after a cast ends a later hit may stand behind its prediction - one has refuted a hold
	/// before, or together they call for mitigation. Two bosses casting the same raidwide at once landed 20 % and 21 % in the
	/// same moment, each small by itself.
	/// </remarks>
	internal static bool BmrRaidwideIsSmallListedCast(out float largest, out uint actionId)
	{
		largest = 0f;
		actionId = 0;
		var casts = _bmrRaidwideCasts;
		if (casts.Count == 0)
		{
			return false;
		}

		var single = 0f;
		var horizon = 0f;
		foreach (var cast in casts)
		{
			if (SmallCastHoldRefuted.Contains(cast.ActionId)
				|| Svc.Objects.SearchById(cast.CasterId) is not IBattleChara caster || !caster.HasNativeState()
				|| !caster.IsCasting || caster.CastActionId != cast.ActionId
				|| !OtherConfiguration.HostileCastingArea.Contains(cast.ActionId))
			{
				return false;
			}

			// A gaze calls for no mitigation at any size (concept 13, "Gegen einen Blick keine Gruppenminderung").
			if (GazeWatch.MissesWhoLooksAway(cast.ActionId))
			{
				actionId = actionId == 0 ? cast.ActionId : actionId;
				continue;
			}

			if (!AreaShareNow(cast.ActionId, caster, out var share))
			{
				return false;
			}

			// Small by a figure the running game version has not confirmed: not held (concept 13, "Stufe 2").
			if (!OtherConfiguration.AreaShareConfirmed(cast.ActionId))
			{
				NoteUnconfirmedReading("the BossModReborn raidwide is not held", cast.ActionId, share);
				return false;
			}

			horizon = Math.Max(horizon, AreaHitHorizon(cast.ActionId, caster));
			if (share > single)
			{
				single = share;
				actionId = cast.ActionId;
			}
		}

		largest = casts.Count == 1 ? single : Math.Max(single, LargestSumOnMember(casts));
		return !AreaShareCallsForMitigation(largest, horizon);
	}

	// What the casts take together from the living party member they take most from, each counted where it reaches him.
	private static float LargestSumOnMember(List<BmrRaidwideCast> casts)
	{
		var most = 0f;
		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null || member.IsDead)
			{
				continue;
			}

			var sum = 0f;
			foreach (var cast in casts)
			{
				if (!GazeWatch.MissesWhoLooksAway(cast.ActionId) && Svc.Objects.SearchById(cast.CasterId) is IBattleChara caster
					&& TryGetCastAction(caster, out var act) && AreaCastReaches(caster, act, member)
					&& AreaShareNow(cast.ActionId, caster, out var share))
				{
					sum += share;
				}
			}

			most = Math.Max(most, sum);
		}

		return most;
	}

	/// <summary>
	/// Records that the area defence was held for the current BossModReborn raidwide because it is the landing of
	/// a small listed cast: the probe of the cast path, and one trace line per prediction.
	/// </summary>
	internal static void NoteBmrRaidwideHeld(float share, uint actionId)
	{
		AreaMitigationSkipped[actionId] = DateTime.Now;
		NoteSmallCastHold("area defence", share, actionId, ref _bmrRaidwideHeldTracedFor);
	}

	/// <summary>
	/// As <see cref="NoteBmrRaidwideHeld"/>, for a mitigation refreshed ahead of a prediction
	/// (<c>Hold a predicted mitigation while a small cast is running</c>).
	/// </summary>
	internal static void NoteProactiveMitigationHeld(float share, uint actionId)
	{
		ProactiveMitigationHeld[actionId] = DateTime.Now;
		NoteSmallCastHold("predicted mitigation", share, actionId, ref _proactiveHeldTracedFor);
	}

	private static void NoteSmallCastHold(string what, float share, uint actionId, ref DateTime tracedFor)
	{
		var now = DateTime.Now;
		if (_heldCasts != _bmrRaidwideCasts)
		{
			// A hold before this one closed with its last cast; what is still to come belongs to this one.
			SettleSmallCastHold(DateTime.MaxValue);
			_heldCasts = _bmrRaidwideCasts;
			_heldTracedAction = actionId;
		}

		_smallCastHeldAt = now;
		if (tracedFor == _bmrRaidwideLandsAt)
		{
			return;
		}

		tracedFor = _bmrRaidwideLandsAt;
		DefenseTrace.Line($"{what} held: BossModReborn's raidwide in {BMRNextRaidwideIn:F1} s came with"
			+ $" {ActionName(actionId)}, " + (GazeWatch.MissesWhoLooksAway(actionId) ? "a gaze, which misses whoever looks away"
				: $"rated {share:P0}, which leaves everybody above the area heal line"));
	}

	/// <summary>
	/// Every enemy hit of an action: the landing of a held cast confirms its hold, and a hit that would have called for the
	/// party mitigation refutes it when it is neither one of the held casts nor a listed action - the cast path sees those
	/// itself and opens the defence beside the hold.
	/// </summary>
	/// <param name="action">The action that landed.</param>
	/// <param name="share">The largest share of maximum HP it took from a party member, as it landed.</param>
	/// <param name="membersHit">How many party members it damaged.</param>
	internal static void ScoreSmallCastHold(Action action, float share, int membersHit)
	{
		if (!SmallCastHeld || membersHit == 0)
		{
			return;
		}

		foreach (var cast in _heldCasts)
		{
			if (cast.ActionId == action.RowId)
			{
				_heldLandedAt = float.IsNaN(_heldLandedAt) ? share : Math.Max(_heldLandedAt, share);
				return;
			}
		}

		if ((membersHit < 2 && PartyMembers.Count > 1) || OtherConfiguration.HostileCastingArea.Contains(action.RowId)
			|| !AreaShareCallsForMitigation(share, 0f))
		{
			return;
		}

		foreach (var cast in _heldCasts)
		{
			_ = SmallCastHoldRefuted.Add(cast.ActionId);
		}

		DefenseTrace.Line($"small-cast hold refuted: {ActionName(action.RowId)} took {share:P0} from {membersHit} member(s)"
			+ $" while the mitigation waited on {ActionName(_heldTracedAction)} - a prediction that comes with it is followed from now on");
		ForgetSmallCastHold();
	}

	/// <summary>Whether a mitigation waits on a small cast, or did within the last GCD.</summary>
	internal static bool SmallCastHeld => SmallCastHoldOpen(DateTime.Now);

	// Open while the mitigation waits and one GCD past it: in that time the defence, open again, is sure of a weave slot.
	private static bool SmallCastHoldOpen(DateTime now) =>
		_heldCasts.Count > 0 && now - _smallCastHeldAt <= TimeSpan.FromSeconds(DefaultGCDTotal);

	// Closes a hold whose time is over: its cast landed and nothing larger came with it.
	private static void SettleSmallCastHold(DateTime now)
	{
		if (_heldCasts.Count == 0 || SmallCastHoldOpen(now))
		{
			return;
		}

		if (!float.IsNaN(_heldLandedAt))
		{
			DefenseTrace.Line($"small-cast hold confirmed: {ActionName(_heldTracedAction)} landed at {_heldLandedAt:P0}, nothing larger with it");
		}

		ForgetSmallCastHold();
	}

	private static void ForgetSmallCastHold()
	{
		_heldCasts = [];
		_smallCastHeldAt = DateTime.MinValue;
		_heldLandedAt = float.NaN;
	}

	private static string ActionName(uint actionId)
		=> $"{Service.GetSheet<Action>().GetRowOrDefault(actionId)?.Name.ExtractText() ?? "?"} #{actionId}";
}
