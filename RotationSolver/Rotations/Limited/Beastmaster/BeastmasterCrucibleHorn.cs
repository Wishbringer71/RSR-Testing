using FFXIVClientStructs.FFXIV.Client.Game.Event;
using FFXIVClientStructs.FFXIV.Client.Game.InstanceContent;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace RotationSolver.Rotations.Limited.Beastmaster;

// A1019 (concept 21, "Horn der Rückkehr"): the Blessed Horn - "Revives an incapacitated familiar. ※Can only be used while
// traversing a Crucible board." A familiar that fell misses every fight left on the board, the final one too; the horn,
// used on the board between fights with the familiar's number (InstanceContentCrucibleOfTheUnbroken.UseItem, beastId),
// brings it back.
public partial class BeastmasterRotation
{
	// The familiars of this run that fell in a use and were not revived since; those the game refused the horn for.
	private static readonly HashSet<BeastmasterPet> _fallen = [];
	private static readonly HashSet<BeastmasterPet> _reviveRefused = [];

	// A1842: those a horn brought back, until the team agent shows HP for them again or they fall once more - its figures
	// follow with a fight's start, and the 0 it still shows is the fall the horn has undone.
	private static readonly HashSet<BeastmasterPet> _revived = [];

	// A1235: those of them that healed or protected in the final fight's plan when they fell - the plan is made anew without
	// them at the next horn screen. The familiar the horn was last kept from, so the trace says it once.
	private static readonly HashSet<BeastmasterPet> _fallenHealers = [];
	private static readonly HashSet<BeastmasterPet> _reviveKept = [];
	private static int _fallenRun = -1;

	// The last use of a horn - its slot, item and familiar, and when - until its slot shows another item.
	private static (int Slot, ushort Item, BeastmasterPet Pet, DateTime At) _reviveTried = (-1, 0, BeastmasterPet.None, DateTime.MinValue);

	// How long a horn may stay in its slot after the use before the game counts as having refused it - well over the
	// frame or two the director takes; a game value is not given.
	private const double ReviveAnswerSeconds = 1d;

	/// <summary>A1019: <paramref name="pet"/> fell in its use - counted for the rate, held until a horn revives it.</summary>
	internal static void NoteFamiliarFell(BeastmasterPet pet)
	{
		FollowRun();
		if (pet != BeastmasterPet.None && _fallen.Add(pet))
		{
			_ = _revived.Remove(pet);
			CrucibleBoard.RecordFamiliarFall();
			if (FinalHealers.Contains(pet))
			{
				_ = _fallenHealers.Add(pet);
			}

			DefenseTrace.Line($"crucible horn: {pet} fell - it misses every fight left until a Blessed Horn revives it");
		}
	}

	/// <summary>
	/// Clears the lists of fallen, refused and kept-back familiars once the Crucible run has changed.
	/// </summary>
	private static void FollowRun()
	{
		if (_fallenRun != CrucibleBoard.Run)
		{
			_fallenRun = CrucibleBoard.Run;
			_fallen.Clear();
			_revived.Clear();
			_reviveRefused.Clear();
			_fallenHealers.Clear();
			_reviveKept.Clear();
		}
	}

	/// <summary>
	/// A1235 (concept 21, "Horn der Rückkehr", rule 1): whether a horn goes to <paramref name="pet"/>. Its use costs the item
	/// bonus of the score, so while one stands and the player carries the way to the final fight, only a fall that takes the
	/// ground from that weighing frees it: a healer of the final fight, whose healing the learned losses contain, or fewer
	/// familiars alive than there are horns.
	/// </summary>
	private static bool ReviveGoes(IBattleChara player, BeastmasterPet pet)
		=> !KeepsNoItemBonus(player) || _fallenHealers.Contains(pet) || FinalHealers.Contains(pet) || TeamAlive() < ThreeHorns.Length;

	// The fallen familiar the next horn goes to, asked of each one in the order of their use; none while each is kept from it.
	private static BeastmasterPet ReviveNext()
	{
		if (Player is { } player)
		{
			foreach (var pet in FallenFamiliars())
			{
				if (!_reviveRefused.Contains(pet) && ReviveGoes(player, pet))
				{
					return pet;
				}
			}
		}

		return BeastmasterPet.None;
	}

	/// <summary>
	/// Counts the familiars of the selected Crucible team that have not fallen in this run; 0 when the game's pet party
	/// agent is missing.
	/// </summary>
	private static unsafe int TeamAlive()
	{
		var party = AgentXBMPetParty.Instance();
		if (party == null)
		{
			return 0;
		}

		var alive = 0;
		var down = FallenFamiliars();
		foreach (var member in party->SelectedPets.AsSpan())
		{
			if (member.PetId != 0 && !down.Contains((BeastmasterPet)member.PetId))
			{
				alive++;
			}
		}

		return alive;
	}

