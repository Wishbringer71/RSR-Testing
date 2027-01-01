using ECommons.DalamudServices;
using RotationSolver.Engine.State;

namespace RotationSolver.Rotations.Limited.BlueMage;

public partial class BlueMageRotation
{
	/// <summary>One damaging spell as the Moon Flute plan weighs it.</summary>
	/// <param name="Group">Its recast group; only the stronger of two that share one goes in a window.</param>
	/// <param name="Potency">What one use, or its whole chain, deals to one enemy.</param>
	/// <param name="Gcds">The GCDs it takes, with the enhancers cast before it; 0 for an ability.</param>
	/// <param name="Ready">Seconds until it is ready.</param>
	/// <param name="Recast">Seconds from one use to the next.</param>
	/// <param name="OverTime">Whether its potency falls over its recast, so a dying enemy takes only a share.</param>
	/// <param name="Bleeds">Whether it lays Bleeding, which the next such spell replaces: a window takes one of them.</param>
	private readonly record struct WindowSpell(int Group, float Potency, int Gcds, float Ready, float Recast, bool OverTime, bool Bleeds)
	{
		public float Rate => Potency / Recast;

		public float PerGcd => Gcds == 0 ? float.PositiveInfinity : Potency / Gcds;
	}

	/// <summary>The best Moon Flute window within reach.</summary>
	/// <param name="Delay">Seconds from the next GCD until the flute should be cast; 0 when it should go now.</param>
	/// <param name="WaxingIn">Seconds until Waxing Nocturne begins.</param>
	/// <param name="Raise">The share the flute adds to damage.</param>
	/// <param name="Net">What the window gains over what it costs, in potency.</param>
	/// <param name="Burst">The potency of the spells that fall into it.</param>
	/// <param name="Cost">What its GCDs and the spells held or barred cost, in potency.</param>
	/// <param name="HoldCostPerSecond">What holding the spells ready now costs per second, in potency.</param>
	/// <param name="Cycle">The longest recast in the window: how long a spell without one, Mortal Flame, counts for.</param>
	private protected readonly record struct MoonFlutePlan(float Delay, float WaxingIn, float Raise, float Net, float Burst, float Cost, float HoldCostPerSecond, float Cycle);

	private readonly List<WindowSpell> _windowSpells = [];

	/// <summary>
	/// The Moon Flute window that gains most among those that begin with the next GCD or up to Waxing's length later (concept
	/// 01, "Mondflöte", A1511; the figures: moon_flute_model.py). False when none gains anything.
	/// </summary>
	/// <remarks>
	/// Gained: the raise on every damaging spell ready a GCD before Waxing ends at the latest, by potency per GCD until its
	/// GCDs are full, and on the filler for the rest. Lost: the flute's GCD and those of Waning at the filler's potency, and
	/// by its potency per second of recast every spell that is held for the window or stands still in Waning. A later start
	/// counts less by the share of a cycle it costs. Where the target is the last enemy and its time to kill is known, all
	/// of it counts only up to then. No window whose Waxing BossModReborn's predicted downtime cuts.
	/// </remarks>
	private protected bool TryPlanMoonFlute(out MoonFlutePlan plan)
	{
		plan = default;
		var gcd = WeaponTotal;
		if (gcd <= 0f || !TryMoonFluteText(out var damageUp, out var waxing, out var waning) || !TryFiller(out var filler, out _))
		{
			return false;
		}

		CollectWindowSpells(filler);
		var cycle = 0f;
		var hold = 0f;
		foreach (var spell in _windowSpells)
		{
			cycle = Math.Max(cycle, spell.Recast);
			hold += spell.Ready <= 0f ? spell.Rate : 0f;
		}

		if (cycle <= 0f)
		{
			return false;
		}

		var left = float.PositiveInfinity;
		if (NumberOfHostilesInRange <= 1 && HostileTarget is { } target && target.GetCorrectedTTK() is var ttk && !float.IsNaN(ttk))
		{
			left = ttk;
		}

		var raise = damageUp / 100f;
		var lead = WeaponRemain + SpellTime(MoonFlutePvE);
		var best = 0f;
		for (var delay = 0f; delay <= waxing; delay += gcd)
		{
			var start = lead + delay;
			var span = left - start;
			if (span <= 0f || BMRDowntimeWithin(start + waxing))
			{
				break;
			}

			var gainSpan = Math.Min(waxing, span);
			var lossSpan = Math.Min(waning, Math.Max(0f, span - waxing));
			var burst = WindowBurst(start, gainSpan, lossSpan, span, gcd, raise, out var taken, out var held);
			var cost = (filler * (1f + (lossSpan / gcd))) + held;
			var net = (raise * (burst + (filler * Math.Max(0f, (gainSpan / gcd) - taken)))) - cost;
			var worth = net * (1f - (delay / cycle));
			if (worth > best)
			{
				best = worth;
				plan = new(delay, start, raise, net, burst, cost, hold, cycle);
			}
		}

		return best > 0f;
	}

