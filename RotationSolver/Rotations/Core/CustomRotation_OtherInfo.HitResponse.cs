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
	/// <summary>Whether RSR wants a heal now, by ability or spell, on one member or on the party.</summary>
	private protected static bool HealWanted => (DataCenter.MergedStatus
		& (AutoStatus.HealAreaAbility | AutoStatus.HealAreaSpell | AutoStatus.HealSingleAbility | AutoStatus.HealSingleSpell)) != 0;

	/// <summary>
	/// How many more hits of a learned series on the party the player would still take - a series running, or one an enemy
	/// cast announces within the next GCD; 0 when none. Counted the way Liturgy of the Bell counts its triggers
	/// (<see cref="HitSeries"/>: within its 20 s, one hit a second, the player and another member), and read by every
	/// healer whose big tool gains from each hit of a series (concept 08, "Glockenspiel", A468).
	/// </summary>
	public static int HitSeriesHitsLeft => HitSeries.TriggersLeft();

	/// <summary>
	/// Whether the party is to take an area hit within <paramref name="seconds"/>: one is announced, a learned series still
	/// hits, or BossModReborn predicts a raidwide. Without its module only what is already on screen is known. Detection
	/// only; the consumer decides what it keeps for the hit.
	/// </summary>
	/// <param name="seconds">How far ahead a prediction counts.</param>
	private protected static bool AreaHitExpectedWithin(float seconds)
		=> DataCenter.AreaHitAnnounced || HitSeriesHitsLeft > 0 || BMRRaidwideWithin(seconds);

	/// <summary>How many living enemies within the player's job range attack this member, those RSR may not attack included.</summary>
	/// <param name="member">The member.</param>
	private protected static int EnemiesAttacking(IBattleChara member)
	{
		var striking = 0;
		foreach (var hostile in DataCenter.LivingEnemies)
		{
			if (hostile != null && hostile.TargetObjectId == member.GameObjectId && hostile.DistanceToPlayer() <= DataCenter.JobRange)
			{
				striking++;
			}
		}

		return striking;
	}

	/// <summary>
	/// Whether one of the party's burst buffs on the player or debuffs on the target (<see cref="Buffs"/>) runs now and is
	/// gone by the end of <paramref name="gcdCount"/> further GCDs. What does not run does not count.
	/// </summary>
	/// <param name="gcdCount">The GCDs after the running one.</param>
	private protected static bool PartyBuffEndsWithinGcd(uint gcdCount)
	{
		StatusList();
		foreach (var buff in Buffs)
		{
			var bearer = buff.Type == StatusType.Buff ? Player : HostileTarget;
			if (bearer != null && bearer.HasStatus(false, buff.Ids) && bearer.WillStatusEndGCD(gcdCount, 0, false, buff.Ids))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether a tool limited to multihit party stacks may go now: a multihit stack marker, or - each under its own switch -
	/// a learned series still hitting (<see cref="HitSeriesHitsLeft"/>) whose damage still to come would take the party
	/// under the area ability threshold (concept 08, "Die Menge der Serie", under its own setting), or an announced area hit that reaches the
	/// player and would put an unprotected member in danger (concept 08, A349, A468).
	/// </summary>
	/// <param name="alsoSeries">Also into a learned series.</param>
	/// <param name="alsoDanger">Also before a dangerous area hit.</param>
	/// <returns>True when the limited tool may go.</returns>
	protected static bool MultiHitAhead(bool alsoSeries, bool alsoDanger)
		=> IsCastingMultiHit || (alsoSeries && HitSeriesHitsLeft > 0 && HitSeries.CallsForPartyHeal(out _))
			|| (alsoDanger && AreaHitOnMe && AreaDefenseDanger(out _));

	/// <summary>
	/// True when a status ends before a predicted BossModReborn event no further away than its duration, and a press
	/// now still arrives in time: refresh it now. False while a small listed cast is the predicted raidwide and the
	/// reserve would be spent (noted). Always false when BossModReborn is inactive or UseBmrTimeline is off.
	/// </summary>
	/// <param name="predictedIn">One of the BMR*In values: seconds until the predicted event.</param>
	/// <param name="statusDuration">The status's own duration, in seconds.</param>
	/// <param name="statusFromSelf">Whether the status is read on the player rather than the target.</param>
	/// <param name="target">Null for a self status, the enemy for a debuff.</param>
	/// <param name="action">
	/// The action this refresh would spend, when the caller can name it. Read by the hold below: an
	/// action with a charge to spare, or with its next charge back before the predicted event, is not
	/// held, because the reserve A9 protects is not at risk. Troubadour, Tactician and Shield Samba pass
	/// theirs and have one charge, so their reserve is always real. Radiant Aegis has two from level 88
	/// ("Enhanced Radiant Aegis [480]: Maximum Charges: 2") and is not passed: the option's own text has
	/// it wait for the bigger hit instead of being spent on the small one.
	/// </param>
	/// <param name="statusIDs">The status or statuses whose remaining time decides the refresh.</param>
	public static bool BMRShouldRefreshBefore(float predictedIn, float statusDuration, bool statusFromSelf, IBattleChara? target, IBaseAction? action, params StatusID[] statusIDs)
	{
		if (!Service.Config.UseBmrTimeline || !BMRActive || predictedIn > statusDuration
			|| !DataCenter.PressReachesBeforeSnapshot(predictedIn))
		{
			return false;
		}

		var chara = statusFromSelf ? Player : target;
		if (chara == null || !chara.WillStatusEnd(predictedIn, statusFromSelf, statusIDs))
		{
			return false;
		}

		// BossModReborn answers when, never how hard. Two area hits in a row, a small one and then a big one: the prediction
		// of the small one has the barrier eaten or the debuff run out before the big one lands. The size is known for a cast
		// on screen, and the prediction that appeared as it began means it, so the refresh waits for the next one
		// (concept 08, "Proaktive Minderung bei laufendem kleinem Cast"). A tankbuster's prediction never waits.
		//
		// Not held where the reserve survives: a charge remains after spending, or the next one returns before the predicted
		// hit. That counts from the moment of spending - with a charge recharging its remaining time, with none a full recast;
		// the remaining time of a ready single-charge action reads 0 only because nothing recharges yet.
		var reserveSurvivesSpending = action != null
			&& (action.Cooldown.CurrentCharges > 1
				|| (action.Cooldown.IsCoolingDown
					? action.Cooldown.RecastTimeRemainOneCharge
					: action.Cooldown.RecastTimeOneChargeRaw) <= predictedIn);

		if (Service.Config.HoldProactiveMitigationForSmallCast && !reserveSurvivesSpending && DataCenter.IsBmrRaidwide(predictedIn)
			&& DataCenter.BmrRaidwideIsSmallListedCast(out var share, out var held))
		{
			DataCenter.NoteProactiveMitigationHeld(share, held);
			return false;
		}

		return true;
	}

	/// <summary>
	/// As above, for callers that do not name the action they would spend.
	/// </summary>
	public static bool BMRShouldRefreshBefore(float predictedIn, float statusDuration, bool statusFromSelf, IBattleChara? target, params StatusID[] statusIDs)
	{
		return BMRShouldRefreshBefore(predictedIn, statusDuration, statusFromSelf, target, null, statusIDs);
	}

	/// <summary>
	/// As above, for an action that declares on itself which statuses already do its job on the player
	/// (<see cref="ActionSetting.StatusProvide"/>), and whether only its own count
	/// (<see cref="ActionSetting.StatusFromSelf"/>). The proactive refresh then asks the same question
	/// as the action's own status check, so the two cannot drift apart.
	/// </summary>
	/// <remarks>
	/// Written for Troubadour, Tactician and Shield Samba, each of which "cannot be stacked" with the
	/// other two. The game replaces a standing one with the new one whoever cast it (measured, A592), so casting ours while another player's still covers the predicted hit
	/// gains nothing for that hit and spends the cooldown the next one needed. Their reactive path
	/// always checked the whole family; the proactive one checked only the player's own status.
	/// </remarks>
	/// <param name="predictedIn">One of the BMR*In values: seconds until the predicted event.</param>
	/// <param name="action">The action the refresh would spend; also read by the hold above.</param>
	public static bool BMRShouldRefreshBefore(float predictedIn, IBaseAction action)
	{
		var statuses = action.Setting.StatusProvide;
		if (statuses == null || statuses.Length == 0)
		{
			return false;
		}

		var fromSelf = action.Setting.StatusFromSelf;
		return BMRShouldRefreshBefore(predictedIn, DefensiveValues.DurationOf(action.ID), fromSelf, fromSelf ? null : Player, action, statuses);
	}

	/// <summary>
	/// The duration of Reprisal's debuff at the player's synced level, from the game - the figure Addle and Feint share
	/// with it today (<see cref="MitigationDebuffDurationOf"/>).
	/// </summary>
	/// <remarks>
	/// The Enhanced traits extend the three debuffs and change nothing else - not the reduction, which stays at each
	/// debuff's base figure whatever the level (action 7535 states 10% for Reprisal and leaves only the duration blank,
	/// which is how the game data marks a trait-modified figure). The duration comes from
	/// <see cref="DefensiveValues.DurationOf"/>, which reads the trait and the tooltip at the synced level (A338).
	/// </remarks>
	protected static float MitigationDebuffDuration => MitigationDebuffDurationOf(StatusHelper.ReprisalStatus);

	/// <summary>
	/// The duration at the player's synced level of the enemy mitigation debuff the given statuses belong to: the
	/// action that lays them (<see cref="DefensiveValues.MitigatingStatusesByActionId"/>) and its duration from the game
	/// (<see cref="DefensiveValues.DurationOf"/>). Where the game answers nothing below the trait's level, the trait's
	/// figure - a duration taken too long has a refresh come early, one of zero would hold Reprisal for a raidwide it
	/// already covers.
	/// </summary>
	/// <param name="statusIDs">The statuses of one debuff: Addle's, Feint's or Reprisal's.</param>
	/// <returns>The duration in seconds; zero when no action lays any of them.</returns>
	protected static float MitigationDebuffDurationOf(params StatusID[] statusIDs)
	{
		foreach (var (actionId, statuses) in DefensiveValues.MitigatingStatusesByActionId)
		{
			foreach (var statusId in statusIDs)
			{
				if (Array.IndexOf(statuses, (uint)statusId) < 0)
				{
					continue;
				}

				return EffectDurationOfAction(actionId);
			}
		}

		return 0f;
	}

	/// <summary>
	/// Returns how many seconds an action's defensive effect lasts, by the action itself or else by its trait; 0 when
	/// neither is known.
	/// </summary>
	private protected static float EffectDurationOfAction(uint actionId)
	{
		var seconds = DefensiveValues.DurationOf(actionId);
		return seconds > 0f
			? seconds
			: DefensiveValues.TraitDurationByActionId.TryGetValue(actionId, out var trait) ? trait.Seconds : 0f;
	}

	/// <summary>
	/// Whether an enemy mitigation debuff (Addle/Feint/Reprisal) is due for a proactive refresh: either
	/// BMR predicts damage landing after the debuff would have expired, or enough hostiles are in range
	/// to keep it up without a prediction to time it against, since trash pulls usually have no active
	/// BMR module at all. Both branches look at the target's status from any source, so a debuff another
	/// party member already applied is not overwritten.
	/// </summary>
	protected static bool ShouldSustainMitigationDebuff(params StatusID[] statusIDs)
	{
		return BMRShouldRefreshBefore(BMRDamageIn, MitigationDebuffDurationOf(statusIDs), false, HostileTarget, statusIDs)
			|| (NumberOfHostilesInRange >= Service.Config.MitigationSustainHostileCount
				&& (HostileTarget?.WillStatusEndGCD(StatusRefreshGcdCountOf(statusIDs), 0, false, statusIDs) ?? false));
	}

	/// <summary>
	/// Concept 02, "Ansturm der Tanks im Kampf" (A954): whether a tank's dash may go for damage - only at a boss, where
	/// no pack follows before it dies; in a dungeon or an alliance raid the charge is kept for the way to the next
	/// pack. Asked only behind the option that allows the damage use, off by default: the charge is kept for the way to
	/// a pack.
	/// </summary>
	protected static bool DashDamageTarget => HostileTarget is { } target && target.IsBossFromIcon();

	/// <summary>
	/// Lays the enemy mitigation debuff ahead of predicted damage or holds it up on a pack
	/// (<see cref="ShouldSustainMitigationDebuff"/>, which counts the target's debuff from any source), by the statuses
	/// the action itself declares. False otherwise; the plain use is the caller's next question, because a rotation may
	/// hold the two back for different reasons (concept 03, "C2").
	/// </summary>
	/// <param name="debuff">Addle, Feint or Reprisal.</param>
	protected static bool SustainMitigationDebuff(IBaseAction debuff, out IAction? act, bool skipAoeCheck = false)
	{
		act = null;
		return debuff.Setting.TargetStatusProvide is { Length: > 0 } statuses
			&& ShouldSustainMitigationDebuff(statuses)
			&& debuff.CanUse(out act, skipStatusProvideCheck: true, skipAoeCheck: skipAoeCheck);
	}

	/// <summary>
	/// Addle for every job that has it, in the defense branches (concept 02, "Identisch in allen vier"; the Blue Mage too,
	/// concept 01, A943): ahead of predicted damage or held up on a pack (<see cref="SustainMitigationDebuff"/>),
	/// otherwise whenever the branch opened and the target lacks it.
	/// </summary>
	protected bool UseAddle(out IAction? act)
	{
		return SustainMitigationDebuff(AddlePvE, out act) || AddlePvE.CanUse(out act);
	}

	/// <summary>
	/// Feint for the melee jobs, in the defense branches (concept 02, "Identisch in allen sechs"), as
	/// <see cref="UseAddle"/>.
	/// </summary>
	protected bool UseFeint(out IAction? act)
	{
		return SustainMitigationDebuff(FeintPvE, out act) || FeintPvE.CanUse(out act);
	}

	/// <summary>
	/// Reprisal for the tanks, in the defense branches (concept 02, "Identisch in allen vier"), as
	/// <see cref="UseAddle"/>; on a single enemy as well.
	/// </summary>
	protected bool UseReprisal(out IAction? act)
	{
		return SustainMitigationDebuff(ReprisalPvE, out act, skipAoeCheck: true) || ReprisalPvE.CanUse(out act, skipAoeCheck: true);
	}

	/// <summary>
	/// Lays a mitigation on the party again ahead of a predicted hit that outlasts the standing one
	/// (<see cref="BMRShouldRefreshBefore(float, IBaseAction)"/>): Troubadour, Tactician, Shield Samba (concept 02,
	/// "Identisch in allen drei"). False otherwise; the plain use is the caller's next question.
	/// </summary>
	/// <param name="hitIn">Seconds until the predicted hit, one of the BMR*In values.</param>
	protected static bool RefreshBeforeHit(IBaseAction mitigation, float hitIn, out IAction? act)
	{
		act = null;
		return BMRShouldRefreshBefore(hitIn, mitigation) && mitigation.CanUse(out act, skipStatusProvideCheck: true);
	}

	/// <summary>
	/// The horizon the action laying these statuses names in its own setting, "Number of GCDs before the DOT/Status
	/// effect is reapplied" - the test CanUse makes when its status check is not skipped. The count branch above skips
	/// it for the prediction branch's sake and asked a copy of the default instead, so a changed setting did not reach
	/// it (A340). Without a rotation that lays them, the default of a fresh action configuration.
	/// </summary>
	private static uint StatusRefreshGcdCountOf(StatusID[] statusIDs)
	{
		var actions = DataCenter.CurrentRotation?.AllBaseActions;
		if (actions != null)
		{
			foreach (var action in actions)
			{
				var provided = action.Setting.TargetStatusProvide;
				if (provided == null)
				{
					continue;
				}

				foreach (var status in provided)
				{
					if (Array.IndexOf(statusIDs, status) >= 0)
					{
						return action.Config.StatusRefreshGcdCount;
					}
				}
			}
		}

		return new ActionConfig().StatusRefreshGcdCount;
	}

	// How long before the pull a melee presses its dash: The Balance's Viper opener (Slither at -0.5 s) and upstream's
	// Thunderclap. No game figure gives a dash's delay before the character moves (A347).
	private const float PullDashLead = 0.5f;

	/// <summary>
	/// The melee's dash at the end of a countdown: in its last <see cref="PullDashLead"/> seconds, when the target - an
	/// enemy - stands beyond the range of <paramref name="reach"/>, the job's opening weaponskill. So the first weaponskill
	/// lands at the pull instead of after the walk there; in range, no charge and no animation lock is spent. Governed by
	/// "Dash to the target at the end of the countdown when out of melee range" (concept 03, A347).
	/// </summary>
	/// <param name="remainTime">Seconds left on the countdown.</param>
	/// <param name="dash">The job's target dash.</param>
	/// <param name="reach">An opening weaponskill whose range is melee range.</param>
	/// <param name="act">The dash.</param>
	/// <returns>True when the dash goes out.</returns>
	protected static bool PullGapCloser(float remainTime, IBaseAction dash, IBaseAction reach, out IAction? act)
	{
		act = null;
		return Service.Config.PullGapCloser && PullDash(remainTime, dash, reach, out act);
	}

	/// <summary>
	/// The dash of <see cref="PullGapCloser"/> without its setting, for a rotation whose own opener option asks for it
	/// (concept 02, "Ansturm der Tanks im Kampf", A1295).
	/// </summary>
	private protected static bool PullDash(float remainTime, IBaseAction dash, IBaseAction reach, out IAction? act)
	{
		act = null;
		if (remainTime > PullDashLead
			|| Svc.Targets.Target is not IBattleChara target || !target.IsHostile()
			|| target.DistanceToPlayer() <= reach.Info.Range)
		{
			return false;
		}

		// A dash that may also go to a party member picks the focus target first; it has to land on the enemy.
		return dash.CanUse(out act, targetFilter: static t => t.GameObjectId == Svc.Targets.Target?.GameObjectId)
			&& dash.Target.Target?.GameObjectId == target.GameObjectId;
	}

	/// <summary>
	/// Whether a damage area laid now would hold its enemies: around <paramref name="centre"/> - or the player, where none
	/// is given - at least one enemy has been inside the area's radius throughout the last GCD, and no fewer are inside it
	/// now than, of those still alive, were inside at its start (<see cref="HostileMovement.AreaHolds"/>). Enemies moving
	/// about inside it, a swap at its edge and a death leave it open; a pack moving on closes it, and so do an enemy not
	/// yet in combat in the area or within a tank's reach and a group picked up within that GCD - a tank stopping for the
	/// next group. For every class with damage areas: only once the movement after a wall-to-wall pull stops, with enemies
	/// moving inside an area, swaps in a big pull, deaths and the tank's stop to pick up the next group read as such
	/// (concept 03, A350-A353).
	/// </summary>
	/// <param name="area">The action that lays the area; its radius is the game's effect range.</param>
	/// <param name="centre">Where the area is laid: the target of an area laid around it, none for one at the player's feet.</param>
	/// <returns>True when the enemies stay in the area.</returns>
	protected static bool DamageAreaSettled(IBaseAction area, IBattleChara? centre = null)
	{
		return DamageAreaSettled((centre ?? Player)?.Position, area.Info.EffectRange);
	}

	internal static bool DamageAreaSettled(Vector3? centre, float radius)
	{
		return centre is { } at && HostileMovement.AreaHolds(at, radius, DataCenter.AllHostileTargets);
	}

	/// <summary>
	/// Whether an attack that carries the player onto <paramref name="target"/> may go out: the target stands closer than
	/// "Only use damaging gap closers within this distance" and within <paramref name="rotationLimit"/>, a rotation's own
	/// limit for that attack - or the player asked for the move: a move-forward command, the countdown, or this very
	/// action queued by him (his press, intercepted, or a /rotation command). The setting's text covers every gap closer
	/// that deals damage; the leaps typed <see cref="SpecialActionType.HostileMovingAttack"/> take the regular targeting,
	/// which does not read it (A358). A rotation switch the player turns on to leap regardless of distance is checked by
	/// its rotation, not here.
	/// </summary>
	/// <param name="target">Where the attack lands.</param>
	/// <param name="rotationLimit">The rotation's own limit for this attack, if it has one.</param>
	/// <param name="pressed">The attack itself, for a check that also runs when the player queued it.</param>
	/// <returns>True when the leap does not take the player further than he allows.</returns>
	public static bool GapCloserAllowed(IBattleChara? target, float rotationLimit = float.MaxValue, ActionID pressed = default)
	{
		// Not the intercepting state: it lasts a few seconds after any press the player makes, a heal included, and
		// would open every leap in that time.
		if (DataCenter.MergedStatus.HasFlag(AutoStatus.MoveForward) || Service.CountDownTime > 0
			|| (pressed != default && DataCenter.CommandNextAction?.ID == (uint)pressed))
		{
			return true;
		}

		// Within the distance, the bound included: set to 0, a leap onto a target the player already touches is only
		// damage (concept 03, "Abstand für Sprungangriffe"; it never went before, as no distance is below 0, A528).
		var distance = target?.DistanceToPlayer() ?? float.MaxValue;
		return distance <= Service.Config.DistanceForMoving2 && distance <= rotationLimit;
	}

	/// <summary>What the last resort question answers for one target (concept 07, "Der letzte Ausweg").</summary>
	internal enum LastResortChoice : byte
	{
		/// <summary>Nothing is missing for the next damage no heal GCD can still answer: the last resort waits.</summary>
		None,

		/// <summary>Something is missing, and the cheaper heal does not cover it: the last resort goes.</summary>
		LastResort,

		/// <summary>Something is missing, and the cheaper heal covers it: the cheaper heal goes now, in its place.</summary>
		Cheaper,
	}

	/// <summary>
	/// The last resort <paramref name="lastResort"/> for <paramref name="target"/>, or the job's cheaper instant heal
	/// <paramref name="cheaper"/> in its place where its measured heal covers what is missing - Tetragrammaton for
	/// Benediction, Lustrate for Excogitation, Druochole for Taurochole, Celestial Intersection for the last charge of
	/// Essential Dignity. Concept 07, "Nicht das Mittel erster Wahl" and "Die günstigere Sofortheilung je Heiler" (A1040,
	/// A1045): the last resort is not the first choice where a cheaper heal covers the need.
	/// </summary>
	internal static LastResortChoice ChooseLastResort(IBaseAction lastResort, IBattleChara? target, IBaseAction cheaper,
		bool cheaperUsedUp)
	{
		if (target == null)
		{
			return LastResortChoice.None;
		}

		var shortfall = target.LastResortShortfall(lastResort);
		if (shortfall <= 0f)
		{
			return LastResortChoice.None;
		}

		return target.CoveredBy(lastResort, shortfall, CheaperHealCover(cheaper, target, cheaperUsedUp))
			? LastResortChoice.Cheaper
			: LastResortChoice.LastResort;
	}

	/// <summary>
	/// The last resort on the figure only healing defeats that misses most, while the healing the figures receive does not
	/// finish them before the end of their cast (concept 07, "Heilziele außerhalb der Gruppe", A1640). Asked behind the
	/// member it is kept for.
	/// </summary>
	internal static bool LastResortOnFigure(IBaseAction lastResort, out IAction? act)
	{
		act = null;
		return HealToDefeat.Behind && lastResort.CanUse(out act, usedUp: true, targetFilter: HealToDefeat.IsNeediest);
	}

	/// <summary>
	/// The share of <paramref name="target"/>'s maximum HP <paramref name="cheaper"/> restores if it can go to him now: its
	/// smallest heal measured in this area (<see cref="DataCenter.GetObservedHealPerCast"/>); zero when it cannot go to him
	/// or has not been measured, which leaves the last resort as before. A barrier it lays besides is not counted: the
	/// cover is underestimated, never overestimated.
	/// </summary>
	private static float CheaperHealCover(IBaseAction cheaper, IBattleChara target, bool usedUp)
	{
		if (target.MaxHp == 0 || !cheaper.CanUse(out _, usedUp: usedUp)
			|| cheaper.Target.Target?.GameObjectId != target.GameObjectId)
		{
			return 0f;
		}

		return DataCenter.GetObservedHealPerCast(cheaper.ID) / target.MaxHp;
	}
}
