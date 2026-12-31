using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Engine.Actions;

internal partial class MpPotionItem
{
	private readonly uint _maxMpNq;

	private readonly uint _maxMpHq;

	/// <summary>
	/// The MP this potion restores in the form that will be drunk: UseItem takes the HQ one whenever the bag holds one, else
	/// the NQ one (concept 03, "Die Menge der Fassung, die er trinkt", A1694). The HQ figure for an NQ potion would hold it
	/// back longer than it restores.
	/// </summary>
	public uint MaxMp => _maxMpHq > 0 && HasHq ? _maxMpHq : _maxMpNq;

	/// <summary>Whether the bag holds the HQ form, which UseItem prefers.</summary>
	private unsafe bool HasHq => InventoryManager.Instance()->GetInventoryItemCount(ID, true) > 0;
}
