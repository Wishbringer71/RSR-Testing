using ECommons.DalamudServices;

namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>
/// Concept 21, K9 (A1066): where the fight takes place. The enemy walks to whoever holds its enmity, and the familiar
/// barely moves in a fight, so a Snarl fights where the familiar stands and a Challenge where you stand. Followed here:
/// the reach of your basic attacks against your target, the pull of a target the familiar holds out of that reach
/// (rule 4) and the window it needs (rule 0), the wait for its arrival (rule 5), the check that a Snarl by the situation
/// does not take your target out of your reach (rule 6), the self-checks of the pull and of holding Snarl back, and the
/// spare of a familiar the final fight needs (K11) for every Snarl. The decision stays in FamiliarTankSwapAbility.
/// </summary>
public sealed partial class BST_Reborn
{
	// K8 item 7 (concept 21, A642): what the familiar out can lose before the next weave window - its largest hit in this
	// fight (K9), and while enemies attack it its holding rate over a GCD's lead and the sum of what each of its attackers
	// took within a GCD (A1218), the largest. A hit counts once; a stream of small ones from several enemies shows in the
	// rate, and their hits landing together in the sum. A658: before its first hit in this fight, the largest hit a
	// familiar took on this board - one that comes out with fewer HP falls to the first such hit otherwise.
	// `potion`: for the potion's mark the sum counts only while it stays under the familiar's maximum HP - above, no potion
	// covers the fall, and Challenge (K9 rule 2), which reads the same sum, answers it.
	private static uint FamiliarLossAhead(IBattleChara? familiar, bool potion = false)
	{
		var loss = (float)(_familiarLargestHit > 0u ? _familiarLargestHit : _familiarLargestHitOnBoard);
		if (familiar != null && IsFamiliarTanking(familiar))
		{
			loss = Math.Max(loss, HoldingRate(_familiarHeldLoss, _familiarHeldSeconds) * ObjectHelper.GetHealLeadTime());
			var together = FamiliarAttackersTogether(familiar);
			if (!potion || together < familiar.MaxHp)
			{
				loss = Math.Max(loss, together);
			}
		}

		return (uint)loss;
	}

	// K11 (concept 21, "Zähnefletschen und Campsite nach Bedarf", A590): before the final fight, no Snarl on a familiar
	// the final fight needs to heal or protect while its HP would not keep a loss for it - under Snarl it takes all that
	// was yours, and only items and the campsite give it back; your HP its Tricks heal again there. Unless your HP are at
	// the floor (K9 rule 1).
	private bool SparedForFinal(IBattleChara familiar, bool playerCritical)
	{
		if (playerCritical || !IsInCrucible || CrucibleBoard.Fight == 0 || CrucibleBoard.IsFinalBattle(CrucibleBoard.Fight)
			|| !ShortForFinal(CurrentPet, familiar.CurrentHp, LossPerUse(CrucibleBoard.Fight)))
		{
			return false;
		}

		if (_sparedForFinal != (CrucibleBoard.Fight, CurrentPet))
		{
			_sparedForFinal = (CrucibleBoard.Fight, CurrentPet);
			DefenseTrace.Line($"beastmaster: no Snarl on {CurrentPet} at {familiar.CurrentHp} HP - the final fight needs it to "
				+ $"heal or protect; a use costs up to {LossPerUse(CrucibleBoard.Fight)} HP here and {FinalLossPerUse} there");
		}

		return true;
	}

	// Your target and whom it attacks; when it left your reach (MinValue: in reach), the distance at the start of the
	// current span, and whether a GCD passed in it without the distance shrinking.
	private static ulong _reachTarget;
	private static ulong _reachHolder;
	private static DateTime _outSince = DateTime.MinValue;
	private static DateTime _markAt;
	private static float _mark;
	private static bool _standsOut;
	private static float _reachDistance;

