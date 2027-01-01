namespace RotationSolver.Rotations.Limited.Beastmaster;

/// <summary>Concept 21, K9: who holds the enemies - Snarl, Challenge and the pull of your target -, and what the familiar loses while it holds them.</summary>
public sealed partial class BST_Reborn
{
	// K9 (A550): the largest drop of the familiar's HP from one frame to the next in this fight - a hit, or several landing
	// together, which errs on the safe side; and the familiar and its HP the frame before. A582: a drop to 0 is no hit - the
	// game shows a retreating familiar at 0 HP for a frame (Parting Blow, a Release it leaves after), and a killing hit
	// shows only what was left; counted, every familiar up to that HP drew Challenge at full HP.
	private static uint _familiarLargestHit;
	private static ulong _familiarWatched;

	// A660: the fight in which Snarl came for an arriving enemy, for one trace line.
	private static uint _snarlForArrival;

	// A658: the largest such hit any familiar took on this board - K8 item 7's mark before a familiar's first hit in a fight.
	private static uint _familiarLargestHitOnBoard;
	private static uint _familiarLastHp;

	// A610: per fight, the HP the familiar out and the player lost while they held the enemies, and for how long - the
	// familiar's anew with each familiar. Read with each holder's window (FamiliarTankSwapAbility, K9 rule 0).
	private static uint _familiarHeldLoss;
	private static float _familiarHeldSeconds;
	private static uint _playerHeldLoss;
	private static float _playerHeldSeconds;
	private static uint _playerLastHp;
	private static DateTime _heldLastRead = DateTime.MinValue;

	// A582: when the familiar out now appeared, for whether it has been sent off since (FamiliarLeaving).
	private static DateTime _familiarSince = DateTime.MinValue;

	// K11 (concept 21, A585): the use of the familiar out - which one, its HP when it appeared, its last HP above 0, whether
	// it fell -; per familiar the HP it last left a fight with and what the team agent showed for it then (the agent takes
	// a fight's losses over only with the next fight, a campsite at once); the largest loss of one use on this board.
	private static BeastmasterPet _usePet = BeastmasterPet.None;
	private static uint _useStartHp;
	private static uint _useLastHp;
	private static bool _useFell;
	private static uint _largestLossPerUse;
	private static uint _petSeenArea;

	/// <summary>
	/// Follows the familiar out each frame: its largest hit in this fight and on this board, what it and the player
	/// lose while they hold the enemies and for how long, and its use from appearing to leaving. A reading of 0 HP is
	/// no hit, and dead after being sent off (leaving) is no fall. Resets per fight and area. (Concept 21, K9; A637.)
	/// </summary>
	private static void FollowFamiliarHits(bool leaving)
	{
		if (_petSeenArea != DataCenter.TerritoryID)
		{
			_petSeenArea = DataCenter.TerritoryID;
			PetSeenHp.Clear();
			_largestLossPerUse = 0u;
			_familiarLargestHitOnBoard = 0u;
			FinalHealers.Clear();
			FinalTeam.Clear();
			FinalBattle = 0u;
			FinalLossPerUse = 0u;
			_usePet = BeastmasterPet.None;
		}

		var familiar = Familiar;
		if (!InCombat || familiar == null)
		{
			if (!InCombat)
			{
				_familiarLargestHit = 0u;
				_familiarHeldLoss = 0u;
				_familiarHeldSeconds = 0f;
				_playerHeldLoss = 0u;
				_playerHeldSeconds = 0f;
			}

			CloseFamiliarUse();
			_familiarWatched = 0;
			return;
		}

		var hp = familiar.CurrentHp;
		if (_familiarWatched == familiar.GameObjectId && hp < _familiarLastHp && hp > 0)
		{
			_familiarLargestHit = Math.Max(_familiarLargestHit, _familiarLastHp - hp);
			_familiarLargestHitOnBoard = Math.Max(_familiarLargestHitOnBoard, _familiarLargestHit);
		}

		// A610: the holder's loss and time; a pause longer than a GCD between reads is no holding time.
		var now = DateTime.UtcNow;
		var since = (float)(now - _heldLastRead).TotalSeconds;
		_heldLastRead = now;
		var playerHp = Player?.CurrentHp ?? 0u;
		if (_familiarWatched != familiar.GameObjectId)
		{
			_familiarHeldLoss = 0u;
			_familiarHeldSeconds = 0f;
		}
		else if (since > 0f && since <= DataCenter.DefaultGCDTotal)
		{
			if (IsFamiliarTanking(familiar))
			{
				_familiarHeldSeconds += since;
				if (hp < _familiarLastHp && hp > 0)
				{
					_familiarHeldLoss += _familiarLastHp - hp;
				}
			}
			else if (PlayerHeldByEnemies())
			{
				_playerHeldSeconds += since;
				if (playerHp < _playerLastHp)
				{
					_playerHeldLoss += _playerLastHp - playerHp;
				}
			}
		}

		_playerLastHp = playerHp;

		if (_familiarWatched != familiar.GameObjectId)
		{
			CloseFamiliarUse();
			_familiarSince = DateTime.UtcNow;
			_usePet = IsInCrucible ? CurrentPet : BeastmasterPet.None;
			_useStartHp = hp;
			_useLastHp = hp;
			_useFell = false;
		}

		if (hp > 0)
		{
			_useLastHp = hp;
		}

		_useFell |= familiar.IsDead && !leaving;
		_familiarWatched = familiar.GameObjectId;
		_familiarLastHp = hp;
	}

