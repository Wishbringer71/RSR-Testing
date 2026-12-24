using RotationSolver.Engine.State;

namespace RotationSolver.Rotations.Magical.Pictomancer;

public partial class PictomancerRotation
{
	/// <summary>
	/// Whether a charge of Holy in White and Comet in Black, which they share, goes to the healing: at least the cure Holy in
	/// White states is missing (concept 25, "PvP: Jobs", A1508).
	/// </summary>
	private protected bool HolyHealsPvP => HolyInWhitePvP.Cooldown.HasOneCharge && Player is { } player
		&& ActionTooltip.TryStatedCurePotency((uint)ActionID.HolyInWhitePvP, out var cure)
		&& player.MaxHp - player.CurrentHp >= cure;

	/// <summary>
	/// Whether Subtractive Palette is to be on: for a charge of Comet in Black, which has no cast time, unless that charge
	/// goes to the healing; without a charge while standing, as its other spells have a cast time.
	/// </summary>
	private protected bool PaletteWantedPvP => CometInBlackPvP.Cooldown.HasOneCharge ? !HolyHealsPvP : !IsMoving;

	/// <summary>
	/// Whether Tempera Coat runs out within a GCD: Tempera Grassa then turns what is left of it into a new barrier.
	/// </summary>
	private protected static bool TemperaCoatEndsPvP => StatusHelper.PlayerHasStatus(true, StatusID.TemperaCoat_4114)
		&& StatusHelper.PlayerWillStatusEndGCD(1, 0, true, StatusID.TemperaCoat_4114);

	/// <summary>
	/// Whether an enemy has another living member in reach of Tempera Grassa as his target: two of its barriers take more
	/// than the one of Tempera Coat.
	/// </summary>
	private protected static bool OtherMemberAttackedPvP
	{
		get
		{
			var reach = EffectRangeOf((uint)ActionID.TemperaGrassaPvP);
			var party = DataCenter.PartyMembers;
			for (var i = 0; i < party.Count; i++)
			{
				var member = party[i];
				if (member is { IsDead: false } && member.GameObjectId != Player?.GameObjectId
					&& member.DistanceToPlayer() <= reach && member.EnemiesOn() > 0)
				{
					return true;
				}
			}

			return false;
		}
	}
}