	// What falls into a Waxing that begins at start, and what the spells held for it or barred in Waning cost.
	/// <summary>
	/// What falls into a Waxing that begins at start, and what the spells held for it or barred in Waning cost. Of the
	/// spells that lay Bleeding only the first that fits counts.
	/// </summary>
	private float WindowBurst(float start, float gainSpan, float lossSpan, float left, float gcd, float raise, out int taken, out float held)
	{
		var burst = 0f;
		taken = 0;
		held = 0f;
		var bleeds = false;
		foreach (var spell in _windowSpells)
		{
			// Nightbloom comes first, as an ability; Song of Torment beside it would only lose its ticks (concept 01, "Bluten").
			if (spell.Bleeds && bleeds)
			{
				continue;
			}

			var share = spell.OverTime ? Math.Min(1f, left / spell.Recast) : 1f;
			var ready = Math.Max(0f, spell.Ready);
			if (ready < start)
			{
				if (start - ready < raise * spell.Recast)
				{
					held += (start - ready) * spell.Rate * share;
					ready = start;
				}
				else
				{
					ready += spell.Recast;
				}
			}

			if (ready <= start + gainSpan - (Math.Max(1, spell.Gcds) * gcd) && (taken + spell.Gcds) * gcd <= gainSpan)
			{
				burst += spell.Potency * share;
				taken += spell.Gcds;
				bleeds |= spell.Bleeds;
			}
			else if (ready < start + gainSpan + lossSpan)
			{
				held += (start + gainSpan + lossSpan - ready) * spell.Rate * share;
			}
		}

		return burst;
	}

	/// <summary>
	/// Fills the list of spells worth casting in a Moon Flute window: ready time, recast, casts needed and potency
	/// beyond the filler, best per GCD first. Covers slotted damage spells on longer recasts and damage over time.
	/// </summary>
	private void CollectWindowSpells(float filler)
	{
		_windowSpells.Clear();
		var cycle = 0f;
		foreach (var action in AllBaseActions)
		{
			if (action == null || action.ID == MoonFlutePvE.ID || action.Setting.IsFriendly || !action.Info.IsOnSlot
				|| !Presses(action) || action.Cooldown.RecastTimeOneChargeRaw <= WeaponTotal
				|| !MayTakeSharedRecast(action) || !KnockbackHarmless(action)
				|| !TryWindowPotency(action, filler, out var potency, out var gcds))
			{
				continue;
			}

			var charges = action.Cooldown.MaxCharges;
			var ready = charges > 1
				? action.Cooldown.IsCoolingDown ? action.Cooldown.RecastTimeRemain : 0f
				: action.Cooldown.HasOneCharge ? 0f : action.Cooldown.RecastTimeRemainOneChargeRaw;
			var recast = action.Cooldown.RecastTimeOneChargeRaw * charges;
			cycle = Math.Max(cycle, recast);
			AddWindowSpell(new(action.Cooldown.CoolDownGroup, potency, gcds, ready, recast, false, LaysBleeding(action)));
		}

		AddOverTime(BreathOfMagicPvE, StatusID.BreathOfMagic, filler);
		AddOverTime(SongOfTormentPvE, StatusID.None, filler);
		if (MortalFlamePvE.Info.IsOnSlot && Presses(MortalFlamePvE) && cycle > 0f && OwnBearer(StatusID.MortalFlame_3643) == null
			&& !LeftToAnotherBlueMage(StatusID.MortalFlame_3643) && ActionTooltip.TryStatedPotency(MortalFlamePvE.ID, out var tick))
		{
			AddWindowSpell(Boosted(-(int)MortalFlamePvE.ID, tick * TicksIn(cycle), 0f, cycle, filler, false));
		}

		_windowSpells.Sort(static (a, b) => b.PerGcd.CompareTo(a.PerGcd));
	}