	// K11 (A585): the use of the familiar that just left - its loss into the board's measure, the HP it left with (0 when it
	// fell) beside what the team agent shows for it now.
	private static unsafe void CloseFamiliarUse()
	{
		if (_usePet == BeastmasterPet.None)
		{
			return;
		}

		var left = _useFell ? 0u : _useLastHp;
		if (_useFell)
		{
			// A1019: it misses every fight left on the board until a Blessed Horn revives it.
			NoteFamiliarFell(_usePet);
		}

		if (_useStartHp > left)
		{
			_largestLossPerUse = Math.Max(_largestLossPerUse, _useStartHp - left);
			CrucibleBoard.RecordFamiliarLoss(_useStartHp - left);
		}

		if (AgentHealth(_usePet) is { } agent)
		{
			PetSeenHp[_usePet] = (left, agent);
		}

		_usePet = BeastmasterPet.None;
	}

	// The HP the team agent (AgentXBMPetParty) shows for `pet`, null when it is not in the team or the agent is not there.
	private static unsafe uint? AgentHealth(BeastmasterPet pet)
	{
		var party = FFXIVClientStructs.FFXIV.Client.UI.Agent.AgentXBMPetParty.Instance();
		if (party == null)
		{
			return null;
		}

		var team = party->SelectedPets.AsSpan();
		var current = party->PetCurrentHealth;
		for (var i = 0; i < team.Length && i < current.Length; i++)
		{
			if ((BeastmasterPet)team[i].PetId == pet)
			{
				return current[i];
			}
		}

		return null;
	}

	// A582: the familiar out has been sent off since it appeared - Parting Blow, or a Tempered Release it leaves after - and
	// covers you only until it is gone. Snarl on it would hold the 15 s recast from the one that follows.
	private bool FamiliarLeaving
	{
		get
		{
			if (_familiarWatched == 0)
			{
				return false;
			}

			var sent = DataCenter.LastUseOf(PartingBlowPvE.ID, PartingBlowPvE.AdjustedID) is { } blow && blow >= _familiarSince;
			if (!sent && ReleaseRetreatsFamiliar)
			{
				sent = (DataCenter.LastUseOf(TemperedReleasePvE.ID, TemperedReleasePvE.AdjustedID) is { } release && release >= _familiarSince)
					|| (DataCenter.LastUseOf(TemperedReleasePvE_47092.ID, TemperedReleasePvE_47092.AdjustedID) is { } other
						&& other >= _familiarSince);
			}

			return sent;
		}
	}

	private static (uint Fight, BeastmasterPet Pet) _sparedForFinal;

	// A610: whether an enemy in combat attacks the player.
	private static bool PlayerHeldByEnemies()
	{
		return Player is { } player && DataCenter.AnyEnemyAttacks(player.GameObjectId);
	}

