using ECommons.DalamudServices;
using Lumina.Excel.Sheets;

namespace RotationSolver.Rotations;

/// <summary>
/// Represents a custom rotation with various item-related methods.
/// </summary>
public partial class CustomRotation
{
	internal static PhoenixDownItem[] PhoenixDowns { get; } = [new PhoenixDownItem(Service.GetSheet<Item>().GetRow(4570))];

	private static class Consumables
	{
		internal static readonly MedicineItem[] Medicines;
		internal static readonly MpPotionItem[] MpPotions;
		internal static readonly HpPotionItem[] HpPotions;

		static Consumables()
		{
			List<MedicineItem> medicines = [];
			List<MpPotionItem> mpPotions = [];
			List<HpPotionItem> hpPotions = [];
			foreach (var i in Service.GetSheet<Item>())
			{
				var isMedicineCategory = i.ItemSearchCategory.RowId == 43;
				if (isMedicineCategory && i.FilterGroup == 6)
				{
					var medicine = new MedicineItem(i);
					if (medicine.Type != MedicineType.None)
					{
						medicines.Add(medicine);
					}
				}
				else if (isMedicineCategory && i.FilterGroup == 9)
				{
					mpPotions.Add(new MpPotionItem(i));
				}

				if ((isMedicineCategory && i.FilterGroup == 8) || HpPotionItem.IsContentRegenerationId(i.RowId))
				{
					hpPotions.Add(new HpPotionItem(i));
				}
			}

			medicines.Reverse();
			mpPotions.Reverse();
			hpPotions.Reverse();
			Medicines = [.. medicines];
			MpPotions = [.. mpPotions];
			HpPotions = [.. hpPotions];
		}
	}

	/// <summary>
	/// Uses a Phoenix Down.
	/// </summary>
	/// <param name="nextGCD">The next GCD action.</param>
	/// <param name="act">The action to be performed.</param>
	/// <returns>True if a Phoenix Down can be used; otherwise, false.</returns>
	public static bool UsePhoenixDown(IAction nextGCD, out IAction? act)
	{
		act = null;

		if (DataCenter.DeathTarget == null)
		{
			return false;
		}

		foreach (var phoenixdown in PhoenixDowns)
		{
			// Report it, do not cast it. This used to call Use() here and set act as well, so
			// hooking it up the way every other item is hooked up would have fired UseAction twice
			// for one corpse in the same frame - once here, once in RSCommands.DoAction, which calls
			// Use() on whatever is reported. That second call is not discarded: UseAction queues an
			// action that arrives during a lock, which its own documentation says outright. And even
			// where the game refuses it, DoAction books the result of that second call as the
			// outcome, so CurrentAction, _lastActionID and _lastUsedTick all follow a call that did
			// not do the work. The reason for casting here is gone anyway: BaseItem.Use gives item
			// 4570 its own branch targeting DataCenter.DeathTarget, HQ and NQ included.
			//
			// No target override around this either. Items carry no target of their own - BaseItem
			// reads DataCenter.DeathTarget directly in both CanUse and Use - so setting one here
			// changed nothing and suggested a target selection that never happened.
			if (phoenixdown.CanUse(out act, true))
			{
				return true;
			}
		}

		act = null;
		return false;
	}

	#region Burst Medicine

	/// <summary>
	/// Gets the type of medicine.
	/// </summary>
	public abstract MedicineType MedicineType { get; }

	internal static MedicineItem[] Medicines => Consumables.Medicines;

