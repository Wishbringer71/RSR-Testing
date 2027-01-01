namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether the role's anti-knockback action - Surecast for healers and casters, Arm's Length for everyone else - can be
	/// pressed now and its effect is not up yet. Asked before a long cast begins (concept 18, the lead times of
	/// BossModReborn's timeline).
	/// </summary>
	internal bool AntiKnockbackReady
	{
		get
		{
			var mage = Role is JobRole.Healer or JobRole.RangedMagical;
			var answer = mage ? SurecastPvE : ArmsLengthPvE;
			return answer.EnoughLevel && answer.IsEnabled && answer.Cooldown.HasOneCharge
				&& !StatusHelper.PlayerHasStatus(true, mage ? StatusID.Surecast : StatusID.ArmsLength);
		}
	}
}