	// A610: the HP a holder loses per second - measured while it held for at least a GCD, else the enemies' measured stream
	// on the party (EnemyDanger, A541).
	private static float HoldingRate(uint loss, float seconds)
	{
		if (seconds >= DataCenter.DefaultGCDTotal)
		{
			return loss / seconds;
		}

		var stream = 0f;
		foreach (var hostile in DataCenter.AllHostileTargets)
		{
			stream += EnemyDanger.Rate(hostile, out _, out _);
		}

		return stream;
	}

	// `needOnly` (A1021, A1236): no swap by the situation on this horn (K9 rule 6) - Snarl only for your floor, your window or
	// an enemy about to blow up, Challenge only for a familiar the next loss would fell and for the pull of your target.
	private bool FamiliarTankSwapAbility(bool needOnly, out IAction? act)
	{
		act = null;

		var familiar = Familiar;
		if (!FamiliarHasHp(familiar) || Player == null)
		{
			return false;
		}

		var playerHp = Player.GetHealthRatio();
		var familiarHp = familiar!.GetHealthRatio();

		// at or below the floor the player never takes damage back, so the familiar dies first.
		var playerCritical = playerHp <= PlayerHpFloor;

		bool shouldSnarl;
		bool shouldChallenge;
		if (needOnly)
		{
			shouldSnarl = playerCritical;
			shouldChallenge = false;
		}
		else if (TankSwap == TankSwapMode.Dynamic)
		{
			shouldSnarl = playerCritical || familiarHp >= playerHp;
			shouldChallenge = !playerCritical && playerHp > familiarHp + DynamicSwapMargin;
		}
		else
		{
			shouldSnarl = playerCritical || (familiarHp >= SnarlFamiliarHp && familiarHp > ChallengeFamiliarHp);
			shouldChallenge = !playerCritical && familiarHp <= ChallengeFamiliarHp;
		}

		// K9 rule 0 (concept 21, A1066): Snarl and Challenge each have their own recast (measured 14.12.2026, C252), so
		// whoever holds after a swap holds until the other's counter is ready, plus the lead to the next weave window: the
		// familiar until Challenge is ready again, you until Snarl is, on every horn (rule 3 comes on each).
		// The loss in a window is the holder's measured rate over it, at least its largest hit in this fight. Rules 1 to 3:
		// at your floor the familiar takes everything; Challenge and no Snarl when the familiar would fall and you hold your
		// window; Snarl when you would not hold it.
		var lead = ObjectHelper.GetHealLeadTime();
		var familiarWindow = ChallengePvE.Cooldown.RecastTimeRemainOneChargeRaw + lead;
		var playerWindow = SnarlPvE.Cooldown.RecastTimeRemainOneChargeRaw + lead;
		// A1218: at least what the attackers of both take together in a GCD - a swap takes them along.
		var familiarLoss = Math.Max(Math.Max(HoldingRate(_familiarHeldLoss, _familiarHeldSeconds) * familiarWindow, _familiarLargestHit),
			HitBurst.Sum(false, familiar!.GameObjectId, Player.GameObjectId));
		var playerLoss = Math.Max(Math.Max(HoldingRate(_playerHeldLoss, _playerHeldSeconds) * playerWindow, _playerLargestHit),
			HitBurst.Sum(true, Player.GameObjectId, familiar.GameObjectId));
		var nextHitFells = !playerCritical && familiarLoss > 0f && familiar!.CurrentHp <= familiarLoss;
		var playerHoldsWindow = Player.CurrentHp - playerLoss > PlayerHpFloor * Player.MaxHp;
		var why = playerCritical ? SnarlWhy.Floor : SnarlWhy.Situation;
		// Rule 2 only while you hold your window; when you would not, rule 3 below takes it, even onto a familiar that falls.
		if (nextHitFells && playerHoldsWindow)
		{
			shouldSnarl = false;
			shouldChallenge = true;
		}
		else if (!playerCritical && !playerHoldsWindow)
		{
			shouldSnarl = true;
			shouldChallenge = false;
			why = SnarlWhy.Window;
		}

		// A660, A724 (concept 21, K3): an enemy running to another arrives within a GCD and blows up there (the Ogre's
		// wisps) - with the familiar's Cover up, the blast and its Vulnerability Up land on the familiar, not on you. While
		// it is not learned yet where its kind arrives, as soon as it is seen running: Cover outlasts the march. Not onto a
		// familiar the next loss would fell.
		if (!shouldSnarl && !nextHitFells && !IsCoveredByFamiliar && Approach.TryNextArrival(out var arrival, out var learned)
			&& (!learned || arrival <= DataCenter.DefaultGCDTotal))
		{
			shouldSnarl = true;
			shouldChallenge = false;
			why = SnarlWhy.Arrival;
			if (_snarlForArrival != CrucibleBoard.Fight)
			{
				_snarlForArrival = CrucibleBoard.Fight;
				DefenseTrace.Line(learned
					? $"beastmaster: Snarl - an enemy running to another arrives in {arrival:F1} s; the familiar's Cover takes it"
					: "beastmaster: Snarl - an enemy runs to another, where its kind arrives is not learned yet; the familiar's Cover takes it");
			}
		}

		// K11 (concept 21, "Zähnefletschen und Campsite nach Bedarf", A590): before the final fight, not on a familiar
		// the final fight needs to heal or protect while its HP would not keep a loss for it - under Snarl it takes all
		// that was yours, and only items and the campsite give it back; your HP its Tricks heal again there. Unless
		// your HP are at the floor.
		if (shouldSnarl && SparedForFinal(familiar!, playerCritical))
		{
			shouldSnarl = false;
		}

		// K9 rule 5: a Snarl by the situation waits while your target comes to you under Enmity Up - whoever provoked.
		if (shouldSnarl && why == SnarlWhy.Situation && ArrivalPending(Player, out var coming))
		{
			shouldSnarl = false;
			if (EnmityNoteDue(EnmityNote.Waits, coming!.GameObjectId))
			{
				DefenseTrace.Line($"Snarl waits: {coming.Name} comes to you under Challenge, {_reachDistance:F1} y off");
			}
		}

		// A582: not on a familiar that is leaving - it covers only until it is gone, and the recast would hold the next one's.
		if (shouldSnarl && !FamiliarLeaving && SnarlPvE.CanUse(out act, skipTargetStatusNeedCheck: true))
		{
			// K9 rule 6: a Snarl by the situation only when it does not take your target out of your reach.
			var enemy = SnarlPvE.Target.Target;
			if (why == SnarlWhy.Situation && SnarlHeld(Player, familiar!, enemy, out var held))
			{
				act = null;
				if (EnmityNoteDue(EnmityNote.Held, held!.GameObjectId, once: true))
				{
					DefenseTrace.Line(_pullOpen
						? $"Snarl held: {held.Name} stands out of your reach of {Reach} y - the pull needs Snarl by its arrival"
						: $"Snarl held: {held.Name} would walk to {CurrentPet}, {ObjectHelper.EdgeDistance(familiar!, held):F1} y from it "
							+ $"and {ObjectHelper.EdgeDistance(familiar!, Player):F1} y from you - out of your reach of {Reach} y");
				}
			}
			else
			{
				if (EnmityNoteDue(EnmityNote.Snarl, (ulong)why))
				{
					DefenseTrace.Line(SnarlLine(why, playerHp, familiarHp, playerLoss, playerWindow));
				}

				ForgetEnmityNote(EnmityNote.Held);
				SnarlChosen(enemy);

				return true;
			}
		}

		if (shouldChallenge && IsFamiliarTanking(familiar) && ChallengePvE.CanUse(out act))
		{
			if (EnmityNoteDue(EnmityNote.Challenge, nextHitFells ? 1ul : 0ul))
			{
				DefenseTrace.Line(nextHitFells
					? $"Challenge: {CurrentPet} holds {familiar!.CurrentHp} HP, it would lose {familiarLoss:F0} in the {familiarWindow:F1} s "
						+ $"until Challenge is ready again (largest hit in this fight {_familiarLargestHit}); you {playerLoss:F0} in "
						+ $"{playerWindow:F1} s"
					: $"Challenge: by the situation ({TankSwap}) - {CurrentPet} at {familiarHp:P0}, you at {playerHp:P0}");
			}

			return true;
		}

		// K9 rule 4: the pull of your target, while the familiar would not fall; PullTarget checks your window after it.
		return !playerCritical && !nextHitFells && PullTarget(Player, familiar!, !needOnly, out act);
	}
}
