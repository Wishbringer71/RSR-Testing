using Dalamud.Game.ClientState.Objects.SubKinds;

namespace RotationSolver.Rotations.Healer.WhiteMage;

public partial class WHM_DefaultPVP
{
	private static readonly Func<IBattleChara, bool> FallsUnderAquaveil = static member => FallsWithin(member, ActionID.AquaveilPvP);

	// Its effect text leaves out every other target: "no effect on players under an effect that nullifies status
	// afflictions [...] or non-player combatants".
	private static readonly Func<IBattleChara, bool> TakesMiracle = static enemy => enemy is IPlayerCharacter && !enemy.IsCrowdControlImmune();

	// Without an affliction to lift, Aquaveil is a barrier for whom the measured course of HP brings into the critical class
	// (concept 25, "PvP: Jobs", A1509).
	[RotationDesc(ActionID.AquaveilPvP)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		return AquaveilPvP.CanUse(out action, skipTargetStatusNeedCheck: true, targetFilter: FallsUnderAquaveil,
				targetOverride: AquaveilEsuna ? TargetType.BeAttacked : TargetType.Self)
			|| base.DefenseSingleAbility(nextGCD, out action);
	}
}
