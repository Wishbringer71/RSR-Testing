# Rotations.Limited.BlueMage.BLU_Reborn

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Limited.BlueMage.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## BLU_Reborn

Rotation "Reborn", a BlueMageRotation. (abgeleitet)

[BLU_Reborn.Channels.cs](../../RotationSolver/Rotations/Limited/BlueMage/BLU_Reborn.Channels.cs) · [BLU_Reborn.MoonFlute.cs](../../RotationSolver/Rotations/Limited/BlueMage/BLU_Reborn.MoonFlute.cs) · [BLU_Reborn.Spells.cs](../../RotationSolver/Rotations/Limited/BlueMage/BLU_Reborn.Spells.cs) · [BLU_Reborn.cs](../../RotationSolver/Rotations/Limited/BlueMage/BLU_Reborn.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| AntiKnockbackAbility(IAction, out IAction?) | = base.AntiKnockbackAbility(nextGCD, out act) | abgeleitet |
| ApokalypsisClosesWaxing | Whether Apokalypsis is ready and, on the enemies now in its line, stronger than Being Mortal. | 1× bestätigt |
| AttackAbility(IAction, out IAction?) | As CustomRotation.AttackAbility: The ability that attacks an enemy. | Auszug |
| BleedingPays(IBaseAction) | Whether the Bleeding of spell, asked after its CanUse, brings more than the filler until it ends, its target dies or Nightbloom replaces it (concept 01, "Bluten"). | beschrieben |
| Boost(IBaseAction, float, ref IAction?) | Bristle before the spell its CanUse has just allowed, where it pays and, in Waxing, both still fit. | 1× bestätigt |
| BoostedSpellInWaxing | Whether a spell Bristle pays for opens Waxing Nocturne: Breath of Magic or Mortal Flame that is due, Matra Magic. | beschrieben |
| BristlePays(float) | Whether Bristle adds more to a spell of that potency than the filler brings in Bristle's GCD. | 1× bestätigt |
| CanHealAreaSpell | True when the base allows an area heal and either the Blue Mage has healer mimicry or no healer in the party is alive. | beschrieben |
| CanHealSingleSpell | True when the base allows a single-target heal and either the Blue Mage has healer mimicry or no healer in the party is alive. | beschrieben |
| ColdFogPays | Whether Cold Fog turns into White Death and that pays for its GCD: a hit announced on the player lands within its effect, or an enemy attacks him, whose own attacks fall within it, and the target lives for enough White Deaths (concept 01 … | beschrieben |
| CountDownAction(float) | = base.CountDownAction(remainTime) | abgeleitet |
| DecideMoonFlute() | Returns the best Moon Flute window, or null out of combat, in Waxing or Waning Nocturne, without the flute in the set, without a window that gains, or while the safe-only option holds it. | beschrieben |
| DefenseAreaAbility(IAction, out IAction?) | Addle as for every caster (concept 01, "Minderung", A943). | 1× bestätigt |
| DefenseAreaGCD(out IAction?) | As CustomRotation.DefenseAreaGCD: Attempts to use the Defense Area GCD action. Asks in this order, each under conditions of its own: BadBreathPvE, AngelsSnackPvE, GobskinPvE, base.DefenseAreaGCD(). | Auszug |
| DefenseSingleAbility(IAction, out IAction?) | = UseAddle(out act) \|\| base.DefenseSingleAbility(nextGCD, out act) | abgeleitet |
| DefenseSingleGCD(out IAction?) | As CustomRotation.DefenseSingleGCD: Attempts to use the Defense Single GCD action. | Auszug |
| DispelAbility(IAction, out IAction?) | = base.DispelAbility(nextGCD, out act) | abgeleitet |
| DispelGCD(out IAction?) | As CustomRotation.DispelGCD: Attempts to use the Dispel GCD action. Asks in this order, each under conditions of its own: ExuviationPvE, base.DispelGCD(). | Auszug |
| EmergencyAbility(IAction, out IAction?) | As CustomRotation.EmergencyAbility: Determines if an emergency ability can be used. Asks in this order, each under conditions of its own: SurpanakhaPvE, base.EmergencyAbility(). | Auszug |
| EmergencyGCD(IAction?, out IAction?) | As CustomRotation.EmergencyGCD: Attempts to use the Emergency GCD action. Asks in this order, each under conditions of its own: SurpanakhaPvE, DiamondbackPvE, SwitchMightyGuard(), BasicInstinctPvE, EerieSoundwavePvE, base.EmergencyGCD(). | Auszug |
| EnhancersPayForThrow | Whether Whistle, Tingle and a throw of Winged Reprobation bring more potency on one enemy than the bare throw and two fillers, by their texts; false while either is not in the set. | beschrieben |
| Fillers | The spells without a recast of their own that deal plain damage, in the order that decides a tie. | 1× bestätigt |
| FlutePlan | The Moon Flute window planned: in combat, neither Waxing nor Waning running, the flute in the set, a window within reach that gains, and - under MoonFluteOnlyWhenSafe - safe (concept 01, "Mondflöte", A1511). | 1× bestätigt |
| GeneralAbility(IAction, out IAction?) | = base.GeneralAbility(nextGCD, out act) | abgeleitet |
| GeneralGCD(out IAction?) | As CustomRotation.GeneralGCD: Attempts to use the General GCD action. Asks in this order, each under conditions of its own: UseUtilityAndDebuffs(), MaintainDoTs(), SpendCooldowns(), UseSituational(), UseFiller(), base.GeneralGCD(). | Auszug |
| GoesWithoutItsBonus(IBaseAction) | These four ask for a state of the target that only raises their potency; the Dragon's Voice needs the freeze only where the Ram's Voice can give it. | 1× bestätigt |
| HealAreaAbility(IAction, out IAction?) | = base.HealAreaAbility(nextGCD, out act) | abgeleitet |
| HealAreaGCD(out IAction?) | As CustomRotation.HealAreaGCD: Attempts to use the Heal Area GCD action. Asks in this order, each under conditions of its own: WhiteWindPvE, AngelsSnackPvE, WhiteWindPvE, StotramPvE\_23416, ExuviationPvE, base.HealAreaGCD(). | Auszug |
| HealSingleAbility(IAction, out IAction?) | = base.HealSingleAbility(nextGCD, out act) | abgeleitet |
| HealSingleGCD(out IAction?) | As CustomRotation.HealSingleGCD: Offers the single-target heal GCD of a rotation, for a rotation to override; the base offers none and returns false. | Auszug |
| InterruptAbility(IAction, out IAction?) | = base.InterruptAbility(nextGCD, out act) | abgeleitet |
| KnifeCanFollow(IBaseAction, IBaseAction) | Whether a stun from stun pays through knife: Knife in the set, the target already within Knife's reach (RSR moves nobody for damage), not stunned now, still able to be stunned ( StunWatch) or the stun ignoring that, and living through the … | 1× bestätigt |
| KnightsTourCanBegin(IBaseAction, IBaseAction, float) | Whether the Knight's Tour cycle should begin with opener, chosen by its CanUse: the other tour is in the set, the target takes Bind and Slow, the raised tours bring more potency per second over the enemies in the line than best, and the … | 1× bestätigt |
| MaintainDoTs(out IAction?) | The damage over time the player's spells lay, the strongest first, so that a Bristle cast for one is not taken by a weaker one (concept 01, "Verstärker beim Legen", A1511). | beschrieben |
| MoonFluteComing | Whether the planned Moon Flute goes with the next GCDs. | 1× bestätigt |
| MoveBackAbility(IAction, out IAction?) | = base.MoveBackAbility(nextGCD, out act) | abgeleitet |
| MoveForwardAbility(IAction, out IAction?) | = base.MoveForwardAbility(nextGCD, out act) | abgeleitet |
| MoveForwardGCD(out IAction?) | As CustomRotation.MoveForwardGCD: Attempts to use the Move Forward GCD action. Asks in this order, each under conditions of its own: LoomPvE, base.MoveForwardGCD(). | Auszug |
| MyInterruptGCD(out IAction?) | As CustomRotation.MyInterruptGCD: Attempts to use the Interrupt GCD action. Asks in this order, each under conditions of its own: FlyingSardinePvE, BadBreathStopsCast(), StunStopsCast(), base.MyInterruptGCD(). | Auszug |
| NightbloomJustFell | Its Bleeding shows on the targets only once the hit has landed; until then the other two would replace it unseen. | beschrieben |
| NightbloomReplacesIn(IBattleChara) | Seconds until Nightbloom would replace a Bleeding laid on that enemy now: when it is ready, or when the flute it waits for begins. Without end while it is not in the set or the enemy stands outside its reach around the player. | beschrieben |
| ProvokeAbility(IAction, out IAction?) | = base.ProvokeAbility(nextGCD, out act) | abgeleitet |
| ProvokeGCD(out IAction?) | As CustomRotation.ProvokeGCD: Picks a GCD that pulls enemies to the player while provoking is due; returns false here, for a job's rotation to override. | Auszug |
| RaiseGCD(out IAction?) | As CustomRotation.RaiseGCD: Offers the raise GCD of a rotation, for a rotation to override; the base offers none and returns false. Asks in this order, each under conditions of its own: AngelWhisperPvE, base.RaiseGCD(). | Auszug |
| SecondsLeft(IBaseAction, float) | How long the spell's effect runs on the target its CanUse chose: its duration, or until that target dies. | 1× bestätigt |
| SpeedAbility(IAction, out IAction?) | = base.SpeedAbility(nextGCD, out act) | abgeleitet |
| SpendCooldowns(out IAction?) | Second group: spells with a recast or a short status. | beschrieben |
| SwitchMightyGuard(out IAction?) | Mighty Guard on as tank and under Basic Instinct, which lifts its 40% less damage, and off again once neither holds - by a second cast, "Effect ends upon reuse" -, where RSR put it on. | beschrieben |
| TridentInWaxing | Whether Triple Trident is ready within Waxing Nocturne and reaches an enemy, so Whistle and Tingle go before the flute. | 1× bestätigt |
| TridentReaches | = NumberOfHostilesInRangeOf(TripleTridentPvE.Info.Range) \> 0 | abgeleitet |
| TridentTakesEnhancers | Whistle and Tingle up belong to Triple Trident while it is ready, or ready with the GCDs they were cast ahead of it. | beschrieben |
| UpdateServices() | Improves the active blue mage set on every service update, RSR on or off, while the option for it is on; the improvement itself waits for the end of combat and leaves a set the player changed alone. | beschrieben |
| UseApokalypsisNow(out IAction?) | Uses Apokalypsis where it deals more than what it holds back and it need not wait for a planned Moon Flute: in Waxing Nocturne only as its last action. | beschrieben |
| UseBeingMortal(out IAction?) | Uses Being Mortal unless it waits for a planned Moon Flute. In Waxing Nocturne it leaves the recast they share to Apokalypsis until the last action, and goes then where Apokalypsis cannot. | beschrieben |
| UseBestFiller(out IAction?) | Uses the filler with most potency per second over the enemies it reaches, among those that beat Sonic Boom, Saintly Beam on undead always; before it an opener of the Knight's Tour cycle where that pays, or Perpetual Ray where its chain … | beschrieben |
| UseBreathOfMagic(out IAction?) | Gives Breath of Magic, or Bristle before it where that pays. | beschrieben |
| UseFiller(out IAction?) | Last group: fillers. | beschrieben |
| UseMortalFlame(out IAction?) | Gives Mortal Flame, or Bristle before it where that pays, and remembers the damage raise it was cast with. | beschrieben |
| UsePhantomFlurry(out IAction?) | Uses Phantom Flurry unless it waits for a planned Moon Flute; in Waxing Nocturne only where its second use still falls into it, beats the fillers of that time and nothing stronger comes ready. | beschrieben |
| UseSituational(out IAction?) | Third group: spells that pay only in a given state. | beschrieben |
| UseSongOfTorment(out IAction?) | Gives Song of Torment, or Bristle before it when the effect on the target runs out by the time both are cast and Bristle pays or its boost is already up. | beschrieben |
| UseUtilityAndDebuffs(out IAction?) | First group of the damage GCDs: Sharpened Knife after Perpetual Ray's stun, Divine Cataract as tank, Deep Clean, Peat Pelt where it opens a Deep Clean, Gobskin and Chirp, low-chance spells if allowed, debuffs on the enemy. | beschrieben |
| UseWingedReprobation(out IAction?) | Gives the next throw of Winged Reprobation, Whistle and Tingle before each where both are in the set and the three GCDs bring more than the bare throw with two fillers. | beschrieben |
| WaitsForFlute(float) | True when Moon Flute comes soon enough that holding a spell with this recast (seconds) pays off. False without a flute plan, or once waiting for a due flute has cost as much as its window gains. | beschrieben |
| WaitsForFlute(IBaseAction) | Whether action, ready now, waits for the planned Moon Flute: while the wait is shorter than the flute's raise times its recast - then the raise brings more than the later return costs - and costs it no use before the target dies. | 1× bestätigt |
| WaxingLeft | = StatusHelper.PlayerStatusTime(true, StatusID.WaxingNocturne) | abgeleitet |
