using ECommons.DalamudServices;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

/// <remarks>
/// A halved Guard and the one target a vulnerability brings the most (concept 25, "PvP: Ziele unter Guard und
/// Unverwundbarkeit", A1490).
/// </remarks>
internal static partial class PvPDamageTaken
{
	private static readonly Regex HalvesGuard = new(@"Halves the defensive bonus of Guard", RegexOptions.Compiled);
	private static readonly Regex StatedSeconds = new(@"Duration: (?<value>\d+)s", RegexOptions.Compiled);

	private static float _guardShare;
	private static float _guardSeconds;

	// "Halves the defensive bonus of Guard".
	/// <summary>
	/// Returns half of the share of damage Guard takes off (0 to 1), as Guard's own text states it: what a halved Guard
	/// still takes off, and what halving it frees. 0 until the texts are read.
	/// </summary>
	private static float HalfGuard => _guardShare / 2f;

	// Targets whose Guard an own hit halved, until that Guard runs out (Environment.TickCount64).
	private static readonly Dictionary<ulong, long> _halvedByOwnHit = [];

	/// <summary>Returns the first duration a text states ("Duration: 10s") in seconds; 0 when it states none.</summary>
	private static float Seconds(string text)
	{
		var match = StatedSeconds.Match(text);
		return match.Success ? Figure(match) : 0f;
	}

	/// <summary>
	/// Returns the seconds left on the target's PvP Guard, the longest of its statuses; 0 without one.
	/// </summary>
	private static float GuardLeft(IBattleChara target)
	{
		var left = 0f;
		foreach (var guard in StatusHelper.PvPGuardStatuses)
		{
			left = Math.Max(left, StatusHelper.TimedStatusLeft(target, (uint)guard));
		}

		return left;
	}

	/// <summary>
	/// Whether the Guard <paramref name="target"/> stands under is halved: by an own hit that said so, or by a status of
	/// such an action - anyone's - that is younger than the Guard. One put on before it raised the damage taken and leaves
	/// the Guard whole. Game thread.
	/// </summary>
	public static bool GuardHalved(IBattleChara target)
	{
		if (!DataCenter.IsPvP || _guardShare <= 0f || GuardLeft(target) is not (> 0f and var guardLeft) || Changes() is not { } changes)
		{
			return false;
		}

		if (_halvedByOwnHit.TryGetValue(target.GameObjectId, out var until) && Environment.TickCount64 < until)
		{
			return true;
		}

		foreach (ref readonly var status in target.GetStatuses())
		{
			if (status.StatusId != 0 && status.RemainingTime > 0f && changes.TryGetValue(status.StatusId, out var change)
				&& change.HalvesGuard && change.Seconds - status.RemainingTime < _guardSeconds - guardLeft)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Notes the targets under Guard an own action hit that halves it. Game thread, from the effect handler.</summary>
	internal static void NoteOwnHit(uint actionId, ulong targetId)
	{
		if (DataCenter.IsPvP && HalvesGuard.IsMatch(ActionTooltip.Text(actionId))
			&& Svc.Objects.SearchById(targetId) is IBattleChara target && GuardLeft(target) is > 0f and var left)
		{
			_halvedByOwnHit[targetId] = Environment.TickCount64 + (long)TimeSpan.FromSeconds(left).TotalMilliseconds;
			DefenseTrace.Line($"PvP: Guard halved on the target of action {actionId}, {left:F1} s of it left");
		}
	}

	/// <summary>
	/// Returns what an action's vulnerability brings on a target in seconds of one attacker's damage: attackers
	/// (members targeting it, plus the player) times its share times the seconds it adds. Under Guard only halving
	/// counts, half of Guard's share while it lasts. NaN until the texts are read and for an action whose text states
	/// no share or duration.
	/// </summary>
	public static float VulnerabilityWorth(uint actionId, IBattleChara target)
	{
		if (Changes() is not { } changes || !ActionTooltip.TryStated(actionId, StatedShare, out var percent)
			|| !ActionTooltip.TryStatedDuration(actionId, out var seconds))
		{
			return float.NaN;
		}

		var guardLeft = GuardLeft(target);
		float perAttacker;
		if (guardLeft > 0f)
		{
			perAttacker = GuardHalved(target) || !HalvesGuard.IsMatch(ActionTooltip.Text(actionId)) ? 0f : HalfGuard * guardLeft;
		}
		else
		{
			var standing = 0f;
			foreach (ref readonly var status in target.GetStatuses())
			{
				if (status.StatusId != 0 && changes.TryGetValue(status.StatusId, out var change) && change.ActionId == actionId)
				{
					standing = Math.Max(standing, status.RemainingTime);
				}
			}

			perAttacker = Share(percent) * Math.Max(0f, seconds - standing);
		}

		var attackers = 1;
		var self = ECommons.GameHelpers.Player.Object?.GameObjectId ?? 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (!member.IsDead && member.GameObjectId != self && member.TargetObjectId == target.GameObjectId)
			{
				attackers++;
			}
		}

		return attackers * perAttacker;
	}
}
