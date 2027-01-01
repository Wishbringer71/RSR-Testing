using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.Config;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.Game.Fate;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using Lumina.Excel.Sheets;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using Action = Lumina.Excel.Sheets.Action;
using Buddy = FFXIVClientStructs.FFXIV.Client.Game.UI.Buddy;
using CharacterManager = FFXIVClientStructs.FFXIV.Client.Game.Character.CharacterManager;
using CombatRole = RotationSolver.Engine.Data.CombatRole;

namespace RotationSolver.Engine.State;

internal static partial class DataCenter
{
	/// <summary>
	/// Whether the party is in a fight: the player is (<see cref="InCombat"/>), or an enemy already aims at a member. The
	/// game sets the combat state per character, and the tank takes hits before the healer behind him has it (measured in
	/// 299 pulls, concept 07, "Heilung außerhalb des Kampfes", A1651).
	/// </summary>
	internal static bool PartyFights => InCombat || TargetedPartyMembers.Count > 0;

	/// <summary>
	/// Whether the cast of <paramref name="enemy"/> is measured and would leave a living member it reaches at or below the line
	/// of the critical class: his forecast effective health less what the area table or the table of aimed hits gives for it
	/// under the mitigation that still stands when it lands. False for a cast without a figure; it is a detection, and the reader decides (concept 08,
	/// "Ein gegnerisches Wirken stoppen", A1605).
	/// </summary>
	internal static bool CastLeavesMemberNearDeath(IBattleChara enemy)
	{
		var actionId = enemy.CastActionId;
		if (actionId == 0)
		{
			return false;
		}

		var toParty = 0f;
		var onParty = enemy.CastAreaReachesParty() && AreaShareNow(actionId, enemy, out toParty);
		var line = Service.Config.HealthForDyingTanks;
		foreach (var member in PartyMembers)
		{
			if (member == null || member.IsDead || member.MaxHp == 0 || !member.IsUnprotectedForHealing())
			{
				continue;
			}

			var share = onParty ? toParty : 0f;
			if (enemy.CastTargetObjectId == member.GameObjectId)
			{
				share = Math.Max(share, TankbusterTable.PredictedShareOf(actionId, member, enemy, enemy.TotalCastTime - enemy.CurrentCastTime));
			}

			if (share > 0f && (member.GetForecastEffectiveHp() / (float)member.MaxHp) - share <= line)
			{
				return true;
			}
		}

		return false;
	}

	private static readonly FrameCached<float> _areaDefenseOpenFor = new(FindAreaDefenseOpenFor);
	private static readonly FrameCached<float> _singleDefenseOpenFor = new(FindSingleDefenseOpenFor);

	/// <summary>
	/// Seconds the area defence still stays open for the earliest announced hit (concept 08, "Rückhaltung für Schaden: der
	/// letzte Einschub gehört der Abwehr"): zero where the time of the hit is unknown or the player asked for the defence
	/// himself, <see cref="float.MaxValue"/> while it does not stand open.
	/// </summary>
	internal static float AreaDefenseOpenFor => _areaDefenseOpenFor.Value;

	/// <summary>
	/// The same for the single-target defence; <see cref="float.MaxValue"/> also where only a pull or an attack on a player
	/// without a living healer opens it, which has no moment it is for.
	/// </summary>
	internal static float SingleDefenseOpenFor => _singleDefenseOpenFor.Value;

	/// <summary>
	/// Returns the seconds until the open area defence closes for the earliest announced hit, or until a forced march
	/// holds back what protects by turning the player, whichever is sooner; 0 when that time is unknown, for a marker
	/// or a command, and float.MaxValue while the defence is not open.
	/// </summary>
	private static float FindAreaDefenseOpenFor()
	{
		if (!MergedStatus.HasFlag(AutoStatus.DefenseArea))
		{
			return float.MaxValue;
		}

		// A marker names no time.
		if (CommandStatus.HasFlag(AutoStatus.DefenseArea) || IsCastingAreaVfx())
		{
			return 0f;
		}

		var predicted = Service.Config.UseBmrTimeline && BMRNextRaidwideIn > 0f
			&& (BMRNextRaidwideIn <= Service.Config.BMRRaidwideMitWindow || FacingHold.ShieldBefore(BMRNextRaidwideIn));
		var open = predicted ? PressDeadline(BMRNextRaidwideIn) : float.MaxValue;
		var casters = AreaCasters;
		for (var i = 0; casters != null && i < casters.Count; i++)
		{
			var h = casters[i];
			if (h != null && h.IsValid() && h.IsCasting && OtherConfiguration.HostileCastingArea.Contains(h.CastActionId))
			{
				open = Math.Min(open, AnswerWindowLeft(h, predicted || h.IsCastInterruptible));
			}
		}

		// What protects by turning the player has to go before a forced march holds it back.
		return open == float.MaxValue ? 0f : Math.Min(open, FacingHold.BeginsIn());
	}

