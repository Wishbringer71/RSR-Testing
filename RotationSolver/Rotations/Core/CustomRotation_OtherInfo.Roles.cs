using Dalamud.Game;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Plugin.Services;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether <paramref name="area"/>, after its <c>CanUse</c> chose where it lands, deals at least the potency of
	/// <paramref name="single"/> on one target over the enemies it reaches, by the tooltips of the running patch (their
	/// first stated potency, a stated falloff applied). A tie goes to the area: the same damage, spread over every enemy.
	/// True when a tooltip states no potency, so a caller keeps what it did without the comparison. The area's own AoE
	/// count stays the lower bound, since <c>CanUse</c> asked it first (concept 02, "Ausgaben in der Fläche erst, wo sie
	/// mindestens so viel bringen"; A473).
	/// </summary>
	/// <param name="area">The area version, asked after its <c>CanUse</c> returned true.</param>
	/// <param name="single">The single-target version it replaces.</param>
	/// <returns>True when the area deals at least as much.</returns>
	public static bool AreaWorthOver(IBaseAction area, IBaseAction single)
	{
		return area == null || single == null
			|| ActionTooltip.AreaAtLeastSingle(area.AdjustedID, area.Target.AffectedTargets?.Length ?? 1, single.AdjustedID);
	}

	/// <summary>
	/// Whether the last step of a begun single target combo goes before the area attack that would break it: both can go
	/// now and the step is worth more than one GCD of the area on the enemies it hits. A rotation that asks its area
	/// attacks before its combo skips them while this is true (concept 03, "Der letzte Schritt einer begonnenen
	/// Kombination", A1736).
	/// </summary>
	/// <param name="area">The area attack or the first step of the area combo.</param>
	/// <param name="finisher">The last step of the single target combo.</param>
	/// <returns>True while the combo is to be finished first.</returns>
	public static bool FinishesComboFirst(IBaseAction area, IBaseAction finisher)
	{
		return finisher.CanUse(out _) && area.CanUse(out _) && AreaCount.FinisherGoesFirst(area, finisher);
	}

	/// <summary>
	/// Whether holding <paramref name="action"/> for <paramref name="holdSeconds"/> costs it a use before the hostile
	/// target dies: fewer of its recasts fit into the target's corrected time to kill after the hold than without it -
	/// The Balance's test for aligning a cooldown with a buff ("Align with Embolden only if you're sure you won't lose a
	/// use"). Asked only while the target is the last hostile in range, since otherwise the fight goes on after it; false
	/// whenever no time to kill is measured, so the hold stays as it was (A464). The target is the enemy RSR attacks, not
	/// the game's target: a healer's game target is often the member last healed, and a hold would then always count as
	/// free (concept 03, "Eine Abklingzeit wartet auf einen Buff nur, wo das keinen Einsatz kostet").
	/// </summary>
	/// <param name="action">The cooldown that would wait.</param>
	/// <param name="holdSeconds">How long from now it would wait.</param>
	/// <returns>True when the hold loses a use before the target dies.</returns>
	public static bool HoldCostsUse(IBaseAction action, float holdSeconds) => HoldCostsFullUse(action, holdSeconds, 0f);

	/// <summary>
	/// <see cref="HoldCostsUse"/> for an effect that lasts <paramref name="effectSeconds"/>: only uses whose effect runs in
	/// full before the target falls count, and a hold after which none does costs one (A1293).
	/// </summary>
	internal static bool HoldCostsFullUse(IBaseAction action, float holdSeconds, float effectSeconds)
	{
		if (action == null || holdSeconds <= 0f || NumberOfHostilesInRange > 1 || HostileTarget is not { } target)
		{
			return false;
		}

		var ttk = target.GetCorrectedTTK();
		var recast = action.Cooldown.RecastTimeOneChargeRaw;
		if (float.IsNaN(ttk) || recast <= 0f)
		{
			return false;
		}

		var ready = action.Cooldown.HasOneCharge ? 0f : Math.Max(0f, action.Cooldown.RecastTimeRemainOneCharge);
		var left = ttk - effectSeconds;
		var held = UsesWithin(left - Math.Max(ready, holdSeconds), recast);
		return UsesWithin(left - ready, recast) > held || (effectSeconds > 0f && held == 0);

		static int UsesWithin(float span, float recast)
		{
			return span < 0f ? 0 : (int)(span / recast) + 1;
		}
	}

	/// <summary>
	/// Whether <paramref name="buff"/> comes back only after the current target dies: its recast ends at or after the
	/// target's corrected time to kill. A resource held for that buff is then held for nothing. Asked, like
	/// <see cref="HoldCostsUse"/>, only while the target is the last hostile in range; false whenever no time to kill is
	/// measured. Concept 01, "Mana vor Embolden" (A966).
	/// </summary>
	/// <param name="buff">The buff a resource waits for.</param>
	/// <returns>True when the buff returns only after the target dies.</returns>
	public static bool BuffReturnsAfterDeath(IBaseAction buff)
	{
		if (buff == null || NumberOfHostilesInRange > 1 || HostileTarget is not { } target || buff.Cooldown.HasOneCharge)
		{
			return false;
		}

		var ttk = target.GetCorrectedTTK();
		return !float.IsNaN(ttk) && buff.Cooldown.RecastTimeRemainOneCharge >= ttk;
	}

	/// <summary>
	/// Whether a gauge saved for <paramref name="window"/> is lost with the boss: no fight follows this one and the window
	/// comes back only after the boss dies. Then the gauge goes at once. At any other boss it is kept, since it carries over
	/// to the next pack. Concept 03, "K2 – Kampfende: Grundlagen" (A1304).
	/// </summary>
	/// <param name="window">The action whose window the gauge is saved for.</param>
	/// <returns>True when saving on gains nothing.</returns>
	protected static bool SavedForNothing(IBaseAction window)
	{
		if (!IsLastBoss || !BuffReturnsAfterDeath(window))
		{
			return false;
		}

		var fight = DataCenter.CombatTimeRaw;
		if (!_savedGaugeTraced.TryGetValue(window.ID, out var tracedAt) || fight < tracedAt)
		{
			_savedGaugeTraced[window.ID] = fight;
			DefenseTrace.Line($"saved gauge: goes without {window.Name} - the boss falls in {HostileTarget?.GetCorrectedTTK():F1} s, "
				+ $"the window comes back in {window.Cooldown.RecastTimeRemainOneCharge:F1} s");
		}

		return true;
	}

	/// <summary>
	/// Whether the last boss leaves room for no more weaponskills than <paramref name="count"/>: what a gauge without a
	/// window of its own still holds goes now, one per weaponskill. Concept 03, "K2 – Kampfende: Grundlagen" (A1304).
	/// </summary>
	/// <param name="count">The weaponskills the gauge still pays for.</param>
	/// <param name="weaponskill">The weaponskill that spends it, where it takes longer than an ordinary one.</param>
	/// <returns>True when the fight ends with them.</returns>
	protected static bool FightEndsWithin(int count, IBaseAction? weaponskill = null)
	{
		if (!IsLastBoss || NumberOfHostilesInRange > 1 || HostileTarget is not { } target)
		{
			return false;
		}

		// Whole weaponskills only: the part of one that is left over covers a forecast that runs a little long.
		var ttk = target.GetCorrectedTTK();
		return !float.IsNaN(ttk) && MathF.Floor(ttk / Math.Max(WeaponTotal, weaponskill?.Cooldown.RecastTimeOneChargeRaw ?? 0f)) <= count;
	}

	private static bool IsLastBoss => DataCenter.NoFightFollowsInThisDuty && HostileTarget is { } target && target.IsBossFromIcon();

	private static readonly Dictionary<uint, float> _savedGaugeTraced = [];
}
