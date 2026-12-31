using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.SubKinds;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.System.Framework;
using FFXIVClientStructs.FFXIV.Common.Component.BGCollision;
using Lumina.Excel.Sheets;
using System.Collections.Concurrent;
using System.Text;
using System.Text.RegularExpressions;

namespace RotationSolver.Engine.Helpers;

public static partial class ObjectHelper
{
	/// <summary>
	/// How long an off-GCD heal decided on now takes to go out: until the current animation lock and
	/// any cast in progress have ended - nothing is woven over a hard cast (concept 08, A217).
	/// </summary>
	internal static float GetInstantHealLeadTime()
	{
		var player = Player.Object;
		var castLeft = player != null && player.IsCasting
			? Math.Max(0f, player.TotalCastTime - player.CurrentCastTime)
			: 0f;
		return Math.Max(Math.Max(0f, DataCenter.AnimationLock), castLeft);
	}

	/// <summary>
	/// How far ahead the decision for a heal GCD looks: what is left of this GCD, plus one GCD - until then the healer
	/// decides once, whether the heal has a cast or lands at once (concept 08, "Der Verbraucher: vorausberechnete
	/// Gesundheit statt zweiter Mechanismus", A1307). Read from the game, so a shortened GCD shortens it.
	/// </summary>
	internal static float GetHealLeadTime() => _healLead.Value;

	/// <summary>
	/// Whether any living party member is forecast to reach zero HP within the heal lead time, the rest of this GCD
	/// plus one, by the corrected time to death. A member with no measured fall never counts. Bounds every rule that
	/// yields a GCD; answers for the whole party, not the tank alone.
	/// </summary>
	internal static bool AnyPartyMemberFallingWithinHealWindow()
	{
		var lead = GetHealLeadTime();
		if (lead <= 0f)
		{
			return false;
		}

		var party = DataCenter.PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null || member.IsDead)
			{
				continue;
			}

			var ttk = member.GetCorrectedTTK();
			if (!float.IsNaN(ttk) && ttk <= lead)
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// How far the next damage no heal GCD can still answer would leave <paramref name="member"/> at or below the critical
	/// class's line, as a share of his maximum HP (<see cref="DataCenter.LastResortDeficit"/>); zero when it leaves him
	/// above it, the whole when nobody is named. Read for the last-resort heal <paramref name="heal"/> - Benediction,
	/// Excogitation or Taurochole as a heal, the last charge of Essential Dignity - through
	/// <c>CustomRotation.ChooseLastResort</c>. Concept 07, "Der letzte Ausweg" (A1040).
	/// </summary>
	/// <remarks>
	/// The emergency heal only when danger is coming (A180), and only when other heals and HoTs do not keep the member
	/// alive in the time left - it is not the first choice. A hold
	/// that rests on measured hits is noted, and a hit that then leaves him near death counts as unmeasured in this area
	/// (<see cref="LastResortHeal"/>).
	/// </remarks>
	internal static float LastResortShortfall(this IBattleChara member, IAction heal)
	{
		if (member == null)
		{
			return 1f;
		}

		if (!DataCenter.LastResortDeficit(member, LastResortHeal.RaiseWindowLeft(member), out var deficit))
		{
			var relied = DataCenter.LastResortRelied;
			for (var i = 0; i < relied.Count; i++)
			{
				LastResortHeal.NoteHeld(member, relied[i].Action, relied[i].LandsIn, heal.ID);
			}

			return 0f;
		}

		var unlisted = DataCenter.LastResortUnlisted;
		if (unlisted.Action != 0)
		{
			LastResortHeal.NoteFreed(member, unlisted.Action, unlisted.LandsIn, heal.ID);
		}

		return deficit;
	}

	/// <summary>
	/// Whether the cheaper heal the job has ready for <paramref name="member"/> lifts him above the critical class's line
	/// against <paramref name="shortfall"/>: its <paramref name="cover"/>, a share of his maximum HP, must exceed what is
	/// missing - restoring exactly to the line leaves him at it, which is near death by the rule's own measure. A cover that
	/// failed in this area counts no more; a cover that holds the last resort back is noted and scored like a measured hit
	/// (<see cref="LastResortHeal.NoteCovered"/>).
	/// </summary>
	internal static bool CoveredBy(this IBattleChara member, IAction heal, float shortfall, float cover)
	{
		if (member == null || shortfall <= 0f || cover <= shortfall || LastResortHeal.CoverFailed(heal.ID))
		{
			return false;
		}

		// Against a hit already reported it can come too late, which says nothing about its size (concept 07, A1276).
		if (!member.FallsToReportedHit())
		{
			LastResortHeal.NoteCovered(member, heal.ID, cover, shortfall);
		}

		return true;
	}

	/// <summary>
	/// <see cref="GetHealthRatio"/> carried forward to the moment a heal begun now would land. With
	/// "Heal ahead of incoming damage" off it is exactly <see cref="GetHealthRatio"/>. Every healing
	/// threshold reads this, as that setting's text promises.
	/// </summary>
	public static float GetForecastHealthRatio(this IBattleChara battleChara)
	{
		return battleChara.GetHealthRatio() * battleChara.GetForecastSurvivingShare();
	}

	/// <summary>
	/// GetForecastHealthRatio(IBattleChara) for a heal of the given kind: an off-GCD heal (instant) looks ahead only
	/// until the current animation lock and any cast in progress have ended.
	/// </summary>
	public static float GetForecastHealthRatio(this IBattleChara battleChara, bool instant)
	{
		return battleChara.GetHealthRatio() * battleChara.GetForecastSurvivingShare(instant);
	}

	/// <summary>
	/// The health ratio expected seconds from now at the measured net rate, with the forecast error taken out
	/// (GetCorrectedTTK). Today's ratio while the health is not falling on balance, and also once the forecast time to
	/// death has run out to 0. Independent of "Heal ahead of incoming damage".
	/// </summary>
	internal static float GetHealthRatioIn(this IBattleChara battleChara, float seconds)
	{
		var ratio = battleChara.GetHealthRatio();
		var ttk = battleChara.GetCorrectedTTK();
		if (float.IsNaN(ttk) || ttk <= 0f || seconds <= 0f)
		{
			return ratio;
		}

		return ratio * Math.Clamp(1f - (seconds / ttk), 0f, 1f);
	}

	/// <summary>
	/// <see cref="GetEffectiveHp"/> carried forward to the moment a heal begun now would land.
	/// </summary>
	internal static uint GetForecastEffectiveHp(this IBattleChara battleChara, bool instant = false)
	{
		return (uint)(battleChara.GetEffectiveHpAfterReport() * battleChara.GetForecastSurvivingShare(instant));
	}
}