	/// <summary>
	/// Returns the seconds until the open single-target defence closes for the earliest announced tankbuster; 0 for a
	/// marker, a command or an unknown reason. float.MaxValue while it is closed or stands open only for a pull or
	/// because no healer lives.
	/// </summary>
	private static float FindSingleDefenseOpenFor()
	{
		if (!MergedStatus.HasFlag(AutoStatus.DefenseSingle))
		{
			return float.MaxValue;
		}

		if (CommandStatus.HasFlag(AutoStatus.DefenseSingle) || IsCastingTankVfx() || IsTankbusterVfxOnPlayer())
		{
			return 0f;
		}

		var predicted = BMRTankbusterImminent;
		var open = predicted ? PressDeadline(BMRNextTankbusterIn) : float.MaxValue;
		var casters = AreaCasters;
		for (var i = 0; casters != null && i < casters.Count; i++)
		{
			var h = casters[i];
			if (h != null && h.IsValid() && h.IsCasting && IsCastingTankbuster(h))
			{
				open = Math.Min(open, IsKnownTankbusterCast(h) ? AnswerWindowLeft(h, predicted) : CastWindowLeft(h, predicted));
			}
		}

		return open < float.MaxValue || TankPullOnPlayer || UnhealedUnderAttack ? open : 0f;
	}

	// The cast recognition lets go one GCD before the cast ends (IsHostileCastingBase). Beside a prediction, or for a large
	// interruptible cast, the defence stays open until a press no longer arrives in time.
	private static float CastWindowLeft(IBattleChara caster, bool untilHit)
	{
		var left = caster.TotalCastTime - caster.CurrentCastTime;
		return untilHit ? PressDeadline(left) : Math.Max(0f, left - DefaultGCDTotal);
	}

	// As above, with the window a known cast under two GCDs has of its own (IsCastInAnswerWindow).
	private static float AnswerWindowLeft(IBattleChara caster, bool untilHit) => !untilHit && IsShortCast(caster)
		? Math.Min(PressDeadline(caster.TotalCastTime - caster.CurrentCastTime), ShortCastWindowLeft(caster))
		: CastWindowLeft(caster, untilHit);

	private static float PressDeadline(float hitIn) => Math.Max(0f, hitIn - Math.Max(0f, TankbusterForecast.RoundTrip));

	/// <summary>
	/// Whether to heal before the announced area hit lands: it would leave an unprotected member in the critical
	/// class (<see cref="AnnouncedHitDropsUnprotectedBelow"/> at <c>HealthForDyingTanks</c>), and full health would keep him
	/// out of it, or alive where the hit kills him now. <paramref name="who"/> names the first such member.
	/// </summary>
	/// <remarks>
	/// <para>The second stage: where the current health is below the size of the hit, a heal up to full health
	/// comes first. A heal comes first where the hit reaches the health a member has; concept 08's table
	/// answers a hit below it with cover alone. Asked on the critical class's footing rather than at zero, as the
	/// barrier of the holds is (A159, A283): a member the hit leaves at a few percent is lost to the next tick, so
	/// the safe direction is to heal him first. The member is then missing at least one minus the hit's share minus
	/// that line of his health - forty percent before a 45 % hit at the default line - so the heal lands on health
	/// he lacks. Before a hit near his whole health a heal that changes neither line nor survival waits for the
	/// mitigation, which would lose the first weave to it (A1662).</para>
	///
	/// <para>This was asked at the area heal threshold before. A 45 % raidwide crosses 65 % from full health, so
	/// every area heal went out before it on a full party and healed nobody, direct heals included (A292).</para>
	///
	/// <para>A member at full health gains nothing from a heal before the hit. Barrier and mitigation are the
	/// answer for him, and the barrier of the holds opens them for the same hit.</para>
	/// </remarks>
	internal static bool AnnouncedHitCallsForHealFirst(out string who)
	{
		return AnnouncedHitDropsBelow(Service.Config.HealthForDyingTanks, true, true, out who);
	}

	private static readonly List<(uint Action, float LandsIn)> _lastResortRelied = [];

	/// <summary>
	/// The measured hits the last <see cref="LastResortDeficit"/> found the member surviving by their sum, each with the
	/// seconds until it lands. Read right after a call that returned false; after true it means nothing.
	/// </summary>
	internal static IReadOnlyList<(uint Action, float LandsIn)> LastResortRelied => _lastResortRelied;

	private static (uint Action, float LandsIn) _lastResortUnlisted;