	/// <summary>
	/// Uses the burst medicines.
	/// </summary>
	/// <param name="act">The action to be performed.</param>
	/// <param name="clippingCheck">Indicates whether to perform a clipping check.</param>
	/// <returns>True if a burst medicine was used; otherwise, false.</returns>
	public bool UseBurstMedicine(out IAction? act, bool clippingCheck = true)
	{
		act = null;

		// The rotation asks for a tincture in a fight: from here on a potion can cost it one (PotionsWaitForTincture).
		if (DataCenter.InCombat)
		{
			_asksForTinctureInCombat = true;
			// A885: the ask marks the rotation's burst for every buff aligned to it (concept 03, "Der Burst des Jobs als Uhr").
			BurstClock.NoteAsk();
		}

		// Out of combat only under a countdown: a burst tincture drunk while waiting for a pull without one runs out
		// before the fight and keeps every medicine on its recast. Upstream closed this in three rotations (White Mage,
		// Viper, Dancer); here it holds for every caller, the countdown openers included (A433). With the burst held the
		// countdown's tincture would run without it (A1454).
		if (!DataCenter.InCombat && (Service.CountDownTime <= 0 || !IsBurst))
		{
			return false;
		}

		if (!TinctureAllowedHere)
		{
			TraceTinctureHold(TinctureHold.NotAllowed);
			return false;
		}

		foreach (var medicine in Medicines)
		{
			if (medicine.Type != MedicineType)
			{
				continue;
			}

			// A780, A781 (concept 03): the first burst's tincture waits while learning the fight, and for a job whose
			// two-minute burst is stronger where that costs no tincture over the fight.
			if (TinctureWaitsForLaterBurst(medicine.EffectSeconds, medicine.RecastSeconds))
			{
				TraceTinctureHold(TinctureHold.LaterBurst);
				return false;
			}

			if (DowntimeHold.BurstWaits(medicine.EffectSeconds))
			{
				TraceTinctureHold(TinctureHold.Pause);
				return false;
			}

			if (medicine.CanUse(out act, clippingCheck))
			{
				return true;
			}
		}

		// A881 (concept 03, "Warum keine kam"): what holds the tincture, once per pull and reason; the bags are read only
		// while that reason is not written yet (an inventory count per grade, every frame of a burst otherwise).
		if (DataCenter.InCombat && TinctureBagsUnwritten())
		{
			var held = false;
			var heldEnabled = false;
			foreach (var medicine in Medicines)
			{
				if (medicine.Type == MedicineType && medicine.HasIt)
				{
					held = true;
					heldEnabled |= medicine.IsEnabled;
				}
			}

			TraceTinctureHold(!held ? TinctureHold.NoneHeld : !heldEnabled ? TinctureHold.SwitchedOff : TinctureHold.None);
		}

		return false;
	}

	#endregion

	#region MP Potions

	internal static MpPotionItem[] MpPotions => Consumables.MpPotions;

	private static bool UseMpPotion(IAction nextGCD, float? tinctureDue, out IAction? act)
	{
		act = null;
		if (DataCenter.IsPvP || !Service.Config.UseMpPotions)
		{
			return false;
		}

		if (!DataCenter.InCombat && !Service.Config.UseMpPotionsOutOfCombat)
		{
			return false;
		}

		MpPotionItem? best = null;
		foreach (var a in MpPotions)
		{
			// An MP potion blocks the tincture for longer than any burst cycle, so it also waits where the burst's time is not
			// known (A1453).
			if (a.CanUse(out _, true) && !(tinctureDue is { } due && (float.IsNaN(due) || a.RecastSeconds > due)))
			{
				if (best == null || a.MaxMp >= best.MaxMp)
				{
					best = a;
				}
			}
		}
		act = best;
		return act != null;
	}
	#endregion

	#region HP Potions

	internal static HpPotionItem[] HpPotions => Consumables.HpPotions;

