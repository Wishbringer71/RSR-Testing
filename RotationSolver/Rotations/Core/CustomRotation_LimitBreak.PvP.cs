using ECommons.DalamudServices;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// The job's own Limit Break in PvP, once the game allows it (a full gauge), with the condition of its kind (concept 25,
	/// "PvP: Limit Break", A756). Until A756 RSR never pressed it: every job's base names it (`LimitBreakPvP`), nothing read it.
	/// - A finishing blow on one target waits until it kills: its stated potency (one potency is one HP in PvP) covers the
	///   target's HP and barrier, or the target is below the share its text names, or carries Kuzushi for Zantetsuken.
	/// - A shield for the party goes when the player stands in the critical class.
	/// - One aimed at an enemy goes on a target: it hits at least that one.
	/// - A circle around the player, a line or cone from the player and a zone at the player's feet need the enemy count of
	///   their setting ("AoE Count"); a circle asks for one by default (A1348).
	/// - One that only grants the player a state goes with an enemy within the rotation's reach.
	/// </summary>
	private bool PvPLimitBreak(out IAction? act)
	{
		act = null;
		return !HoldsLimitBreakPvP && PvPLimitBreakFor(out act) && act is IBaseAction limitBreak
			&& (!IsFinishingBlow(limitBreak.ID) || limitBreak.Target.Target is not { } finished
				|| !finished.OutlivesHit(limitBreak.Info.CastTime))
			&& (!Rushes.IsMatch(ActionTooltip.Text(limitBreak.ID))
				|| GapCloserAllowed(limitBreak.Target.Target, pressed: (ActionID)limitBreak.ID));
	}

	/// <summary>
	/// Whether the job keeps its Limit Break in PvP for an own action that is about to come back and belongs with it.
	/// </summary>
	private protected virtual bool HoldsLimitBreakPvP => false;

	// A Limit Break that carries the player onto its target ("Rushes target", "Swiftly charges forward", "a jumping ...
	// attack") goes within the reach he allows damaging gap closers, as every other leap (concept 25, "PvP: Bewegung").
	private static readonly System.Text.RegularExpressions.Regex Rushes = new(@"Rushes target|charges forward|jumping (?:physical )?attack",
		System.Text.RegularExpressions.RegexOptions.Compiled);

	private static bool IsFinishingBlow(uint limitBreak)
	{
		return limitBreak is PvPLimitBreakRow.MarksmansSpite or PvPLimitBreakRow.Meteodrive or PvPLimitBreakRow.SeitonTenchu
			or PvPLimitBreakRow.Zantetsuken;
	}

	/// <summary>
	/// Decides whether the job's PvP Limit Break pays now, in combat with the gauge's own action on the button.
	/// Finishing blows need a target they kill, party shields the player in the critical class, others their own rule;
	/// the rest go by shape: on an enemy target, or with enough enemies in the area.
	/// </summary>
	private bool PvPLimitBreakFor(out IAction? act)
	{
		act = null;
		var limitBreak = LimitBreakPvP;
		// Only the Limit Break itself, not the action its button turns into after it (Terminal Trigger, Sky Shatter, Oracle
		// ...): those end the Limit Break's effect early, the rotations cast them, and most fire on their own at its end
		// (concept 25, "PvP: Limit Break", A760).
		if (!DataCenter.IsPvP || !DataCenter.InCombat || limitBreak == null || Player == null || !IsGaugeLimitBreak(limitBreak))
		{
			return false;
		}

		switch (limitBreak.ID)
		{
			case PvPLimitBreakRow.MarksmansSpite:
			case PvPLimitBreakRow.Meteodrive:
				return ActionTooltip.TryStatedTotalPotency(limitBreak.ID, out var potency)
					&& limitBreak.CanUse(out act, skipAoeCheck: true, targetOverride: TargetType.LowHP)
					&& limitBreak.Target.Target is { } target
					&& PvPDamageTaken.DamageToKill(target, ActionTooltip.HandlesGuard(limitBreak.ID)) <= potency * PvPDamageTaken.DamagePerPotency;

			case PvPLimitBreakRow.SeitonTenchu:
				return ActionTooltip.TryStatedHealthBelow(limitBreak.ID, out var below)
					&& limitBreak.CanUse(out act, skipAoeCheck: true, targetOverride: TargetType.LowHPPercent)
					&& limitBreak.Target.Target is { } low && low.GetHealthRatio() < below;

			case PvPLimitBreakRow.Zantetsuken:
				// The job's base gives it Kuzushi as the status its target needs (SamuraiRotation.PvP.cs, A761).
				return limitBreak.CanUse(out act, skipAoeCheck: true);

			case PvPLimitBreakRow.Phalanx:
			case PvPLimitBreakRow.Mesotes:
				return Player.IsInCriticalClass() && limitBreak.CanUse(out act, skipAoeCheck: true);

			case PvPLimitBreakRow.SkyHigh:
				// Sky High lands as Sky Shatter around the player; its own row has no radius. Its evasion and its barrier are
				// worth as much at any health, but only while someone attacks him; a second enemy struck makes up for them (A1497).
				var struck = NumberOfHostilesInRangeOf(EffectRangeOf(PvPLimitBreakRow.SkyShatter));
				return (struck > 1 || (struck > 0 && Player.EnemiesOn() > 0)) && limitBreak.CanUse(out act);

			case PvPLimitBreakRow.Eventide:
				return limitBreak.CanUse(out act) && EventidePaysForHisHp(limitBreak);

			case PvPLimitBreakRow.SouthernCross:
				return SouthernCross(limitBreak, out act);

			case PvPLimitBreakRow.AdventOfChocobastion:
				// Its damage is Star Prism, which it frees: the enemies within that one's reach count, not those in the zone.
				return NumberOfHostilesInRangeOf(ReachOf((uint)ActionID.StarPrismPvP)) >= Math.Max(1, (int)limitBreak.Config.AoeCount)
					&& limitBreak.CanUse(out act, skipAoeCheck: true);

			case PvPLimitBreakRow.SummonBahamut when limitBreak.AdjustedID == PvPLimitBreakRow.SummonPhoenix:
				// Phoenix heals around its place and looks for its enemies itself.
				return NumberOfHostilesInRangeOf(ReachOf(PvPLimitBreakRow.SummonPhoenix)) > 0
					&& OnMembers(limitBreak).CanUse(out act, skipAoeCheck: true);
		}

		var row = limitBreak.Action;
		if (row.CanTargetHostile && row.Range > 0)
		{
			return limitBreak.CanUse(out act, skipAoeCheck: true);
		}

		if (row.TargetArea || (CastType)row.CastType is CastType.StraightLine or CastType.Cone)
		{
			return limitBreak.CanUse(out act);
		}

		return (row.EffectRange > 0
				? NumberOfHostilesInRangeOf(row.EffectRange) >= Math.Max(1, (int)limitBreak.Config.AoeCount)
				: HasHostilesInMaxRange)
			&& limitBreak.CanUse(out act, skipAoeCheck: true);
	}

	/// <summary>
	/// The player's protection at "Use Guard below this HP", by his health forecast to the landing of an action begun now,
	/// as for the heal targets (concept 25, "PvP: Gemeinsame Aktionen", A756). Guard goes first: it takes 99 % for 4 s and
	/// is back in 30 s, where the gauge takes 90 to 135 s. A shielding Limit Break goes before it in the critical class -
	/// Seiton Tenchu and Zantetsuken kill through Guard - and instead of it where Guard cannot go and the course of his
	/// health ends in that class within the time a Guard lasts ("PvP: Wechselwirkungen und Synergien", A1343).
	/// </summary>
	private bool PvPGuardOrShield(out IAction? act)
	{
		act = null;
		if (Player == null || HasPVPGuard || ObjectHelper.GetForecastPlayerHealthRatio() > Service.Config.HealthForGuard)
		{
			return false;
		}

		IAction? guard = null;
		var guardGoes = !StatusHelper.PlayerHasStatus(false, StatusHelper.GuardWastedStatuses) && GuardPvP.CanUse(out guard);
		if (!StatusHelper.PlayerHasStatus(false, StatusHelper.ShieldWastedStatuses)
			&& (Player.IsInCriticalClass()
				|| (!guardGoes && ActionTooltip.TryStatedDuration(GuardPvP.ID, out var guardLasts)
					&& Player.GetHealthRatioIn(guardLasts) <= Service.Config.HealthForDyingTanks))
			&& PvPShieldLimitBreak(out act))
		{
			return true;
		}

		act = guardGoes ? guard : null;
		return guardGoes;
	}

	/// <summary>
	/// The job's shielding Limit Break (concept 25, "PvP: Wechselwirkungen und Synergien", A757):
	/// Phalanx (10 s impervious, the party 33 % less damage), Mesotes (damage from outside its zone negated) and Sky High
	/// (4 s out of reach, then a 24,000 barrier with Sky Shatter) hold longer or cover more than Guard's 4 s on the player
	/// alone; so does Eventide, whose Undead Redemption keeps the HP above 1 against most attacks for 10 s and heals with every
	/// weaponskill (A761, a reading of its text). Guard afterwards would end them, and `GuardWastedStatuses` keeps it off under
	/// Hallowed Ground, Sky High and Undead Redemption. When it goes: <see cref="PvPGuardOrShield"/>.
	/// </summary>
	private bool PvPShieldLimitBreak(out IAction? act)
	{
		act = null;
		var limitBreak = LimitBreakPvP;
		return DataCenter.IsPvP && limitBreak != null && IsGaugeLimitBreak(limitBreak)
			&& limitBreak.ID is PvPLimitBreakRow.Phalanx or PvPLimitBreakRow.Mesotes or PvPLimitBreakRow.SkyHigh
				or PvPLimitBreakRow.Eventide
			// Its protection is the healing his weaponskills bring; without an enemy in their reach he stays at 1 HP (A1497).
			&& (limitBreak.ID != PvPLimitBreakRow.Eventide || HasHostilesInRange)
			// As a protection it needs nobody in its line.
			&& (limitBreak.ID == PvPLimitBreakRow.Eventide ? OnMembers(limitBreak) : limitBreak).CanUse(out act, skipAoeCheck: true);
	}

	/// <summary>
	/// Whether the Limit Break button holds a Limit Break of the gauge: its own action, or one it turns into that its text
	/// names by the full gauge - Summon Phoenix after Summon Bahamut. Not a follow-up such as Sky Shatter or Terminal
	/// Trigger, whose text names the Limit Break's effect instead (concept 25, "PvP: Limit Break", A760).
	/// </summary>
	private static bool IsGaugeLimitBreak(IBaseAction limitBreak)
	{
		return limitBreak.AdjustedID == limitBreak.ID
			|| ActionTooltip.Text(limitBreak.AdjustedID).Contains("limit gauge is full", StringComparison.Ordinal);
	}

	/// <summary>
	/// Returns the radius of an action's area in yalms from the game's sheet; 0 when the row is missing.
	/// </summary>
	private protected static float EffectRangeOf(uint row)
	{
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Action>();
		return sheet != null && sheet.TryGetRow(row, out var action) ? action.EffectRange : 0f;
	}

	/// <summary>
	/// Rows of the Action sheet for the PvP Limit Breaks with a condition of their own. The generated `ActionID` names none
	/// of them: each job's base creates its Limit Break from the row number, as `(ActionID)29415`.
	/// </summary>
	private static class PvPLimitBreakRow
	{
		public const uint MarksmansSpite = 29415;
		public const uint Meteodrive = 29485;
		public const uint SeitonTenchu = 29515;
		public const uint Zantetsuken = 29537;
		public const uint Phalanx = 29069;
		public const uint Mesotes = 29266;
		public const uint SkyHigh = 29497;
		public const uint SkyShatter = 29498;
		public const uint Eventide = 29097;
		public const uint SouthernCross = 41498;
		public const uint AdventOfChocobastion = 39215;
		public const uint SummonBahamut = 29673;
		public const uint SummonPhoenix = 29678;
	}
}
