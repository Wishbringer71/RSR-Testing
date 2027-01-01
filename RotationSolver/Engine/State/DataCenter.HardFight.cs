using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;

namespace RotationSolver.Engine.State;

// Concept 03, "Tinktur nur in schwierigen Kämpfen" (A1455, A1734): whether the fight under way is a hard one.
internal static partial class DataCenter
{
	// The encounter sheet's kind of the raids inside a field operation: Castrum Lacus Litore, the Dalriada, the Forked Towers.
	private const byte RaidEncounterType = 4;

	private static readonly FrameCached<bool> _hardForkedTower = new(FindHardForkedTower);

	/// <summary>
	/// True in content that is hard with today's gear: the territory's own (<see cref="TerritoryInfo.IsHardForNow"/>), or
	/// one of the two hard Forked Towers of the Occult Crescent, which share their horn's territory.
	/// </summary>
	internal static bool IsInHardContent => (Territory?.IsHardForNow ?? false) || _hardForkedTower.Value;

	/// <summary>
	/// True in the Forked Tower: Blood or Magic (Extreme) once the player has left its first room: the raid encounter runs
	/// and he may no longer change his job. The normal Tower of Magic never sets that status. Where the client names no
	/// encounter, the status alone decides.
	/// </summary>
	private static unsafe bool FindHardForkedTower()
	{
		if (!IsInForkedTowerBlood)
		{
			return false;
		}

		var events = DynamicEventContainer.GetInstance();
		var running = events == null ? null : events->GetCurrentEvent();
		return running == null || running->EventType == RaidEncounterType;
	}
}
