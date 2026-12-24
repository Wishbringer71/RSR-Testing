using Dalamud.Utility;
using static FFXIVClientStructs.FFXIV.Client.UI.Misc.RaptureHotbarModule;

namespace RotationSolver.UI.TeachingMode;

internal static partial class HotbarAddonHelper
{
	/// <summary>
	/// The id a hotbar slot shows, comparable with RSR's: the game numbers a high-quality item apart from the normal
	/// one, RSR names both by the normal one (A1299).
	/// </summary>
	private static uint SlotActionId(uint shown, HotbarSlotType type)
	{
		return type == HotbarSlotType.Item ? ItemUtil.GetBaseId(shown).ItemId : shown;
	}
}