	/// <summary>
	/// Adds a spell to the Moon Flute window list; of several in the same recast group only the one with the highest
	/// potency stays.
	/// </summary>
	private void AddWindowSpell(WindowSpell spell)
	{
		for (var i = 0; i < _windowSpells.Count; i++)
		{
			if (_windowSpells[i].Group == spell.Group)
			{
				if (_windowSpells[i].Potency < spell.Potency)
				{
					_windowSpells[i] = spell;
				}

				return;
			}
		}

		_windowSpells.Add(spell);
	}

	// A damage over time without a recast is ready when its own effect ends. Only one Breath of Magic runs at a time, so its
	// bearer decides; Song of Torment is asked at the enemy RSR attacks.
	private void AddOverTime(IBaseAction spell, StatusID single, float filler)
	{
		if (!spell.Info.IsOnSlot || !Presses(spell) || !ActionTooltip.TryStatedDuration(spell.ID, out var lasts) || lasts <= 0f
			|| (single != StatusID.None && LeftToAnotherBlueMage(single)))
		{
			return;
		}

		var bearer = single == StatusID.None ? AttackTarget : OwnBearer(single);
		var statuses = spell.Setting.TargetStatusProvide ?? [];
		var ready = bearer != null && bearer.HasStatus(true, statuses) ? bearer.StatusTime(true, statuses) : 0f;
		AddWindowSpell(Boosted(-(int)spell.ID, PotencyOverTime(spell, lasts), ready, lasts, filler, LaysBleeding(spell)));
	}

	private static bool LaysBleeding(IBaseAction spell)
		=> spell.Setting.TargetStatusProvide is { } statuses && Array.IndexOf(statuses, StatusID.Bleeding_1714) >= 0;

	// Bristle before the spell, where its raise is worth more than the filler in its GCD.
	private WindowSpell Boosted(int group, float potency, float ready, float recast, float filler, bool bleeds)
	{
		var pays = BristleGain(potency) > filler;
		return new(group, pays ? potency + BristleGain(potency) : potency, pays ? 1 + 1 : 1, ready, recast, true, bleeds);
	}

	/// <summary>What Bristle adds to a spell of that potency; 0 without Bristle in the set or a figure in its text.</summary>
	private protected float BristleGain(float potency)
		=> BristlePvE.Info.IsOnSlot && BristlePvE.EnoughLevel && ActionTooltip.TryNextSpellShare(BristlePvE.ID, out var share)
			? potency * share / 100f
			: 0f;

	/// <summary>
	/// The potency <paramref name="spell"/> deals over <paramref name="seconds"/> of its damage over time, its first hit
	/// included where its text states one beside the ticks.
	/// </summary>
	private protected static float PotencyOverTime(IBaseAction spell, float seconds)
	{
		if (!ActionTooltip.TryStatedPotency(spell.ID, out var first))
		{
			return 0f;
		}

		return ActionTooltip.TryStatedDamageOverTime(spell.ID, out var tick, out var lasts)
			? first + (tick * TicksIn(Math.Min(seconds, lasts)))
			: first * TicksIn(seconds);
	}

