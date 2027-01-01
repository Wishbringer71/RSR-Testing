using ECommons.GameFunctions;
using ECommons.DalamudServices;
using ECommons.GameHelpers;

namespace RotationSolver.Updaters;

internal static partial class StateUpdater
{
	// Figures only healing defeats (concept 07, A516): a reason to heal of their own, apart from the party's health and
	// from the settings that let a non-healer heal the party - a healer whenever one stands, anyone else when the option
	// and the deadline call for it (HealToDefeat.CallsForPlayer). "Auto heal" switches it off as it does every heal.
	private static AutoStatus StatusFromHealToDefeat()
	{
		return Service.Config.AutoHeal && HealToDefeat.CallsForPlayer
			? AutoStatus.HealSingleAbility | AutoStatus.HealSingleSpell
			: AutoStatus.None;
	}

	private static string? _antiKnockbackWhy;

	/// <summary>
	/// The threshold under which the party calls for an area heal ability now: the area ability threshold, lowered toward
	/// its value under heals over time by how far the party carries them, as the area ability flag reads it - for the
	/// readers that weigh a hit series against it (concept 08, "Die Menge der Serie").
	/// </summary>
	internal static float AreaAbilityThreshold()
	{
		return Lerp(Service.Config.HealthAreaAbility, Service.Config.HealthAreaAbilityHot, AreaHotRatio(DataCenter.PartyMembers.Count));
	}

	// How far the party carries heals over time, for the area thresholds: none below upstream's gate of area healing, more
	// than two members - the same as ShouldHealArea's own partyCount <= 2 (A442).
	private static float AreaHotRatio(int partyCount) => partyCount > 2 ? PartyHealingOfTimeRatio() : 0f;

	/// <summary>
	/// Returns whether the member's health calls for a single-target heal spell, by the thresholds of the single heal
	/// spell flag, but also where the flag leaves him to his heal over time. A share of his maximum HP can be left out
	/// of his health, or added when negative.
	/// </summary>
	/// <param name="member">The member asked about.</param>
	/// <param name="without">A share of his maximum HP to leave out of his health; negative for one a heal would add.</param>
	internal static bool NeedsSingleHealSpell(IBattleChara member, float without = 0f)
	{
		// The cast stop reads it, and its text names the threshold: the heal over time left alone does not count there
		// (concept 07, "Ohne Gefahr trägt der HoT", A1041).
		return ShouldHealSingle(member, Service.Config.HealthSingleSpell,
			Service.Config.HealthSingleSpellHot, false, leaveToHot: false, without: without);
	}

	/// <summary>
	/// Returns whether the member's health calls for an area heal spell: below the area spell threshold or the single one, as
	/// either calls for it once the party's average or three members are; one whom an area heal brings nothing does not.
	/// </summary>
	/// <param name="member">The member asked about.</param>
	/// <param name="without">A share of his maximum HP to leave out of his health.</param>
	internal static bool NeedsAreaHealSpell(IBattleChara member, float without = 0f)
	{
		return ShouldHealSingle(member, Service.Config.HealthAreaSpell, Service.Config.HealthAreaSpellHot, false, restorable: true,
				leaveToHot: false, without: without)
			|| ShouldHealSingle(member, Service.Config.HealthSingleSpell, Service.Config.HealthSingleSpellHot, false, restorable: true,
				leaveToHot: false, without: without);
	}

	// Whether some member below the area threshold is not left to his heal over time: the area heal is for him. Asked once
	// the party's figures call for it; when every member below is left alone, the area heal is held back for each of them,
	// and each is watched and noted (concept 07, "Lernen im Spiel").
	private static bool AnyBelowNotCarried(float threshold, bool instant)
	{
		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (Below(member, threshold, instant) && !HotCarry.CarriesOutOfDanger(member))
			{
				return true;
			}
		}

		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (Below(member, threshold, instant))
			{
				HotCarry.NoteLeftAlone(member);
			}
		}

		return false;
	}

	private static bool Below(IBattleChara? member, float threshold, bool instant)
	{
		return member != null && !member.IsDead && member.MaxHp > 0 && member.GetForecastHealthRatio(instant) < threshold;
	}
}
