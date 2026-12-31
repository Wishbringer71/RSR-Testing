using ECommons.DalamudServices;
using RotationSolver.Configuration.RotationConfig;

namespace RotationSolver.Commands;

public static partial class RSCommands
{
	/// <summary>
	/// Says in chat why a command for an option of the rotation changed nothing: an option of that name refused the value,
	/// or none has the name (concept 03, "Chatbefehle: was RSR nicht versteht, ändert nichts").
	/// </summary>
	private static void ReportRefusedOption(IRotationConfigSet configs, string str)
	{
		foreach (var config in configs)
		{
			if (RotationConfigBase.IsCommandFor(config.Name, str))
			{
				Svc.Chat.PrintError(Loc.Text("Failed to parse the value."));
				return;
			}
		}

		Svc.Chat.PrintError(Loc.Text("Couldn't find that setting in this rotation. Check the name."));
	}
}
