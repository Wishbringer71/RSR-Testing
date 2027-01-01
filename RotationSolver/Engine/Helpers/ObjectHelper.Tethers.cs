using ECommons.GameFunctions;

namespace RotationSolver.Engine.Helpers;

public static partial class ObjectHelper
{
	/// <summary>True while a tether starts from the first figure and ends at the second, read from the game's effect list.</summary>
	internal static unsafe bool HasTetherTo(IBattleChara from, IBattleChara to)
	{
		var figure = from.Struct();
		if (figure == null)
		{
			return false;
		}

		var tethers = figure->Vfx.Tethers;
		for (var i = 0; i < tethers.Length; i++)
		{
			if (tethers[i].Id != 0 && (ulong)tethers[i].TargetId == to.GameObjectId)
			{
				return true;
			}
		}

		return false;
	}
}
