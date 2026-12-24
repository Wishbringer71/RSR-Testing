using ECommons.GameHelpers;

namespace RotationSolver.Engine.State;

internal static partial class DataCenter
{
	/// <summary>
	/// Whether an enemy has the player or a living party member as his target, <paramref name="within"/> yalms of the player:
	/// the sign of a hit in PvP, where nothing announces one (concept 25, "PvP: Wechselwirkungen und Synergien", A1498).
	/// </summary>
	internal static bool AnyMemberAttacked(float within = float.MaxValue)
	{
		if (Player.Object is { } player && player.EnemiesOn() > 0)
		{
			return true;
		}

		var party = PartyMembers;
		for (var i = 0; i < party.Count; i++)
		{
			var member = party[i];
			if (member is { IsDead: false } && member.DistanceToPlayer() <= within && member.EnemiesOn() > 0)
			{
				return true;
			}
		}

		return false;
	}
}
