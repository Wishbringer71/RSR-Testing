using RotationSolver.Rotations.Limited.Beastmaster;
using RotationSolver.Rotations.Limited.BlueMage;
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
	/// Whether a member who takes healing lacks HP. The party figures count one under a strong heal-lowering status as full,
	/// because an area heal brings him nothing; a single heal may still (concept 07, "Heilung, die nur geschwächt ankommt", A1672).
	/// </summary>
	private static bool AnyMemberToHeal()
	{
		foreach (var member in PartyMembers)
		{
			if (member != null && member.IsValid() && member.GameObjectId != 0
				&& GetPartyMemberHPRatio(member) is > 0f and < 1f && !member.HealingDoesNothing())
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Drops a command for <paramref name="actionId"/> (its row id or the id it is adjusted to); whether there was one. A
	/// ground-target circle the player cancels takes with it the command RSR made from the same intercepted press, which
	/// RSR would otherwise place itself (concept 03, "Zielkreis von Hand: RSR drückt nicht dazwischen", A1204).
	/// </summary>
	internal static bool RemoveCommandAction(uint actionId)
	{
		lock (_nextActsLock)
		{
			for (var i = 0; i < NextActs.Count; i++)
			{
				var act = NextActs[i].Act;
				if (act.ID == actionId || act.AdjustedID == actionId)
				{
					NextActs.RemoveAt(i);
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>Whether a command for this action still waits in the queue and its time has not run out.</summary>
	internal static bool IsCommanded(IAction action)
	{
		lock (_nextActsLock)
		{
			foreach (var next in NextActs)
			{
				if (next.Act.ID == action.ID && next.DeadTime >= DateTime.UtcNow)
				{
					return true;
				}
			}

			return false;
		}
	}

	// A779: the length of the last combat and the territory it was fought in, so a rotation can tell whether the pull
	// before this one here reached a later burst (set by ActionUpdater when combat ends).
	internal static float LastPullSeconds { get; set; }

	internal static uint LastPullTerritoryId { get; set; }

	// A1033 (concept 03, "Ein Kampf, der vor dem Laden begann"): RSR counts combat time from the first frame it sees
	// combat. Loaded in the middle of a fight, that is the moment of loading, not the pull - so a rule asking "early in
	// the fight" would take the middle of it for the opener. Set from the edge into combat to the edge out of it.
	private static bool _combatFrameSeen;

	/// <summary>
	/// True through a fight whose start RSR did not see: on at the first frame RSR counted combat time, or against an enemy
	/// that was fighting and hurt when first seen. The combat time counts from the load or that first sight.
	/// <c>CombatElapsedLess</c> answers no while it holds.
	/// </summary>
	internal static bool CombatStartUnknown { get; private set; }

	/// <summary>
	/// The combat status was on at the plugin's load with no enemy fighting the party: the rest of a status, not a fight.
	/// The start is the first moment an enemy fights the party (A1451).
	/// </summary>
	internal static bool CombatStartPending { get; private set; }

	/// <summary>Whether a living enemy fights the party, read from the game's own objects and enemy list.</summary>
	private static bool AnyEnemyFightsParty()
	{
		foreach (var obj in Svc.Objects)
		{
			if (obj is IBattleChara { IsDead: false } enemy && enemy.IsEnemy() && enemy.IsEngagedWithParty())
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Tracks how the fight began, once per frame after the combat state is read, and returns the tick its time counts
	/// from. A fight already running on the first frame seen has an unknown start; combat on that frame without an enemy
	/// fighting the party stays pending until one does. Otherwise the start is the player's combat status or, where sooner,
	/// the moment the enemy the party fights was seen to begin (<see cref="FightStart"/>), asked until one is found. All is
	/// cleared when combat ends.
	/// </summary>
	/// <param name="starts">Whether the combat status came on in this frame.</param>
	/// <param name="ends">Whether it went out in this frame.</param>
	/// <param name="now">The tick of this frame.</param>
	/// <param name="start">The tick the combat time counts from so far.</param>
	internal static long CombatFrame(bool starts, bool ends, long now, long start)
	{
		if (starts)
		{
			start = now;
			CombatStartUnknown = !_combatFrameSeen && AnyEnemyFightsParty();
			CombatStartPending = !_combatFrameSeen && !CombatStartUnknown;
			_enemyStartAsked = _combatFrameSeen;
		}
		else if (ends)
		{
			CombatStartUnknown = CombatStartPending = CombatJoinedLate = _enemyStartAsked = false;
		}
		else if (CombatStartPending)
		{
			// The combat time stays at zero until an enemy fights the party (A1451).
			start = now;
			CombatStartPending = !AnyEnemyFightsParty();
		}

		if (_enemyStartAsked && FightStart.TryFind(out var began, out var known))
		{
			_enemyStartAsked = false;
			var late = (float)TimeSpan.FromMilliseconds(start - began).TotalSeconds;
			CombatStartUnknown = !known;
			CombatJoinedLate = !known || late > DefaultGCDTotal;
			if (CombatJoinedLate)
			{
				DefenseTrace.Line($"combat joined late: an enemy fighting the party was seen fighting {late:F1} s before your combat status"
					+ (known ? string.Empty : ", already hurt - the start is not known, so no rule takes this for the opener"));
			}

			start = Math.Min(start, began);
		}

		_combatFrameSeen = true;
		return start;
	}

	private static bool _enemyStartAsked;

	/// <summary>
	/// True through a fight the player entered more than a GCD after it began, or whose start is unknown: raised in the middle
	/// of it, or joining one under way. The first burst seen in it is not the pull's.
	/// </summary>
	internal static bool CombatJoinedLate { get; private set; }

	/// <summary>
	/// The party's living tank: with two of them the one in tank stance, who holds the pack, otherwise the first; null if
	/// there is none (concept 02, "Lagen: kein Tank, zwei Tanks, NPC-Tank", A1618).
	/// </summary>
	public static IBattleChara? PartyTank
	{
		get
		{
			IBattleChara? first = null;
			foreach (var member in PartyMembers)
			{
				if (!member.IsJobCategory(JobRole.Tank) || member.IsDead)
				{
					continue;
				}

				if (member.HasStatus(false, StatusHelper.TankStanceStatus))
				{
					return member;
				}

				first ??= member;
			}

			return first;
		}
	}

	/// <summary>
	/// Whether <see cref="AllHostileTargets"/> and the other target lists were built in this frame: while RSR is on or an
	/// automatic start is set (<c>MajorUpdater</c>), or a service asked for them (<see cref="AskForHostileList"/>). Off, the lists keep the objects of the last frame they were built in,
	/// and those are not valid any more (concept 03, "Dritte Invariante"). A rotation service that reads them asks this
	/// first (A576).
	/// </summary>
	public static bool HostileListLive { get; internal set; }

	private static bool _hostileListAsked;

	/// <summary>
	/// A rotation service has something to do that reads the hostile lists: with RSR and its automatic start off they are
	/// built for it too, from the next frame on, as often as with the automatic start alone. Asked again in each frame it
	/// still needs them; turns nothing else on (concept 03, "Vierte Invariante", A1444).
	/// </summary>
	internal static void AskForHostileList()
	{
		_hostileListAsked = true;
	}

	/// <summary>Whether a service asked since the last call. Main update.</summary>
	internal static bool TakeHostileListAsk()
	{
		var asked = _hostileListAsked;
		_hostileListAsked = false;
		return asked;
	}

	/// <summary>
	/// The most cast time left on any untargetable enemy-side figure, whatever it casts, in seconds - zero when none
	/// casts. Rebuilt with <see cref="AreaCasters"/>; read by the tankbuster marker watch, which waits for every enemy
	/// cast that runs while a marker stands, the helpers' included (A334).
	/// </summary>
	internal static float LongestHelperCastRemaining { get; set; }

	/// <summary>
	/// Whether an untargetable enemy casting this action is read as an enemy: the action is on the area,
	/// tankbuster or knockback list, or the tankbuster table has measured it. The list itself is the evidence of
	/// hostility - an id is there only once it hit the party, or by the shipped list (A277, A303).
	/// </summary>
	internal static bool IsListedHostileCast(uint actionId)
		=> OtherConfiguration.HostileCastingArea.Contains(actionId)
			|| OtherConfiguration.HostileCastingTank.Contains(actionId)
			|| OtherConfiguration.HostileCastingKnockback.Contains(actionId)
			|| TankbusterForecast.IsLearned(actionId);

	/// <summary>
	/// Whether <paramref name="h"/> counts as an enemy for the cast recognition: targetable and hostile, or an
	/// untargetable enemy casting a listed action (<see cref="IsListedHostileCast"/>; the area list since A277, the
	/// tankbuster and knockback lists and the measured tankbusters since A303).
	/// </summary>
	/// <param name="h">The caster.</param>
	/// <returns>True for an enemy whose area cast is read.</returns>
	internal static bool IsAreaCastEnemy(IBattleChara h) => h.IsEnemy() || AreaCastHelperIds.Contains(h.GameObjectId);

	/// <summary>
	/// Whom each enemy last struck, and when, from the effect handler. The provoke delay ends at the latest with an enemy's first hit on
	/// the party member it turned to (A500).
	/// </summary>
	internal static readonly ConcurrentDictionary<ulong, (ulong Target, DateTime At)> LastStrikeByEnemy = new();

	/// <summary>How far each enemy's auto-attack reaches, from the action it last swung with (concept 18, "Tarnung: Zufallsverzögerungen").</summary>
	internal static readonly ConcurrentDictionary<ulong, float> SwingReachByEnemy = new();

	// The plain attack most enemies swing with, for one that has not swung yet (row 870 "attack" of the action sheet).
	private const uint PlainEnemyAttack = 870;

	/// <summary>
	/// Whether the enemy can strike this member from where both stand: hitbox to hitbox within the reach of its
	/// auto-attack, as seen this fight or the plain one of the action sheet, or while it casts at him.
	/// </summary>
	internal static bool CanStrike(IBattleChara enemy, IBattleChara member)
	{
		if (enemy.IsCasting && enemy.CastTargetObjectId == member.GameObjectId)
		{
			return true;
		}

		var reach = SwingReachByEnemy.TryGetValue(enemy.GameObjectId, out var seen) ? seen
			: Service.GetSheet<Action>().GetRowOrDefault(PlainEnemyAttack)?.Range ?? 0f;
		return HorizontalDistance(enemy.Position, member.Position) - enemy.HitboxRadius - member.HitboxRadius <= reach;
	}

	/// <summary>
	/// The dead another player is casting a raise on right now, by object id: the caster whose raise lands
	/// first and when it lands. Rebuilt each target update (<c>TargetUpdater.UpdateCastsByOthers</c>, A293).
	/// <see cref="TargetFilter.GetDeath"/> leaves them out, and the player's own raise on such a body is broken
	/// off when the other lands first (<c>CancelCastUpdater</c>, A294).
	/// </summary>
	internal static Dictionary<ulong, (string Caster, DateTime LandsAt)> RaisedByOthers { get; set; } = [];

	/// <summary>
	/// Yalms per second by which the distance between the player and <paramref name="target"/> shrinks, from this read and
	/// the last one; 0 on a new target or after more than a GCD without a read, negative while it grows (concept 03, "C4",
	/// A605).
	/// </summary>
	internal static float ClosingSpeed(IBattleChara target)
	{
		var now = DateTime.UtcNow;
		var distance = target.DistanceToPlayer();
		var since = (float)(now - _closingLastRead).TotalSeconds;
		if (target.GameObjectId != _closingTargetId || since > DefaultGCDTotal)
		{
			_closingTargetId = target.GameObjectId;
			_closingSpeed = 0f;
		}
		else if (since > 0f)
		{
			_closingSpeed = (_closingLastDistance - distance) / since;
		}

		_closingLastDistance = distance;
		_closingLastRead = now;
		return _closingSpeed;
	}

	/// <summary>
	/// Whether an enemy with a boss icon (<see cref="ObjectHelper.IsBossFromIcon"/>) is alive and fighting. One reading for
	/// the Crucible's items and the deep dungeon's pomanders (A625).
	/// </summary>
	internal static bool BossInCombat
	{
		get
		{
			foreach (var hostile in AllHostileTargets)
			{
				if (hostile != null && !hostile.IsDead && hostile.InCombat() && hostile.IsBossFromIcon())
				{
					return true;
				}
			}

			return false;
		}
	}

	private static bool _packTTKKnown;

	/// <summary>
	/// No tank and no healer of the party is alive beside the player: nobody holds the enemies off him and nobody heals
	/// him but himself. A blue mage beside him counts in the role of his Aetheric Mimicry (concept 03, "Zielart ohne Tank
	/// und Heiler", A525, A526).
	/// </summary>
	public static bool NoTankNoHealerBeside => !AnyLiving(JobRole.Tank, true) && !AnyLiving(JobRole.Healer, true);

	/// <summary>
	/// Concept 03, "Zielart ohne Tank und Heiler" (A525, A526, A541): the job the precept names and none beside him who
	/// holds or heals. The enemy to attack first is then the one <see cref="EnemyDanger.Compare"/> puts first - danger per
	/// second against the time until it falls, the fewest HP while nothing is measured. A line whenever that turns.
	/// </summary>
	internal static bool DangerFirstAlone
	{
		get
		{
			var holds = (CurrentRotation is BeastmasterRotation or BlueMageRotation) && NoTankNoHealerBeside;
			if (holds != _dangerFirstAlone)
			{
				_dangerFirstAlone = holds;
				DefenseTrace.Line(holds
					? "targeting: the most dangerous per HP first - no tank and no healer alive beside you"
					: "targeting: your setting again");
			}

			return holds;
		}
	}

	/// <summary>When the player last died, in milliseconds of <see cref="Environment.TickCount64"/>; 0 before the first death.</summary>
	internal static long LastOwnDeathTick { get; set; }

	// A blue mage counts in the role of his Aetheric Mimicry through IsJobCategory (A526, A559).
	/// <summary>
	/// True while a living party member has the role, the player left out when asked. With healing and raising of party
	/// NPCs turned off, living NPC companions of that role count too. A blue mage counts in the role of his Aetheric
	/// Mimicry.
	/// </summary>
	private static bool AnyLiving(JobRole role, bool excludeSelf)
	{
		var playerId = Player.Object?.GameObjectId ?? 0;
		foreach (var member in PartyMembers)
		{
			if (member != null && !member.IsDead && !(excludeSelf && member.GameObjectId == playerId) && member.IsJobCategory(role))
			{
				return true;
			}
		}

		// "Heal and raise party NPCs" says whether the player heals his companions, not whether their healer heals him or
		// their tank holds the enemy: with it off they are no party members here, and still at his side (A1661).
		if (!FriendlyPartyNpcHealRaiseEnabled)
		{
			foreach (var figure in AllTargets)
			{
				if (figure != null && !figure.IsDead && figure.IsJobCategory(role) && figure.IsNpcPartyMember())
				{
					return true;
				}
			}
		}

		return false;
	}

	/// <summary>
	/// No healer is alive and an enemy attacks the player, with "Without a living healer, spend your defence to stay
	/// alive longer" on: the single-target defence stands open for it (<c>StateUpdater.ShouldAddDefenseSingle</c>,
	/// A361). Unless a tankbuster on him opens it as well (<see cref="TankbusterOnPlayerOpensDefence"/>), a mitigation on the player
	/// goes only once it is back before the next tankbuster on him (<see cref="TankbusterForecast.NextOnPlayerIn"/>).
	/// </summary>
	public static bool UnhealedUnderAttack { get; set; }

	/// <summary>
	/// An enemy's effect packet dealt damage to the player in this fight, auto-attacks included (A818): what "attacks
	/// him" needs beyond holding him as its target - a training dummy holds him and never hits. Cleared at each fight's
	/// start and end (ActionUpdater).
	/// </summary>
	public static bool EnemyHitPlayerThisFight { get; set; }

	// A tankbuster marker on a tank of the party, or a cast at him from the tankbuster list or the measured table.
	// A method group, not a lambda: the compiler checks a lambda in a static initializer against the initialization order,
	// and PartyMembers is set in another part file; the body runs only when called, after the type initializer (concept 24).
	private static readonly FrameCached<bool> _knownTankbusterAtATank = new(KnownTankbusterAtATank);

	/// <summary>
	/// True when a tankbuster is known to be aimed at a living tank of the party, the player included: by marker, by a
	/// listed or measured cast at him, or by a BossModReborn prediction that names him.
	/// </summary>
	private static bool KnownTankbusterAtATank()
	{
		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member != null && !member.IsDead && member.IsJobCategory(JobRole.Tank) && IsTankbusterAimedAt(member))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// A tankbuster, or the player, opens the single-target defence this frame: his command, a listed tankbuster cast
	/// at him, BossModReborn's imminent one, or for a tank a known tankbuster aimed at either tank. What the defence
	/// spends then is for that hit; the pull rule and an attack on an unhealed player are the other sources. Asked for what
	/// helps whoever is hit, a debuff on the enemy.
	/// </summary>
	/// <remarks>
	/// Known, not the unlisted reading "an enemy casting at the one it attacks" that also opens a tank's defence: that
	/// matches every uninterruptible trash cast in a pull, and here it lifted the pull's hold on the big mitigation and
	/// the hold for the next tankbuster without a healer, so the old 60 s / 30 s stagger came back with the first such
	/// cast (A395).
	/// </remarks>
	internal static bool TankbusterOpensDefence =>
		CommandStatus.HasFlag(AutoStatus.DefenseSingle) || IsHostileCastingTankBusterAtMe || BMRTankbusterImminent
		|| (Role == JobRole.Tank && _knownTankbusterAtATank.Value);

	private static readonly FrameCached<bool> _knownTankbusterAtPlayer = new(KnownTankbusterAtPlayer);

	/// <summary>
	/// True when a tankbuster is known to be aimed at the player: by marker, by a listed or measured cast, or by a
	/// BossModReborn prediction that names him.
	/// </summary>
	private static bool KnownTankbusterAtPlayer() => Player.Object is { } player && IsTankbusterAimedAt(player);

	/// <summary>
	/// As <see cref="TankbusterOpensDefence"/>, for what protects the player alone: one on the other tank does not count. It
	/// released the player's own big mitigation in his pull for a hit it does nothing about (concept 09, "Die Abwehr im
	/// Pull", A1780).
	/// </summary>
	internal static bool TankbusterOnPlayerOpensDefence =>
		CommandStatus.HasFlag(AutoStatus.DefenseSingle) || IsHostileCastingTankBusterAtMe || BMRTankbusterReachesPlayer
		|| (Role == JobRole.Tank && _knownTankbusterAtPlayer.Value);

	/// <summary>
	/// Is someone alive who could raise, in the set the current raise settings draw targets from?
	///
	/// Two callers ask this with opposite intent, which is why the player is a parameter rather
	/// than a fixed rule. A Phoenix Down asks "can nobody do this properly" and must count the
	/// player, because a living raiser uses their spell instead of an item. The only-healer hard
	/// cast modes ask "is there anyone else", and there the player is the one deciding.
	///
	/// The reference set follows <see cref="Configs.RaiseType"/>, because that is what decides
	/// where a corpse may come from. Under the alliance modes the other alliances are real parties
	/// with their own raisers: while one of them is alive the raise is theirs to take. AllOutOfDuty
	/// raises the alliance too and counts it the same way. Strangers in the open world stay out - they
	/// are not a raise reserve, and counting them would suppress raising almost always; since upstream
	/// 7.5.7.5 they are kept apart from <see cref="AllianceMembers"/>, which before held them under
	/// that mode and was left out for it (A332).
	/// </summary>
	/// <param name="excludeSelf">Skip the player, for callers asking whether anyone *else* can.</param>
	public static bool AnyLivingRaiser(bool excludeSelf)
	{
		return AnyLivingRaiser(excludeSelf, healersOnly: false);
	}

	/// <summary>
	/// Whether anyone is with the player whom he could raise, dead or alive: another party member, or someone "Who to raise"
	/// adds. Alone nothing is kept for a raise, neither Swiftcast nor mana (concept 11, "Zustand von Spontaneität", A1629).
	/// Strangers outside duties are not counted, only allowed for: they come and go.
	/// </summary>
	internal static bool SomeoneToRaise => PartyMembers.Count > 1
		|| Service.Config.RaiseType == RaiseType.AllOutOfDuty
		|| (Service.Config.RaiseType is RaiseType.PartyAndAllianceSupports or RaiseType.PartyAndAllianceHealers or RaiseType.All
			&& AllianceMembers.Count > 0);

	/// <summary>
	/// True when someone alive in the party could raise; with a raise setting that includes the alliance, also someone
	/// there. healersOnly counts healer jobs alone, otherwise Summoner, Arcanist and Red Mage as well. MP and cooldowns are not
	/// checked.
	/// </summary>
	/// <param name="excludeSelf">Skip the player, for callers asking whether anyone *else* can.</param>
	/// <param name="healersOnly">
	/// Count only the healer jobs, leaving Summoner and Red Mage out.
	/// The two "only healer" hard cast modes ask for this, because their option text does: "Raise
	/// while Swiftcast is on cooldown and other <i>healers</i> are dead". The wider question - can
	/// anybody raise - would hold the hard cast back on the strength of a living Summoner, that is
	/// on an assumption about what another player is going to do. The option text binds: those
	/// modes wait for healers and for nobody else.
	/// The feather keeps the wide set, because its option text is the opposite one and says
	/// raiser: a Phoenix Down goes out when nobody left can raise at all.
	/// The level check applies either way - a healer below <see cref="RaiseLevel"/> has no raise to
	/// wait for.
	/// </param>
	public static bool AnyLivingRaiser(bool excludeSelf, bool healersOnly)
	{
		if (HasLivingRaiser(PartyMembers, excludeSelf, healersOnly))
		{
			return true;
		}

		return Service.Config.RaiseType is RaiseType.PartyAndAllianceSupports
				or RaiseType.PartyAndAllianceHealers
				or RaiseType.All
				or RaiseType.AllOutOfDuty
			&& HasLivingRaiser(AllianceMembers, excludeSelf, healersOnly);
	}

	/// <summary>
	/// Whether the player's job raises: his rotation names a raise (<see cref="CustomRotation.RaiseAction"/>) and he has its
	/// level. Not a list of jobs: it left out the blue mage, who raises in any role with Angel Whisper in his set (concept 11,
	/// "Die Bezugsmenge: wer gilt als lebender Rezzer", A1825).
	/// </summary>
	/// <param name="ready">Only a raise that can go now: leaves out Angel Whisper while it recharges. A raise on the GCD alone
	/// is always ready.</param>
	internal static bool PlayerRaisesByJob(bool ready)
		=> CurrentRotation is CustomRotation { RaiseAction: { EnoughLevel: true } raise }
			&& !(ready && !raise.Info.IsGeneralGCD && raise.Cooldown.IsCoolingDown);

	/// <summary>
	/// Whether a phantom job or an action of the duty gives the player a raise, whatever his job (concept 11, "Die
	/// Phönixfeder", A1789).
	/// </summary>
	/// <param name="ready">
	/// Only a raise that can go now: leaves out Variant Raise while it recharges, and Variant Raise II, whose uses are
	/// limited and not read.
	/// </param>
	internal static bool PlayerRaisesByDuty(bool ready)
		=> DutyRotation.ChemistLevel >= 3
			|| DutyRotation.WhiteMageLevel >= 4
			|| (StatusHelper.PlayerHasStatus(false, StatusID.VariantRaiseSet) && !(ready && ActionID.VariantRaisePvE.IsCoolingDown()))
			// Criterion dungeons: every member carries it, whatever the job.
			|| (!ready && Array.IndexOf(DutyActions, (uint)ActionID.VariantRaiseIiPvE) >= 0);

	/// <summary>
	/// True when the list holds a living healer, or without healersOnly a Summoner, Arcanist or Red Mage, whose level
	/// has the raise. excludeSelf leaves out the player. False for a missing list.
	/// </summary>
	private static bool HasLivingRaiser(IEnumerable<IBattleChara>? members, bool excludeSelf, bool healersOnly)
	{
		if (members == null)
		{
			return false;
		}

		foreach (var member in members)
		{
			if (member == null || member.IsDead)
			{
				continue;
			}

			if (excludeSelf && member.IsPlayer())
			{
				continue;
			}

			if (member.IsJobCategory(JobRole.Healer)
				|| (!healersOnly && member.IsJobs(ECommons.ExcelServices.Job.SMN, ECommons.ExcelServices.Job.ACN)))
			{
				if (member.Level >= RaiseLevel)
				{
					return true;
				}

				continue;
			}

			if (!healersOnly && member.IsJobs(ECommons.ExcelServices.Job.RDM) && member.Level >= VerraiseLevel)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Returns the level at which a healer or Summoner learns their raise, read from the action sheet and kept; Red
	/// Mage's Verraise has a level of its own. Applied to the player and other members alike, so that a raiser below it
	/// does not count.
	/// </summary>
	private static byte RaiseLevel => _raiseLevel ??= LevelOf(ActionID.RaisePvE);

	/// <inheritdoc cref="RaiseLevel"/>
	private static byte VerraiseLevel => _verraiseLevel ??= LevelOf(ActionID.VerraisePvE);

	private static byte? _raiseLevel;

	/// <summary>
	/// Whether the tank's interrupt takes this cast: it can be interrupted
	/// (<see cref="ObjectHelper.CanInterrupt"/>, which includes "Interrupt enemy casts"), and Interject is learned at the
	/// player's level and off cooldown. Every other threatening cast is Low Blow's (concept 08, "Entscheidung").
	/// </summary>
	internal static bool InterjectTakes(IBattleChara enemy)
		=> enemy.CanInterrupt()
			&& (ECommons.GameHelpers.Player.Object?.Level ?? 0) >= InterjectLevel
			&& !ActionID.InterjectPvE.IsCoolingDown();

	/// <inheritdoc cref="RaiseLevel"/>
	private static byte InterjectLevel => _interjectLevel ??= LevelOf(ActionID.InterjectPvE);

	private static byte? _interjectLevel;

	private static byte? _verraiseLevel;

	// The level an action is learned at, from the action sheet (Raise 12, Verraise 64 today). The healers' raises all
	// share Raise's level; a sheet that cannot be read answers 1, so the level check then lets every member count, the
	// state before this check (A340).
	internal static byte LevelOf(ActionID action)
		=> Service.GetSheet<Lumina.Excel.Sheets.Action>().TryGetRow((uint)action, out var row) && row.ClassJobLevel > 0
			? row.ClassJobLevel
			: (byte)1;

	private static float _lastGcdTotal;

	/// <summary>
	/// The frame: one more on every run of <c>MajorUpdater.OnUpdate</c>, also one the minimum update interval skips.
	/// A reading of the figures is kept while it stays the same (concept 24).
	/// </summary>
	internal static long Frame { get; private set; }

	internal static void NextFrame() => Frame++;

	/// <summary>
	/// The smallest party composition in the game: one tank, one healer, one melee, one ranged
	/// (ContentMemberType row 2). The area-heal statistics weigh the lowest this many members of a
	/// larger party, so a full party is judged on the four who need it most.
	/// </summary>
	internal const int LightPartySize = 4;

	/// <summary>
	/// The lowest forecast health in the party, from the same members and the same moment as
	/// <see cref="ComputeForecastAreaStats"/>: what the downtime heal's threshold reads (A358).
	/// </summary>
	internal static float ForecastMinHp(bool instant)
	{
		ComputeForecastAreaStats(instant, out _, out _, out _, out _);
		return _forecastMinCache[instant ? 1 : 0];
	}

	/// <summary>
	/// The area-heal statistics on forecast health: each member's health carried forward to the moment
	/// a heal begun now would land (<see cref="ObjectHelper.GetForecastSurvivingShare(IBattleChara, bool)"/>).
	/// </summary>
	/// <remarks>
	/// "Heal ahead of incoming damage" states that every healing threshold reads the health a member is
	/// heading for; the area thresholds read the level only. Kept apart from the statistics above
	/// because those have many readers outside the heal chain, foreign rotations among them, tuned to
	/// the level - only the two area thresholds read this. With the setting off the forecast share is
	/// 1 and the figures equal the level ones.
	/// </remarks>
	internal static void ComputeForecastAreaStats(bool instant, out float avgHp, out float stdDevHp, out float lowestAvgHp, out float lowestStdDevHp)
	{
		var kind = instant ? 1 : 0;
		var now = Frame;
		if (_forecastStatsCacheTick[kind] != long.MinValue && now == _forecastStatsCacheTick[kind])
		{
			avgHp = _forecastAvgCache[kind];
			stdDevHp = _forecastStdDevCache[kind];
			lowestAvgHp = _forecastLowestAvgCache[kind];
			lowestStdDevHp = _forecastLowestStdDevCache[kind];
			return;
		}

		// The same members as the level statistics count - valid, with an id, alive - so that with the
		// setting off both give the same figures, as the setting's text promises.
		var count = 0;
		foreach (var member in PartyMembers)
		{
			if (!member.IsValid() || member.GameObjectId == 0 || count >= _forecastHpBuffer.Length)
			{
				continue;
			}

			var hp = GetPartyMemberHPRatio(member);
			if (hp > 0)
			{
				_forecastHpBuffer[count++] = HealReduction.AreaHealRatio(member, hp * member.GetForecastSurvivingShare(instant));
			}
		}

		avgHp = stdDevHp = lowestAvgHp = lowestStdDevHp = 0;
		_forecastMinCache[kind] = 0;
		if (count > 0)
		{
			Array.Sort(_forecastHpBuffer, 0, count);
			_forecastMinCache[kind] = _forecastHpBuffer[0];
			var lowestCount = Math.Min(count, LightPartySize);

			float sum = 0, lowestSum = 0;
			for (var i = 0; i < count; i++)
			{
				sum += _forecastHpBuffer[i];
				if (i < lowestCount)
				{
					lowestSum += _forecastHpBuffer[i];
				}
			}

			avgHp = sum / count;
			lowestAvgHp = lowestSum / lowestCount;

			float variance = 0, lowestVariance = 0;
			for (var i = 0; i < count; i++)
			{
				var diff = _forecastHpBuffer[i] - avgHp;
				variance += diff * diff;
				if (i < lowestCount)
				{
					var lowestDiff = _forecastHpBuffer[i] - lowestAvgHp;
					lowestVariance += lowestDiff * lowestDiff;
				}
			}

			stdDevHp = (float)Math.Sqrt(variance / count);
			lowestStdDevHp = (float)Math.Sqrt(lowestVariance / lowestCount);
		}

		_forecastAvgCache[kind] = avgHp;
		_forecastStdDevCache[kind] = stdDevHp;
		_forecastLowestAvgCache[kind] = lowestAvgHp;
		_forecastLowestStdDevCache[kind] = lowestStdDevHp;
		_forecastStatsCacheTick[kind] = now;
	}

	/// <summary>
	/// Whether an enemy cast certainly reaches the player and a step avoids it: not aimed at him, of a shape measured
	/// exactly here (a circle, a line, a cross or a charge with a width, and a cone or a ring whose omen names its
	/// angle or inner circle), and leaving a living party member other than him outside - unlike a raidwide, which
	/// reaches everyone. False without such a member to compare.
	/// </summary>
	internal static bool CastCertainlyDodgeable(IBattleChara h)
	{
		var player = Player.Object;
		if (player == null || h == null || !h.IsValid() || !h.IsCasting || h.CastTargetObjectId == player.GameObjectId
			|| !TryGetCastAction(h, out var act))
		{
			return false;
		}

		// A731: a cone with its angle and a ring with its inner circle in the omen are measured too, and the circle of type 5.
		var (degrees, inner) = OmenShape(act);
		var measured = (CastType)act.CastType is CastType.Circle or CastType.StraightLine or CastType.Unknown5
			|| act.CastType == LineFromCasterCastType || IsCross(act) || IsCharge(act)
			|| (IsConeCastType(act.CastType) && degrees > 0f)
			|| ((CastType)act.CastType == CastType.Donut && (degrees > 0f || inner > 0f));
		if (!measured || !AreaCastReaches(h, act, player))
		{
			return false;
		}

		foreach (var member in PartyMembers)
		{
			if (member != null && member.GameObjectId != player.GameObjectId && !member.IsDead && !AreaCastReaches(h, act, member))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether the player cannot walk out of the area of this cast in the seconds left: a circle whose edge is farther
	/// than he runs in that time, or a cast without an effect range, which reaches everyone - a charge with a width
	/// excepted, whose sheet names no range. False for every other shape, whose edge is near, and without a known
	/// speed.
	/// </summary>
	internal static bool CastCannotBeLeft(IBattleChara h, float left)
	{
		if (Player.Object is not { } player || !TryGetCastAction(h, out var act)
			|| ((CastType)act.CastType == CastType.Targeted && act.Range > 0))
		{
			return false;
		}

		if (act.EffectRange == 0)
		{
			return !IsCharge(act);
		}

		// Only a plain circle: of the other types the shape gives a full circle where the omen names no angle or inner circle.
		var speed = KillOrder.OwnSpeed;
		return speed > 0f && (CastType)act.CastType is CastType.Circle or CastType.Unknown5
			&& PlainAreaShape(h, act) is { Line: false } shape
			&& shape.Reach + player.HitboxRadius - HorizontalDistance(player.Position, shape.Centre) > speed * left;
	}

	/// <summary>A place an area may reach: a member where he stands, or where he would land.</summary>
	/// <param name="Position">The place.</param>
	/// <param name="Hitbox">The radius counted in favour of the hit.</param>
	/// <param name="Id">Whose place it is: an area aimed at him reaches him anywhere.</param>
	internal readonly record struct Spot(Vector3 Position, float Hitbox, ulong Id)
	{
		/// <summary>The place a figure stands on, with its hitbox.</summary>
		internal static Spot Of(IBattleChara figure) => new(figure.Position, figure.HitboxRadius, figure.GameObjectId);
	}

	/// <summary>
	/// The name of an enemy cast running now whose area covers <paramref name="landing"/> and not the place the player stands on;
	/// null without one. The landing point counts with his hitbox, his own place without it, so standing just outside is not
	/// taken for being in it already. Left out: an action that only aids enemies, and one aimed at
	/// <paramref name="leapTarget"/>, the member he would leap to (concept 03, "Sicherheit des Landepunkts", A1757).
	/// </summary>
	internal static string? CastCoversOnly(Vector3 landing, IBattleChara? leapTarget)
	{
		if (Player.Object is not { } player)
		{
			return null;
		}

		var there = Spot.Of(player) with { Position = landing };
		var here = Spot.Of(player) with { Hitbox = 0f };
		var member = leapTarget != null && !leapTarget.IsEnemy() ? leapTarget.GameObjectId : 0;
		foreach (var h in CastingEnemies)
		{
			if (h != null && h.IsValid() && h.IsCasting && (member == 0 || h.CastTargetObjectId != member)
				&& !OnlyAidsEnemy(h.CastActionId) && TryGetCastAction(h, out var act)
				&& AreaCastReaches(h, act, there) && !AreaCastReaches(h, act, here))
			{
				var name = act.Name.ToString();
				return name.Length > 0 ? name : "an enemy cast without a name";
			}
		}

		return null;
	}

	/// <summary>
	/// True when the area cast reaches the member by the shape the game data gives it, his hitbox counted, or when
	/// another hit of the same attack does: adjacent rows of the same name without a cast time. A single-target action
	/// reaches only its target, a self-targeted one without an effect range everyone.
	/// </summary>
	private static bool AreaCastReaches(IBattleChara h, Action act, IBattleChara member)
		=> AreaCastReaches(h, act, Spot.Of(member));

	/// <summary>The same question for a place instead of a member where he stands.</summary>
	private static bool AreaCastReaches(IBattleChara h, Action act, in Spot member)
	{
		if (AreaShapeReaches(h, act, member))
		{
			return true;
		}

		// A765: the same attack's hits without a cast of their own, in the rows next to it (concept 13, "Mehrteilige Angriffe").
		foreach (var part in SameAttackHits(act))
		{
			if (AreaShapeReaches(h, part, member))
			{
				return true;
			}
		}

		return false;
	}

	private static readonly ConcurrentDictionary<uint, Action[]> _sameAttackHits = new();

	// A765: the rows that adjoin <act> without a gap, carry its name and have no cast time - the hits of a cast that lands as
	// another action, such as Claw and Tail (#43132 cast as a line, #43131 hitting as a cone behind).
	private static Action[] SameAttackHits(Action act)
	{
		return _sameAttackHits.GetOrAdd(act.RowId, static (id, cast) =>
		{
			var name = cast.Name.ToString();
			if (string.IsNullOrEmpty(name))
			{
				return [];
			}

			var sheet = Service.GetSheet<Action>();
			var parts = new List<Action>();
			foreach (var step in new[] { -1, 1 })
			{
				for (var row = (long)id + step; row > 0 && row <= uint.MaxValue; row += step)
				{
					if (sheet.GetRowOrDefault((uint)row) is not { } other || other.Name.ToString() != name)
					{
						break;
					}

					// A row without an effect range draws no area; read alone it would reach everyone.
					if (other.Cast100ms == 0 && other.EffectRange > 0)
					{
						parts.Add(other);
					}
				}
			}

			return [.. parts];
		}, act);
	}

	/// <summary>
	/// True when the area of an enemy's cast covers this member, by the shape, size and direction of the game's data
	/// and both hitboxes. A targeted single hit reaches only its target; an action without a radius counts as reaching
	/// everyone, except a charge with a width, which covers the bar to the place it lands.
	/// </summary>
	private static bool AreaShapeReaches(IBattleChara h, Action act, in Spot member)
	{
		if ((CastType)act.CastType == CastType.Targeted && act.Range > 0)
		{
			return h.CastTargetObjectId == member.Id;
		}

		// A766: a cone or a line hits where it points, not whom it names; a circle or ring on a target hits its target.
		var (degrees, inner) = OmenShape(act);
		var directional = (act.CastType is (byte)CastType.StraightLine or LineFromCasterCastType && act.XAxisModifier > 0)
			|| ((IsConeCastType(act.CastType) || (CastType)act.CastType == CastType.Donut) && degrees > 0f)
			|| IsCross(act);
		if ((act.EffectRange == 0 && !IsCharge(act)) || (h.CastTargetObjectId == member.Id && !directional))
		{
			return true;
		}

		var aimedAt = CastAimedAt(h);

		// A charge to a place the game does not name could go anywhere.
		if (IsCharge(act) && ChargeEnd(h, aimedAt) is null)
		{
			return true;
		}

		// A920: circles and lines come from the one description the area display draws.
		if (PlainAreaShape(h, act, aimedAt, degrees, inner) is { } shape)
		{
			return shape.Reaches(member);
		}

		// A731: a cone by the angle its omen names, in the cast's direction (A766); a ring with a sector in its omen counts as
		// that cone without its inner circle.
		if ((IsConeCastType(act.CastType) || (CastType)act.CastType == CastType.Donut) && degrees > 0f)
		{
			return InCone(h.Position, CastDirection(h), act.EffectRange + CasterRadius(h, act), degrees, member);
		}

		// A731: a ring spares who stands wholly inside its inner circle.
		var centre = act.Range > 0 && !act.CanTargetSelf && aimedAt != null ? aimedAt.Position : h.Position;
		var distance = HorizontalDistance(member.Position, centre);
		return distance - member.Hitbox <= act.EffectRange && distance + member.Hitbox >= inner;
	}

	// The target a cast names, while it is another valid character than the caster.
	private static IBattleChara? CastAimedAt(IBattleChara h)
	{
		var aimedAt = h.CastTargetObjectId != h.GameObjectId
			? Svc.Objects.SearchById(h.CastTargetObjectId) as IBattleChara
			: null;
		return aimedAt != null && aimedAt.IsValid() ? aimedAt : null;
	}

	// A731: types 3, 4 and 5 reach past the caster's hitbox, 2, 12 and 13 do not (BossModReborn's analysis, "range X+R").
	private static float CasterRadius(IBattleChara h, Action act)
		=> (CastType)act.CastType is CastType.Cone or CastType.StraightLine or CastType.Unknown5 ? h.HitboxRadius : 0f;

	/// <summary>
	/// A920 (concept 13, "Flächenanzeige: eine richtige Anzeige je Wirken"): a circle or a line as the game lays it for an enemy cast - a line
	/// from the caster in the direction the game keeps (A766), a circle on the place the game keeps, on the target it names
	/// (moving with it) or around the caster, a cross as two bars through the caster. The reach is measured without the struck member's hitbox. Null for a cone by
	/// its omen and a ring with its inner circle, which only the hit test knows.
	/// </summary>
	internal readonly record struct AreaShape(bool Line, Vector3 Centre, Vector3 Direction, float Reach, float HalfWidth, ulong Follows, bool Cross = false)
	{
		/// <summary>
		/// True when the member's hitbox touches the circle, the line or one of a cross's two bars. A circle that follows a target is measured from
		/// where that target stands now.
		/// </summary>
		internal bool Reaches(in Spot member)
		{
			if (!Line)
			{
				return HorizontalDistance(member.Position, Follows != 0 && Svc.Objects.SearchById(Follows) is { } followed ? followed.Position : Centre)
					- member.Hitbox <= Reach;
			}

			var toMember = member.Position - Centre;
			toMember.Y = 0;
			var along = Vector3.Dot(Direction, toMember);
			var across = Vector3.Cross(Direction, toMember).Length();
			if (Cross && across <= Reach + member.Hitbox && MathF.Abs(along) <= HalfWidth + member.Hitbox)
			{
				return true;
			}

			return along >= (Cross ? -Reach : 0f) - member.Hitbox && along <= Reach + member.Hitbox
				&& across <= HalfWidth + member.Hitbox;
		}
	}

	/// <summary>
	/// Returns the circle, line or cross an enemy's cast will cover, in yalms and world position; null for a cone or a ring,
	/// which cannot be described that way.
	/// </summary>
	internal static AreaShape? PlainAreaShape(IBattleChara h, Action act)
	{
		var (degrees, inner) = OmenShape(act);
		return PlainAreaShape(h, act, CastAimedAt(h), degrees, inner);
	}

	/// <summary>
	/// Returns the circle, line or cross of a cast: around its target and moving with it, along the caster's direction, from
	/// the caster to where a charge ends, at the chosen place or around the caster. Null for a cone or ring whose shape is known; an unknown one counts as a full
	/// circle.
	/// </summary>
	private static AreaShape? PlainAreaShape(IBattleChara h, Action act, IBattleChara? aimedAt, float degrees, float inner)
	{
		if ((CastType)act.CastType == CastType.Circle && act.Range > 0 && !act.CanTargetSelf && !act.TargetArea && aimedAt != null)
		{
			return new(false, aimedAt.Position, default, act.EffectRange + aimedAt.HitboxRadius, 0f, aimedAt.GameObjectId);
		}

		var casterRadius = CasterRadius(h, act);
		if (act.CastType is (byte)CastType.StraightLine or LineFromCasterCastType && act.XAxisModifier > 0)
		{
			var direction = CastDirection(h);
			if (direction.LengthSquared() > 0f)
			{
				return new(true, h.Position, Vector3.Normalize(direction), act.EffectRange + casterRadius, act.XAxisModifier / 2f, 0);
			}
		}

		if (IsCross(act))
		{
			var direction = CastDirection(h);
			if (direction.LengthSquared() > 0f)
			{
				return new(true, h.Position, Vector3.Normalize(direction), act.EffectRange, act.XAxisModifier / 2f, 0, true);
			}
		}

		if (IsCharge(act) && ChargeEnd(h, aimedAt) is { } end)
		{
			var way = end - h.Position;
			way.Y = 0;
			var length = way.Length();
			return new(true, h.Position, length > 0f ? way / length : CastDirection(h), length, act.XAxisModifier / 2f, 0);
		}

		if (act.TargetArea)
		{
			// A766: around the place the game keeps for the cast; without one, from the caster with both hitboxes.
			return CastLocation(h) is { } place
				? new(false, place, default, act.EffectRange, 0f, 0)
				: new(false, h.Position, default, act.EffectRange + h.HitboxRadius, 0f, 0);
		}

		if (((IsConeCastType(act.CastType) || (CastType)act.CastType == CastType.Donut) && degrees > 0f)
			|| ((CastType)act.CastType == CastType.Donut && inner > 0f))
		{
			return null;
		}

		return new(false, h.Position, default, act.EffectRange + casterRadius, 0f, 0);
	}

	// A766 (concept 13, "Wirkrichtung und Ort aus dem Spiel"): the direction the game keeps for the cast, as BossMod reads
	// it (Character.CastRotation); the omen and the hit keep it while the target moves. The caster's facing without one.
	private static unsafe Vector3 CastDirection(IBattleChara h)
	{
		if (h.Address == nint.Zero || !h.IsCasting)
		{
			return h.GetFaceVector();
		}

		var rotation = ((FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)h.Address)->CastRotation;
		return new Vector3(MathF.Sin(rotation), 0f, MathF.Cos(rotation));
	}

	// A766: the place of a ground-targeted cast as the game keeps it (CastInfo.TargetLocation); null while it gives none.
	internal static unsafe Vector3? CastLocation(IBattleChara h)
	{
		if (h.Address == nint.Zero || !h.IsCasting)
		{
			return null;
		}

		var info = ((FFXIVClientStructs.FFXIV.Client.Game.Character.Character*)h.Address)->GetCastInfo();
		if (info == null)
		{
			return null;
		}

		var place = new Vector3(info->TargetLocation.X, info->TargetLocation.Y, info->TargetLocation.Z);
		return place.LengthSquared() > 0f ? place : null;
	}

	// Cast type 11 is a cross of two bars through the caster, 8 a charge along a bar to where he lands; the enum names
	// neither. Without a width they stay what the sheet's range says (concept 13, "Wen die Form erreicht, aus den Spieldaten").
	private const byte CrossCastType = 11;
	private const byte ChargeCastType = 8;

	private static bool IsCross(Action act) => act.CastType == CrossCastType && act.XAxisModifier > 0;

	internal static bool IsCharge(Action act) => act.CastType == ChargeCastType && act.XAxisModifier > 0;

	// Where a charge ends: the place the game keeps for the cast, else the target it names; null without either.
	private static Vector3? ChargeEnd(IBattleChara h, IBattleChara? aimedAt) => CastLocation(h) ?? aimedAt?.Position;

	// A731: cast type 13 is a cone like type 3 (Cone), which the enum does not name, measured from the caster's centre.
	private const byte ConeFromCentreCastType = 13;

	internal static bool IsConeCastType(byte castType) => castType == (byte)CastType.Cone || castType == ConeFromCentreCastType;

	// A731: whether <member> stands in a cone from <origin> towards <direction> - within its reach and its angle, its hitbox
	// in favour of the hit.
	private static bool InCone(Vector3 origin, Vector3 direction, float reach, float degrees, in Spot member)
	{
		var toMember = member.Position - origin;
		toMember.Y = 0;
		var distance = toMember.Length();
		if (distance - member.Hitbox > reach)
		{
			return false;
		}

		direction.Y = 0;
		if (distance <= member.Hitbox || direction.LengthSquared() <= 0f)
		{
			return true;
		}

		var cosine = Math.Clamp(Vector3.Dot(Vector3.Normalize(direction), toMember / distance), -1f, 1f);
		var allowance = MathF.Asin(Math.Min(1f, member.Hitbox / distance));
		return MathF.Acos(cosine) <= float.DegreesToRadians(degrees / 2f) + allowance;
	}

	// A731: per action, the cone angle and the ring's inner radius its omen names (0 for none).
	private static readonly ConcurrentDictionary<uint, (float Degrees, float Inner)> _omenShapes = new();

	// Cast type 12 is a rectangle from the caster like type 4 (StraightLine), which the enum does not
	// name: the area list's type-12 entries carry a length and a width (Diffuse Laser 60 by 60, the
	// line stacks 60 by 8).
	private const byte LineFromCasterCastType = 12;

	/// <summary>
	/// A701: the listed knockback that opened the anti-knockback flag in this frame - its caster and action -, for the
	/// trace line of the flag; null while none reaches the player.
	/// </summary>
	internal static (IBattleChara Caster, Action Action)? KnockbackReachingPlayer { get; private set; }

	/// <summary>
	/// Whether the raidwide BossModReborn predicts hits the player, from the entry's own list of whom it hits;
	/// null when that list belongs to another entry or the prediction comes from the timeline, which names
	/// nobody. BossModReborn's "raidwide" also covers towers, baits, spreads and charges on single players
	/// (A273).
	/// </summary>
	public static bool? BMRRaidwideHitsPlayer { get; set; }

	/// <summary>One enemy cast a BossModReborn raidwide prediction came with (A301).</summary>
	internal readonly record struct BmrRaidwideCast(ulong CasterId, uint ActionId);

	/// <summary>
	/// The enemy casts the current BossModReborn raidwide prediction came with: those that began in the update in
	/// which its landing time first appeared. Empty when it appeared at no cast's start.
	/// </summary>
	/// <remarks>
	/// <para>BossModReborn names no action for a prediction. Its time does not tie it to a cast either: against a
	/// running listed cast the predicted landing lay 0.4 to 2.9 s after the cast's end in 13 days of traces,
	/// depending on the module. Its start does: a cast-bound raidwide component adds the prediction
	/// when the cast begins and drops it when the cast ends (<c>Components.RaidwideCast</c>, landing
	/// <c>CastFinishAt</c>), so a landing time that appears in the same update as a cast's start came with that
	/// cast.</para>
	///
	/// <para>Every enemy cast that began then is kept, the untargetable helpers included whatever they cast: a
	/// visual cast on the list and the real hit from a helper beside it must not read as the visual cast alone.
	/// Recognition only; whether a cast kept here is worth a mitigation is asked by the reader.</para>
	/// </remarks>
	internal static IReadOnlyList<BmrRaidwideCast> BMRRaidwideCasts => _bmrRaidwideCasts;

	/// <summary>
	/// Keeps BMRRaidwideCasts for the prediction read now: finds the enemy casts begun since the last reading when the
	/// landing time is new, clears them when nothing is predicted. Called with every reading of BMRNextRaidwideIn after
	/// the hostile lists are built; also closes a small-cast hold whose time is over, with a trace line.
	/// </summary>
	internal static void NoteBmrRaidwide(float raidwideIn)
	{
		var now = DateTime.UtcNow;
		var frame = Svc.Framework.UpdateDelta;
		var previousRead = _bmrRaidwideReadAt;
		var previousFrame = _bmrRaidwideReadFrame;
		_bmrRaidwideReadAt = now;
		_bmrRaidwideReadFrame = frame;
		SettleSmallCastHold(now);

		if (raidwideIn is <= 0f or float.MaxValue)
		{
			_bmrRaidwideLandsAt = DateTime.MinValue;
			_bmrRaidwideCasts = [];
			return;
		}

		// The same prediction keeps its landing time; BossModReborn's own reading may lag RSR's by a frame.
		var landsAt = now + TimeSpan.FromSeconds(raidwideIn);
		var lag = frame > previousFrame ? frame : previousFrame;
		if (_bmrRaidwideLandsAt != DateTime.MinValue && (landsAt - _bmrRaidwideLandsAt).Duration() <= lag)
		{
			return;
		}

		_bmrRaidwideLandsAt = landsAt;
		_bmrRaidwideCasts = previousRead == DateTime.MinValue ? [] : CastsBegunBetween(previousRead - lag, now);
	}

	/// <summary>
	/// Lists the enemy casts, untargetable helpers included, that began after the first time and up to the second,
	/// judged by how long each has been running. Each caster appears once.
	/// </summary>
	private static List<BmrRaidwideCast> CastsBegunBetween(DateTime after, DateTime until)
	{
		List<BmrRaidwideCast> begun = [];
		HashSet<ulong> seen = [];
		void Consider(IBattleChara h)
		{
			if (!h.IsCasting || !seen.Add(h.GameObjectId))
			{
				return;
			}

			var began = until - TimeSpan.FromSeconds(h.CurrentCastTime);
			if (began > after && began <= until)
			{
				begun.Add(new BmrRaidwideCast(h.GameObjectId, h.CastActionId));
			}
		}

		foreach (var h in AllHostileTargets)
		{
			if (h != null && h.HasNativeState())
			{
				Consider(h);
			}
		}

		foreach (var obj in Svc.Objects)
		{
			if (obj is IBattleChara h && h.ObjectKind == Dalamud.Game.ClientState.Objects.Enums.ObjectKind.BattleNpc
				&& !h.IsTargetable && h.HasNativeState() && h.IsEnemySideFigure())
			{
				Consider(h);
			}
		}

		return begun;
	}

	/// <summary>
	/// True while the player holds a movement key, as BossMod reads it (<c>Movement.IsMoveRequested</c>). BossMod
	/// then sets <see cref="BMRMaxCastTime"/> to zero, which says nothing about danger (concept 03, "Bewegungssperre beim
	/// Wirken und die KI von BossMod").
	/// </summary>
	public static bool BMRMoveRequested { get; set; }

	/// <summary>True while BossMod's AI steers the player toward a destination (<c>AI.IsNavigating</c>).</summary>
	public static bool BMRIsNavigating { get; set; }

	/// <summary>Where BossMod's AI steers the player (<c>AI.NaviTargetPos</c>); null when it does not.</summary>
	public static Vector3? BMRNaviTargetPos { get; set; }

	/// <summary>The player's movement speed as BossMod's AI reads it (<c>AI.PlayerSpeed</c>); zero without it.</summary>
	public static float BMRPlayerSpeed { get; set; }

	/// <summary>No tank of the party is alive beside the player, a blue mage counting in his mimicry's role: nobody holds the
	/// enemies off him (concept 01, C1 at the pull, A542).</summary>
	public static bool NoTankBeside => !AnyLiving(JobRole.Tank, true);

	private static bool _dangerFirstAlone;

	/// <summary>
	/// Whether a healer in the party is alive, the player counted unless <paramref name="excludeSelf"/>. Without one
	/// nothing restores what a member loses but his own heals: the heals a tank or damage dealer holds back for the
	/// healers go (<c>CustomRotation.HoldPartyHeal</c>, <c>GcdHealsAllowed</c>), and so does the defence the player
	/// keeps (<see cref="UnhealedUnderAttack"/>, A361). A living raiser does not count here: whether he raises, and
	/// when, is another player's doing, and a Phoenix Down in someone's bag cannot be seen at all. One definition for the three callers that carried it as their own loop.
	/// </summary>
	/// <param name="excludeSelf">Skip the player, for a healer asking whether another healer is there.</param>
	/// <returns>True when a healer of the party is alive.</returns>
	public static bool AnyLivingHealer(bool excludeSelf)
	{
		return AnyLiving(JobRole.Healer, excludeSelf);
	}

	/// <summary>
	/// Every living enemy within 48 yalms, whether or not RSR may attack it: <see cref="AllHostileTargets"/> and the
	/// invulnerable, spiked and held-back ones, and out of PvP those out of sight. Read by whoever asks who is attacked, never
	/// for a target. Without the sleepers of a deep dungeon, who strike nobody (concept 07, "Die Aggro", A1826).
	/// </summary>
	internal static List<IBattleChara> LivingEnemies { get; } = [];

	/// <summary>Whether a living enemy has the object <paramref name="id"/> for its target, one RSR may not attack included.</summary>
	internal static bool AnyEnemyAttacks(ulong id)
	{
		foreach (var hostile in LivingEnemies)
		{
			if (hostile.TargetObjectId == id)
			{
				return true;
			}
		}

		return false;
	}

	// Fields only this part reads; they read no other static at start, so no order binds them to another file (concept 24).
	private static DateTime _closingLastRead = DateTime.MinValue;

	private static DateTime _bmrRaidwideReadAt = DateTime.MinValue;

	private static TimeSpan _bmrRaidwideReadFrame = TimeSpan.Zero;

	/// <summary>
	/// A trial or an eight-player raid: one encounter, after whose boss no fight follows. An ultimate, whose bosses follow
	/// one another, is a content type of its own (concept 03, "Das Ende der Gruppe", A1292). A dungeon counts from the
	/// start of its last boss, where the game gives the party the second Limit Break bar (A1304).
	/// </summary>
	internal static bool NoFightFollowsInThisDuty => Territory?.ContentType switch
	{
		TerritoryContentType.Trials => true,
		TerritoryContentType.Raids => !IsInAllianceRaid,
		TerritoryContentType.Dungeons => HasSecondLimitBreakBar,
		_ => false,
	};

	private static unsafe bool HasSecondLimitBreakBar =>
		FFXIVClientStructs.FFXIV.Client.Game.UI.UIState.Instance()->LimitBreakController.BarCount > 1;
}