	// The pull: the enemy, its kind and name, when Challenge was chosen, whether it went off, and the span the self-check
	// measures the approach in.
	private static ulong _pullTarget;
	private static uint _pullKind;
	private static string _pullName = string.Empty;
	private static DateTime _pullAt;
	private static bool _pullConfirmed;
	private static DateTime _pullMarkAt;
	private static Vector3 _pullMarkPosition;
	private static bool _pullMarked;
	private static DateTime _pullCastEnds;

	// Rule 6 self-check: the enemy the last Snarl was chosen for, the last Snarl seen going off, and the check under way -
	// the enemy, its kind and name, the span, its distance to the familiar at the span's start, the cast it was in.
	private static ulong _snarlEnemy;
	private static DateTime _snarlSeen;
	private static ulong _checkTarget;
	private static uint _checkKind;
	private static string _checkName = string.Empty;
	private static DateTime _checkAt;
	private static float _checkGap;
	private static DateTime _checkCastEnds;

	// Whether rule 6 held the last Snarl for the pull (true) or because the enemy would walk away (false); for its line.
	private static bool _pullOpen;

	// The last frame FollowEnmity ran: it runs only while RSR is on, and measurements across a pause are stale.
	private static DateTime _followedAt;

	// Rule 0: the largest drop of your HP from one frame to the next in this fight - a hit, or several landing together -,
	// the floor of what you lose in your window, as the familiar's largest hit is of its (A550). A short window holds no
	// rate worth a single heavy hit.
	private static uint _playerLargestHit;
	private static uint _playerHpSeen;

	// Kinds whose pull failed in this area (rule 4, self-check), kinds that stayed by you after a Snarl (rule 6,
	// self-check), and the area.
	private static readonly HashSet<uint> _pullFailed = [];
	private static readonly HashSet<uint> _snarlStays = [];
	private static uint _pullArea;

	// Rule 0 (concept 21, K9, rule 4): per enemy kind in this area, the slowest approach measured - after a pull its way
	// from Challenge into your reach over the time to arrival, after a Snarl its way to the familiar in the first GCD past
	// its cast. The pull's window counts its arrival by it, so that a slow walker does not shorten the window.
	private static readonly Dictionary<uint, float> _approach = [];

	// The pull's edge distance when Challenge went off, for its approach on arrival.
	private static float _pullStartDistance;

	private enum SnarlWhy : byte
	{
		Situation,
		Floor,
		Window,
		Arrival,
	}

	/// <summary>
	/// The kinds of enmity events written to the trace; each has its own memory of last subject and time, so the same
	/// note is not repeated every frame.
	/// </summary>
	private enum EnmityNote : byte
	{
		Snarl,
		Challenge,
		Waits,
		Held,
		Status,
		Pull,
		PullMissed,
	}

	// One trace line per note and subject a GCD: each rule is asked every frame until its action goes off, and two rules
	// can be asked in one frame (EmergencyAbility, GeneralAbility).
	private static readonly ulong[] _noteSubject = new ulong[Enum.GetValues<EnmityNote>().Length];
	private static readonly DateTime[] _noteAt = new DateTime[Enum.GetValues<EnmityNote>().Length];

	// `once`: a state that lasts (a Snarl held back) is written once per subject, until ForgetEnmityNote.
	/// <summary>
	/// Returns whether a trace note is due and, when it is, records its subject and time. The same subject again waits
	/// a GCD; with once, a lasting state (a Snarl held back) is written once until the subject changes or
	/// ForgetEnmityNote.
	/// </summary>
	private static bool EnmityNoteDue(EnmityNote note, ulong subject, bool once = false)
	{
		var now = DateTime.UtcNow;
		var slot = (int)note;
		if (subject == _noteSubject[slot] && (once || (now - _noteAt[slot]).TotalSeconds < DataCenter.DefaultGCDTotal))
		{
			return false;
		}

		_noteSubject[slot] = subject;
		_noteAt[slot] = now;
		return true;
	}

	private static void ForgetEnmityNote(EnmityNote note)
	{
		_noteSubject[(int)note] = 0;
	}

