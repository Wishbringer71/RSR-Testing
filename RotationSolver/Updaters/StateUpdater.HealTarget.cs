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
	/// Whether <paramref name="member"/> calls for a single-target heal spell, by the decision that sets
	/// <see cref="AutoStatus.HealSingleSpell"/> for him - for a reader that weighs one cast against its target.
	/// </summary>
	internal static bool NeedsSingleHealSpell(IBattleChara member)
	{
		// The cast stop reads it, and its text names the threshold: the heal over time left alone does not count there
		// (concept 07, "Ohne Gefahr trägt der HoT", A1041).
		return ShouldHealSingle(member, Service.Config.HealthSingleSpell,
			Service.Config.HealthSingleSpellHot, false, leaveToHot: false);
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