	/// <summary>
	/// The unlisted area cast that made the last <see cref="LastResortDeficit"/> answer with the whole deficit, with the
	/// seconds until it lands; no action when something else answered (concept 07, "Ungelistete Flächenwürfe im letzten
	/// Ausweg", A1077). Read right after the call.
	/// </summary>
	internal static (uint Action, float LandsIn) LastResortUnlisted => _lastResortUnlisted;

	/// <summary>
	/// Whether the next damage on <paramref name="member"/> that no heal GCD can still answer leaves him at or below the
	/// critical class's line, and by how much (<paramref name="deficit"/>, a share of his maximum HP; the whole of it when
	/// the damage has no measured size). Concept 07, "Der letzte Ausweg" (A1040).
	/// </summary>
	/// <remarks>
	/// <para>The last-resort heal goes only when other heals and HoTs do not keep the member alive in the time left, and
	/// the damage expected to land counts. A heal GCD begun at
	/// the next free GCD has landed after the time left to it plus one GCD - a GCD rather than the heal's cast, so the
	/// doubt frees the last resort earlier. Damage landing later meets the smaller heals first; asked again every frame,
	/// the last resort is freed as it comes closer while they have not been enough.</para>
	/// <para>Inside a raise window (<paramref name="raiseWindowLeft"/>) only damage landing after it counts: before, the
	/// protection covers it or the member forfeited it by acting early. A marker and the falling course have no landing
	/// time; they count once the window ends before a heal GCD could land, the falling course only after it ended.</para>
	/// <para>The measured hits landing in that time are added up: two hits of ten percent each leave a member at 28 % at 8 %,
	/// though each alone leaves 18 %. An enemy that targets the member (<see cref="TargetedPartyMembers"/>) lands its
	/// auto-attacks in that time too, and with them actions without a cast bar, later hits of a cast and damage over time that
	/// no figure foresees: the whole deficit, as before the rule - aggro or a damage event is what calls for the stronger
	/// heal (concept 07, "Autoangriffe im letzten Ausweg", A1046).</para>
	/// <para>Every cast on screen counts whose area reaches the member, listed or not, of an enemy or an untargetable
	/// helper; an unlisted one has no size, and the whole deficit stands (<see cref="LastResortUnlisted"/>; concept 07,
	/// "Ungelistete Flächenwürfe im letzten Ausweg", A1077). One without an area counts unless it was seen to only aid an
	/// enemy. A cast that freed the last resort keeps it free for the member until a GCD after its cast bar ends.</para>
	/// <para>A Doom that only full health ends counts once its end is within the reach of a heal GCD, with all that is missing
	/// to full health (A1646).</para>
	/// <para><see cref="LastResortRelied"/> lists every measured hit the member survives by their sum, with the seconds until
	/// it lands: what a hold rests on, for <see cref="LastResortHeal.NoteHeld"/>. All of them, as any one can be the hit
	/// that proves larger than its figure (concept 07, "Lernen im Spiel").</para>
	/// <para><paramref name="horizon"/>: how far ahead announced damage counts; the reach of a heal GCD when left out. The
	/// heal over time left alone asks one heal GCD further, so a smaller heal lands before the last resort would be called
	/// for (concept 07, "Ohne Gefahr trägt der HoT", A1041); the falling course is still asked at the reach of a heal GCD.</para>
	/// </remarks>
	internal static bool LastResortDeficit(IBattleChara member, float raiseWindowLeft, out float deficit, float horizon = 0f)
	{
		if (LastResortDeficitNow(member, raiseWindowLeft, out deficit, horizon, out var castLandsIn))
		{
			// A cast within the last resort's own reach keeps it free until its hit has landed (A1077).
			if (castLandsIn >= 0f && castLandsIn <= DefaultGCDRemain + DefaultGCDTotal)
			{
				var until = Environment.TickCount64 + (long)TimeSpan.FromSeconds(castLandsIn + DefaultGCDTotal).TotalMilliseconds;
				if (!_lastResortCastFreed.TryGetValue(member.GameObjectId, out var known) || known.Until < until)
				{
					_lastResortCastFreed[member.GameObjectId] = (until, deficit);
				}
			}

			return true;
		}

		if (member != null && _lastResortCastFreed.TryGetValue(member.GameObjectId, out var kept))
		{
			if (!member.IsDead && Environment.TickCount64 <= kept.Until)
			{
				deficit = kept.Deficit;
				return true;
			}

			_ = _lastResortCastFreed.Remove(member.GameObjectId);
		}

		return false;
	}

	// Concept 07, "Ungelistete Flächenwürfe im letzten Ausweg" (A1077): a cast that freed the last resort keeps it free for the
	// member until a GCD after its cast bar ends - its hit lands after the bar (0.28 s after it on 13.12.2026), the span in
	// which a landing still counts as the cast's (L5), and a heal GCD begun meanwhile would otherwise find no danger and hold
	// on nothing it could learn from. In ticks, so a new fight needs no reset; the entry goes when it is read past its end.
	private static readonly Dictionary<ulong, (long Until, float Deficit)> _lastResortCastFreed = [];

