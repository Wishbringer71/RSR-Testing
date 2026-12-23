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
	/// Is anything actually threatening this character right now?
	/// </summary>
	/// <remarks>
	/// An emergency heal on a freshly raised player is right when danger is coming, a big heavy area
	/// attack for one - but when the player has no aggro, no area attack is coming and no other
	/// damage is due, a HoT or smaller heals or both are enough.
	///
	/// That is three questions, and the tree can answer all three:
	/// <list type="bullet">
	/// <item>aimed at - an enemy is attacking this member, or casting something that will land on
	/// them (<see cref="DataCenter.TargetedPartyMembers"/>)</item>
	/// <item>an announced area cast - <see cref="DataCenter.IsHostileCastingAOE"/></item>
	/// <item>damage actually arriving - the health trend has a finite time to zero</item>
	/// </list>
	///
	/// Deliberately not a rule about raising. A player who has just been resurrected is only the
	/// most visible case: he holds a few percent, carries no aggro and takes no damage, so every
	/// threshold in the tree reads him as the most urgent member in the party while nothing at all
	/// is happening to him. The same is true of a damage dealer who has just run out of an area
	/// effect. The condition is danger, not raising.
	///
	/// The third arm is why this is worth the name: aggro and an announced cast are both predictions
	/// that can miss - a boss mechanic that neither casts nor retargets shows up in neither - and
	/// the health trend catches what they miss, one sample after the first hit lands. An emergency
	/// heal is an ability without a cast time, so the cost of finding out that way is a delay, not a
	/// death.
	///
	/// Errs towards "threatened": every arm that cannot answer says yes by staying silent, and the
	/// caller then behaves exactly as it does today.
	/// </remarks>
	/// <summary>
	/// Is anybody in the party going to fall before a heal decided on now could reach them?
	/// </summary>
	/// <remarks>
	/// The bound on every rule that yields a GCD: suspending something is only right while
	/// the incoming damage is still manageable. Manageable is not a number of enemies and not a sum
	/// of their output - it is whether the group holds, and that is measured rather than set.
	///
	/// A rule that gives up a GCD costs the party exactly that GCD. So the question is whether
	/// everyone survives it with enough left over to be healed afterwards, which is the same lead
	/// time the forward-looking health uses: the rest of this GCD plus one for the cast.
	///
	/// Nobody falling means NaN everywhere, and NaN is not a short time - it is no death in sight.
	/// So a party being held steady never trips this, however many enemies are standing on it, and
	/// a single member actually going down stops the hold even if the pack is small. That is the
	/// intended shape: the old proxy measured the pack, and a big pack that is being healed through
	/// is precisely where stretching the throttle pays.
	///
	/// It answers for the whole party rather than for the tank alone, which is deliberately
	/// conservative: a damage dealer standing in fire blocks the hold even though the stun would not
	/// have helped him. The cost of that is one GCD of stun stretching, and the group's
	/// survival ranks ahead of output.
	/// </remarks>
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
	/// <see cref="GetForecastHealthRatio(IBattleChara)"/> for a heal of the given kind: an off-GCD heal
	/// (<paramref name="instant"/>) looks ahead only as far as the current animation lock.
	/// </summary>
	public static float GetForecastHealthRatio(this IBattleChara battleChara, bool instant)
	{
		return battleChara.GetHealthRatio() * battleChara.GetForecastSurvivingShare(instant);
	}

	/// <summary>
	/// The health ratio this character is expected to hold <paramref name="seconds"/> from now, at the
	/// measured net rate - every heal, barrier and mitigation already in it - with the forecast error of
	/// the time to death taken out (<see cref="GetCorrectedTTK"/>). Today's ratio while the health is not
	/// falling on balance. For a cooldown whose worth lasts that long, asked independently of "Heal ahead
	/// of incoming damage", whose text promises the moment a heal lands.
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
