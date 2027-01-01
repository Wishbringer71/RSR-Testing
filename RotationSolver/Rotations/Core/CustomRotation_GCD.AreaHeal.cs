using System.Globalization;
using RotationSolver.Engine.Actions;
using RotationSolver.Engine.Data;
using RotationSolver.Engine.Helpers;
using RotationSolver.Engine.State;
using RotationSolver.Updaters;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	private static uint _areaInsteadTraced;
	private static DateTime _areaInsteadTracedAt;

	/// <summary>
	/// Concept 07, "Die Fläche statt der Einzelheilung, wo sie mehr heilt" (A1481): the heal GCD where only the
	/// single-target threshold calls for one. A party that falls evenly crosses that threshold one member at a time and
	/// gets a single heal each; the healer's own area heal goes instead where it closes more of what the party lacks and
	/// lifts the single heal's target over the threshold as well. The area heal is asked first, so that the single heal's
	/// target is the one just chosen when it goes.
	/// </summary>
	private bool SingleOrAreaHealGcd(out IAction? act)
	{
		IAction? area = null;
		var areaAsked = DataCenter.Role == JobRole.Healer && CanHealAreaSpell
			&& !DataCenter.AutoStatus.HasFlag(AutoStatus.HealAreaSpell)
			&& CollectCriticalMembers() == 0 && HealAreaGCD(out area);

		if (!HealSingleGCD(out act))
		{
			return false;
		}

		if (areaAsked && AreaHealBeatsSingle(area as IBaseAction, act as IBaseAction, out var areaSum, out var singleSum))
		{
			TraceAreaInstead(area!, areaSum, singleSum);
			act = area;
			return true;
		}

		act = TraceForecastHeal(act, false);
		return true;
	}

	/// <summary>
	/// Returns whether the area heal restores more in total than the single heal, counted without overhealing, while it
	/// also reaches the single heal's target and lifts them out of need. False when a target is missing or neither
	/// heal's amount is known.
	/// </summary>
	private static bool AreaHealBeatsSingle(IBaseAction? area, IBaseAction? single, out float areaSum, out float singleSum)
	{
		areaSum = 0f;
		singleSum = 0f;
		if (area == null || single?.Target.Target is not { } target || area.Action.EffectRange == 0
			|| area.Target.AffectedTargets is not { } reached
			|| !TryHealAmounts(area.AdjustedID, single.AdjustedID, out var areaHeal, out var singleHeal))
		{
			return false;
		}

		var reachesTarget = false;
		foreach (var member in reached)
		{
			reachesTarget |= member.GameObjectId == target.GameObjectId;
			if (member.IsHeldForDeathTrigger() || member.IsLostToReportedHit() || member.WalkingDeadCarriedBySelfHeal(out _)
				|| HotCarry.CarriesOutOfDanger(member))
			{
				continue;
			}

			areaSum += Arriving(areaHeal, member);
		}

		singleSum = Arriving(singleHeal, target);
		return reachesTarget && areaSum > singleSum && target.MaxHp > 0
			&& !StateUpdater.NeedsSingleHealSpell(target, -areaHeal * HealReduction.Factor(target) / target.MaxHp);
	}

	// What of a heal arrives at him, in HP: less under a status that lowers healing, and no more than he lacks.
	private static float Arriving(float heal, IBattleChara member)
		=> Math.Min(heal * HealReduction.Factor(member), (1f - member.GetActualHealthRatio()) * member.MaxHp);

	/// <summary>
	/// What each heal restores to one member: the smallest full heal measured in this area; with only one of them measured,
	/// the other by the ratio of the potencies both tooltips state. False while neither is measured, or when the one
	/// unmeasured heals over time.
	/// </summary>
	private static bool TryHealAmounts(uint areaId, uint singleId, out float area, out float single)
	{
		area = DataCenter.GetObservedHealPerCast(areaId);
		single = DataCenter.GetObservedHealPerCast(singleId);
		if (area > 0f && single > 0f)
		{
			return true;
		}

		if ((area <= 0f && single <= 0f)
			|| !ActionTooltip.TryStatedDirectHeal(areaId, out var areaPotency) || areaPotency <= 0f
			|| !ActionTooltip.TryStatedDirectHeal(singleId, out var singlePotency) || singlePotency <= 0f)
		{
			return false;
		}

		if (area <= 0f)
		{
			area = single * areaPotency / singlePotency;
		}
		else
		{
			single = area * singlePotency / areaPotency;
		}

		return true;
	}

	// One line per action within a GCD; the path asks every frame until the heal goes out.
	private static void TraceAreaInstead(IAction area, float areaSum, float singleSum)
	{
		var now = DateTime.UtcNow;
		if (area.ID == _areaInsteadTraced && (now - _areaInsteadTracedAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		_areaInsteadTraced = area.ID;
		_areaInsteadTracedAt = now;
		DefenseTrace.Line(string.Create(CultureInfo.InvariantCulture,
			$"area heal in place of a single one -> {area.Name} #{area.ID}: {areaSum:F0} HP over the party against {singleSum:F0}"));
	}
}
