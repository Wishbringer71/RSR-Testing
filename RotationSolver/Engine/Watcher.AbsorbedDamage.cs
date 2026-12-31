using ECommons.Hooks.ActionEffectTypes;

namespace RotationSolver.Engine;

/// <summary>
/// What a barrier took of an enemy's hit, handed to everyone who asks how hard it hit (concept 13, "Der geschluckte Teil
/// eines Treffers", A1281). The area table reads it in its landing, the tankbuster table in its series.
/// </summary>
public static partial class Watcher
{
	// The enemy's danger, the floor of a heal over time, and for the player the stream of damage a barrier would face and the
	// open hold of a predicted mitigation. Not the largest burst in the Crucible: that asks what the health loses.
	/// <summary>
	/// Adds what a barrier took of an enemy's hit, once known, to the enemy's danger and to the floor of a heal over
	/// time, for the player also to his damage intake per second and to the damage stream a barrier would face. Covers
	/// the player and party members. Not the largest burst in the Crucible: that asks what the health loses.
	/// </summary>
	private static void RecordAbsorbed(ActionEffectSet set, IBattleChara source, IBattleChara player)
	{
		var party = DataCenter.PartyMembers;
		foreach (var effect in set.TargetEffects)
		{
			var member = effect.TargetID == player.GameObjectId ? player : null;
			for (var i = 0; member == null && i < party.Count; i++)
			{
				member = party[i]?.GameObjectId == effect.TargetID ? party[i] : null;
			}

			if (member == null || AbsorbedDamage.Follow(set, member) is not { } hit)
			{
				continue;
			}

			var sourceId = source.GameObjectId;
			var attacked = DataCenter.TargetedPartyMembers.Contains(effect.TargetID);
			var isPlayer = effect.TargetID == player.GameObjectId;
			hit.Then(taken =>
			{
				if (taken.Share <= 0f)
				{
					return;
				}

				EnemyDanger.AddAbsorbed(sourceId, taken.Absorbed, taken.Amount == 0);
				HotCarry.NoteHit(taken.Id, taken.Share, attacked);
				if (isPlayer)
				{
					DataCenter.AddDamageRec(taken.Share);
					DataCenter.AddStreamHit(taken.Share, sourceId);
				}
			});
		}
	}

	// The damage of a series of hits on the player, and the tankbuster a repeat of which the tank swap weighs.
	private static void AddAbsorbedToSeriesAndSwap(ActionEffectSet set, IBattleChara player, IBattleChara source, uint actionId,
		uint tankbusterId, float hitShare)
	{
		if (AbsorbedDamage.Follow(set, player) is not { } hit)
		{
			return;
		}

		var others = DamagedPartyMembers(set) > 1;
		var scale = UnmitigatedScale(actionId, player, source);
		hit.Then(taken =>
		{
			TankSwapWatch.RaiseHardestShare(tankbusterId, hitShare + taken.Share);
			TankSwapWatch.AddAbsorbedToLeastShare(tankbusterId, hitShare, taken.Share);
			if (others)
			{
				HitSeries.AddAbsorbed(actionId, taken.Share * scale);
			}
		});
	}
}
