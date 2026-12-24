using ECommons.GameHelpers;

namespace RotationSolver.Engine.Actions;

public partial struct ActionTargetInfo
{
	/// <summary>
	/// Concept 03, "Gegner, die keine Fläche treffen darf" (A1423): whether this is a tank's area around himself that would
	/// hit an enemy now attacking a member who is no tank. Such an area may take an enemy with spikes along: the hit turned
	/// back costs him 4 % of his HP (measured once), the loose pack its healer more.
	/// </summary>
	private readonly bool RecallsLoosePack(IBattleChara centre)
	{
		if (Player.Object is not { } player || centre.GameObjectId != player.GameObjectId || !LoosePack.TankMayRecall(player))
		{
			return false;
		}

		foreach (var enemy in DataCenter.AllHostileTargets)
		{
			if (enemy != null && LoosePack.IsLoose(enemy) && GetCanTarget(centre, enemy))
			{
				return true;
			}
		}

		return false;
	}
}