	private static bool AnyLivingHealerInParty()
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.IsJobCategory(JobRole.Healer) && !member.IsDead)
			{
				return true;
			}
		}
		return false;
	}

	private static bool UseHpPotion(IAction nextGCD, float? tinctureDue, out IAction? act)
	{
		act = null;
		if (DataCenter.IsPvP || !Service.Config.UseHpPotions || DataCenter.IsTyrantCastingSpecialIndicator())
		{
			return false;
		}

		if (DataCenter.InCombat)
		{
			if (Service.Config.UseHpPotionsTimeToKill > 0f && !IsLongerThan(Service.Config.UseHpPotionsTimeToKill))
			{
				return false;
			}
		}
		else if (!Service.Config.UseHpPotionsOutOfCombat)
		{
			return false;
		}

		if (Service.Config.UseHpPotionsOnlyWhenNoHealer && DataCenter.Role != JobRole.Healer && AnyLivingHealerInParty())
		{
			return false;
		}

		HpPotionItem? best = null;
		var bestIsEmergency = false;

		// The feather and every medicine share one recast (cooldown group 59, Item sheet): a potion now keeps a raise
		// that is due off for its 75 s, the feather keeps potions off for 360 s. While the player lives through the
		// feather's cast, the raise goes first; a potion with a tankbuster on the way to the player still goes (A372).
		var featherFirst = DataCenter.MergedStatus.HasFlag(AutoStatus.Raise) && PhoenixDowns.Length > 0
			&& PhoenixDowns[0].RaisePending && PhoenixDowns[0].PlayerOutlivesTheCast;
		var bestIsOrdinary = false;

		foreach (var a in HpPotions)
		{
			// More healing wins; at EQUAL healing the lower grade wins, and both halves are stated
			// rather than left to the order of HpPotions.
			//
			// MaxHp is what this potion restores HERE AND NOW: the smaller of its own percentage of
			// Player.MaxHp and its own cap, and Player.MaxHp is already the synced pool. So the
			// comparison needs no knowledge about item levels or sync rules - it reads the effect.
			//
			// The tie is the case that matters: a level 100 character in a level 50 instance may
			// still drink a level 100 potion, but the percentage is what binds there, and if two
			// grades state the same percentage they restore the same amount. Spending the expensive
			// one then buys nothing. Where the grades differ in percentage they differ in MaxHp too,
			// and the first half of the comparison picks the stronger one on its merits.
			//
			// The grade is the item level from the Item sheet, not the id: the ids happen to run in
			// grade order today, but nothing in the game ties them to it. Datamining table, checked
			// 25.09.2026: Potion 10, Hi- 25, Mega- 45, X- 70, Max- 150, Super- 290, Hyper- 560,
			// Ultra-Potion 690 - and the last three all restore 25 % in HQ (20 % in NQ), so they tie
			// wherever the percentage binds. Not relying on the list running strongest-first either: that order
			// is a property of GetHpPotions and would silently invert this rule if it ever changed.
			// The content potions that regenerate are no rival here; they follow below (A613).
			if (!a.IsContentRegeneration && a.CanUse(out _, true))
			{
				if (best == null || a.MaxHp > best.MaxHp || (a.MaxHp == best.MaxHp && a.ItemLevel < best.ItemLevel))
				{
					best = a;
					bestIsEmergency = false;
					bestIsOrdinary = true;
				}
			}

			// A confirmed tankbuster on the player, or one BMR predicts within Config.BMRTankbusterMitWindow
			// that reaches him, can exceed current HP even above the normal reactive threshold - any role, not
			// just tanks, can be caught under-margin. CanUseEmergency drops the HP% gate but keeps the same
			// missing-HP guard against wasting the potion via overheal. The BMR half used to ask only whether a
			// tankbuster comes, so a healer at 60 % drank for one on the tank (A284).
			if ((DataCenter.IsHostileCastingTankBusterAtMe || DataCenter.BMRTankbusterReachesPlayer) && !a.IsContentRegeneration && a.CanUseEmergency(out _))
			{
				if (best == null || a.MaxHp > best.MaxHp || (a.MaxHp == best.MaxHp && a.ItemLevel < best.ItemLevel))
				{
					best = a;
					bestIsEmergency = !a.CanUse(out _, true);
					bestIsOrdinary = false;
				}
			}
		}

		// An ordinary potion waits for the feather; with a tankbuster on the way it goes, as the emergency branch would
		// have taken the same potion for it.
		if (featherFirst && bestIsOrdinary && !DataCenter.IsHostileCastingTankBusterAtMe && !DataCenter.BMRTankbusterReachesPlayer)
		{
			best = null;
		}

		// The same for the tincture under "Hold HP and MP potions for the tincture" (A502), where the potion would not be back
		// before the tincture's burst (A1453). The potion against a tankbuster still goes, and the one ahead of a fall no
		// healer prevents: a death costs more damage than the tincture brings. The potions of Eureka and the deep
		// dungeons are never ordinary here and keep their own recast (cooldown group 60), so they are not held.
		if (bestIsOrdinary && CostsTheTincture(best!, tinctureDue) && !FallsBeforeTheNextWeave() && !DataCenter.IsHostileCastingTankBusterAtMe && !DataCenter.BMRTankbusterReachesPlayer)
		{
			best = null;
		}

		// Concept 03, "Regenerationstränke der Sonderinhalte" (A613): a content potion that regenerates shares no recast with
		// the others, so it is its own decision under the same threshold, after an ordinary potion chosen now, and only
		// while no Rehabilitation runs. The game refuses it outside its content, which CanUse asks.
		if (best == null && !PlayerRegenerates())
		{
			foreach (var a in HpPotions)
			{
				if (a.IsContentRegeneration && a.CanUse(out _, true))
				{
					best = a;
					bestIsEmergency = false;
					break;
				}
			}
		}

		act = best;
		if (best != null)
		{
			DefenseTrace.Potion(best, bestIsEmergency);
		}

		return act != null;
	}

	/// <summary>
	/// A530/A531: why each HP potion in the bag does not go out now, for the trace line of a player in the critical
	/// class - the first stopping condition of each, as the diagnostics window shows it. The global setting, the
	/// per-item switch and the threshold are the player's configuration, which the upload does not carry.
	/// </summary>
	/// <returns>One phrase, "no HP potion in the bag" when there is none.</returns>
	private string DescribeHpPotionsHeld()
	{
		var due = TinctureDueIn();
		var text = string.Empty;
		var held = false;
		foreach (var potion in HpPotions)
		{
			if (!potion.HasIt)
			{
				continue;
			}

			held = true;
			text += $"{potion.Name} {potion.DescribeBlock()}"
				+ (CostsTheTincture(potion, due) ? $", held for the tincture due in {due:F0} s (Hold HP and MP potions for the tincture); " : "; ");
		}

		return "HP potions: " + (held ? text.TrimEnd(' ', ';') : text + "none in the bag");
	}
	#endregion
}