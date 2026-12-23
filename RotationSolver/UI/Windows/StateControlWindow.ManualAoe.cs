using static RotationSolver.Configuration.ConfigTypes;

namespace RotationSolver.UI.Windows;

internal partial class StateControlWindow
{
	/// <summary>
	/// Puts the switch's own AoE choice for Manual in place of "AoE usage" and keeps what the player had there
	/// (concept 03, "Hilfsfenster", A1299).
	/// </summary>
	private static void EnterManualAoe(AoEType type)
	{
		var config = Service.Config;
		if (!config.StateWindowManualAoEApplied || config.AoEType != config.StateWindowAppliedAoEType)
		{
			config.StateWindowAoEBeforeManual = config.AoEType;
			config.StateWindowManualAoEApplied = true;
		}

		config.StateWindowAppliedAoEType = type;
		config.AoEType = type;
	}

	/// <summary>Gives "AoE usage" back, unless the player has set it to something else in the meantime.</summary>
	private static void LeaveManualAoe()
	{
		var config = Service.Config;
		if (config.StateWindowManualAoEApplied && config.AoEType == config.StateWindowAppliedAoEType)
		{
			config.AoEType = config.StateWindowAoEBeforeManual;
		}

		config.StateWindowManualAoEApplied = false;
	}
}