	// The whole potency of one use, or of the chain a use begins, on one enemy, with the enhancers the set holds for it.
	private bool TryWindowPotency(IBaseAction action, float filler, out float potency, out int gcds)
	{
		gcds = action.Info.IsRealGCD ? 1 : 0;
		if (!ActionTooltip.TryPotencyOn(action.ID, 1, out potency))
		{
			return false;
		}

		if (IsDamageChannel(action))
		{
			potency = ChannelPotency(action);
			return potency > 0f;
		}

		if (action.ID == MatraMagicPvE.ID)
		{
			potency = MatraPotency;
			if (BristleGain(potency) > filler)
			{
				potency += BristleGain(potency);
				gcds++;
			}

			return true;
		}

		if (action.ID == TripleTridentPvE.ID)
		{
			if (TinglePvE.Info.IsOnSlot && ActionTooltip.TryNextSpellPotency(TinglePvE.ID, out var added))
			{
				potency += added;
				gcds++;
			}

			if (WhistlePvE.Info.IsOnSlot && ActionTooltip.TryNextSpellShare(WhistlePvE.ID, out var share))
			{
				potency *= 1f + (share / 100f);
				gcds++;
			}
		}
		else if (action.ID == WingedReprobationPvE.ID && ActionTooltip.TryStackPotency(action.ID, out var last, out var stacks))
		{
			var throws = Math.Max(1, (int)stacks - StatusHelper.PlayerStatusStack(true, StatusID.WingedReprobation));
			potency = (potency * (throws - 1)) + last;
			gcds = throws;
			return true;
		}
		else if (action.ID == SeaShantyPvE.ID && ActionTooltip.TryWeatherPotency(action.ID, CurrentWeather, out var raised))
		{
			potency = raised;
		}
		else if (action.Cooldown.MaxCharges > 1)
		{
			// Surpanakha: each use of the chain raises the next one.
			_ = ActionTooltip.TryChainRise(action.ID, out var rise);
			var chain = 0f;
			for (var use = 0; use < action.Cooldown.MaxCharges; use++)
			{
				chain += potency * (1f + (use * rise / 100f));
			}

			potency = chain;
		}

		potency *= ActionTooltip.HitsOf(action.ID);
		if (ActionTooltip.TryStatedDamageOverTime(action.ID, out var tick, out var lasts))
		{
			potency += tick * TicksIn(lasts);
		}

		return potency > 0f;
	}

	/// <summary>The potency of all hits of Matra Magic, under damage mimicry its raised one.</summary>
	private protected float MatraPotency
		=> (IsDPS && ActionTooltip.TryMimicryPotency(MatraMagicPvE.ID, out var hit)) || ActionTooltip.TryPotencyOn(MatraMagicPvE.ID, 1, out hit)
			? hit * ActionTooltip.HitsOf(MatraMagicPvE.ID)
			: 0f;

	private static byte _weatherId;
	private static string _weatherName = string.Empty;

	// The weather over the player by its English name, as the effect texts name it; empty where the game names none.
	private static unsafe string CurrentWeather
	{
		get
		{
			var manager = FFXIVClientStructs.FFXIV.Client.Game.WeatherManager.Instance();
			var id = manager == null ? (byte)0 : manager->GetCurrentWeather();
			if (id != _weatherId)
			{
				_weatherId = id;
				_weatherName = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Weather>(Dalamud.Game.ClientLanguage.English)
					.TryGetRow(id, out var row) ? row.Name.ToString() : string.Empty;
			}

			return _weatherName;
		}
	}

	/// <summary>The living enemy that carries the player's own <paramref name="status"/>, null when none does.</summary>
	private protected static IBattleChara? OwnBearer(StatusID status)
	{
		// One RSR may not attack for a phase burns on, and the effect comes back with it (A1850).
		foreach (var hostile in DataCenter.LivingEnemies)
		{
			if (hostile is { IsDead: false } && hostile.HasStatus(true, status))
			{
				return hostile;
			}
		}

		return null;
	}

