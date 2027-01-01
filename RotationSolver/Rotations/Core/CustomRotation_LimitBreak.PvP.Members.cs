using ECommons.DalamudServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// The same Limit Breaks once more, aimed at the party: an action looks for enemies or for members, not for both, and
	// these have a part for each - Southern Cross, Summon Phoenix, and Eventide as a protection (concept 25, "PvP: Limit
	// Break", A1496, A1497).
	private static readonly Dictionary<uint, IBaseAction> _limitBreakOnMembers = [];

	// The member the Southern Cross of this frame goes on; read by a condition that is not created per call.
	private static ulong _crossMember;
	private static readonly Func<IBattleChara, bool> IsCrossMember = static member => member.GameObjectId == _crossMember;

	/// <summary>
	/// Returns a version of this action that is aimed at party members instead of enemies. It is created once per
	/// action and reused.
	/// </summary>
	private protected static IBaseAction OnMembers(IBaseAction limitBreak)
	{
		if (!_limitBreakOnMembers.TryGetValue(limitBreak.ID, out var onMembers))
		{
			onMembers = new BaseAction((ActionID)limitBreak.ID);
			onMembers.Setting.IsFriendly = true;
			_limitBreakOnMembers[limitBreak.ID] = onMembers;
		}

		return onMembers;
	}

	/// <summary>
	/// Southern Cross heals members and strikes enemies alike, twice as much at its centre. It goes on a member in the
	/// critical class first, else where the most arrives at the centre, one potency being one HP for both; without an enemy
	/// in reach only for as much as one enemy would take. The arms are left out: no source states which way they point
	/// (concept 25, "PvP: Limit Break", A1496).
	/// </summary>
	private static bool SouthernCross(IBaseAction limitBreak, out IAction? act)
	{
		act = null;
		if (!ActionTooltip.TryStatedCurePotency(limitBreak.ID, out var once))
		{
			return limitBreak.CanUse(out act, skipAoeCheck: true);
		}

		var atCentre = 2f * once;
		var centre = limitBreak.Action.XAxisModifier / 2f;
		IBattleChara? best = null;
		var most = 0f;
		var saves = false;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member == null || member.IsDead || member.DistanceToPlayer() > limitBreak.Action.Range)
			{
				continue;
			}

			var endangered = member.IsInCriticalClass();
			var arrives = ArrivesAt(member, atCentre, centre);
			if (best == null || (endangered && !saves) || (endangered == saves && arrives > most))
			{
				best = member;
				most = arrives;
				saves = endangered;
			}
		}

		var onEnemy = limitBreak.CanUse(out var enemyAct, skipAoeCheck: true) && limitBreak.Target.Target is not null;
		var owed = onEnemy ? ArrivesAt(limitBreak.Target.Target!, atCentre, centre) : atCentre;
		if (best != null && (saves || (onEnemy ? most > owed : most >= owed)))
		{
			_crossMember = best.GameObjectId;
			if (OnMembers(limitBreak).CanUse(out act, skipAoeCheck: true, targetFilter: IsCrossMember))
			{
				return true;
			}
		}

		act = onEnemy ? enemyAct : null;
		return onEnemy;
	}

	/// <summary>
	/// What a doubled Southern Cross brings within <paramref name="radius"/> of <paramref name="centre"/>: to each member what
	/// he lacks, to each enemy the share his statuses let through.
	/// </summary>
	private static float ArrivesAt(IBattleChara centre, float amount, float radius)
	{
		var sum = 0f;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member != null && !member.IsDead && Vector3.Distance(member.Position, centre.Position) <= radius)
			{
				sum += Math.Min(amount * HealReduction.Factor(member), member.MaxHp - member.CurrentHp);
			}
		}

		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (Vector3.Distance(enemy.Position, centre.Position) <= radius)
			{
				sum += amount * PvPDamageTaken.FactorOf(enemy);
			}
		}

		return sum;
	}

	private static readonly System.Text.RegularExpressions.Regex PotencyUpTo = new(@"Potency increases up to (?<value>\d[\d,]*)",
		System.Text.RegularExpressions.RegexOptions.Compiled);

	/// <summary>
	/// Eventide's potency rises with the player's HP and takes all but one of them: both grow alike with his health, so at any
	/// health it pays as an attack where the rise over the enemies it strikes covers his maximum HP. Below that it is kept
	/// as a protection, which costs next to nothing at low HP (concept 25, "PvP: Limit Break", A1497).
	/// </summary>
	private static bool EventidePaysForHisHp(IBaseAction limitBreak)
	{
		if (Player == null || !ActionTooltip.TryStatedPotency(limitBreak.ID, out var least)
			|| !ActionTooltip.TryStated(limitBreak.ID, PotencyUpTo, out var most))
		{
			return false;
		}

		var rise = 0f;
		foreach (var enemy in limitBreak.Target.AffectedTargets)
		{
			rise += (most - least) * PvPDamageTaken.FactorOf(enemy);
		}

		return rise >= Player.MaxHp;
	}

	/// <summary>Returns an action's cast range in yalms from the game's sheet; 0 when the row is missing.</summary>
	private static float ReachOf(uint row)
	{
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Action>();
		return sheet != null && sheet.TryGetRow(row, out var action) ? action.Range : 0f;
	}
}
