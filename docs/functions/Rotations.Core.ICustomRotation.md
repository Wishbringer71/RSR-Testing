# Rotations.Core.ICustomRotation

<!-- Written by function_docs.py; changes here are overwritten. -->

Ein Typ aus Rotations.Core.

[Inhaltsverzeichnis](README.md) · [Typen von A bis Z](types.md)

## ICustomRotation

Represents a custom rotation with various properties and methods. (1× bestätigt)

[ICustomRotation.cs](../../RotationSolver/Rotations/Core/ICustomRotation.cs)

| Funktion | Was sie tut | Stand |
|---|---|---|
| ActionAntiKnockbackAbility | The ability against knockback the control window shows; null when none fits. | beschrieben |
| ActionDefenseAreaAbility | The ability for the party's defence that the control window shows for the Defense Area command; null when none fits. | beschrieben |
| ActionDefenseAreaGCD | The GCD for the party's defence that the control window shows for the Defense Area command; null when none fits. | beschrieben |
| ActionDefenseSingleAbility | The ability for defending one member that the control window shows for the Defense Single command; null when none fits. | beschrieben |
| ActionDefenseSingleGCD | The GCD for defending one member that the control window shows for the Defense Single command; null when none fits. | beschrieben |
| ActionDispelStancePositionalAbility | The ability the control window shows for the shared dispel, stance and positional command: True North for melee, the tank stance for tanks, null for every other role. | beschrieben |
| ActionDispelStancePositionalGCD | The dispel GCD of a healer, shown by the control window while someone can be dispelled; null for every other role. | beschrieben |
| ActionHealAreaAbility | The area heal ability the control window shows for the Heal Area command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionHealAreaGCD | The area heal GCD the control window shows for the Heal Area command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionHealSingleAbility | The single heal ability the control window shows for the Heal Single command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionHealSingleGCD | The single heal GCD the control window shows for the Heal Single command; null when none fits, and for a healer while everyone is at full health. | beschrieben |
| ActionMoveBackAbility | The ability that carries the player back, as the control window shows it for the Move Back command; null when none fits. | beschrieben |
| ActionMoveForwardAbility | The ability that carries the player forward, as the control window shows it for the Move Forward command; null when none fits. | beschrieben |
| ActionMoveForwardGCD | The GCD that carries the player forward, as the control window shows it for the Move Forward command; null when none fits. | beschrieben |
| ActionRaiseShirkAbility | Shirk for a tank, as the control window shows it for the shared raise and shirk command; null for every other role. | beschrieben |
| ActionRaiseShirkGCD | The raise GCD of a healer, shown by the control window while someone can be raised; null for every other role. | beschrieben |
| ActionSpeedAbility | The movement speed ability the control window shows for the Speed command; null when none fits. | beschrieben |
| AllActions | Gets all actions, including base and item actions, associated with this rotation. | 1× bestätigt |
| AllBaseActions | Gets all base actions associated with this rotation. | 1× bestätigt |
| AllBools | Gets all boolean properties associated with this rotation. | 1× bestätigt |
| AllBytesOrInt | Gets all byte or integer properties associated with this rotation. | 1× bestätigt |
| AllFloats | Gets all float properties associated with this rotation. | 1× bestätigt |
| AllTraits | Gets all traits associated with this rotation. | 1× bestätigt |
| AverageCountOfCombatTimeUsing | Gets how often on average per update in combat the rotation read the discouraged combat time members, such as CombatTime or CombatElapsedLess. | beschrieben |
| AverageCountOfLastUsing | Gets how often on average per update in combat the rotation read the discouraged members about the last used action, such as IsLastGCD or RecordActions. | beschrieben |
| Configs | Holds the rotation's configurable options as the settings window shows and stores them. | beschrieben |
| CreateSystemWarning(string) | Creates a system warning to display to the end-user. | 1× bestätigt |
| DisplayBaseStatus() | Displays the status of the job's base class, such as its gauge, on the window; without an override only a hint to override it. | beschrieben |
| DisplayRotationStatus() | Displays the rotation status on the window. | 1× bestätigt |
| IsInBurstWindow | Gets whether the rotation reports its burst window through IsBursting. Always true for a job whose base class does not define its own window. | beschrieben |
| IsValid | Gets a value indicating whether this rotation is valid. | 1× bestätigt |
| Job | Gets the job associated with this rotation. | 1× bestätigt |
| MaxCountOfCombatTimeUsing | Gets the most reads in one update in combat of the discouraged combat time members, such as CombatTime or CombatElapsedLess. | beschrieben |
| MaxCountOfLastUsing | Gets the most reads in one update in combat of the discouraged members about the last used action, such as IsLastGCD or RecordActions. | beschrieben |
| MedicineType | Gets the type of medicine associated with this rotation. | 1× bestätigt |
| OnTerritoryChanged() | Occurs when the territory changes or the rotation changes. | 1× bestätigt |
| ProcessFrame() | Runs the rotation's work for one frame, before the next action is chosen. | beschrieben |
| Role | Gets the role associated with this rotation. | 1× bestätigt |
| ShowStatus | Gets a value indicating whether to show the status on the formal page. | 1× bestätigt |
| TryInvoke(out IAction?, out IAction?) | Picks the next action and the next GCD for this update. | beschrieben |
| WhyNotValid | Gets the reason why this rotation is not valid. | 1× bestätigt |