	// The reach of your basic attacks (Shieldsplitter, read from the game), hitbox to hitbox.
	private float Reach => ShieldsplitterPvE.Info.Range;

	// `target` when it is one of the enemies in combat, else null.
	private static IBattleChara? HostileOf(IBattleChara? target)
	{
		if (target == null)
		{
			return null;
		}

		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			if (hostile.GameObjectId == target.GameObjectId)
			{
				return hostile;
			}
		}

		return null;
	}

	// Every frame: the reach of your target, the pull under way and the check after a Snarl.
	private void FollowEnmity()
	{
		if (_pullArea != DataCenter.TerritoryID)
		{
			_pullArea = DataCenter.TerritoryID;
			_pullFailed.Clear();
			_snarlStays.Clear();
			_approach.Clear();
		}

		// RSR was off for more than a GCD: what was measured before belongs to another moment.
		var now = DateTime.UtcNow;
		if ((now - _followedAt).TotalSeconds > DataCenter.DefaultGCDTotal)
		{
			if (_pullTarget != 0)
			{
				DefenseTrace.Line($"pull-in: observation of {_pullName} dropped - RSR was off for {(now - _followedAt).TotalSeconds:F1} s");
			}

			_pullTarget = 0;
			_checkTarget = 0;
			_reachTarget = 0;
			_outSince = DateTime.MinValue;
			_standsOut = false;
		}

		_followedAt = now;

		var player = Player;
		var hp = player?.CurrentHp ?? 0u;
		if (!InCombat)
		{
			_playerLargestHit = 0u;
		}
		else if (hp < _playerHpSeen && hp > 0u)
		{
			_playerLargestHit = Math.Max(_playerLargestHit, _playerHpSeen - hp);
		}

		_playerHpSeen = hp;
		if (InCombat && IsInCrucible && player != null && HostileOf(AttackTarget) is { } target)
		{
			FollowReach(player, target);
		}
		else
		{
			_reachTarget = 0;
			_reachHolder = 0;
			_outSince = DateTime.MinValue;
			_standsOut = false;
		}

		FollowPull(player);
		FollowSnarl(player);
	}

	/// <summary>
	/// Tracks the edge distance to the target and marks it as standing out of reach once it has not come closer over a
	/// whole GCD. Starts over with a new target or when the target turns between the familiar and the player.
	/// </summary>
	private void FollowReach(IBattleChara player, IBattleChara target)
	{
		var now = DateTime.UtcNow;
		var distance = ObjectHelper.EdgeDistance(player, target);
		_reachDistance = distance;

		// A new target, or the target turned from the familiar to you or back: every distance so far belonged to another
		// approach. A target held for a moment by nobody or a third keeps the span.
		var holder = target.TargetObjectId;
		var turnedBetween = holder != _reachHolder && (holder == player.GameObjectId || holder == Familiar?.GameObjectId);
		if (target.GameObjectId != _reachTarget || turnedBetween)
		{
			_reachTarget = target.GameObjectId;
			_reachHolder = holder;
			_outSince = DateTime.MinValue;
			_standsOut = false;
		}

		if (distance <= Reach)
		{
			_outSince = DateTime.MinValue;
			_standsOut = false;
			return;
		}

		if (_outSince == DateTime.MinValue)
		{
			_outSince = now;
			_markAt = now;
			_mark = distance;
			_standsOut = false;
			return;
		}

		if ((now - _markAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		// Closing: a new span starts here. Not closing over a whole GCD: it stands out of your reach.
		if (distance < _mark)
		{
			_markAt = now;
			_mark = distance;
			_standsOut = false;
		}
		else
		{
			_standsOut = true;
		}
	}

	// Self-check of rule 4: after Challenge the enemy turns to you and comes closer within every GCD until it is in your
	// reach - its own position against where you stand now, so that your dodging does not count against it. Only the cast
	// it was in when Challenge went off pauses the span; one that does not come closer fails for its kind in this area.
	private void FollowPull(IBattleChara? player)
	{
		if (_pullTarget == 0)
		{
			return;
		}

		var now = DateTime.UtcNow;
		if (!_pullConfirmed)
		{
			if (DataCenter.LastUseOf(ChallengePvE.ID, ChallengePvE.AdjustedID) is { } used && used >= _pullAt)
			{
				_pullConfirmed = true;
				_pullAt = used;
				_pullMarkAt = now;
				_pullMarked = false;
				ForgetEnmityNote(EnmityNote.PullMissed);
			}
			else if ((now - _pullAt).TotalSeconds >= DataCenter.DefaultGCDTotal)
			{
				if (EnmityNoteDue(EnmityNote.PullMissed, _pullTarget, once: true))
				{
					DefenseTrace.Line($"pull-in: Challenge on {_pullName} did not go off within a GCD - no pull");
				}

				_pullTarget = 0;
				return;
			}
			else
			{
				return;
			}
		}

		var seconds = (now - _pullAt).TotalSeconds;
		if (player == null || !InCombat || Svc.Objects.SearchById(_pullTarget) is not IBattleChara { IsDead: false } pulled)
		{
			DefenseTrace.Line($"pull-in: {_pullName} fell or the fight ended {seconds:F1} s after Challenge, before it arrived");
			EndPull();
			return;
		}

		var distance = ObjectHelper.EdgeDistance(player, pulled);
		if (!_pullMarked)
		{
			_pullMarked = true;
			_pullMarkPosition = pulled.Position;
			_pullCastEnds = CastEnds(pulled, now);
			_pullStartDistance = distance;
		}

		if (distance <= Reach)
		{
			DefenseTrace.Line($"pull-in: {_pullName} arrived after {seconds:F1} s");
			if (seconds > 0d && _pullStartDistance > Reach)
			{
				LearnApproach(_pullKind, _pullName, (float)((_pullStartDistance - Reach) / seconds), "after Challenge");
			}

			EndPull();
			return;
		}

		// A Snarl for your floor or your window (rules 1, 3) turned it back: no failure of the pull.
		if (DataCenter.LastUseOf(SnarlPvE.ID, SnarlPvE.AdjustedID) is { } snarl && snarl >= _pullAt)
		{
			DefenseTrace.Line($"pull-in: {_pullName} turned back by Snarl after {seconds:F1} s, {distance:F1} y off");
			EndPull();
			return;
		}

		if (now < _pullCastEnds)
		{
			_pullMarkAt = now;
			_pullMarkPosition = pulled.Position;
			return;
		}

		if ((now - _pullMarkAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		// Judged by the enemy's own position against where you stand now, not the distance: you may keep dodging while it
		// follows, and a shift sideways or away from you is no approach.
		var turned = pulled.TargetObjectId == player.GameObjectId;
		var closer = Vector3.Distance(pulled.Position, player.Position) < Vector3.Distance(_pullMarkPosition, player.Position);
		if (turned && closer)
		{
			_pullMarkAt = now;
			_pullMarkPosition = pulled.Position;
			return;
		}

		_ = _pullFailed.Add(_pullKind);
		DefenseTrace.Line($"pull-in: {_pullName} did not come - {distance:F1} y off {seconds:F1} s after Challenge, "
			+ (!turned ? "it did not turn to you" : pulled.IsCasting ? "it casts without coming closer" : "it came no closer for a GCD")
			+ "; no more pulls for its kind in this area");
		EndPull();
	}

	/// <summary>
	/// Clears the target being pulled in with Challenge and lets the next pull be written to the trace again.
	/// </summary>
	private static void EndPull()
	{
		_pullTarget = 0;
		ForgetEnmityNote(EnmityNote.Pull);
	}

	// When the cast `enemy` is in now ends; MinValue when it casts nothing.
	private static DateTime CastEnds(IBattleChara enemy, DateTime now)
	{
		return enemy.IsCasting ? now.AddSeconds(Math.Max(0f, enemy.TotalCastTime - enemy.CurrentCastTime)) : DateTime.MinValue;
	}

	/// <summary>
	/// The enemy a Snarl was just chosen for (any rule), for the self-check of rule 6 once it goes off.
	/// </summary>
	private static void SnarlChosen(IBattleChara? enemy)
	{
		_snarlEnemy = enemy?.GameObjectId ?? 0;
	}

	// Self-check of rule 6 (assumption d): after a Snarl on an enemy in your reach whose familiar stood out of your reach
	// of it - the case in which rule 6 holds Snarl back -, the enemy comes closer to the familiar within a GCD; the cast it
	// was in pauses the span. One that does not shows that its kind stays where it is: rule 6 no longer holds for it here.
	private void FollowSnarl(IBattleChara? player)
	{
		var now = DateTime.UtcNow;
		var familiar = Familiar;
		if (DataCenter.LastUseOf(SnarlPvE.ID, SnarlPvE.AdjustedID) is { } used && used > _snarlSeen)
		{
			_snarlSeen = used;
			_checkTarget = 0;
			if (player != null && familiar != null && (now - used).TotalSeconds < DataCenter.DefaultGCDTotal
				&& Svc.Objects.SearchById(_snarlEnemy) is IBattleChara { IsDead: false } snarled
				&& ObjectHelper.EdgeDistance(player, snarled) <= Reach && ObjectHelper.EdgeDistance(familiar, snarled) > Reach)
			{
				_checkTarget = snarled.GameObjectId;
				_checkKind = snarled.NameId;
				_checkName = snarled.Name.TextValue;
				_checkAt = now;
				_checkGap = Vector3.Distance(snarled.Position, familiar.Position);
				_checkCastEnds = CastEnds(snarled, now);
			}
		}

		if (_checkTarget == 0)
		{
			return;
		}

		if (player == null || familiar == null || !InCombat
			|| Svc.Objects.SearchById(_checkTarget) is not IBattleChara { IsDead: false } checkedEnemy)
		{
			_checkTarget = 0;
			return;
		}

		var gap = Vector3.Distance(checkedEnemy.Position, familiar.Position);
		if (now < _checkCastEnds)
		{
			_checkAt = now;
			_checkGap = gap;
			return;
		}

		if ((now - _checkAt).TotalSeconds < DataCenter.DefaultGCDTotal)
		{
			return;
		}

		if (gap < _checkGap)
		{
			DefenseTrace.Line($"Snarl check: {_checkName} walks to {CurrentPet} after Snarl, {gap:F1} y from it - it leaves you, as rule 6 assumes");
			// Only while it still walks at the span's end: one that reached the familiar earlier stood part of the span.
			if (ObjectHelper.EdgeDistance(familiar, checkedEnemy) > Reach)
			{
				LearnApproach(_checkKind, _checkName, (float)((_checkGap - gap) / (now - _checkAt).TotalSeconds), "after Snarl");
			}
		}
		else
		{
			_ = _snarlStays.Add(_checkKind);
			DefenseTrace.Line($"Snarl check: {_checkName} stayed by you a GCD after Snarl, {gap:F1} y from {CurrentPet}; rule 6 holds no "
				+ "Snarl for its kind in this area");
		}

		_checkTarget = 0;
	}

	/// <summary>
	/// Rule 5: you carry Enmity Up and your target comes to you from out of your reach - whoever provoked. Ends as soon
	/// as it stands still for a GCD, or its kind failed a pull here.
	/// </summary>
	private static bool ArrivalPending(IBattleChara player, out IBattleChara? coming)
	{
		coming = HostileOf(AttackTarget);
		return coming != null && coming.GameObjectId == _reachTarget && _outSince != DateTime.MinValue && !_standsOut
			&& coming.TargetObjectId == player.GameObjectId && !_pullFailed.Contains(coming.NameId)
			&& StatusHelper.PlayerHasStatus(false, StatusID.EnmityUp_5586);
	}

	/// <summary>
	/// Rule 6: whether a Snarl by the situation waits, and for which enemy. Your target out of your reach: it waits while
	/// the pull is open, since the pull needs Snarl by the arrival. Your target in your reach: it waits when that Snarl
	/// turns your target itself to a familiar that stands out of your reach of you and of it - the enemy walks to the
	/// familiar -, unless its kind stayed by you after a Snarl in this area (self-check).
	/// </summary>
	private bool SnarlHeld(IBattleChara player, IBattleChara familiar, IBattleChara? enemy, out IBattleChara? held)
	{
		_pullOpen = false;
		held = HostileOf(AttackTarget);
		if (held == null)
		{
			return false;
		}

		if (ObjectHelper.EdgeDistance(player, held) > Reach)
		{
			_pullOpen = held.TargetObjectId == familiar.GameObjectId && !_pullFailed.Contains(held.NameId)
				&& PullWindowHeld(player, familiar, held, true);
			return _pullOpen;
		}

		return enemy != null && enemy.GameObjectId == held.GameObjectId && !_snarlStays.Contains(held.NameId)
			&& ObjectHelper.EdgeDistance(familiar, player) > Reach && ObjectHelper.EdgeDistance(familiar, held) > Reach;
	}

	// Rule 0: keeps the slowest approach of the kind in this area and says when it changes.
	private static void LearnApproach(uint kind, string name, float speed, string after)
	{
		if (speed <= 0f || _approach.TryGetValue(kind, out var slowest) && slowest <= speed)
		{
			return;
		}

		_approach[kind] = speed;
		DefenseTrace.Line($"approach: {name} came {speed:F1} y per second {after} - a pull's window counts its kind by it in this area");
	}

	// Rule 0: the speed a pulled enemy's arrival is counted by - the slowest measured for its kind in this area, else the
	// slowest of another kind here, else your own running speed (0 when none is known: arrival at once).
	private static float ApproachSpeed(uint kind)
	{
		if (_approach.TryGetValue(kind, out var own))
		{
			return own;
		}

		var slowest = float.MaxValue;
		foreach (var speed in _approach.Values)
		{
			slowest = Math.Min(slowest, speed);
		}

		return slowest < float.MaxValue ? slowest : KillOrder.OwnSpeed;
	}

	/// <summary>
	/// Rule 0 for a pull: you hold until the relief that then comes. With Snarl on this horn and the familiar in your reach
	/// of you, rule 6 lets the Snarl through on arrival: the walk plus the lead. Otherwise none comes by the situation, and
	/// you hold the walk and until the target dies (its corrected time to kill; unknown, no pull). The loss is your rate
	/// over it, at least your largest hit in this fight. The walk at the slowest approach measured (ApproachSpeed), so that
	/// a slow walker does not shorten the window.
	/// </summary>
	private bool PullWindowHeld(IBattleChara player, IBattleChara familiar, IBattleChara target, bool snarlOnThisHorn)
	{
		var speed = ApproachSpeed(target.NameId);
		var arrival = speed > 0f ? Math.Max(0f, ObjectHelper.EdgeDistance(player, target) - Reach) / speed : 0f;
		float window;
		if (snarlOnThisHorn && ObjectHelper.EdgeDistance(familiar, player) <= Reach)
		{
			window = arrival + ObjectHelper.GetHealLeadTime();
		}
		else
		{
			var untilDead = target.GetCorrectedTTK();
			if (float.IsNaN(untilDead))
			{
				return false;
			}

			window = arrival + untilDead;
		}

		// A1218: at least what your attackers and the pulled target take together in a GCD.
		var together = HitBurst.Sum(true, player.GameObjectId)
			+ (target.TargetObjectId != player.GameObjectId ? HitBurst.Worst(true, target) : 0u);
		var loss = Math.Max(Math.Max(HoldingRate(_playerHeldLoss, _playerHeldSeconds) * window, _playerLargestHit), together);
		return player.CurrentHp - loss > PlayerHpFloor * player.MaxHp;
	}

	/// <summary>
	/// Rule 4: the familiar holds your target, you have stood out of your reach of it for a GCD without closing in, you
	/// hold the pull's window (rule 0), and Snarl is ready by its arrival or does not come on this horn
	/// (<paramref name="snarlOnThisHorn"/>) - Challenge on it. The caller has checked that the familiar would not fall. Kept
	/// while the chosen Challenge has not gone off yet.
	/// </summary>
	private bool PullTarget(IBattleChara player, IBattleChara familiar, bool snarlOnThisHorn, out IAction? act)
	{
		act = null;
		// Under way, or gone off and not yet seen by the self-check: the enemy already turns away from the familiar.
		if (_pullTarget != 0 && (_pullConfirmed
			|| (DataCenter.LastUseOf(ChallengePvE.ID, ChallengePvE.AdjustedID) is { } used && used >= _pullAt)))
		{
			return false;
		}

		var target = HostileOf(AttackTarget);
		if (target == null || !_standsOut || target.GameObjectId != _reachTarget
			|| target.TargetObjectId != familiar.GameObjectId || _pullFailed.Contains(target.NameId)
			|| !PullWindowHeld(player, familiar, target, snarlOnThisHorn))
		{
			_pullTarget = 0;
			return false;
		}

		// Its arrival at the player's own running speed: the enemies measured ran slower, so the estimate errs early and asks
		// for Snarl sooner; with no speed known, Snarl has to be ready now.
		if (snarlOnThisHorn)
		{
			var speed = KillOrder.OwnSpeed;
			var arrival = speed > 0f ? Math.Max(0f, _reachDistance - Reach) / speed : 0f;
			if (SnarlPvE.Cooldown.RecastTimeRemainOneChargeRaw > arrival)
			{
				_pullTarget = 0;
				return false;
			}
		}

		if (!ChallengePvE.CanUse(out act) || ChallengePvE.Target.Target?.GameObjectId != target.GameObjectId)
		{
			act = null;
			_pullTarget = 0;
			return false;
		}

		if (_pullTarget != target.GameObjectId)
		{
			_pullTarget = target.GameObjectId;
			_pullKind = target.NameId;
			_pullName = target.Name.TextValue;
			_pullAt = DateTime.UtcNow;
			_pullConfirmed = false;
			if (EnmityNoteDue(EnmityNote.Pull, target.GameObjectId, once: true))
			{
				DefenseTrace.Line($"pull-in: Challenge on {_pullName} - {CurrentPet} holds it {ObjectHelper.EdgeDistance(familiar, target):F1} y "
					+ $"from itself, you stand {_reachDistance:F1} y off (reach {Reach} y) and came no closer for a GCD");
			}
		}

		return true;
	}

	/// <summary>
	/// Returns the trace text that says why Snarl is used: HP at the floor, HP loss expected until Snarl is ready
	/// again, an arriving enemy the familiar covers, or the general situation.
	/// </summary>
	private string SnarlLine(SnarlWhy why, float playerHp, float familiarHp, float playerLoss, float playerWindow)
	{
		return why switch
		{
			SnarlWhy.Floor => $"Snarl: your HP at the floor ({playerHp:P0}, floor {PlayerHpFloor:P0}) - {CurrentPet} takes everything",
			SnarlWhy.Window => $"Snarl: you would lose {playerLoss:F0} of your {Player?.CurrentHp} HP in the {playerWindow:F1} s "
				+ "until Snarl is ready again",
			SnarlWhy.Arrival => $"Snarl: an enemy runs to another and arrives - {CurrentPet}'s Cover takes it",
			_ => $"Snarl: by the situation ({TankSwap}) - {CurrentPet} at {familiarHp:P0}, you at {playerHp:P0}; the enemy "
				+ "stays in your reach",
		};
	}
}
