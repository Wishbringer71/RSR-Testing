using RotationSolver.Updaters;

namespace RotationSolver.Configuration.RotationConfig;

internal abstract partial class RotationConfigBase
{
	/// <summary>
	/// The key this rotation's settings are stored under for the player's job: the choice when it names this rotation;
	/// the empty choice when nothing is chosen and this is the rotation that then runs - where the settings of a player
	/// who never chose one are stored; otherwise its full type name, which the window writes when it is chosen. Settings were read
	/// and written under the choice alone, so a rotation running in place of a chosen one that could not be loaded took
	/// the chosen one's values for its settings of the same name (concept 03, "Jede Rotation ihre eigenen Werte", A1057).
	/// </summary>
	private string OwnChoiceKey()
	{
		var rotation = _rotation!;
		var type = rotation.GetType();
		var combatType = rotation.GetAttributes()?.Type ?? CombatType.PvE;
		var pvp = combatType == CombatType.PvP || (combatType != CombatType.PvE && DataCenter.IsPvP);
		var choice = (pvp ? Service.Config.PvPRotationChoice : Service.Config.RotationChoice) ?? string.Empty;
		if (RotationUpdater.MatchesRotationName(type, choice))
		{
			return choice;
		}

		if (choice.Length == 0 && RotationUpdater.IsFallback(rotation, pvp ? CombatType.PvP : CombatType.PvE))
		{
			return choice;
		}

		return type.FullName ?? type.Name;
	}
}
