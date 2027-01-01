namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	// The universal layer under every rule that holds back a defensive action (concept 08, "Die Abwehrsperren"). The
	// holds themselves are special rules of single jobs - a white mage stretching its party mitigation, a dark knight
	// keeping its burst window for damage, a machinist not weaving during Overheat - and each is right only while the
	// party is safe. That condition is the same for all of them, so it is asked here once: the survival of the party
	// comes before anything a hold saves (concept 09, "Rangordnung": no hold is checked before stage 1 is secured), and
	// a rule that sits on one job would leave the same situation open on every other.
	//
	// Not every early return is a hold of this kind. A hold that protects another safety rule
	// (Swiftcast kept for a raise, the Living Dead window, a heal ban) or one the game imposes
	// (no action possible at all) is not a strategic choice and does not come through here; nor is a
	// hold a setting's own text orders without exception (Prioritize Microcosmos, Prevent the use of
	// defense abilities during burst), because the setting text binds.
	//
	// Heals are held by the same layer where the hold is strategic. The single-target scope covers a
	// heal or defense on the player or a tank; HoldSelfHeal covers a heal only the player receives.

	/// <summary>
	/// Whether a strategic hold of an area defense stands. <paramref name="wanted"/> is the job's own
	/// reason to hold; the hold yields when the party is in danger (<see cref="AreaDefenseDanger"/>).
	/// </summary>
	/// <param name="wanted">The job rule's own verdict that the defense should wait.</param>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <returns>True while the hold stands.</returns>
	protected static bool HoldAreaDefense(bool wanted, string rule)
	{
		if (!wanted)
		{
			return false;
		}

		return Record("area", rule, !AreaDefenseDanger(out var why), why);
	}

	/// <summary>
	/// Whether a strategic hold of a single-target defense stands; it yields when the player or a
	/// tank is in danger (<see cref="SingleDefenseDanger"/>).
	/// </summary>
	/// <param name="wanted">The job rule's own verdict that the defense should wait.</param>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <returns>True while the hold stands.</returns>
	protected static bool HoldSingleDefense(bool wanted, string rule)
	{
		if (!wanted)
		{
			return false;
		}

		return Record("single", rule, !SingleDefenseDanger(out var why), why);
	}

	/// <summary>
	/// <see cref="HoldAreaDefense"/> for a hold that keeps a weave free for damage: it delays the defence and never drops
	/// it. It stands only while a later weave is still free before the announced hit; the last one belongs to the defence
	/// (concept 08, "Rückhaltung für Schaden: der letzte Einschub gehört der Abwehr").
	/// </summary>
	/// <param name="wanted">The job rule's own verdict that the defense should wait.</param>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <returns>True while the hold stands.</returns>
	protected static bool HoldAreaDefenseForDamage(bool wanted, string rule)
	{
		if (wanted && !LaterWeaveWithin(DataCenter.AreaDefenseOpenFor))
		{
			return Record("area", rule, false, LastWeaveReason);
		}

		return HoldAreaDefense(wanted, rule);
	}

	/// <summary>
	/// <see cref="HoldSingleDefense"/> for a hold that keeps a weave free for damage, with the same limit as
	/// <see cref="HoldAreaDefenseForDamage"/>. A pull without a tankbuster has no last weave: there the hold yields to
	/// danger alone.
	/// </summary>
	/// <param name="wanted">The job rule's own verdict that the defense should wait.</param>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <returns>True while the hold stands.</returns>
	protected static bool HoldSingleDefenseForDamage(bool wanted, string rule)
	{
		if (wanted && !LaterWeaveWithin(DataCenter.SingleDefenseOpenFor))
		{
			return Record("single", rule, false, LastWeaveReason);
		}

		return HoldSingleDefense(wanted, rule);
	}

	private const string LastWeaveReason = "the last weave before the announced hit";

	// The next weave opens after the coming GCD: its cast, where it has one, then the measured spacing of two presses, and
	// that spacing once more for an ability that goes ahead of the defence there. Before the first measurement no later
	// weave is counted on.
	/// <summary>
	/// True when the defence stays open longer than until the next weave: the rest of this GCD, the coming GCD's cast
	/// and twice the measured spacing of two presses, once for an ability that goes ahead of it. Always true for
	/// float.MaxValue; otherwise false before the first measurement.
	/// </summary>
	private static bool LaterWeaveWithin(float openFor)
	{
		if (openFor == float.MaxValue)
		{
			return true;
		}

		var spacing = TankbusterForecast.PressSpacing;
		return spacing > 0f && openFor > WeaponRemain + (NextGCDAction?.Info.CastTime ?? 0f) + spacing + spacing;
	}

	/// <summary>
	/// Whether a strategic hold of a heal the player casts on itself stands; it yields when the
	/// player is in the critical class. The same universal layer as the defense holds, for the one
	/// member such a heal can reach.
	/// </summary>
	/// <param name="wanted">The job rule's own verdict that the heal should wait.</param>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <returns>True while the hold stands.</returns>
	protected static bool HoldSelfHeal(bool wanted, string rule)
	{
		if (!wanted)
		{
			return false;
		}

		var danger = Player != null && !Player.IsDead && Player.IsInCriticalClass();
		return Record("self heal", rule, !danger, danger ? $"{Player!.Name} is in the critical class" : string.Empty);
	}

	/// <summary>
	/// Whether a strategic hold of a heal the player casts on the party stands. It yields when no
	/// healer in the party is alive, or when the healers do not keep up: a living member stands in the
	/// critical class. A damage dealer's heal goes when it is needed
	/// and the healers are dead or cannot keep up, for instance without mana - own damage is worth
	/// nothing when others die and deal none. A healer short of mana shows here by its effect, a member
	/// falling into the critical class, not by reading the mana itself. Nor do they keep up when a figure only healing
	/// defeats will not be full before its cast ends and this player is to help (<see cref="HealToDefeat.CallsForPlayer"/>).
	/// </summary>
	/// <param name="wanted">The job rule's own verdict that the heal should wait.</param>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <returns>True while the hold stands.</returns>
	protected static bool HoldPartyHeal(bool wanted, string rule)
	{
		if (!wanted)
		{
			return false;
		}

		if (!DataCenter.AnyLivingHealer(false))
		{
			return Record("party heal", rule, false, "no healer in the party is alive");
		}

		if (HealToDefeat.Behind && HealToDefeat.CallsForPlayer)
		{
			return Record("party heal", rule, false, "a figure only healing defeats runs out of time");
		}

		foreach (var member in PartyMembers)
		{
			if (member != null && !member.IsDead && member.MaxHp > 0 && member.IsInCriticalClass())
			{
				return Record("party heal", rule, false, $"{member.Name} is in the critical class");
			}
		}

		return Record("party heal", rule, true, string.Empty);
	}

	/// <summary>
	/// Whether a rotation's GCD heals may go while its "Use GCDs to heal" is off: when no other healer is alive - a
	/// healer leaves them to the co-healer, a tank or damage dealer to the healers - or when those healers do not keep
	/// up (<see cref="HoldPartyHeal"/>). The rule for a heal that waits on the
	/// healers, and the universal layer every strategic hold yields to; until A360 the setting held
	/// them even for a member about to fall while another healer lived. One definition for the seven rotations that
	/// carried the check as their own copy.
	/// </summary>
	/// <param name="useGcdHeals">The rotation's "Use GCDs to heal".</param>
	/// <returns>True when its GCD heals may go.</returns>
	protected static bool GcdHealsAllowed(bool useGcdHeals)
	{
		if (useGcdHeals)
		{
			return true;
		}

		return !DataCenter.AnyLivingHealer(true) || !HoldPartyHeal(true, "GCD heals left to the healers");
	}

	/// <summary>
	/// The stretching of a job's own defense: after one of <paramref name="triggers"/> the rest waits
	/// until that trigger's effect has run out, so two hits in a row both get something instead of
	/// the first getting everything. Area scope; yields like <see cref="HoldAreaDefense"/>, and to a hit that takes at least
	/// what a large shield absorbs: held back from it, a tool often waits until the first one is ready again, and a fifth of
	/// the mitigation is lost (concept 08, "Gestreckt wird vor kleinen Treffern, gestapelt vor großen", A1409).
	/// </summary>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <param name="triggers">The actions after which the job's area defense waits.</param>
	/// <returns>True while the stretch holds.</returns>
	protected static bool AreaDefenseStretched(string rule, params IBaseAction[] triggers)
	{
		if (!AnyTriggerInEffect(triggers, true))
		{
			return false;
		}

		return DataCenter.AnnouncedHitIsLarge
			? Record("area", rule, false, $"the announced cast takes {DataCenter.AnnouncedAreaShare:P0} of max HP as measured, a large hit")
			: HoldAreaDefense(true, rule);
	}

	/// <summary>
	/// The tanks' stage of the stretch: Reprisal and the job's party mitigation take turns over a run of area attacks
	/// instead of both falling on the first - The Balance stacks them for a big hit and spreads them over several, and
	/// the measured size decides which through the danger yield (concept 09, "Krieger: die übrige Abwehr", rule 9). Read
	/// only with "Spread Reprisal and the party mitigation over a run of area attacks" on.
	/// </summary>
	/// <param name="partyTools">The job's party mitigation: Divine Veil and Passage of Arms, Shake It Off, Dark
	/// Missionary, Heart of Light.</param>
	/// <returns>True while Reprisal and the party tools wait.</returns>
	protected bool TankAreaDefenseStretched(params IBaseAction[] partyTools)
	{
		if (!Service.Config.SpreadTankAreaDefense)
		{
			return false;
		}

		IBaseAction[] triggers = [ReprisalPvE, .. partyTools];
		return AreaDefenseStretched("Tank: Reprisal or the party mitigation still in effect", triggers);
	}

	/// <summary>
	/// <see cref="AreaDefenseStretched"/> for single-target defense, asked once <paramref name="defense"/> has chosen its
	/// target: it waits while that target carries the effect of one of <paramref name="triggers"/> laid by the player, which
	/// carries the next hit on him. A target without it gets the defense at once - the other tank under a tankbuster on
	/// both, which the target selection picks as the less protected, or the tank whose barrier the last hit took. Yields
	/// like <see cref="HoldSingleDefense"/>.
	/// </summary>
	/// <remarks>
	/// Asked without the target, the stretch held every single-target defense while a trigger was in effect anywhere:
	/// after Divine Benison on one tank, Aquaveil waited for its 15 s even for the other tank of the same tankbuster
	/// (Zoraal Ja, 26.10.2026, A419, A440).
	/// </remarks>
	/// <param name="defense">The defense whose <c>CanUse</c> has just chosen its target.</param>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <param name="triggers">The actions after which the job's single-target defense waits.</param>
	/// <returns>True while the stretch holds for that target.</returns>
	protected static bool SingleDefenseStretched(IBaseAction defense, string rule, params IBaseAction[] triggers)
	{
		return HoldSingleDefense(AnyTriggerOn(defense.Target.Target, triggers), rule);
	}

	/// <summary>
	/// The stretch of single-target defense asked before any target is chosen: it holds while a trigger is in effect at
	/// all, also for a member who does not carry it.
	/// </summary>
	/// <param name="rule">What the hold is, in a few words, for the diagnostics window.</param>
	/// <param name="triggers">The actions after which the job's single-target defense waits.</param>
	/// <returns>True while the stretch holds.</returns>
	[Obsolete("Ask with the defense whose target is chosen: SingleDefenseStretched(defense, rule, triggers).")]
	protected static bool SingleDefenseStretched(string rule, params IBaseAction[] triggers)
	{
		return HoldSingleDefense(AnyTriggerInEffect(triggers, false), rule);
	}

	// A trigger is in effect from its use until the duration its own effect text states, and only
	// while it has no charge back - a trigger that still holds a charge does not stretch, as the job
	// rules had it before. The use is taken from the record of the player's own actions, and the
	// charge from the action's recast group, never from the button: some buttons turn into another
	// action while the effect runs (Liturgy of the Bell's second press, Macrocosmos and Microcosmos),
	// and that other action's cooldown is not the trigger's. A text that states no duration never
	// stretches - a figure the game did not give is not invented.
	private static bool AnyTriggerInEffect(IBaseAction[] triggers, bool area)
	{
		foreach (var trigger in triggers)
		{
			if (TriggerInEffect(trigger) && !(area && EffectGoneFromPlayer(trigger)))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Returns whether the player's use of this mitigation is still running: used within its stated effect duration,
	/// with no charge back yet. False when its duration is unknown or the level is too low.
	/// </summary>
	private protected static bool TriggerInEffect(IBaseAction trigger)
	{
		var duration = DefensiveValues.DurationOf(trigger.ID);
		if (duration <= 0f || !trigger.EnoughLevel)
		{
			return false;
		}

		var cooldown = trigger.Cooldown;
		if (!ActionIdHelper.IsCoolingDownGroup(cooldown.CoolDownGroup))
		{
			return false;
		}

		// The recast of a charged action runs over all its charges, and the elapsed time counts the
		// charges already back: an elapsed time of at least one charge means a charge is ready.
		// The game counts every charge of the highest level in the recast, also synced down where fewer are there: one charge
		// is the time the game names for it, not the recast divided by the charges at hand. Asked of the trigger itself: its
		// button turns into another action with another recast while it is in effect (Macrocosmos, Liturgy of the Bell; A1593).
		var oneCharge = ActionManagerHelper.GetAdjustedRecastTime(trigger.ID);
		return oneCharge > 0f && cooldown.RecastTimeElapsedRaw < oneCharge && UsedWithin(trigger.ID, duration);
	}

	// Whether a trigger in effect lies on the chosen target. Read like the area stretch reads the player: a beneficial
	// status of the trigger's name, laid by the player. A trigger without such a status, or within a GCD of its press
	// before the status had time to show, cannot be read on a member and keeps its stated time for every target - the
	// record of own actions names no target. A barrier the last hit took is gone from him, and so is the stretch.
	private static bool AnyTriggerOn(IBattleChara? target, IBaseAction[] triggers)
	{
		foreach (var trigger in triggers)
		{
			if (!TriggerInEffect(trigger))
			{
				continue;
			}

			var statuses = OwnEffectStatusesOf(trigger.ID);
			if (statuses.Length == 0 || UsedWithin(trigger.ID, DataCenter.DefaultGCDTotal)
				|| (target != null && target.HasStatus(true, statuses)))
			{
				return true;
			}
		}

		return false;
	}

	// An effect works until it is gone, not always for the time its text states: Shake It Off and Divine Veil give 30 s,
	// and the area attack they were pressed for takes the barrier with it; Liturgy of the Bell ends at its second press or
	// its last stack. Read on the player, who is in the effect's range: the game names such an effect after the action,
	// and once a beneficial status of that name - laid by the player - is gone from him, a GCD after the press so it had
	// time to show, the effect is over and nothing is left to stretch (A340). An action without such a status keeps its
	// stated time: Reprisal lies on the enemy, a detrimental status, and is left alone. Asked for the area stretch only,
	// whose effect reaches the player; a single-target one lies on its target (Divine Benison on the tank). This can only
	// end a stretch early.
	private static bool EffectGoneFromPlayer(IBaseAction trigger)
	{
		if (Player == null)
		{
			return false;
		}

		var statuses = OwnEffectStatusesOf(trigger.ID);
		return statuses.Length > 0 && !UsedWithin(trigger.ID, DataCenter.DefaultGCDTotal)
			&& !Player.HasStatus(true, statuses);
	}

	private static readonly Dictionary<uint, StatusID[]> _effectStatuses = [];

	// The beneficial statuses bearing the action's own name, read once from the English sheets.
	private static StatusID[] OwnEffectStatusesOf(uint actionId)
	{
		if (_effectStatuses.TryGetValue(actionId, out var known))
		{
			return known;
		}

		List<StatusID> found = [];
		var actions = ECommons.DalamudServices.Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Action>(Dalamud.Game.ClientLanguage.English);
		var statuses = ECommons.DalamudServices.Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
		if (actions.TryGetRow(actionId, out var action))
		{
			var name = action.Name.ToString();
			foreach (var row in statuses)
			{
				if (row.StatusCategory == (byte)StatusCategory.Beneficial && row.Name.ToString() == name)
				{
					found.Add((StatusID)row.RowId);
				}
			}
		}

		known = [.. found];
		_effectStatuses[actionId] = known;
		return known;
	}

	// The record is newest first and ordered by time, so the walk stops at the first entry older
	// than the window. It is cleared with the fight, and so is every stretch.
	private static bool UsedWithin(uint actionId, float seconds)
	{
		var now = DateTime.UtcNow;
		foreach (var record in DataCenter.RecordActions)
		{
			if ((now - record.UsedTime).TotalSeconds >= seconds)
			{
				return false;
			}

			if (record.Action.RowId == actionId)
			{
				return true;
			}
		}

		return false;
	}

	// One entry per scope and rule: several jobs ask the same rule for area and single-target
	// defense in one frame, and the two can answer differently.
	private static bool Record(string scope, string rule, bool held, string why)
	{
		var name = $"{rule} ({scope})";
		DataCenter.DefenseHolds[name] = new(name, held, held ? string.Empty : why, DateTime.UtcNow);
		return held;
	}

	/// <summary>
	/// Returns whether a hold of an area defence must yield: a living member stands in the heal chain's critical class,
	/// or the announced area cast, as measured, would put an unprotected living member there; why names it. The size
	/// counts under the mitigation standing now; a cast never measured answers only through the class test. Kept for
	/// one frame.
	/// </summary>
	/// <param name="why">Who is in danger, or empty.</param>
	internal static bool AreaDefenseDanger(out string why)
	{
		(var danger, why) = _areaDanger.Value;
		return danger;
	}

	private static readonly FrameCached<(bool Danger, string Why)> _areaDanger =
		new(static () => (FindAreaDanger(out var why), why));

	/// <summary>
	/// Returns whether a living party member is in the critical health class, or the announced area hit would put an
	/// unprotected one there. Gives the reason as text for the trace, empty when there is no danger.
	/// </summary>
	private static bool FindAreaDanger(out string why)
	{
		foreach (var member in PartyMembers)
		{
			if (member != null && !member.IsDead && member.MaxHp > 0 && member.IsInCriticalClass())
			{
				why = $"{member.Name} is in the critical class";
				return true;
			}
		}

		if (DataCenter.AnnouncedHitDropsUnprotectedBelow(HealthForDyingTanks, out var who))
		{
			why = $"the announced cast ({DataCenter.AnnouncedAreaShare:P0} of max HP as measured) would put {who} into the critical class";
			return true;
		}

		why = string.Empty;
		return false;
	}

	/// <summary>
	/// Whether a single-target defense must not wait: the player or a tank stands in the critical
	/// class, or the tankbuster aimed at a tank, as measured, would put him there.
	/// </summary>
	/// <remarks>
	/// <para>Only the player and the tanks, because they are who a single-target defense reaches: the
	/// dispatch opens it for a tankbuster or for the player's own danger, and most of what it gates goes
	/// on the caster (Camouflage, Rampart, Heart of Corundum). A damage dealer in danger across the
	/// arena gains nothing from it; the heal chain answers for them.</para>
	/// <para>An announced tankbuster is deliberately not a reason by itself. It is the very signal that
	/// opens the single-target defense, so yielding to it would dissolve every hold at the moment it is
	/// asked - two busters in a row would both lose the stretch. Its measured size is what counts, as for the
	/// area cast (<see cref="DataCenter.AimedTankbusterLeaves"/>, concept 08, A1659); one never measured answers only
	/// through the class test.</para>
	/// <para>The answer is kept for one frame, like the area's.</para>
	/// </remarks>
	/// <param name="why">Who is in danger, or empty.</param>
	/// <returns>True when a hold of a single-target defense must yield.</returns>
	internal static bool SingleDefenseDanger(out string why)
	{
		(var danger, why) = _singleDanger.Value;
		return danger;
	}

	private static readonly FrameCached<(bool Danger, string Why)> _singleDanger =
		new(static () => (FindSingleDanger(out var why), why));

	// The tankbuster the trace has named, so one cast writes one line; the next one without danger clears it.
	private static uint _releasedForBuster;

	/// <summary>
	/// Returns whether the player or a tank in the party is in the critical health class, or a measured tankbuster
	/// aimed at an unprotected tank would put them there. Gives the reason as text and writes one trace line per
	/// tankbuster.
	/// </summary>
	private static bool FindSingleDanger(out string why)
	{
		foreach (var member in PartyMembers)
		{
			if (member == null || member.IsDead || member.MaxHp == 0)
			{
				continue;
			}

			if ((member.GameObjectId == Player?.GameObjectId || member.IsJobCategory(JobRole.Tank))
				&& member.IsInCriticalClass())
			{
				why = $"{member.Name} is in the critical class";
				return true;
			}

			// The rating covers tanks alone, and an invulnerable one is not in danger from the hit.
			if (DataCenter.AimedTankbusterLeaves(member, out var actionId, out var share, out var left)
				&& left <= HealthForDyingTanks && member.IsUnprotectedForHealing())
			{
				why = $"the tankbuster ({share:P0} of max HP as measured) would put {member.Name} into the critical class";
				if (_releasedForBuster != actionId)
				{
					_releasedForBuster = actionId;
					DefenseTrace.Line($"held single defences released: tankbuster #{actionId} takes {share:P0}, leaves the tank {left:P0}");
				}

				return true;
			}
		}

		_releasedForBuster = 0;
		why = string.Empty;
		return false;
	}

	/// <summary>
	/// Whether a heal spent to keep a resource from overflowing, not because anyone lacks health, should
	/// wait: area damage on the party is announced and has not landed, and the resource is not lost within
	/// the next GCD (<paramref name="lostWithinGcd"/>).
	/// </summary>
	/// <remarks>
	/// Such a heal - the White Mage's lilies at the cap - goes out whatever the party's health. Spent just
	/// before a raidwide it lands on full health and is gone; spent after it, the same GCD heals what the
	/// raidwide took: an area heal right before it is wasted (A292). Read from
	/// the recognition (<see cref="DataCenter.AreaHitAnnounced"/>), not from the mitigation verdict: any area
	/// hit leaves health to restore. Not a strategic hold of the kind above, so it does not yield to danger;
	/// a member in danger is healed through the heal flags, where the same action is the first choice.
	/// The Sage's Druochole at three stacks of Addersgall asks it too; the Astrologian's third Essential Dignity asks for
	/// health. Lilies and Addersgall lose nothing at the cap but the time their clock stands still (A1650).
	/// </remarks>
	protected static bool HealForResourceWaitsForAreaHit(bool lostWithinGcd)
	{
		return !lostWithinGcd && DataCenter.AreaHitAnnounced;
	}

	/// <summary>
	/// No healer alive, with "Without a living healer, spend your defence to stay alive longer" on: nothing restores what
	/// the player loses, so neither the pull hold below nor the fixed spacing of the big mitigation and Rampart keeps
	/// anything - a tool goes once it is back before the next tankbuster on him is due (BaseAction,
	/// "KeptForTheNextTankbuster"). In the model he lives a quarter to a third longer against a boss after the
	/// healer's death; in a big pull it changes almost nothing (A361, A1634, tank_pull_defense_model.py).
	/// </summary>
	private static bool DefenceSpentWithoutHealer =>
		Service.Config.SpendDefenceWithoutHealer && !DataCenter.AnyLivingHealer(false);

	/// <summary>
	/// Whether a tank's mitigation waits in a pull: "Hold mitigation in a pull until your health needs it" is on, the
	/// defence stands open by the pull alone, and the player's health, at the rate measured net of every heal and
	/// mitigation, stays at or above "Health your mitigation waits for" through <paramref name="mitigation"/>'s own
	/// duration. Healing comes before mitigation: what the healer carries costs no cooldown, and what he does not is
	/// answered by one that is still there. Before a pull has a rate, it waits. A strategic hold, so it yields while the
	/// player or a tank is in danger (<see cref="HoldSingleDefense"/>).
	/// </summary>
	/// <remarks>
	/// For the big mitigation, Rampart, Arm's Length for its Slow, the mid cooldowns of 60 to 90 s and, through
	/// <see cref="EnemyDebuffHeldInPull"/>, Reprisal. Not for the short mitigation: it is back within 25 s, so holding it
	/// saved no death in the model and cost the healer 5 to 6 % more GCD heals. In tank_pull_defense_model.py holding the
	/// rest as well as the big one and Rampart costs fewer deaths wherever the pull presses the healer (concept 09, "Die
	/// Abwehr im Pull", A359, A1331).
	/// </remarks>
	/// <param name="mitigation">The mitigation.</param>
	/// <param name="lasts">How long the effect meant lasts, where it is not the first one its text states; 0 reads the
	/// action's own duration.</param>
	/// <returns>True while it waits.</returns>
	protected static bool BigMitigationHeldInPull(IBaseAction mitigation, float lasts = 0f)
		=> HeldInPull(mitigation, lasts, DataCenter.TankbusterOnPlayerOpensDefence);

	// tankbusterOpens: a tankbuster this mitigation helps against, or the player's command, opens the defence too, not the
	// pull rule alone.
	private static bool HeldInPull(IBaseAction mitigation, float lasts, bool tankbusterOpens)
	{
		if (!Service.Config.HoldBigTankMitigationInPull || !DataCenter.TankPullOnPlayer || tankbusterOpens || Player == null
			|| DefenceSpentWithoutHealer)
		{
			return false;
		}

		var heading = Player.GetHealthRatioIn(lasts > 0f ? lasts : EffectDurationOfAction(mitigation.ID));
		return HoldSingleDefense(heading >= Service.Config.HoldBigTankMitigationBelow, "pull: mitigation waits for the measured fall");
	}

	/// <summary>
	/// The same hold for a debuff that lowers what the enemies deal, Reprisal: a tankbuster on the other tank releases it
	/// too, it weakens that hit. Asked in <c>CanUse</c>, not where a rotation
	/// presses it, so that every rotation follows it.
	/// </summary>
	internal static bool EnemyDebuffHeldInPull(IBaseAction action)
		=> OnlyLowersWhatEnemiesDeal(action) && HeldInPull(action, 0f, DataCenter.TankbusterOpensDefence);

	/// <summary>
	/// The tank's big mitigation - <paramref name="upgraded"/> once learned, else <paramref name="big"/> - and Rampart
	/// outside an announced hit, the part every tank rotation carried as its own copy. The two exclude each other through
	/// their statuses, and nothing else spaces them: a fixed gap left tankbusters that come at uneven intervals under neither
	/// of the two while one was ready, and saved nothing in a pull (concept 09, "Ohne Vorhersage: eine zur Zeit", A1519). In
	/// a pull under <see cref="BigMitigationHeldInPull"/> each goes once the measured fall would cross the line within its
	/// own duration.
	/// </summary>
	/// <param name="big">The job's big mitigation (Sentinel, Vengeance, Shadow Wall, Nebula).</param>
	/// <param name="upgraded">Its upgrade (Guardian, Damnation, Shadowed Vigil, Great Nebula).</param>
	/// <param name="act">The action to use.</param>
	/// <returns>True when one goes.</returns>
	protected bool StaggeredBigMitigation(IBaseAction big, IBaseAction upgraded, out IAction? act)
	{
		var current = upgraded.EnoughLevel ? upgraded : big;
		if (current.EnoughLevel && !BigMitigationHeldInPull(current) && current.CanUse(out act))
		{
			return true;
		}

		if (!BigMitigationHeldInPull(RampartPvE) && RampartPvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	/// <summary>
	/// The big mitigation, or Rampart while that one is spent, first on a tankbuster aimed at the player: one BossModReborn
	/// predicts, a marker on him or a listed cast at him. Its window opens a few seconds before the hit; behind the short
	/// ones the big one landed last, 0.7 s before the hit in the trace of 01.10.2026 (concept 09, "Die große Minderung
	/// zuerst", A241, A243, A1637).
	/// </summary>
	/// <param name="big">The job's big mitigation.</param>
	/// <param name="bigStatus">Its status.</param>
	/// <param name="upgraded">Its upgrade.</param>
	/// <param name="upgradedStatus">The status of the upgrade.</param>
	/// <param name="act">The action to use.</param>
	/// <returns>True when one goes.</returns>
	protected bool BigMitigationForTankbuster(IBaseAction big, StatusID bigStatus, IBaseAction upgraded, StatusID upgradedStatus, out IAction? act)
	{
		var (current, status) = upgraded.EnoughLevel ? (upgraded, upgradedStatus) : (big, bigStatus);
		var predicted = DataCenter.BMRTankbusterTakenOnPlayerIn;
		// One of the two per predicted tankbuster, whichever took it first (concept 09, A1830).
		if (BMRShouldRefreshBefore(predicted, DefensiveValues.DurationOf(current.ID), true, null, status)
			&& !CoversHitIn(predicted, RampartPvE, StatusID.Rampart)
			&& current.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (BMRShouldRefreshBefore(predicted, DefensiveValues.DurationOf(RampartPvE.ID), true, null, StatusID.Rampart)
			&& RampartTakesPredictedTankbuster(current, status)
			&& RampartPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		act = null;
		return DataCenter.IsHostileCastingTankBusterAtMe && StaggeredBigMitigation(big, upgraded, out act);
	}

	/// <summary>
	/// Whether an own cooldown already lies over a hit in so many seconds: it was the last action pressed, before its status
	/// shows, or its status outlasts the hit.
	/// </summary>
	private static bool CoversHitIn(float seconds, IBaseAction action, StatusID status)
		=> IsLastAction(false, action) || (Player is { } player && !player.WillStatusEnd(seconds, true, status));

	/// <summary>
	/// Whether a mitigation on the tank would spare nothing now: Hallowed Ground or Superbolide keeps every hit off him, or
	/// Holmgang, Walking Dead or Undead Rebirth keeps him above zero while he stands at the line his invulnerability goes at.
	/// It ends one GCD before the protection does, so that the mitigation lies over the time after it (concept 09, "Solange
	/// er nicht sterben kann, wartet die Minderung", A1374, A1637).
	/// </summary>
	protected static bool MitigationSparesNothing()
	{
		return Player is { } player
			&& (player.ImperviousThrough(DataCenter.DefaultGCDTotal)
				|| (player.GetActualHealthRatio() <= Service.Config.HealthForDyingTanks
					&& !StatusHelper.PlayerHasStatus(true, StatusID.LivingDead)
					&& player.InvulnerableThrough(DataCenter.DefaultGCDTotal)));
	}
}