	// What the game was seen to do with this action where it landed (concept 08, "Andere schädliche Wirkungen"): strengthen
	// or heal an enemy and harm no member - an enemy's buff on itself, which has the shape of a party-wide cast.
	private static bool OnlyAidsEnemy(uint actionId)
	{
		var marks = HarmfulCasts.Of(actionId);
		return marks.HasFlag(HarmfulCast.AidsEnemy) && !marks.HasFlag(HarmfulCast.HarmsMember);
	}

	/// <summary>
	/// Whether a hit on <paramref name="member"/> is due within <paramref name="seconds"/>: an enemy targets him, whose next
	/// attack has no announced time, or a cast on screen that is aimed at him or whose area reaches him ends by then
	/// (concept 07, "Ein Angriffszauber weicht der Notfallheilung", A1649).
	/// </summary>
	internal static bool HitDueWithin(IBattleChara member, float seconds)
	{
		if (TargetedPartyMembers.Contains(member.GameObjectId))
		{
			return true;
		}

		foreach (var h in CastingEnemies)
		{
			if (h != null && h.IsValid() && h.IsCasting && h.TotalCastTime - h.CurrentCastTime <= seconds && TryGetCastAction(h, out var act)
				&& !OnlyAidsEnemy(h.CastActionId) && (h.CastTargetObjectId == member.GameObjectId || AreaCastReaches(h, act, member)))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether announced damage would leave <paramref name="member"/> in the critical class unless a heal that could go now
	/// goes now: the question of the last resort (<see cref="LastResortDeficit"/>), two GCDs ahead, as the heal before a
	/// smaller area hit closes a GCD before it lands. Auto-attacks are left out - the critical class reads their measured
	/// course up to the next heal already. No hit brings an invulnerable member there (A1873), but a Doom only full health ends
	/// kills him all the same (A1876). Concept 01, "Eine Lilie bei voller Blutlilie" (A1863).
	/// </summary>
	internal static bool HitComesBeforeALaterHeal(IBattleChara member)
	{
		if (member == null || member.CurrentHp >= member.MaxHp)
		{
			return false;
		}

		var laterHeal = DefaultGCDRemain + DefaultGCDTotal;
		return StatusHelper.FullHealingDeadline(member) <= laterHeal
			|| (member.IsUnprotectedForHealing()
				&& LastResortDeficitNow(member, LastResortHeal.RaiseWindowLeft(member), out _, laterHeal + DefaultGCDTotal, out _, false));
	}

	// The question at this frame; castLandsIn: when the cast that made the answer true lands, -1 when no cast on screen did.
	// attacks: whether an enemy that targets him counts as damage of unknown size.
	private static bool LastResortDeficitNow(IBattleChara member, float raiseWindowLeft, out float deficit, float horizon,
		out float castLandsIn, bool attacks = true)
	{
		deficit = 0f;
		castLandsIn = -1f;
		_lastResortRelied.Clear();
		_lastResortUnlisted = default;
		if (member == null || member.IsDead || member.MaxHp == 0 || member.IsLostToReportedHit())
		{
			return false;
		}

		// A reported hit that reaches his health is the next damage, of known size (concept 07, "Der gemeldete Treffer").
		if (member.FallsToReportedHit())
		{
			deficit = Service.Config.HealthForDyingTanks + ((member.ReportedLoss() - member.CurrentHp) / (float)member.MaxHp);
			return true;
		}

		var reach = DefaultGCDRemain + DefaultGCDTotal;

		// A Doom only full health ends kills at its end whatever he has left: past the reach of a heal GCD all that is missing
		// counts (concept 07, "Der letzte Ausweg", A1646).
		if (StatusHelper.FullHealingDeadline(member) <= reach && member.CurrentHp < member.MaxHp)
		{
			deficit = 1f - (member.CurrentHp / (float)member.MaxHp);
			return true;
		}

		horizon = Math.Max(horizon, reach);
		if (raiseWindowLeft >= horizon)
		{
			return false;
		}

		// Time and size unknown: as before the rule.
		if (IsCastingAreaVfx() || IsTankbusterVfxOn(member.GameObjectId))
		{
			deficit = 1f;
			return true;
		}

		// Auto-attacks of an enemy holding the member land within a heal GCD too, of no measured size.
		if (attacks && raiseWindowLeft < reach && TargetedPartyMembers.Contains(member.GameObjectId))
		{
			deficit = 1f;
			return true;
		}

		var line = Service.Config.HealthForDyingTanks;
		var health = member.GetForecastEffectiveHp() / (float)member.MaxHp;
		var total = 0f;
		var announced = AnnouncedAreaAction;
		var announcedCounted = false;

		// Every cast on screen, every one by an enemy-side figure (concept 07, "Ungelistete Flächenwürfe im letzten Ausweg",
		// A1077): the casters the defences read leave out a helper whose action is not listed, as the list is their evidence
		// that a defence is worth it; here a hit of unknown size reaching the member is the danger itself.
		var casters = CastingEnemies;
		for (var i = 0; i < casters.Count; i++)
		{
			var h = casters[i];
			if (h == null || !h.IsValid() || !h.IsCasting)
			{
				continue;
			}

			var landsIn = Math.Max(0f, h.TotalCastTime - h.CurrentCastTime);
			if (landsIn <= raiseWindowLeft || landsIn > horizon || !TryGetCastAction(h, out var act))
			{
				continue;
			}

			var id = h.CastActionId;
			var aimed = h.CastTargetObjectId == member.GameObjectId;
			var onList = OtherConfiguration.HostileCastingArea.Contains(id);
			var listed = onList && AreaCastReaches(h, act, member);

			// An unlisted area reaching him has no size: unmeasured, as before the rule. One without an area (effect range 0)
			// reaches everyone, as the listed ones of that form; only an action the game was seen to strengthen or heal an
			// enemy with, and to harm no member with, is no hit (HarmfulCasts, A1077).
			if (!onList && !aimed && !OnlyAidsEnemy(id) && AreaCastReaches(h, act, member))
			{
				_lastResortUnlisted = (id, landsIn);
				castLandsIn = landsIn;
				deficit = 1f;
				return true;
			}

			if (!aimed && !listed)
			{
				continue;
			}

			// A rating of 0 from the area table is a landing measured without damage (A366); 0 from the aimed tables is none.
			var share = 0f;
			var measured = listed
				? AreaShareNow(id, h, out share)
				: (share = TankbusterTable.PredictedShareOf(id, member, h, landsIn)) > 0f;
			// A figure of an earlier game version may be smaller than the hit is now, and every small one would keep the heal
			// back: unconfirmed it counts as unmeasured (concept 13, "Stufe 2: Regel 4 für Fläche und Tankbuster", A1778).
			var confirmed = listed ? OtherConfiguration.AreaShareConfirmed(id)
				: member.IsJobCategory(JobRole.Tank) ? OtherConfiguration.TankbusterConfirmed(id)
				: OtherConfiguration.AimedHitConfirmed(id);
			if (measured && !confirmed)
			{
				NoteUnconfirmedReading("the last resort goes as for an unmeasured hit", id, share);
			}

			if (!measured || !confirmed || LastResortHeal.IsUnderestimated(id))
			{
				castLandsIn = landsIn;
				deficit = 1f;
				return true;
			}

			// The table's figure of an area action is what all who cast it took together (A349): it counts once.
			if (!listed || !ReliedOnBefore(id))
			{
				total += share;
			}

			announcedCounted |= listed && id == announced;
			_lastResortRelied.Add((id, landsIn));
			castLandsIn = Math.Max(castLandsIn, landsIn);
		}

		if (Service.Config.UseBmrTimeline)
		{
			var raidwide = BMRNextRaidwideIn;
			// The cast on screen is counted above already; BossModReborn announces the same hit then.
			if (!announcedCounted && raidwide > raiseWindowLeft && raidwide <= horizon)
			{
				// BossModReborn names no size; the cast announced now is the only figure there is (AnnouncedAreaShare).
				var share = AnnouncedAreaShare;
				if (share <= 0f || !OtherConfiguration.AreaShareConfirmed(announced) || LastResortHeal.IsUnderestimated(announced))
				{
					castLandsIn = -1f;
					deficit = 1f;
					return true;
				}

				total += share;
				_lastResortRelied.Add((announced, raidwide));
			}

			var tankbuster = BMRTankbusterExpectedOnIn(member);
			if (tankbuster > raiseWindowLeft && tankbuster <= horizon)
			{
				castLandsIn = -1f;
				deficit = 1f;
				return true;
			}
		}

		// The measured hits together, against the health he has. No hit, no danger from hits: a member low by his own early
		// attack meets a heal and a heal over time first (concept 07, "Der letzte Ausweg").
		var endangered = total > 0f && health - total <= line;
		if (endangered)
		{
			deficit = line - (health - total);
		}
		else
		{
			// Only the casts' own sum keeps the answer after the bars end; the course and BossModReborn are asked anew.
			castLandsIn = -1f;
		}

		// Falling on balance - net of every heal, barrier and mitigation already in the course: where it stands once a heal
		// GCD could have landed. Not inside a raise window: what falls there, he took by acting early.
		if (raiseWindowLeft <= 0f && !float.IsNaN(member.GetCorrectedTTK()))
		{
			var then = member.GetHealthRatioIn(reach);
			if (then <= line)
			{
				deficit = Math.Max(deficit, line - then);
				endangered = true;
			}
		}

		if (endangered)
		{
			_lastResortRelied.Clear();
		}

		return endangered;
	}

	/// <summary>
	/// Fills the list with the measured hits that reach the member within the given seconds, in landing order: casts at
	/// him, and listed area casts that reach him and cannot be left. All count the mitigation standing when they
	/// land; one barrier is spent across all. No BossModReborn predictions.
	/// </summary>
	internal static void CollectMeasuredHitsOn(IBattleChara member, float within, List<(float LandsIn, float Share)> hits)
	{
		hits.Clear();
		_measuredHitActions.Clear();
		foreach (var h in CastingEnemies)
		{
			if (h == null || !h.IsValid() || !h.IsCasting || !TryGetCastAction(h, out var act))
			{
				continue;
			}

			var id = h.CastActionId;
			var landsIn = Math.Max(0f, h.TotalCastTime - h.CurrentCastTime);
			if (landsIn > within || _measuredHitActions.Contains(id))
			{
				continue;
			}

			float share;
			if (OtherConfiguration.HostileCastingArea.Contains(id))
			{
				if (!CastCannotBeLeft(h, landsIn) || !AreaCastReaches(h, act, member) || !AreaShareNow(id, h, out share))
				{
					continue;
				}

				// The table's figure is what all who cast the action took together (A349): it counts once.
				_ = _measuredHitActions.Add(id);
			}
			else if (h.CastTargetObjectId == member.GameObjectId)
			{
				share = TankbusterTable.PredictedShareOf(id, member, h, landsIn);
			}
			else
			{
				continue;
			}

			if (share > 0f)
			{
				hits.Add((landsIn, share));
			}
		}

		if (hits.Count == 0)
		{
			return;
		}

		hits.Sort(static (a, b) => a.LandsIn.CompareTo(b.LandsIn));

		// One barrier for all of them: what the first leaves of it meets the next.
		var spent = 0f;
		for (var i = 0; i < hits.Count; i++)
		{
			var (landsIn, share) = hits[i];
			var absorbed = Math.Min(share, Math.Max(0f, TankbusterForecast.BarrierAt(member, landsIn, member.MaxHp) - spent));
			spent += absorbed;
			hits[i] = (landsIn, share - absorbed);
		}
	}

	private static readonly HashSet<uint> _measuredHitActions = [];

	/// <summary>
	/// How many party members the measured announced area hit takes to zero by the figures - the forecast
	/// effective health against its share, the invulnerable left out (the critical class's footing) - and
	/// whether a healer is among them.
	/// </summary>
	internal static int AnnouncedHitKills(out bool healer)
	{
		healer = false;
		var share = AnnouncedAreaShare;
		if (share <= 0f)
		{
			return 0;
		}

		var killed = 0;
		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null || member.IsDead || member.MaxHp == 0 || !member.IsUnprotectedForHealing())
			{
				continue;
			}

			if (member.GetForecastEffectiveHp() / (float)member.MaxHp - share <= 0f)
			{
				killed++;
				healer |= member.IsJobCategory(JobRole.Healer);
			}
		}

		return killed;
	}