	/// <summary>
	/// Whether a living enemy carries another player's <paramref name="status"/>: only one Breath of Magic and one Mortal
	/// Flame run at a time, and a second Blue Mage's replaces the first (concept 01, "Ewige Flammen", A1511).
	/// </summary>
	private protected static bool AnotherPlayerBurns(StatusID status)
	{
		foreach (var hostile in DataCenter.LivingEnemies)
		{
			if (hostile is { IsDead: false } && hostile.HasStatus(false, status) && !hostile.HasStatus(true, status))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether RSR leaves a damage over time only one of which runs to another Blue Mage: his already burns, or the player
	/// would lay it under Mighty Guard, whose 40% less damage it keeps for its whole time, while another Blue Mage of the party
	/// lives. Basic Instinct lifts that penalty (concept 01, "Ewige Flammen", A1751).
	/// </summary>
	private protected static bool LeftToAnotherBlueMage(StatusID status)
	{
		if (AnotherPlayerBurns(status))
		{
			return true;
		}

		if (HasBasicInstinct || !StatusHelper.PlayerHasStatus(true, StatusID.MightyGuard))
		{
			return false;
		}

		foreach (var member in PartyMembers)
		{
			if (!member.IsDead && member.EntityId != Player?.EntityId && member.ClassJob.RowId == (uint)ECommons.ExcelServices.Job.BLU)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Whether <paramref name="action"/> may take the recast it shares with a defence: the Rose and Ruby Dynamics Chelonian
	/// Gate's (<see cref="MayTakeGateRecast"/>), Matra Magic that of Dragon Force under tank and of Angel's Snack under healer
	/// mimicry - 120 s for 190 potency more than the filler, and no announcement reaches that far ahead (concept 01,
	/// "Gemeinsame Abklingzeit mit Drachenkraft und Engelspeise", A1511).
	/// </summary>
	private protected bool MayTakeSharedRecast(IBaseAction action)
	{
		if (action.ID == MatraMagicPvE.ID)
		{
			return !(IsTank && DragonForcePvE.Info.IsOnSlot) && !(IsHealer && AngelsSnackPvE.Info.IsOnSlot);
		}

		return (action.ID != TheRoseOfDestructionPvE.ID && action.ID != RubyDynamicsPvE.ID) || MayTakeGateRecast(action);
	}

	/// <summary>
	/// Whether the knockback <paramref name="action"/> states in its text throws nobody out of the fight's order: true
	/// without one; on enemies of boss rank; on any other only while the player fights it alone. One that takes members too
	/// never goes with a living member beside the player (concept 01, "Zauber mit Rückstoß", A1511).
	/// </summary>
	private protected static bool KnockbackHarmless(IBaseAction action)
	{
		if (!ActionTooltip.KnocksBack(action.ID))
		{
			return true;
		}

		var alone = true;
		foreach (var member in PartyMembers)
		{
			alone &= member.IsDead || member.EntityId == Player?.EntityId;
		}

		if (alone && NumberOfHostilesInMaxRange <= 1)
		{
			return true;
		}

		if (!alone && ActionTooltip.KnocksMembersBack(action.ID))
		{
			return false;
		}

		var hit = action.Target.AffectedTargets;
		if (hit is not { Length: > 0 })
		{
			return AttackTarget?.IsBossFromIcon() ?? false;
		}

		foreach (var enemy in hit)
		{
			if (enemy != null && !enemy.IsBossFromIcon())
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// The potency per second <paramref name="action"/> brings over the enemies its <c>CanUse</c> chose, 0 where its text
	/// states none: the order among the fillers. Saintly Beam counts each enemy of a kind seen to be undead with its raised
	/// potency (concept 01, "Füllreihenfolge", A1511).
	/// </summary>
	private protected float FillerRate(IBaseAction action)
	{
		var targets = Math.Max(1, action.Target.AffectedTargets?.Length ?? 1);
		if (!ActionTooltip.TryPotencyOn(action.AdjustedID, targets, out var potency))
		{
			return 0f;
		}

		if (ActionTooltip.TryUndeadPotency(action.ID, out var undead) && ActionTooltip.TryPotencyOn(action.ID, 1, out var plain))
		{
			foreach (var enemy in action.Target.AffectedTargets ?? [])
			{
				potency += OwnHitWatch.IsUndead(enemy) ? undead - plain : 0f;
			}
		}

		return potency * CarnivaleFactor(action, action.Target.Target) / SpellTime(action);
	}
}
