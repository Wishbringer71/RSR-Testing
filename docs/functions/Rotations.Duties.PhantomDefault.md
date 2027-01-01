# Rotations.Duties.PhantomDefault

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Duties.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## PhantomDefault

Serves as the default rotation of the phantom jobs of the Occult Crescent: offers their attacks, heals, raises, mitigation, interrupts and dispels by the options set. Phantom Aim waits for the job's next burst when that costs no use over the rest of the fight. (beschrieben)

[PhantomDefault.BurstAlignment.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.BurstAlignment.cs) · [PhantomDefault.Necromancer.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.Necromancer.cs) · [PhantomDefault.Oracle.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.Oracle.cs) · [PhantomDefault.cs](../../RotationSolver/Rotations/Duties/PhantomDefault.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AttackAbility(IAction, out IAction?) | As DutyRotation.AttackAbility: Offers a duty ability for damage, asked before the job's own and only while hostiles are in range. | Auszug |
| DefenseAreaAbility(IAction, out IAction?) | As DutyRotation.DefenseAreaAbility: Offers a duty ability that protects the party, asked before the job's own while area defence is due. | Auszug |
| DefenseAreaGCD(out IAction?) | As DutyRotation.DefenseAreaGCD: Offers a duty GCD that protects the party, asked before the job's own while area defence is due. | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | As DutyRotation.DefenseSingleAbility: Offers a duty ability that protects one member, asked before the job's own while single defence is due. | Auszug |
| DefenseSingleGCD(out IAction?) | As DutyRotation.DefenseSingleGCD: Offers a duty GCD that protects one member, asked before the job's own while single defence is due. | Auszug |
| DispelAbility(IAction, out IAction?) | As DutyRotation.DispelAbility: Offers a duty ability that removes a harmful status, asked while a dispel is due. Asks in this order, each under conditions of its own: base.DispelAbility(), RecuperationPvE, base.DispelAbility(). | Auszug |
| DisplayDutyStatus() | Draws the base duty status and, for a phantom Oracle, how many cards are left in the prediction. | beschrieben |
| DrainTouchGoesFirst | = DrainTouchStatusStrategyUsage != DrainTouchStatusStrategy.NoDrainTouch | abgeleitet |
| EmergencyAbility(IAction, out IAction?) | As DutyRotation.EmergencyAbility: Offers a duty ability ahead of the job's emergency abilities; not asked during a no-casting phase. | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As DutyRotation.EmergencyGCD: Offers a duty GCD ahead of everything the job's rotation would choose; gets the player's commanded action, which may be null. | Auszug |
| FindNecromancerSpell(out IAction?) | The spell the Necromancer would cast now, by the weakness of its target; none while it could kill the caster. | beschrieben |
| GeneralAbility(IAction, out IAction?) | As DutyRotation.GeneralAbility: Offers a duty ability that fits at any time, asked near the end of the ability choice, with or without enemies. | Auszug |
| GeneralGCD(out IAction?) | As DutyRotation.GeneralGCD: Offers a duty GCD for damage, asked before the job's own once heals, defence and raises have nothing to do. | Auszug |
| GetActivePredictionCard() | Returns the phantom Oracle action whose prediction status the player carries now; null when there is none. | beschrieben |
| GetStatusForAction(IBaseAction) | Returns the prediction status that belongs to a phantom Oracle card; None for any other action. | beschrieben |
| HandleOraclePrediction(IAction?, out IAction?) | Chooses which prediction card the Oracle plays. | beschrieben |
| HealAreaAbility(IAction, out IAction?) | As DutyRotation.HealAreaAbility: Offers a duty ability that heals the party, asked before the job's own while an area heal is due. | Auszug |
| HealAreaGCD(out IAction?) | As DutyRotation.HealAreaGCD: Offers a duty GCD that heals the party, asked before the job's own. | Auszug |
| HealSingleAbility(IAction, out IAction?) | As DutyRotation.HealSingleAbility: Offers a duty ability that heals one member, asked before the job's own while a single heal is due. | Auszug |
| HealSingleGCD(out IAction?) | As DutyRotation.HealSingleGCD: Offers a duty GCD that heals one member, asked before the job's own. | Auszug |
| HoldForOwnWindow() | Under "Save Phantom Attacks": the job's own window is closed. Notes since when it stands open, so it is asked on every pass over the attacks. | 1× bestätigt |
| HoldsAimForBurst() | Whether a ready Phantom Aim waits for the burst: not in a burst now, the next one due in w s by the measured cadence, and waiting costs no use that runs in full before the last enemy falls ( CustomRotation.HoldCostsFullUse). | beschrieben |
| InterruptAbility(IAction, out IAction?) | As DutyRotation.InterruptAbility: Offers a duty ability that interrupts an enemy's cast, asked before the job's own while an interrupt is due. | Auszug |
| LastCardStarfall(out IAction?) | Plays Starfall as the last card, where letting it lapse costs damage over time, but only above the HP it costs. Below them it kills at once, and the damage over time can be healed against. | beschrieben |
| Learnt(IBaseAction) | The phantom level a spell needs stands in its own check. | beschrieben |
| MoveForwardAbility(IAction, out IAction?) | As DutyRotation.MoveForwardAbility: Offers a duty ability that carries the player forward, asked before the job's own on that command and never under Bind. | Auszug |
| MyInterruptGCD(out IAction?) | As DutyRotation.MyInterruptGCD: Offers a duty GCD that interrupts an enemy's cast, asked before the job's own while an interrupt is due. | Auszug |
| OnFrameUpdate() | UpdateOraclePrediction(); | abgeleitet |
| OwnBlazingEnds | True for a Mystic Knight whose own Blazing Spellblade buff is missing or ends within the refresh the action asks of its target's debuff. Another Mystic Knight's debuff on the target does not stand for it. | beschrieben |
| OwnWindowIsShort | Whether the job's own window ( CustomRotation.IsBursting) is a burst: open for no longer than a tincture lasts. Upstream's own version always answers yes, and several jobs name a buff they never let fall. | 1× bestätigt |
| RaiseGCD(out IAction?) | As DutyRotation.RaiseGCD: Offers a duty GCD that raises a fallen player, asked before the job's own raise. Asks in this order, each under conditions of its own: base.RaiseGCD(), OccultRaisePvE, RevivePvE, base.RaiseGCD(). | Auszug |
| ResetDeck() | Fills the phantom Oracle's deck with all four cards and forgets the current one. | beschrieben |
| ShouldHoldBurst() | Returns whether phantom attacks should be saved: SaveForBurstWindow is on and the job's rotation is not in its burst window. | beschrieben |
| StarfallSurvived() | Returns whether the player lives through Starfall now and through the time until the next heal: under a tank's invulnerability or another Oracle's that lasts until that heal - the own one takes no self (41644, A1856) -, or above its cost … | beschrieben |
| StarfallWaitsForRejuvenation() | Returns whether Starfall should wait because a running Phantom Rejuvenation will heal the player later than the next GCD and before the Starfall card runs out. Writes one trace line per wait. | beschrieben |
| SurvivesOwnDoom() | Whether a spell of the Necromancer may doom the player: at full HP, with no such Doom running and a living healer in the party, the player included. | beschrieben |
| UpdateOraclePrediction() | Follows the phantom Oracle's prediction: fills the deck when the first card shows, and takes a card out once the next one follows. Clears everything without a card or without the Oracle job. | beschrieben |
| UseBlackMage(out IAction?) | Gives the phantom Black Mage attacks: Occult Flare, then Occult Fire III, Blizzard III and Thunder III on a target weak to their element, then Thunder III, Blizzard III and Fire III in that order on any target. False for other phantom jobs. | beschrieben |
| UseBlueMage(out IAction?) | Gives the phantom Blue Mage attacks: Occult Missile, Occult Aqua Breath, then the Occult Aero spells from the highest rank down. False for other phantom jobs. | beschrieben |
| UseDrainTouchWithSpells(out IAction?) | Drain Touch for damage, tied to the spells it belongs to: at once under their Doom, which it helps to heal, and when no spell is due; with a spell due before it where the setting wants the potency, otherwise behind it. | beschrieben |
| UseNecromancer(out IAction?) | Casts the spell FindNecromancerSpell names, as the setting wants it: under Drain Touch; without it, once Drain Touch is back at most a GCD after the spell; or under it where it is back within a GCD. False for other phantom jobs. | beschrieben |
| UseOtherPhantomJobs(out IAction?) | Gives the GCD of the phantom jobs without a method of their own, one fixed list. | beschrieben |
| UseRedMage(out IAction?) | Gives the phantom Red Mage spells on a target weak to them: Occult Blizzard II, Occult Thunder II, Occult Fire II. | beschrieben |
| UseSummoner(out IAction?) | Gives the phantom Summoner attacks: Megaflare, then Thunderstorm, Judgment Bolt and Hellfire on a target weak to their element, then the same three in that order on any target. False for other phantom jobs. | beschrieben |
| UseUtility(out IAction?) | Gives the phantom jobs' supporting GCDs ahead of all attacks: in combat Aetherial Gain, then Occult Dispel; out of combat Hasty Mirage. | beschrieben |
| UseWhileAttacksWait(out IAction?) | The GCDs that deal no damage and so are not held with the phantom attacks: in the burst they would take the place of the job's own strongest (concept 03, \*Drei GCDs ohne Schaden\*, A1857). | beschrieben |
| ViperRefreshesFirst | True while the option is on and the Viper, in combat with an enemy in reach, lacks a buff of its combo or has one about to end: only a hit renews it, so with no enemy in reach no phantom GCD waits for it (concept 03, "Ein Schadensfenster … | beschrieben |
| WaitsForBurst(IBaseAction) | Under "Save Phantom Attacks", for a job whose window is no burst: attack waits for the burst the clock expects (a gap as long as a tincture lasts) when it loses no use before the last enemy falls ( CustomRotation.HoldCostsUse), and goes at … | beschrieben |
