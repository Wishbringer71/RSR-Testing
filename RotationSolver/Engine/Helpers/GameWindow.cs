using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Clicks in the game's own windows and the values they are filled with (concept 24).
/// </summary>
internal static unsafe class GameWindow
{
	/// <summary>
	/// Sends the window the click these whole numbers stand for - first which click, then what it is about - as the
	/// game's own buttons do.
	/// </summary>
	internal static void Click(AtkUnitBase* window, ReadOnlySpan<int> sent)
	{
		var values = stackalloc AtkValue[sent.Length];
		for (var i = 0; i < sent.Length; i++)
		{
			values[i] = default;
			values[i].Type = AtkValueType.Int;
			values[i].Int = sent[i];
		}

		window->FireCallback((uint)sent.Length, values, true);
	}

	/// <summary>
	/// The values a window is set up or refreshed with, and how many; none for any other event.
	/// </summary>
	internal static (uint Count, nint Values) ValuesOf(AddonArgs args) => args switch
	{
		AddonSetupArgs setup => (setup.AtkValueCount, setup.AtkValues),
		AddonRefreshArgs refresh => (refresh.AtkValueCount, refresh.AtkValues),
		_ => (0u, nint.Zero),
	};
}
