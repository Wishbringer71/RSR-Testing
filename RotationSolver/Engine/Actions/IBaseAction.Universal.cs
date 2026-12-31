using Action = Lumina.Excel.Sheets.Action;

namespace RotationSolver.Engine.Actions;

public partial interface IBaseAction : IAction
{
	// The line AutoHealCheck filters at in place of each action's own heal ratio; null keeps the action's. The downtime
	// heal sets its own, "When the lowest party HP is below": it heals the members under the line set for it, and with
	// the action's ratio a line set higher would filter out the very member who opened it (concept 07, "Die
	// Füllheilung", A477).
	internal static float? HealRatioOverride { get; set; }

	// Set while the rotation's countdown path is asked before the first GCD of a pull without a countdown: only an action
	// that states no damage and does not move the player may answer (concept 03, "Den Kampf eröffnen", pull without a countdown, A924).
	internal static bool PullPreparationOnly { get; set; }

	// Set while the heal path asks its GCDs only for a heal that reaches a member in the critical class: any other target
	// is refused (concept 07, "Der Heil-GCD für ein Mitglied der kritischen Klasse", A929).
	internal static List<IBattleChara>? CriticalHealTargets { get; set; }

	// Set beside it while a running Swiftcast is kept for a raise: only a heal GCD without a cast time that heals at once
	// answers, as it leaves the Swiftcast to the raise (concept 11, "Die Regel", A1610).
	internal static bool InstantHealOnly { get; set; }

	// Set while the heal abilities are asked for a member in the critical class: one that heals only with its ticks to come
	// is refused, and the job's heal path goes on to its next (concept 07, "Die Notfallheilung zwischen zwei Zaubern", A1687).
	internal static bool HealsAtOnceOnly { get; set; }

	// Set while the raise path asks whether a raise goes once Swiftcast runs: what keeps only a cast back - walking, a
	// knockback, a hit that lands first - does not count, and a needed instant-cast status counts as there (concept 11,
	// "Im Laufen und vor einer Fläche: gefragt wird die sofortige Wiederbelebung", A1628).
	internal static bool AsWithSwiftcast { get; set; }

	// Set while the way out of a GCD stall asks the rotation's damage GCDs without the rotation's own conditions (ActionCheck,
	// RotationCheck); every central check stays (concept 03, "Dynamische Rotation", D2, A930).
	internal static bool IgnoreRotationChecks { get; set; }

	// Set while a rotation asks for an area on the ground whose own option says it goes while the player moves: the general
	// switch for that does not hold it (concept 07, "Bodenflächen dort, wo die Gruppe steht", A1564).
	internal static bool PlacesWhileMoving { get; set; }

	// Set while a rotation that chooses the member itself asks only whether the action is ready, and gives it its target
	// afterwards: every central check judges the action on this member (concept 13, "Das Ziel, das eine Rotation selbst setzt", A1700).
	internal static IBattleChara? AimedAt { get; set; }

	// Set by the defence dispatch while a defence path runs: whether the hit that opened it reaches the
	// player. False rejects the actions that protect only him (concept 13, A233); null outside the paths.
	internal static bool? SelfProtectionHitsMe { get; set; }

	// Set for a whole cycle of the rotation while a measured tankbuster's plan, or an invulnerability that
	// keeps the hit off, makes the player's own defence unneeded: true rejects every rated defence aimed at
	// him outside the heal paths, except the ids in AllowedDefenceOnSelf (concept 09).
	internal static bool HoldDefenceOnSelf { get; set; }

	// The planned mitigations that stay free while HoldDefenceOnSelf holds the rest; null holds all.
	internal static HashSet<uint>? AllowedDefenceOnSelf { get; set; }

	// Set for a cycle while the single defence is open only because no healer is alive and an enemy attacks the
	// player: seconds until the next tankbuster on him is due (positive infinity: none). A rated defence aimed at him
	// goes only once it is back before then (A361). Null otherwise.
	internal static float? KeepDefenceForTankbusterIn { get; set; }

	// Set while the area defence path runs: the hold above then spares what reaches beyond the player.
	internal static bool AreaDefenceRunning { get; set; }

	// Set while a heal path runs: the hold above spares it (a tank Superbolide left at 1 HP needs the heal
	// in Heart of Corundum). Its own flag, because TargetOverride can outlive its path.
	internal static bool HealPathRunning { get; set; }

	// Set only while the Limit Break path of a party without other players runs (concept 03, "Limit Break allein", A628):
	// upstream's block of every Limit Break in the basic check (54fba5714) stays for all other paths.
	internal static bool LimitBreakPathRunning { get; set; }

	// Set while the single defence runs under the player's command: the hold above spares that path, and only
	// that path - he commanded a defence, not every one (concept 09).
	internal static bool CommandedDefenceRunning { get; set; }

	// Whether the path running now heals or defends: the heal paths, the area defence, the single defence.
	internal static bool ProtectivePathRunning => HealPathRunning || AreaDefenceRunning
		|| TargetOverride is TargetType.Heal or TargetType.BeAttacked;

	/// <inheritdoc cref="BaseAction.TimeToKillAsked"/>
	internal float TimeToKillAsked => this is BaseAction own ? own.TimeToKillAsked : Config.TimeToKill;

	/// <inheritdoc cref="BaseAction.HeldForTheNextFight"/>
	internal bool HeldForTheNextFight(IBattleChara? target) => this is BaseAction own && own.HeldForTheNextFight(target);

	/// <inheritdoc cref="BaseAction.NoFightFollows"/>
	internal bool NoFightFollows(IBattleChara? target) => this is BaseAction own && own.NoFightFollows(target);
}