	/// <summary>
	/// A1019: the familiars of the team that are down - fallen in a use of this run, or shown by the team agent with 0 HP
	/// (it takes a fight's losses over only with the next fight, so the fall seen is the first source) -, those of the
	/// final fight's plan first.
	/// </summary>
	internal static unsafe List<BeastmasterPet> FallenFamiliars()
	{
		FollowRun();
		var down = new List<BeastmasterPet>(_fallen);
		var party = AgentXBMPetParty.Instance();
		if (party != null)
		{
			var team = party->SelectedPets.AsSpan();
			var current = party->PetCurrentHealth;
			var max = party->PetMaxHealth;
			for (var i = 0; i < team.Length && i < current.Length && i < max.Length; i++)
			{
				var pet = (BeastmasterPet)team[i].PetId;
				if (current[i] > 0)
				{
					_ = _revived.Remove(pet);
				}
				else if (pet != BeastmasterPet.None && max[i] > 0 && !_revived.Contains(pet) && !down.Contains(pet))
				{
					down.Add(pet);
				}
			}
		}

		down.Sort((a, b) => FinalTeam.Contains(b).CompareTo(FinalTeam.Contains(a)));
		return down;
	}

	/// <summary>
	/// A1019: on the board, out of a fight, a held Blessed Horn on a fallen familiar of the team. The use is checked: the
	/// horn still in its slot a second later counts as refused, and that familiar is not tried again in this run.
	/// </summary>
	internal static unsafe void ReviveFallenFamiliar()
	{
		if (!DataCenter.IsInCrucible || CrucibleBoard.Fight != 0 || CrucibleBoard.FinalFightOver || Player is not { IsDead: false } player)
		{
			return;
		}

		var crucible = CrucibleInventory();
		if (crucible == null)
		{
			return;
		}

		if (_reviveTried.Slot >= 0)
		{
			if (crucible->Inventory[_reviveTried.Slot].ItemId != _reviveTried.Item)
			{
				_ = _fallen.Remove(_reviveTried.Pet);
				_ = _fallenHealers.Remove(_reviveTried.Pet);
				_ = _revived.Add(_reviveTried.Pet);
				DefenseTrace.Line($"crucible horn: revived {_reviveTried.Pet} - the horn is gone from slot {_reviveTried.Slot}");
			}
			else if ((DateTime.UtcNow - _reviveTried.At).TotalSeconds < ReviveAnswerSeconds)
			{
				return;
			}
			else
			{
				_ = _reviveRefused.Add(_reviveTried.Pet);
				DefenseTrace.Line($"crucible horn: refused for {_reviveTried.Pet} - the horn stayed in slot {_reviveTried.Slot}; "
					+ "not tried again for it in this run");
			}

			_reviveTried = (-1, 0, BeastmasterPet.None, DateTime.MinValue);
		}

		var slot = -1;
		for (var i = 0; i < crucible->Inventory.Length && slot < 0; i++)
		{
			if (CrucibleItems.TryGetValue(crucible->Inventory[i].ItemId, out var item) && item.Kind == CrucibleItemKind.ReviveFamiliar)
			{
				slot = i;
			}
		}

		if (slot < 0)
		{
			return;
		}

		foreach (var pet in FallenFamiliars())
		{
			if (_reviveRefused.Contains(pet))
			{
				continue;
			}

			if (!ReviveGoes(player, pet))
			{
				if (_reviveKept.Add(pet))
				{
					DefenseTrace.Line($"crucible horn: kept from {pet}, fallen in this run - its use costs {ItemBonusPointsAtStake} points, you "
						+ $"carry the way and {TeamAlive()} familiars stand");
				}

				continue;
			}

			_reviveTried = (slot, crucible->Inventory[slot].ItemId, pet, DateTime.UtcNow);
			crucible->UseItem((uint)slot, (int)pet);
			DefenseTrace.Line($"crucible horn: used on {pet}, fallen in this run{(FinalTeam.Contains(pet) ? ", in the final fight's plan" : string.Empty)}");
			return;
		}
	}

	/// <summary>A1019: the shop's and the treasure's line for a Blessed Horn - what it can still do, measured.</summary>
	private static Phrase ReviveWhy()
	{
		var down = FallenFamiliars();
		if (down.Count > 0)
		{
			if (Player != null && ReviveNext() == BeastmasterPet.None)
			{
				return Loc.Say($"kept: {PetWords(down)} fell, but a use costs the score's item bonus while you carry the way without it");
			}

			return Loc.Say($"revives {PetWords(down)}, fallen in this run - used on the board before the next fight");
		}

		if (SpoilsAhead() is not { } ahead)
		{
			return Loc.Say("kept: the way is not read - a familiar may still fall before the final fight");
		}

		return ahead > 0
			? Loc.Say($"kept: {ahead} fight(s) before the final fight, {CrucibleBoard.FallsPerFight:0.00} familiar falls per fight "
				+ $"({CrucibleBoard.FallsMeasured}) - ~{ahead * CrucibleBoard.FallsPerFight:0.00} falls expected")
			: Loc.Say("no fight before the final fight and no familiar down: it cannot be used in a fight - nothing left to do");
	}
}
