using CombatRole = RotationSolver.Engine.Data.CombatRole;

namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	/// <summary>
	/// Whether a spell of fixed damage - 1000 Needles - deals more than the filler in the time it takes: the fixed damage its
	/// text states, at most the health of the enemies it reaches since they share it, against the measured filler damage
	/// over its cast. False while nothing is measured or the text states no figure (concept 01, "Wert statt Reihenfolge").
	/// </summary>
	/// <param name="action">The spell, asked after its <c>CanUse</c> chose its targets.</param>
	protected bool FixedDamageBeatsFiller(IBaseAction action)
	{
		if (!ActionTooltip.TryFixedDamage(action.ID, out var fixedDamage))
		{
			return false;
		}

		var filler = FillerDamageOver(SpellTime(action)) * FillerFactorOn(action);
		return !float.IsNaN(filler) && Math.Min(fixedDamage, HealthReached(action, false)) > filler;
	}

	/// <summary>
	/// Whether a spell dealing a share of each enemy's health - Launcher, Dimensional Shift - deals more than the filler in
	/// the time it takes: the share its text states (the mean, where it names several at random) of the health of the
	/// enemies it reaches, against the measured filler damage over its cast. An enemy of higher level or of a kind such a
	/// spell has been seen to do nothing to counts with nothing.
	/// </summary>
	/// <param name="action">The spell, asked after its <c>CanUse</c> chose its targets.</param>
	protected bool HealthShareBeatsFiller(IBaseAction action)
	{
		if (!ActionTooltip.TryHealthShare(action.ID, out var share))
		{
			return false;
		}

		var filler = FillerDamageOver(SpellTime(action)) * FillerFactorOn(action);
		return !float.IsNaN(filler) && share * HealthReached(action, true) > filler;
	}

	// The current health of the enemies an action reaches as its CanUse chose them. With onlyAffected, an enemy the fixed-or-
	// lethal class does nothing to - of higher level, or of a kind seen unaffected - adds nothing, and each try in a row a
	// spell of low chance did nothing to its kind halves what it adds.
	private static float HealthReached(IBaseAction action, bool onlyAffected)
	{
		var sum = 0f;
		var targets = action.Target.AffectedTargets;
		if (targets == null)
		{
			return sum;
		}

		foreach (var enemy in targets)
		{
			if (enemy == null || !enemy.IsEnemy()
				|| (onlyAffected && (enemy.Level > DataCenter.PlayerSyncedLevel() || OwnHitWatch.FlatOrLethalDoesNothing(enemy)
					|| MaskedCarnivaleHelper.LostOn(enemy, CarnivaleControl.FlatOrDeath))))
			{
				continue;
			}

			sum += onlyAffected ? enemy.CurrentHp / float.Exp2(OwnHitWatch.TriesInVain(enemy, action.ID)) : enemy.CurrentHp;
		}

		return sum;
	}

	/// <summary>
	/// Whether Mortal Flame pays on the target its <c>CanUse</c> chose. It burns until that target dies and only one of its
	/// effects is active at a time, so: its ticks until the target's estimated death must bring more potency than the filler
	/// would in its cast; with the effect already on another living enemy, the target must have that many ticks more ahead
	/// than the bearer, or the move costs a GCD and takes the bearer's ticks. Both sides come from the effect texts, so the
	/// measured damage per potency cancels out. An unknown time to kill counts as long on a fresh target and keeps the effect
	/// where it is when it would move (concept 01, "Ewige Flammen", A940).
	/// </summary>
	/// <param name="flame">Mortal Flame, asked after its <c>CanUse</c> chose its target.</param>
	protected bool MortalFlamePays(IBaseAction flame)
	{
		if (flame.Target.Target is not { } target
			|| !target.StatusFlags.HasFlag(Dalamud.Game.ClientState.Objects.Enums.StatusFlags.InCombat)
			|| AnotherPlayerBurns(StatusID.MortalFlame_3643)
			|| !ActionTooltip.TryStatedPotency(flame.ID, out var potency) || potency <= 0f
			|| !TryFiller(out var fillerPotency, out var fillerTime))
		{
			return false;
		}

		var cost = fillerPotency * SpellTime(flame) / fillerTime;
		var ahead = TicksAhead(target);
		var bearer = OwnBearer(StatusID.MortalFlame_3643);
		if (bearer == null || bearer.EntityId == target.EntityId)
		{
			return float.IsPositiveInfinity(ahead) || potency * ahead > cost;
		}

		var behind = TicksAhead(bearer);
		return !float.IsPositiveInfinity(ahead) && !float.IsPositiveInfinity(behind) && potency * (ahead - behind) > cost;
	}

	// The ticks of a damage over time until the enemy's estimated death; without an estimate the enemy counts as long-lived.
	private static float TicksAhead(IBattleChara enemy)
	{
		var ttk = enemy.GetCorrectedTTK();
		return float.IsNaN(ttk) ? float.PositiveInfinity : TicksIn(ttk);
	}

	private static float TicksIn(float seconds) => MathF.Floor(seconds / (float)TimeSpan.FromMilliseconds(DotTickTracker.TickMs).TotalSeconds);

	/// <summary>
	/// Whether <paramref name="action"/>, a spell without a recast of its own, should go before Sonic Boom: it brings more
	/// potency per time over the enemies it reaches, and on a single target only without a longer cast - a longer cast costs
	/// the weaving room the Blue Mage's many abilities need, which is why Sonic Boom (1 s) is the filler at Blue Academy,
	/// WrathCombo and BossMod. True without Sonic Boom in the set or a figure in either text, so the old order stays
	/// (concept 01, "Füllreihenfolge").
	/// </summary>
	/// <param name="action">The spell, asked after its <c>CanUse</c> chose its targets.</param>
	protected bool OverSonicBoom(IBaseAction action)
	{
		if (!SonicBoomPvE.Info.IsOnSlot || !SonicBoomPvE.EnoughLevel)
		{
			return true;
		}

		var targets = Math.Max(1, action.Target.AffectedTargets?.Length ?? 1);
		if (!ActionTooltip.TryPotencyOn(action.AdjustedID, targets, out var potency)
			|| !ActionTooltip.TryPotencyOn(SonicBoomPvE.ID, 1, out var boom))
		{
			return true;
		}

		// In the Masked Carnivale each counts with what its target does to it (A647): nothing against an immune enemy, the
		// weakness factor against a weak one. An area spell's potency over its targets counts with its main target's factor.
		var target = action.Target.Target;
		var factor = CarnivaleFactor(action, target);
		var boomFactor = CarnivaleFactor(SonicBoomPvE, target);
		if (potency * factor / SpellTime(action) <= boom * boomFactor / SpellTime(SonicBoomPvE))
		{
			return false;
		}

		// A target weaker to it than to Sonic Boom: the doubled hit outweighs the weaving room a longer cast costs.
		return targets > 1 || factor > boomFactor || action.Info.CastTime <= SonicBoomPvE.Info.CastTime;
	}

	/// <summary>
	/// The most stacks of Spick-and-span the Status sheet allows, 0 without a row (Deep Clean then never goes).
	/// </summary>
	protected static byte SpickAndSpanMaxStacks
	{
		get
		{
			// Kept only once read: a lookup before the sheet is there answers 0 now and is asked again (A946).
			if (_spickAndSpanMaxStacks is { } known)
			{
				return known;
			}

			if (!Service.GetSheet<Lumina.Excel.Sheets.Status>().TryGetRow((uint)StatusID.Spickandspan, out var row))
			{
				return 0;
			}

			_spickAndSpanMaxStacks = row.MaxStacks;
			return row.MaxStacks;
		}
	}

	private static byte? _spickAndSpanMaxStacks;

	/// <summary>
	/// Whether a spell sharing its recast with Chelonian Gate - the Rose of Destruction, Ruby Dynamics - may take it: always,
	/// except under tank mimicry with the gate in the set while a tankbuster on the player is announced within that recast;
	/// then the gate keeps it for the hit (concept 01, "Gemeinsame Abklingzeit mit der Barriere", A946). Without an
	/// announcement the damage goes, and an unannounced buster meets the tank without the gate.
	/// </summary>
	/// <param name="spell">The spell that would take the shared recast.</param>
	protected bool MayTakeGateRecast(IBaseAction spell)
	{
		return !IsTank || !ChelonianGatePvE.Info.IsOnSlot || !TankbusterOnMeWithin(spell.Cooldown.RecastTimeOneChargeRaw);
	}

	/// <summary>
	/// Whether Peat Pelt opens a Deep Clean for the tank (concept 01, "Mjam Mjam Matschkuchen und Großes Reinemachen", A942): Deep Clean in
	/// the set and at level, Peat Pelt reaching more than one enemy, and Spick-and-span missing or ending before both land.
	/// </summary>
	/// <param name="pelt">Peat Pelt, asked after its <c>CanUse</c> chose its targets.</param>
	protected bool PeatPeltOpensDeepClean(IBaseAction pelt)
	{
		return IsTank && DeepCleanPvE.Info.IsOnSlot && DeepCleanPvE.EnoughLevel
			&& (pelt.Target.AffectedTargets?.Length ?? 0) > 1
			&& StatusHelper.PlayerWillStatusEnd(SpellTime(pelt) + SpellTime(DeepCleanPvE), true, StatusID.Spickandspan);
	}

	/// <summary>
	/// Whether the player's HP, shields left out, is below the share the text of <paramref name="action"/> states ("when your
	/// HP is below 20%", Revenge Blast): the game reads HP, a shield does not lift it. False without a figure in the text.
	/// </summary>
	protected static bool HealthBelowStated(ActionID action)
	{
		return Player is { MaxHp: > 0 } player && ActionTooltip.TryStatedHealthBelow((uint)action, out var below)
			&& player.CurrentHp < player.MaxHp * below;
	}

	/// <summary>
	/// Whether the player's HP, shields left out, is above the share of maximum HP the text of <paramref name="action"/>
	/// says it consumes (Wild Rage, 50%), so paying it leaves HP. False without a figure in the text.
	/// </summary>
	protected static bool HealthAboveStatedCost(ActionID action)
	{
		return Player is { MaxHp: > 0 } player && ActionTooltip.TryStatedHealthCost((uint)action, out var cost)
			&& player.CurrentHp > player.MaxHp * cost;
	}

	/// <summary>
	/// Whether Revenge Blast at its raised potency beats the filler in the time it takes, its target's Carnivale factor
	/// counted (concept 01, "Rachestoß", A941). Asked after its <c>CanUse</c>, whose check holds the HP below the stated share.
	/// </summary>
	/// <param name="blast">Revenge Blast, asked after its <c>CanUse</c> chose its target.</param>
	protected bool RaisedPotencyBeatsFiller(IBaseAction blast)
	{
		return ActionTooltip.TryRaisedPotencyLowHealth(blast.ID, out var raised)
			&& TryFiller(out var fillerPotency, out var fillerTime)
			&& raised * CarnivaleFactor(blast, blast.Target.Target) / SpellTime(blast) > fillerPotency / fillerTime;
	}

	/// <summary>
	/// Whether the 15 s of Waning Nocturne put anyone at risk (concept 01, "Mondflöte", "Sicherheit"): tank or healer mimicry,
	/// a member in the critical class or an announced area cast that would put one there, the player's own health carried
	/// forward over the window into the critical class, a raidwide BossModReborn predicts within the window, or a tankbuster
	/// on the player within it. Where the chance is measured: the health trend, the announcement, BossModReborn's timeline;
	/// without a module only the first two.
	/// </summary>
	/// <param name="why">The reason it is not safe, or empty.</param>
	/// <returns>True when nothing of that holds.</returns>
	protected bool MoonFluteSafe(out string why)
	{
		if (IsTank || IsHealer)
		{
			why = IsTank ? "tank mimicry: Waning Nocturne leaves no mitigation" : "healer mimicry: Waning Nocturne leaves no heals";
			return false;
		}

		if (AreaDefenseDanger(out var danger))
		{
			why = danger;
			return false;
		}

		var window = TryMoonFluteText(out _, out var waxing, out var waning) ? waxing + waning : 0f;
		if (PlayerFallsWithin(window))
		{
			why = "the player's health, carried forward over the window, falls into the critical class";
			return false;
		}

		if (BMRRaidwideWithin(window))
		{
			why = $"BossMod predicts a raidwide in {BMRRaidwideIn:F0} s";
			return false;
		}

		if (TankbusterOnMeWithin(window))
		{
			why = "a tankbuster on the player is announced within the window";
			return false;
		}

		why = string.Empty;
		return true;
	}

	private static uint _setWrittenId;

	private static uint _setWrittenIn;

	private static uint[]? _setSeen;

	private static bool _setEditedByPlayer;

	/// <summary>
	/// Writes one improvement of the active set per call, out of combat (concept 01, "Verbessern statt ersetzen"): the
	/// filler where it is missing, the partners of the chains one part of which is in the set, then damage spells with a
	/// recast from recast groups the set lacks. It takes only free slots or slots whose spell RSR does not cast at this
	/// level - a plain-potency spell that is neither the best single-target nor the best area filler, or a fixed-damage
	/// spell that does not beat the filler. Cooldowns in the set stay, as do heals, defence, movement,
	/// mimicry, raises, interrupts and every spell with an additional effect stay. A slot is written only while its spell
	/// does not recast. After a write nothing more is written until the slot shows the new spell, so a write the game
	/// refuses - a duty that forbids changing the set - stops the improvement in that area.
	/// </summary>
	protected unsafe void ImproveActiveSet()
	{
		var player = Player;
		var manager = FFXIVClientStructs.FFXIV.Client.Game.ActionManager.Instance();
		// Not between areas: the slots are read only in a valid frame, and a write during the load would land on a set the
		// game is still replacing (A576 calls this every frame, RSR on or off).
		if (DataCenter.InCombat || player == null || player.IsDead || player.IsCasting || player.TargetObject != null
			|| manager == null || manager->ActionQueued || WeaponTotal <= 0f
			|| ECommons.DalamudServices.Svc.Condition[Dalamud.Game.ClientState.Conditions.ConditionFlag.BetweenAreas]
			|| ECommons.DalamudServices.Svc.Condition[Dalamud.Game.ClientState.Conditions.ConditionFlag.BetweenAreas51])
		{
			return;
		}

		// While the window writes a set for a Masked Carnivale stage, the improver waits (A627).
		if (CarnivaleApplying)
		{
			return;
		}

		var slots = DataCenter.BluSlots;

		// A set the player changed themselves - a saved set loaded, a spell for a Masked Carnivale stage put in - is
		// the player's: from then on RSR writes nothing into it in this session. Inside the Carnivale never.
		if (_setSeen != null && !_setEditedByPlayer)
		{
			for (var i = 0; i < slots.Length && i < _setSeen.Length; i++)
			{
				if (slots[i] != _setSeen[i] && !(i == _setWrittenSlot && slots[i] == _setWrittenId))
				{
					_setEditedByPlayer = true;
					DefenseTrace.Line($"blue mage set: changed by the player in slot {i + 1} - RSR leaves the set alone for this session");
					break;
				}
			}
		}

		_setSeen = (uint[])slots.Clone();
		if (_setEditedByPlayer || DataCenter.IsInMaskedCarnivale)
		{
			return;
		}

		if (_setWrittenSlot >= 0)
		{
			if (DataCenter.TerritoryID != _setWrittenIn)
			{
				_setWrittenSlot = -1;
			}
			else if (_setWrittenSlot < slots.Length && slots[_setWrittenSlot] == _setWrittenId)
			{
				DefenseTrace.Line($"blue mage set: slot {_setWrittenSlot + 1} now holds #{_setWrittenId}");
				_setWrittenSlot = -1;
			}

			return;
		}

		if (!TryPlanSetChange(slots, out var slot, out var add, out var why))
		{
			return;
		}

		var old = slots[slot];
		manager->AssignBlueMageActionToSlot(slot, add.ID);
		_setWrittenSlot = slot;
		_setWrittenId = add.ID;
		_setWrittenIn = DataCenter.TerritoryID;
		DefenseTrace.Line($"blue mage set: slot {slot + 1} #{old} -> {add.Name} #{add.ID} ({why})");
	}

	/// <summary>
	/// Finds the next single change that improves the active Blue Mage spell set: a missing filler, chain partner or
	/// damage cooldown, and the slot it goes to. Uses only empty slots or fillers RSR would not cast; false when
	/// nothing improves.
	/// </summary>
	private bool TryPlanSetChange(uint[] slots, out int slot, out IBaseAction add, out string why)
	{
		slot = -1;
		add = null!;
		why = string.Empty;

		var inSet = new Dictionary<uint, IBaseAction>();
		var learned = new List<IBaseAction>();
		foreach (var action in AllBaseActions)
		{
			if (action == null || action.Action.ClassJob.RowId != (uint)ECommons.ExcelServices.Job.BLU || !action.EnoughLevel
				|| !action.Info.IsQuestUnlocked())
			{
				continue;
			}

			if (Array.IndexOf(slots, action.ID) >= 0)
			{
				inSet[action.ID] = action;
			}
			else
			{
				learned.Add(action);
			}
		}

		// The best single-target and the best area filler in the set stay; every other plain filler can make room.
		IBaseAction? bestSingle = null, bestArea = null;
		float single = 0f, area = 0f;
		foreach (var action in inSet.Values)
		{
			if (!IsPlainFiller(action))
			{
				continue;
			}

			var time = SpellTime(action);
			if (ActionTooltip.TryPotencyOn(action.ID, 1, out var one) && one / time > single)
			{
				single = one / time;
				bestSingle = action;
			}

			if (action.Action.EffectRange > 0 && ActionTooltip.TryPotencyOn(action.ID, 1 + 1, out var two) && two / time > area)
			{
				area = two / time;
				bestArea = action;
			}
		}

		bool Removable(IBaseAction action)
		{
			if (IsPlainFiller(action))
			{
				return action != bestSingle && action != bestArea;
			}

			if (!ActionTooltip.TryFixedDamage(action.ID, out var fixedDamage) || action.Cooldown.RecastTimeOneChargeRaw > WeaponTotal)
			{
				return false;
			}

			var filler = FillerDamageOver(SpellTime(action));
			return !float.IsNaN(filler) && fixedDamage <= filler;
		}

		// What comes in, first to last: the filler, the partners of chains in the set, cooldowns of missing recast groups.
		var wanted = new List<(IBaseAction Spell, float Value, string Why)>();
		if (learned.Contains(SonicBoomPvE))
		{
			wanted.Add((SonicBoomPvE, 0f, "the filler"));
		}

		void Pair(IBaseAction part, IBaseAction partner, string chain)
		{
			if (inSet.ContainsKey(part.ID) && learned.Contains(partner) && !wanted.Exists(w => w.Spell == partner))
			{
				wanted.Add((partner, 0f, chain));
			}
		}

		Pair(TripleTridentPvE, WhistlePvE, "Whistle before Triple Trident");
		Pair(TripleTridentPvE, TinglePvE, "Tingle before Triple Trident");
		Pair(WingedReprobationPvE, ConvictionMarcatoPvE, "Conviction Marcato after Winged Redemption");
		Pair(TheRamsVoicePvE, UltravibrationPvE, "Ultravibration after the Ram's Voice");
		Pair(BlackKnightsTourPvE, WhiteKnightsTourPvE, "the Knight's Tour cycle");
		Pair(WhiteKnightsTourPvE, BlackKnightsTourPvE, "the Knight's Tour cycle");
		Pair(PeripheralSynthesisPvE, MustardBombPvE, "Mustard Bomb on Lightheaded");
		Pair(MatraMagicPvE, BristlePvE, "Bristle before Matra Magic");
		Pair(SongOfTormentPvE, BristlePvE, "Bristle before Song of Torment");
		Pair(BreathOfMagicPvE, BristlePvE, "Bristle before Breath of Magic");
		Pair(PeatPeltPvE, DeepCleanPvE, "Deep Clean after Peat Pelt");
		Pair(DeepCleanPvE, PeatPeltPvE, "Peat Pelt before Deep Clean");

		// Mortal Flame pays from about six ticks on, on any target living longer; whether it goes on a target the rotation
		// decides in the fight (concept 01, "Ewige Flammen", A945).
		if (learned.Contains(MortalFlamePvE) && !inSet.ContainsKey(MortalFlamePvE.ID) && !wanted.Exists(w => w.Spell == MortalFlamePvE))
		{
			wanted.Add((MortalFlamePvE, 0f, "damage over time until the target dies"));
		}

		var groupsInSet = new HashSet<byte>();
		foreach (var action in inSet.Values)
		{
			groupsInSet.Add(action.Cooldown.CoolDownGroup);
		}

		var cooldowns = new List<(IBaseAction Spell, float Value, string Why)>();
		foreach (var action in learned)
		{
			var value = CooldownValue(action);
			if (value <= 0f || groupsInSet.Contains(action.Cooldown.CoolDownGroup))
			{
				continue;
			}

			var index = cooldowns.FindIndex(c => c.Spell.Cooldown.CoolDownGroup == action.Cooldown.CoolDownGroup);
			if (index < 0)
			{
				cooldowns.Add((action, value, "a damage cooldown the set lacks"));
			}
			else if (cooldowns[index].Value < value)
			{
				cooldowns[index] = (action, value, "a damage cooldown the set lacks");
			}
		}

		cooldowns.Sort((a, b) => b.Value.CompareTo(a.Value));
		wanted.AddRange(cooldowns);

		foreach (var (spell, value, reason) in wanted)
		{
			// A free slot first, then a filler RSR does not cast. A cooldown in the set stays: which one to hold there is the
			// player's choice. A slot whose spell recasts is left alone.
			var best = -1;
			var bestHeld = float.MaxValue;
			for (var i = 0; i < slots.Length; i++)
			{
				float held;
				if (slots[i] == 0)
				{
					held = -1f;
				}
				else if (!inSet.TryGetValue(slots[i], out var heldAction) || heldAction.Cooldown.IsCoolingDown)
				{
					continue;
				}
				else if (Removable(heldAction))
				{
					held = 0f;
				}
				// The best single-target filler gives way to Sonic Boom where that brings more potency a second.
				else if (heldAction == bestSingle && spell == SonicBoomPvE
					&& ActionTooltip.TryPotencyOn(spell.ID, 1, out var boom) && boom / SpellTime(spell) > single)
				{
					held = 0f;
				}
				else
				{
					continue;
				}

				if (held < bestHeld)
				{
					bestHeld = held;
					best = i;
				}
			}

			if (best >= 0)
			{
				slot = best;
				add = spell;
				why = reason;
				return true;
			}
		}

		NoteLeftOut(wanted, inSet);
		return false;
	}

	// A spell RSR uses only as a filler: no recast of its own, one plain potency in its text and no additional effect,
	// interrupt or enmity - so taking it out costs nothing a better filler does not give.
	private static bool IsPlainFiller(IBaseAction action)
	{
		var text = ActionTooltip.Text(action.ID);
		return !action.Setting.IsFriendly && action.Cooldown.RecastTimeOneChargeRaw <= WeaponTotal
			&& ActionTooltip.TryPlainPotency(action.ID, out _)
			&& !text.Contains("Additional Effect", StringComparison.Ordinal) && !text.Contains("nterrupt", StringComparison.Ordinal)
			&& !text.Contains("enmity", StringComparison.Ordinal);
	}

	// The potency a second a damaging spell with a recast of its own brings over a long fight: all its hits, charges and
	// damage over time, as the Moon Flute's window counts them, less the filler in the GCDs it takes, over the recast. Zero
	// for anything else and for a spell that brings less than the filler (concept 01, "Verbessern statt ersetzen", A1512).
	private float CooldownValue(IBaseAction action)
	{
		var recast = action.Cooldown.RecastTimeOneChargeRaw * action.Cooldown.MaxCharges;
		_ = TryFiller(out var filler, out _);
		if (action.Setting.IsFriendly || action.Cooldown.RecastTimeOneChargeRaw <= WeaponTotal
			|| !TryWindowPotency(action, filler, out var potency, out var gcds))
		{
			return 0f;
		}

		// Over a long fight a channel holds the fillers of its length back; at the end of Waxing it costs none.
		var taken = IsDamageChannel(action) && ActionTooltip.TryStatedDuration(action.ID, out var lasts) ? lasts / WeaponTotal : gcds;
		return Math.Max(0f, potency - (taken * filler)) / recast;
	}

	private static readonly HashSet<uint> _setLeftOut = [];
	private static bool _setLeftOutNoted;

	// Which learned spells of value found no slot, once per state of the set. While a spell in the set recasts, its slot
	// cannot be judged.
	private static void NoteLeftOut(List<(IBaseAction Spell, float Value, string Why)> wanted, Dictionary<uint, IBaseAction> inSet)
	{
		foreach (var action in inSet.Values)
		{
			if (action.Cooldown.IsCoolingDown)
			{
				return;
			}
		}

		var known = _setLeftOutNoted && wanted.Count == _setLeftOut.Count;
		foreach (var (spell, _, _) in wanted)
		{
			known &= _setLeftOut.Contains(spell.ID);
		}

		if (known)
		{
			return;
		}

		_setLeftOutNoted = true;
		_setLeftOut.Clear();
		var text = new System.Text.StringBuilder("blue mage set: ");
		text.Append(wanted.Count == 0 ? "every learned spell of value has its slot" : "no slot for");
		foreach (var (spell, value, why) in wanted)
		{
			text.Append(_setLeftOut.Count == 0 ? " " : ", ").Append($"{spell.Name} #{spell.ID} ({why}");
			text.Append(value > 0f ? $", {value:F1} potency a second)" : ")");
			_ = _setLeftOut.Add(spell.ID);
		}

		DefenseTrace.Line(text.ToString());
	}

	/// <summary>
	/// Whether the player's health, carried forward over what is left of Waxing Nocturne and the whole of Waning Nocturne,
	/// falls into the critical class: the one case for Diamondback at the end of Waxing, which turns it into Waning at once
	/// and roots the player for its duration (concept 01, "Diamantrücken").
	/// </summary>
	protected bool PlayerFallsInWaning
		=> TryMoonFluteText(out _, out _, out var waning)
			&& PlayerFallsWithin(StatusHelper.PlayerStatusTime(true, StatusID.WaxingNocturne) + waning);
}