	/// <summary>
	/// True when the running last-resort calculation has already counted a hit of this enemy action; the list it reads
	/// is emptied at the start of each calculation.
	/// </summary>
	private static bool ReliedOnBefore(uint actionId)
	{
		foreach (var (action, _) in _lastResortRelied)
		{
			if (action == actionId)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether a living party member is in the critical class (<see cref="ObjectHelper.IsInCriticalClass(IBattleChara)"/>):
	/// what may otherwise wait does not.
	/// </summary>
	internal static bool AnyMemberCritical()
	{
		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { IsDead: false, MaxHp: > 0 } member && member.IsInCriticalClass())
			{
				return true;
			}
		}

		return false;
	}

	private static bool AnnouncedHitDropsBelow(float threshold, bool unprotectedOnly, bool healHelps, out string who)
	{
		return HitDropsBelow(AnnouncedAreaShare, threshold, unprotectedOnly, healHelps, out who);
	}

	private static (float Share, DateTime At) _largestPartyHit;

	/// <summary>
	/// Keeps the largest area hit of this fight that took from every living party member, as the share of maximum HP it took
	/// unmitigated. One that struck only some of them could be dodged and says nothing about the next raidwide (A1750).
	/// </summary>
	internal static void NotePartyHit(float share, ICollection<ulong> struck)
	{
		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { IsDead: false, MaxHp: > 0 } member && !struck.Contains(member.GameObjectId))
			{
				return;
			}
		}

		if (share > _largestPartyHit.Share || !InThisFight(_largestPartyHit.At))
		{
			_largestPartyHit = (share, DateTime.UtcNow);
		}
	}

	private static bool InThisFight(DateTime at) => (DateTime.UtcNow - at).TotalSeconds <= CombatTimeRaw;

	/// <summary>
	/// Whether a raidwide as large as the largest this fight has shown would put an unprotected member into the critical
	/// class, named in <paramref name="who"/>; true without a name while the fight has shown none (concept 01, "Mondflöte",
	/// *Sicherheit*).
	/// </summary>
	internal static bool LargestPartyHitEndangers(out string who)
	{
		who = string.Empty;
		return !InThisFight(_largestPartyHit.At)
			|| HitDropsBelow(_largestPartyHit.Share, Service.Config.HealthForDyingTanks, true, false, out who);
	}

	// Whether a hit of that share would put a living party member below the threshold. The barrier counts here though it does
	// not in the healing thresholds (A85): against the one hit being cast it is spent and absorbs, while a member at 40 %
	// behind a shield is still at 40 % once it runs out unspent.
	//
	// healHelps: only a member whom full health would keep above the threshold, or alive where the hit kills him now. Where
	// it does neither, the mitigation is the answer, and once it stands the smaller hit is asked again (A1662).
	private static bool HitDropsBelow(float share, float threshold, bool unprotectedOnly, bool healHelps, out string who)
	{
		who = string.Empty;
		if (share <= 0f)
		{
			return false;
		}

		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member == null || member.IsDead || member.MaxHp == 0
				|| (unprotectedOnly && !member.IsUnprotectedForHealing()))
			{
				continue;
			}

			// The unprotected reading is the critical class's own footing (IsInCriticalClass): the
			// forecast effective health, at or below the threshold. The other keeps its original form
			// for its original readers.
			var left = ((unprotectedOnly ? member.GetForecastEffectiveHp() : member.GetEffectiveHp()) / (float)member.MaxHp) - share;
			if (unprotectedOnly ? left <= threshold : left < threshold)
			{
				var healed = left + ((member.MaxHp - member.CurrentHp) / (float)member.MaxHp);
				if (healHelps && healed <= threshold && (left > 0f || healed <= 0f))
				{
					continue;
				}

				who = member.Name.TextValue;
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Every source that can open the player's defence, as it stands now, for the defence trace.
	/// Reads the same predicates the flags are built from; decides nothing.
	/// </summary>
	internal static string DescribeDefenseSources()
	{
		var parts = new List<string> { $"flags {MergedStatus & (AutoStatus.DefenseArea | AutoStatus.DefenseSingle)}" };
		var player = Player.Object;
		try
		{
			foreach (var vfx in VfxDataQueue)
			{
				if (string.IsNullOrEmpty(vfx.Path))
				{
					continue;
				}

				var kind = IsTankbusterMarkerPath(vfx.Path)
					? IsFalsifiedTankbusterMarker(vfx.Path) ? "tankbuster marker (falsified)" : "tankbuster marker"
					: StartsWithAny(vfx.Path, MultiHitSharedPaths) || StartsWithAny(vfx.Path, SharedDamagePaths) ? "stack marker"
					: StartsWithAny(vfx.Path, SpreadDamagePaths) ? "spread marker"
					: null;
				if (kind == null)
				{
					continue;
				}

				var marked = Svc.Objects.SearchById(vfx.ObjectId) as IBattleChara;
				var onPlayer = player != null && vfx.ObjectId == player.GameObjectId;
				parts.Add($"{kind} {vfx.Path} on {(onPlayer ? "you" : marked?.Name.TextValue ?? "?")}"
					+ (onPlayer || marked == null || player == null ? string.Empty : $" {HorizontalDistance(player.Position, marked.Position):F1} y from you"));
			}

			var sheet = Service.GetSheet<Action>();
			var isTank = Role == JobRole.Tank;
			foreach (var h in AreaCasters)
			{
				if (h == null || !h.IsValid() || !h.IsCasting)
				{
					continue;
				}

				var id = h.CastActionId;
				var listedArea = OtherConfiguration.HostileCastingArea.Contains(id);
				var listedTank = OtherConfiguration.HostileCastingTank.Contains(id);

				// A tank also reads an unlisted cast an enemy aims at the one it is attacking as a
				// tankbuster; that source opened his single-target defence without showing here. A measured one opens every role's.
				if (!listedArea && !listedTank)
				{
					var measured = IsKnownTankbusterCast(h);
					if (measured || (isTank && IsHostileCastingTank(h)))
					{
						var aimed = Svc.Objects.SearchById(h.CastTargetObjectId);
						parts.Add($"cast {sheet?.GetRowOrDefault(id)?.Name.ToString() ?? "?"} #{id} by {h.Name.TextValue} at "
							+ $"{(player != null && h.CastTargetObjectId == player.GameObjectId ? "you" : aimed?.Name.TextValue ?? "?")}"
							+ $" ({(measured ? "measured tankbuster" : "unlisted, cast at its target")}) {h.TotalCastTime - h.CurrentCastTime:F1} s left");
					}

					continue;
				}

				var act = sheet?.GetRowOrDefault(id);
				var target = Svc.Objects.SearchById(h.CastTargetObjectId);
				var text = $"cast {act?.Name.ToString() ?? "?"} #{id} by {h.Name.TextValue}"
					+ $"{(AreaCastHelperIds.Contains(h.GameObjectId) ? " (untargetable)" : string.Empty)} at {target?.Name.TextValue ?? "?"}"
					+ $" ({(listedArea ? "area list" : string.Empty)}{(listedArea && listedTank ? ", " : string.Empty)}{(listedTank ? "tankbuster list" : string.Empty)})"
					+ $" {h.TotalCastTime - h.CurrentCastTime:F1} s left";
				if (act is { } a)
				{
					text += $", type {a.CastType} range {a.Range} effect {a.EffectRange} width {a.XAxisModifier}"
						+ $", caster {h.DistanceToPlayer():F1} y from you";
					// Only side-effect-free reads here: the worth check and the large-cast check record
					// what they decide, and the trace must not make decisions the flags did not make.
					if (listedArea)
					{
						text += $", reaches you {AreaCastCanReachPlayer(h, a)}, reaches the party {AreaCastReachesParty(h, a)}, interruptible {h.IsCastInterruptible}"
							+ $", rated {(OtherConfiguration.HostileCastingAreaPotential.TryGetValue(id, out var share) ? share.ToString("P0") + " unmitigated" : "no")}"
							+ $", last landing reached you {(AreaCastReachedPlayer.TryGetValue(id, out var reachedLast) ? reachedLast.ToString() : "not seen")}"
							+ (AreaCastReachedOthers.ContainsKey(id) ? " but two others" : string.Empty);
					}
				}

				parts.Add(text);
			}
		}
		catch (Exception ex)
		{
			parts.Add($"scan failed: {ex.Message}");
		}

		parts.Add($"area hit reaches you {AreaHitReachesPlayer}");
		parts.Add($"single hit reaches you {SingleHitReachesPlayer}");

		if (TankPullOnPlayer)
		{
			parts.Add($"pull on you: at least {Service.Config.AutoDefenseNumber} enemies within reach attacking you");
		}

		if (UnhealedUnderAttack)
		{
			var due = TankbusterForecast.NextOnPlayerIn;
			parts.Add("no healer alive, an enemy attacks you: mitigation that is back before the next tankbuster"
				+ (float.IsPositiveInfinity(due) ? " (none due)" : $" (due in {due:F1} s)"));
		}

		if (BMRNextRaidwideIn is > 0f and < float.MaxValue)
		{
			parts.Add($"BMR raidwide in {BMRNextRaidwideIn:F1} s (window {Service.Config.BMRRaidwideMitWindow:F1},"
				+ $" {BMRActiveModuleName ?? "no module"} by {BMRNextRaidwideSource}, hits you {BMRRaidwideHitsPlayer?.ToString() ?? "unknown"})");
		}

		if (BMRNextTankbusterIn is > 0f and < float.MaxValue)
		{
			parts.Add($"BMR tankbuster in {BMRNextTankbusterIn:F1} s (window {Service.Config.BMRTankbusterMitWindow:F1}), party tank {PartyTank?.Name.TextValue ?? "none"}"
				+ $", hits you {BMRTankbusterHitsPlayer?.ToString() ?? "unknown"}"
				+ BMRTankbusterNamesOthers());
		}

		if (IsTankbusterVfxOnPlayer())
		{
			parts.Add("tankbuster marker on you");
		}

		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			if (party[i] is { } member && TankbusterHelp.AimedHitCallsForDefence(member, out var aimed))
			{
				parts.Add(aimed);
			}

			if (party[i] is { IsDead: false } exposed && TankbusterHelp.OnlyProtectionHelps(exposed))
			{
				parts.Add($"no heal reaches {exposed.Name.TextValue}, who is attacked and about to fall");
			}
		}

		return string.Join(" | ", parts);
	}

	/// <summary>
	/// Whether the announced area hit takes at least what a large shield absorbs, under the mitigation that stands when it
	/// lands. False for a hit never measured (concept 08, "Gestreckt wird vor kleinen Treffern, gestapelt vor großen").
	/// </summary>
	internal static bool AnnouncedHitIsLarge => AnnouncedAreaShare >= LargeShieldShare;
}
