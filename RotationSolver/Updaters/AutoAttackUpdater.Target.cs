using ECommons.DalamudServices;

namespace RotationSolver.Updaters
{
	internal static partial class AutoAttackUpdater
	{
		/// <summary>
		/// Whether no auto-attack may run now: a status forbids every action, or BossModReborn's module forbids hitting the
		/// player's target (concept 03, "BossModReborns Reihenfolge und Sperren").
		/// </summary>
		private static bool MustNotAutoAttack()
			=> PlayerHasNoCastingStatus() || (Svc.Targets.Target is IBattleChara target && BossModOrder.IsForbidden(target));
	}
}
