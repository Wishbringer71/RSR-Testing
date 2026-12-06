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
			CrucibleBoard.RecordFamiliarFall();
			DefenseTrace.Line($"crucible horn: {pet} fell - it misses every fight left until a Blessed Horn revives it");
		}
	}

	private static void FollowRun()
	{
		if (_fallenRun != CrucibleBoard.Run)
		{
			_fallenRun = CrucibleBoard.Run;
			_fallen.Clear();
			_reviveRefused.Clear();
		}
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
				if (pet != BeastmasterPet.None && current[i] == 0 && max[i] > 0 && !down.Contains(pet))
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
		if (!DataCenter.IsInCrucible || CrucibleBoard.Fight != 0 || CrucibleBoard.FinalFightOver || Player is not { IsDead: false })
		{
			return;
		}

		var director = EventFramework.Instance() is var framework && framework != null
			? framework->GetInstanceContentDirector()
			: null;
		if (director == null || director->InstanceContentType != InstanceContentType.CrucibleOfTheUnbroken)
		{
			return;
		}

		var crucible = (InstanceContentCrucibleOfTheUnbroken*)director;
		if (_reviveTried.Slot >= 0)
		{
			if (crucible->Inventory[_reviveTried.Slot].ItemId != _reviveTried.Item)
			{
				_ = _fallen.Remove(_reviveTried.Pet);
				DefenseTrace.Line($"crucible horn: revived {_reviveTried.Pet} - the horn is gone from slot {_reviveTried.Slot}");
			}
			else if ((DateTime.Now - _reviveTried.At).TotalSeconds < ReviveAnswerSeconds)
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

			_reviveTried = (slot, crucible->Inventory[slot].ItemId, pet, DateTime.Now);
			crucible->UseItem((uint)slot, (int)pet);
			DefenseTrace.Line($"crucible horn: used on {pet}, fallen in this run{(FinalTeam.Contains(pet) ? ", in the final fight's plan" : string.Empty)}");
			return;
		}
	}

	/// <summary>A1019: the shop's and the treasure's line for a Blessed Horn - what it can still do, measured.</summary>
	private static string ReviveWhy()
	{
		var down = FallenFamiliars();
		if (down.Count > 0)
		{
			return $"revives {string.Join(", ", down)}, fallen in this run - used on the board before the next fight";
		}

		if (SpoilsAhead() is not { } ahead)
		{
			return "kept: the way is not read - a familiar may still fall before the final fight";
		}

		return ahead > 0
			? $"kept: {ahead} fight(s) before the final fight, {CrucibleBoard.FallsPerFight:P1} of the fights felled a familiar "
				+ $"({CrucibleBoard.FallsMeasured}) - ~{ahead * CrucibleBoard.FallsPerFight:0.00} falls expected"
			: "no fight before the final fight and no familiar down: it cannot be used in a fight - nothing left to do";
	}
}
