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
	/// True while no spell with a cast time can start and none is instant: the player moves without the movement lock,
	/// BossMod moves him or cancels casts, a knockback runs, no-casting is commanded, or the job's shortest cast meets
	/// BossMod's cast limit, a status that damages actions, a danger, an avoidable hit or the walking forecast.
	/// </summary>
	[Description("Cast start blocked")]
	public static bool CastStartBlocked => !HasSwift
		&& (ActionBasicInfo.CastStartBlockedNow(false) || ActionBasicInfo.NoCastFitsNow());

	/// <summary>
	/// The enemy you attack (concept 03, "Der Gegner, den du angreifst", A1334): your target in the game where that is an
	/// enemy, else the living enemy the rotation last acted on. With a party member selected, or healed under "Hard target
	/// for all actions", the game's target is that member while the rotation keeps attacking; asking it for the boss, its
	/// time to kill or your debuff kept the burst shut. Null before the first enemy.
	/// </summary>
	[Description("Attacked target")]
	protected static IBattleChara? AttackTarget
	{
		get
		{
			var selected = CurrentTarget;
			var attacked = HostileTarget;
			if (selected != null && (selected.GameObjectId == attacked?.GameObjectId || selected.IsEnemy()))
			{
				return selected;
			}

			return attacked is { IsDead: false } ? attacked : null;
		}
	}

	/// <summary>
	/// A damage window is open: a raid buff another member was seen to set in this fight lies on the player, or one that
	/// raises the damage an enemy takes lies on the enemy you attack, or the player is under a tincture (Medicated). An ability
	/// charge spent there hits harder by the buff; whether keeping one for it pays is each job's question - for the machinist
	/// it costs more than it adds (concept 03, "K3", A1078; concept 01, "MCH", A1336). The player's own raid buff and the bard's songs do not count.
	/// </summary>
	[Description("Damage window open")]
	public static bool DamageWindowOpen => StatusHelper.PlayerHasStatus(true, StatusID.Medicated)
		|| GroupBurstWatch.ActiveOn(Player, AttackTarget);

	/// <summary>
	/// Whether a melee job's ranged attack should wait because the player is closing on his target: reaching the range of
	/// the combo starter in t seconds, waiting pays while t &lt; GCD * (1 - ranged potency / starter potency) - the whole
	/// sequence shifts by t and loses t / GCD of a melee GCD at the end, while the first GCD lands as a melee hit instead of
	/// the ranged one. Potencies from the tooltips, what each puts on the gauge counted at the potency of
	/// <paramref name="spender"/> per point (A1440); standing, stepping aside or moving away the ranged attack goes as before
	/// (concept 03, "C4", A605).
	/// </summary>
	/// <param name="starter">The job's melee combo starter.</param>
	/// <param name="ranged">The job's ranged attack.</param>
	/// <param name="spender">The single-target action that spends the gauge both of them fill, if the job has one.</param>
	protected static bool MeleeWorthWaitingFor(IBaseAction starter, IBaseAction ranged, IBaseAction? spender = null)
	{
		if (AttackTarget is not { } target || !target.IsAttackable())
		{
			return false;
		}

		var gap = target.DistanceToPlayer() - starter.TargetInfo.Range;
		var speed = DataCenter.ClosingSpeed(target);
		if (gap <= 0f || speed <= 0f
			|| !ActionTooltip.TryStatedPotency(starter.Info.AdjustedID, out var meleePotency)
			|| !ActionTooltip.TryStatedPotency(ranged.Info.AdjustedID, out var rangedPotency))
		{
			return false;
		}

		if (spender is { EnoughLevel: true })
		{
			var perPoint = ActionTooltip.PotencyPerGaugePoint(spender.Info.AdjustedID);
			meleePotency += perPoint * ActionTooltip.GaugeGain(starter.Info.AdjustedID);
			rangedPotency += perPoint * ActionTooltip.GaugeGain(ranged.Info.AdjustedID);
		}

		if (meleePotency <= rangedPotency)
		{
			return false;
		}

		return gap / speed < DataCenter.DefaultGCDTotal * (1f - (rangedPotency / meleePotency));
	}

	/// <summary>
	/// Whether the filler heal ("Use GCD heals when there's nothing else to do") would heal now: the party's forecast
	/// minimum lies under its line. A damage over time put on again before it is due yields to it - safety before
	/// damage (concept 03, "Ein DoT vor seiner Zeit"); read by <see cref="DotWorthWhileCastBlocked"/>.
	/// </summary>
	internal static bool FillerHealDue
		=> Service.Config.HealWhenNothingTodo && DataCenter.ForecastMinHp(false) < Service.Config.HealWhenNothingTodoBelow;

	/// <summary>
	/// Whether a damage over time on <paramref name="target"/> is worth putting on again before it is due, because no spell
	/// with a cast time can start (<see cref="CastStartBlocked"/>) and the GCD would otherwise stay empty. With R seconds left
	/// of its duration D it pushes the next refresh back by D - R and so saves the share (D - R) / D of a later filler, and
	/// its own hit comes on top, for the MP of a whole GCD. It goes while that share is at least the share the healer has spent of the MP one Lucid
	/// Dreaming gives back: with a full bar always, once more than that is gone never (A1450, A1482). It yields while the filler
	/// heal would heal, which only runs when no attack does (concept 03, "Ein DoT vor seiner Zeit").
	/// </summary>
	/// <param name="dot">The damage over time, with its <see cref="ActionSetting.Dot"/> duration and target statuses.</param>
	/// <param name="target">The enemy it would go on.</param>
	protected static bool DotWorthWhileCastBlocked(IBaseAction dot, IBattleChara? target)
	{
		if (Player is not { MaxMp: > 0 } player || !EarlyDotGains(dot, target, out var gain))
		{
			return false;
		}

		return gain >= (player.MaxMp - player.CurrentMp) / (float)(player.MaxMp - LucidRefillsFrom(player.MaxMp));
	}

	// One potency of Lucid Dreaming's tooltip is ten MP: 55 a tick there, 550 measured in 27 logs (750 with the 200 of
	// natural regeneration).
	private const float MpPerPotency = 10f;

	private static float _lucidRefill;

	/// <summary>
	/// The MP from which one Lucid Dreaming fills the bar again, never above the player's line for it: over it MP are to
	/// spare for what heals and raises do not need (concept 18, "Wiederbelebung, Verbrauchsgüter, MP", A1482). Without a
	/// readable tooltip the line itself, and the empty bar where that says nothing.
	/// </summary>
	private protected static float LucidRefillsFrom(uint maxMp)
	{
		if (_lucidRefill <= 0f && ActionTooltip.TryStatedDamageOverTime((uint)ActionID.LucidDreamingPvE, out var tick, out var seconds))
		{
			_lucidRefill = tick * MpPerPotency * seconds * 1000f / DotTickTracker.TickMs;
		}

		var line = Math.Min(Service.Config.LucidDreamingMpThreshold, maxMp - _lucidRefill);
		return line < maxMp ? Math.Max(0f, line) : 0f;
	}

	/// <summary>
	/// Whether a damage over time put on again before it is due, while no spell with a cast time can start, deals more than
	/// <paramref name="instant"/>, the attack that needs no cast: the share of <paramref name="filler"/> it saves against
	/// the potency the instant states (the scholar's Biolysis against Ruin II, concept 03, "Ein DoT vor seiner Zeit", A1450).
	/// </summary>
	private protected static bool EarlyDotBeatsInstant(IBaseAction dot, IBaseAction filler, IBaseAction instant, IBattleChara? target)
		=> EarlyDotGains(dot, target, out var gain)
			&& ActionTooltip.TryStatedPotency(filler.Info.AdjustedID, out var fillerPotency)
			&& ActionTooltip.TryStatedPotency(instant.Info.AdjustedID, out var instantPotency)
			&& gain * fillerPotency > instantPotency;

	/// <summary>
	/// Returns whether renewing a damage over time before it is due gains anything while no cast can start, and the
	/// share of a filler gained (0..1): the share of its duration, and for one that also hits its own hit. False when a filler heal is due, the target is missing or it dies before
	/// the running effect ends.
	/// </summary>
	private static bool EarlyDotGains(IBaseAction dot, IBattleChara? target, out float gain)
	{
		gain = 0f;
		var setting = dot.Setting;
		if (!CastStartBlocked || FillerHealDue || target == null || setting.Dot is not { Duration: > 0 } effect || setting.TargetStatusProvide == null)
		{
			return false;
		}

		var left = target.StatusTime(setting.StatusFromSelf, setting.TargetStatusProvide);
		var ttk = target.GetTTK();
		// On a target that falls before the running one ends there is no refresh to save.
		if (left >= effect.Duration || (!float.IsNaN(ttk) && ttk <= left))
		{
			return false;
		}

		// What a refresh saves is the filler less the hit of the refresh it spares.
		var filler = effect.FillerPotency?.Invoke() ?? 0f;
		var hit = filler > 0f ? Math.Min(1f, (effect.HitPotency?.Invoke() ?? 0f) / filler) : 0f;
		gain = hit + ((1f - hit) * (1f - (left / effect.Duration)));
		return true;
	}

	/// <summary>
	/// <see cref="PartyMembersAverHP"/> carried forward to the moment a heal begun now would land, each member at the
	/// health he is heading for - what a healing threshold on the party's average reads, as "Heal ahead of incoming
	/// damage" states for every healing threshold. With that setting off it equals <see cref="PartyMembersAverHP"/>
	/// (A358).
	/// </summary>
	/// <param name="instant">An off-GCD heal, which looks ahead only as far as the current animation lock.</param>
	/// <returns>The forecast average health ratio.</returns>
	public static float PartyMembersForecastAverHP(bool instant = false)
	{
		DataCenter.ComputeForecastAreaStats(instant, out var avgHp, out _, out _, out _);
		return avgHp;
	}

	/// <summary>
	/// Surveys the stun state of the hostiles an area action would actually hit.
	/// </summary>
	/// <param name="radius">
	/// The action's effect radius, not the job's attack range: a caster reaches 25 yalms while Holy
	/// covers 8, and measuring over the wider set would count enemies the cast never touches.
	/// </param>
	/// <param name="allStunned">True when every hostile inside the radius is currently stunned.</param>
	/// <param name="headroom">
	/// True when at least one of them could be stunned once more (<see cref="StunWatch.CanStillBeStunned"/>), whether
	/// or not it is stunned now: a stun put into a running one spends an application all the same. The game shows the
	/// halving of repeated stuns as no status, so the end of the chain is what the fight has shown (A272, A1267).
	/// </param>
	/// <returns>How many hostiles were inside the radius. Zero means neither flag says anything.</returns>
	protected static int SurveyStuns(float radius, out bool allStunned, out bool headroom)
		=> SurveyStuns(radius, out _, out allStunned, out headroom);

	/// <summary>
	/// As <see cref="SurveyStuns(float, out bool, out bool)"/>, and additionally reports how many of
	/// the hostiles inside the radius are stunned.
	/// </summary>
	/// <param name="stunnedCount">
	/// How many are stunned, a stun that has hit and not landed yet included. The count is what separates an area stun from a single-target
	/// one: Holy stops everything within its radius, while Low Blow, Shield Bash and Leg Sweep stop
	/// exactly one enemy while the rest of a pull keeps hitting. A rule that reacts to "the damage
	/// stream is interrupted" has to read the share, not the presence, of stunned enemies.
	/// </param>
	/// <param name="radius">How far around the player hostiles are counted, in yalms.</param>
	/// <param name="allStunned">Whether every hostile inside the radius is stunned or immune.</param>
	/// <param name="headroom">
	/// Whether anything inside the radius could still be stunned. Without it there is nothing to
	/// stretch and nothing to save, so a hold rule has no reason to fire.
	/// </param>
	protected static int SurveyStuns(float radius, out int stunnedCount, out bool allStunned,
		out bool headroom)
	{
		var tally = new StunTally();
		var inRange = SurveyHostiles(radius, ref tally);
		allStunned = inRange > 0 && tally.Stunned == inRange;
		stunnedCount = tally.Stunned;
		headroom = tally.Headroom;
		return inRange;
	}

	/// <summary>One question asked of each hostile inside the radius of <see cref="SurveyHostiles{T}"/>.</summary>
	private interface IHostileTally
	{
		/// <summary>Takes one hostile inside the surveyed radius into the tally.</summary>
		void Count(IBattleChara hostile);
	}

	/// <summary>
	/// The walk the area surveys share (concept 24, A825): every hostile within <paramref name="radius"/> of the player is
	/// counted and handed to <paramref name="tally"/>. A struct tally keeps it free of closures and allocation.
	/// </summary>
	/// <returns>How many hostiles were inside the radius.</returns>
	private static int SurveyHostiles<T>(float radius, ref T tally) where T : struct, IHostileTally
	{
		var hostiles = DataCenter.AllHostileTargets;
		if (hostiles == null)
		{
			return 0;
		}

		var inRange = 0;
		for (int i = 0, n = hostiles.Count; i < n; i++)
		{
			var hostile = hostiles[i];
			if (hostile == null || hostile.DistanceToPlayer() > radius)
			{
				continue;
			}

			inRange++;
			tally.Count(hostile);
		}

		return inRange;
	}

	/// <summary>
	/// How many hostiles inside <paramref name="radius"/> stand stunned now, without the stuns still on their way that
	/// <see cref="SurveyStuns(float, out bool, out bool)"/> counts: those enemies still strike.
	/// </summary>
	/// <param name="radius">How far around the player hostiles are counted, in yalms.</param>
	/// <param name="landed">How many of them are stunned.</param>
	/// <returns>How many hostiles were inside the radius.</returns>
	private protected static int SurveyLandedStuns(float radius, out int landed)
	{
		var tally = new LandedStunTally();
		var inRange = SurveyHostiles(radius, ref tally);
		landed = tally.Landed;
		return inRange;
	}

	/// <summary>Counts how many hostiles in the surveyed radius carry a stun, from any source.</summary>
	private struct LandedStunTally : IHostileTally
	{
		public int Landed;

		/// <summary>Adds one when the hostile carries a stun from any source.</summary>
		public void Count(IBattleChara hostile)
		{
			if (hostile.HasStatus(false, StatusHelper.StunStatus))
			{
				Landed++;
			}
		}
	}

	/// <summary>
	/// Counts the hostiles in the surveyed radius that are stunned or about to be, and notes whether any of them can
	/// still be stunned.
	/// </summary>
	private struct StunTally : IHostileTally
	{
		public int Stunned;
		public bool Headroom;

		/// <summary>
		/// Counts the hostile when it is stunned or a stun that has hit is about to land, and notes whether it can
		/// still be stunned.
		/// </summary>
		public void Count(IBattleChara hostile)
		{
			// Any source counts: a stun applied by the tank protects just as well as our own.
			// One that has hit and not landed yet counts as well: the enemy stops 2 to 3 s later (StunWatch, A1286).
			if (hostile.HasStatus(false, StatusHelper.StunStatus) || StunWatch.StunLeft(hostile) > 0f)
			{
				Stunned++;
			}

			Headroom |= StunWatch.CanStillBeStunned(hostile);
		}
	}

	/// <summary>
	/// Adds up the damage output in percent of the hostiles in the surveyed radius, 100 for an enemy that is not
	/// weakened.
	/// </summary>
	private struct OutputTally : IHostileTally
	{
		public int Output;

		public void Count(IBattleChara hostile) => Output += HostileOutputPercent(hostile);
	}

	/// <summary>
	/// Counts how many hostiles in the surveyed radius carry one of the given statuses, from any source.
	/// </summary>
	private struct StatusTally(StatusID[] statuses) : IHostileTally
	{
		public int Carrying;

		/// <summary>Adds one when the hostile carries one of the given statuses from any source.</summary>
		public void Count(IBattleChara hostile)
		{
			// Any source counts, as with stuns: what matters is the state of the enemy, not who put it there.
			if (hostile.HasStatus(false, statuses))
			{
				Carrying++;
			}
		}
	}

	// Carries the status until the stun would land, and lives long enough to be stunned after it: until the status ends, the
	// stuns it still takes and the GCD in which they pay for the wait (concept 08, "Wozu die Aussetzbedingungen da sind").
	private struct OutlivingTally(StatusID[] statuses, float outlasts, float fullStun) : IHostileTally
	{
		public int Carrying;

		/// <summary>
		/// Counts the hostile when it carries the status past the given time and lives long enough after it for the
		/// stuns it still takes and one more GCD. An enemy whose time to kill is unknown does not count.
		/// </summary>
		public void Count(IBattleChara hostile)
		{
			if (hostile.HasStatus(false, statuses) && !hostile.WillStatusEnd(outlasts, false, statuses)
				// No answer yet (NaN) does not count: the stun now is worth more than one that may come too late.
				&& hostile.GetCorrectedTTK() > hostile.StatusTime(false, statuses) + StunWatch.StunSecondsLeft(hostile, fullStun)
					+ DataCenter.DefaultGCDTotal)
			{
				Carrying++;
			}
		}
	}

	/// <summary>
	/// As <see cref="SurveyHostileStatus"/>, counting only the enemies that carry the status until
	/// <paramref name="outlasts"/> seconds from now and outlive it by the stuns they still take,
	/// <paramref name="fullStun"/> seconds the first.
	/// </summary>
	private protected static int SurveyStunnableAfter(float radius, StatusID[] statuses, float outlasts, float fullStun, out int carrying)
	{
		var tally = new OutlivingTally(statuses, outlasts, fullStun);
		var inRange = SurveyHostiles(radius, ref tally);
		carrying = tally.Carrying;
		return inRange;
	}

	/// <summary>
	/// How much longer a slowed enemy takes between attacks. Arm's Length (7548) afflicts
	/// "Slow +20%", and the sign is the point: the delay grows, the hit does not shrink.
	/// </summary>
	/// <remarks>
	/// Read from the action's effect text in the game, the English sheet evaluated like the tooltip, as the trait
	/// durations are (A340). A text that cannot be read answers 0: the slow then leaves an enemy's output whole, the
	/// larger figure, which releases the one ceiling that reads it rather than holding Holy on a guess.
	/// </remarks>
	private static float SlowDelayIncrease => _slowDelayIncrease ??= StatedSlow(ActionID.ArmsLengthPvE);

	private static float? _slowDelayIncrease;

	/// <summary>
	/// How long Arm's Length's Slow lasts on an enemy that struck: the second duration its effect text states, after the
	/// one of the knockback guard. A text that cannot be read answers the guard's duration.
	/// </summary>
	private static float ArmsLengthSlowSeconds => _armsLengthSlowSeconds
		??= ActionTooltip.TrySecondStatedDuration((uint)ActionID.ArmsLengthPvE, out var seconds)
			? seconds
			: DefensiveValues.DurationOf((uint)ActionID.ArmsLengthPvE);

	private static float? _armsLengthSlowSeconds;

	/// <summary>
	/// Returns the slow an action's tooltip states as a share (0..1); 0 when the text cannot be read.
	/// </summary>
	private static float StatedSlow(ActionID action)
	{
		if (ActionTooltip.TryStated((uint)action, StatedSlowPercent, out var percent))
		{
			return percent / 100f;
		}

		return 0f;
	}

	/// <summary>
	/// What share of its damage output a hostile still has, in percent, given the throttles on it.
	/// </summary>
	/// <remarks>
	/// The generalisation of a head count. A rule that asks "is this pull still worth an area cast"
	/// is really asking about output, and a throttled enemy has not left the fight - it contributes
	/// less. Counting heads answers that only in the special case where every throttle is all or
	/// nothing.
	/// <para>
	/// Every factor is quoted from the action's own effect text in ActionId.resx, and they multiply,
	/// as <see cref="GetCurrentMitigationPercent"/> already has them do: Slow +20% (Arm's Length,
	/// 7548), Reprisal 10% (7535), Feint 10%
	/// physical (7549), Addle 5% physical (7560), Dismantle 10% (2887).
	/// </para>
	/// <para>
	/// The physical column is the one taken, without the magical/physical heuristic
	/// <see cref="GetCurrentMitigationPercent"/> uses for a single imminent hit. The question here is
	/// a standing pull's continuous stream, and that stream is auto-attacks - which is also why the
	/// slow belongs in the product at all: it raises auto-attack delay, so it thins exactly the
	/// damage this measures.
	/// </para>
	/// <para>
	/// Reprisal carries one figure at every level: its Enhanced trait extends the debuff from 10s to
	/// 15s and leaves the 10% alone. An earlier version of this method split it by level into 10%
	/// and 15%, which was wrong, and the level it read now serves only
	/// <see cref="MitigationDebuffDuration"/>, where the trait does change the answer.
	/// </para>
	/// </remarks>
	/// <param name="hostile">The enemy to weigh.</param>
	/// <returns>100 for an untouched enemy, less for a throttled one; 0 if there is no enemy.</returns>
	protected static int HostileOutputPercent(IBattleChara hostile)
	{
		if (hostile == null)
		{
			return 0;
		}

		var factor = 1.0f;

		if (hostile.HasStatus(false, StatusHelper.SlowStatus))
		{
			// Slow is the one entry here that is not a damage reduction, so it cannot be multiplied
			// in like one. The effect text of Arm's Length (7548) reads "Slow +20%" - a *longer*
			// delay between the enemy's attacks, not a smaller hit. Twenty percent more time per
			// attack leaves 1/1.20 of the attacks in the same span, so the stream runs at 83% of its
			// rate and not at 80%. The other four below reduce the damage of each hit outright and
			// do multiply in directly.
			factor *= 1f / (1f + SlowDelayIncrease);
		}

		// The physical column of each effect text, through the generated figures (A340).
		if (hostile.HasStatus(false, StatusHelper.ReprisalStatus))
		{
			factor *= 1f - DefensiveValues.For((uint)ActionID.ReprisalPvE).EnemyPhysical;
		}

		if (hostile.HasStatus(false, StatusID.Feint))
		{
			factor *= 1f - DefensiveValues.For((uint)ActionID.FeintPvE).EnemyPhysical;
		}

		if (hostile.HasStatus(false, StatusID.Addle))
		{
			factor *= 1f - DefensiveValues.For((uint)ActionID.AddlePvE).EnemyPhysical;
		}

		if (hostile.HasStatus(false, StatusID.Dismantled))
		{
			factor *= 1f - DefensiveValues.For((uint)ActionID.DismantlePvE).EnemyPhysical;
		}

		return (int)Math.Round(factor * 100f);
	}

	/// <summary>
	/// Counts the hostiles within <paramref name="radius"/> and sums what output they still have.
	/// </summary>
	/// <remarks>
	/// The measure an area rule wants: <c>AoeCount</c> enemies at full output is what a threshold of
	/// <c>AoeCount * 100</c> expresses, and throttled enemies move the sum without being struck from
	/// the count. Three enemies with one slowed come to 283; four with two come to 366.
	/// </remarks>
	/// <param name="radius">The radius to measure over, in yalms.</param>
	/// <param name="output">Summed output in percent across the hostiles inside the radius.</param>
	/// <returns>How many hostiles were inside the radius. Zero means the sum says nothing.</returns>
	protected static int SurveyHostileOutput(float radius, out int output)
	{
		var tally = new OutputTally();
		var inRange = SurveyHostiles(radius, ref tally);
		output = tally.Output;
		return inRange;
	}

	/// <summary>
	/// Counts the hostiles within <paramref name="radius"/> and how many of them carry any of
	/// <paramref name="statuses"/>.
	/// </summary>
	/// <remarks>
	/// The plain counterpart to <see cref="SurveyStuns(float, out int, out bool, out bool)"/>, which
	/// carries stun-specific reasoning (resistance, headroom) that no other effect needs. Written for
	/// the question "is the incoming damage stream being throttled": a share of slowed enemies
	/// answers it the same way a share of stunned ones does, only weaker and for longer.
	/// </remarks>
	/// <param name="radius">The radius to measure over, in yalms.</param>
	/// <param name="statuses">The status group to look for; any one of them counts.</param>
	/// <param name="carrying">How many hostiles inside the radius carry one.</param>
	/// <returns>How many hostiles were inside the radius. Zero means the count says nothing.</returns>
	protected static int SurveyHostileStatus(float radius, StatusID[] statuses, out int carrying)
	{
		var tally = new StatusTally(statuses);
		var inRange = SurveyHostiles(radius, ref tally);
		carrying = tally.Carrying;
		return inRange;
	}

	/// <summary>
	/// Whether the area hit behind the area-defence flag reaches the player himself. The flag asks
	/// whether the party is hit, for party mitigations; an action that protects only the player asks
	/// this as well (concept 13).
	/// </summary>
	public static bool AreaHitOnMe => DataCenter.AreaHitReachesPlayer;
}
