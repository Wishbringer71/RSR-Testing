using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;
using Lumina.Excel.Sheets;

namespace RotationSolver.Engine.Actions;

internal partial class HpPotionItem : BaseItem
{
	private readonly float _percentNq;

	private readonly uint _maxHpNq;

	/// <summary>
	/// What this potion restores here and now, for the form that will actually be drunk: UseItem takes
	/// the HQ one whenever the bag holds one, else the NQ one, and the two state different figures
	/// (Super-Potion 25 % against 20 %). Reading the HQ figure for an NQ potion overrated the heal, so
	/// the missing-health guard held the potion back longer than it restores.
	/// </summary>
	public uint MaxHp
	{
		get
		{
			if (!Player.Available || Player.Object == null)
			{
				return 0;
			}

			var hq = HasHq;
			return Math.Min((uint)(Player.Object.MaxHp * (hq ? _percent : _percentNq)), hq ? _maxHp : _maxHpNq);
		}
	}

	/// <summary>Whether the bag holds the HQ form, which UseItem prefers.</summary>
	private unsafe bool HasHq => InventoryManager.Instance()->GetInventoryItemCount(ID, true) > 0;

	/// <summary>
	/// The potion's item level from the Item sheet - its grade. Decides between two potions that
	/// restore the same amount here: the lower grade goes first.
	/// </summary>
	public uint ItemLevel => _item.LevelItem.RowId;

	/// <inheritdoc/>
	public override bool SwitchForAllJobs => true;

	/// <summary>Whether the item is one of <see cref="ContentRegenerationIds"/>.</summary>
	internal static bool IsContentRegenerationId(uint id)
	{
		return Array.IndexOf(ContentRegenerationIds, id) >= 0;
	}

	/// <summary>
	/// Whether this potion regenerates instead of healing at once (<see cref="ContentRegenerationIds"/>). Its item action
	/// states no percentage and cap, so <see cref="MaxHp"/> is 0, and it does not share the recast of the others: it is
	/// its own decision, not a rival of an ordinary potion (A613).
	/// </summary>
	public bool IsContentRegeneration { get; }

	/// <summary>
	/// The player's health that "Use HP potions below this HP" reads (concept 03, "Die Schwelle nach der Vorhersage, wo
	/// kein Heiler lebt", A641, A1732): now, or 0 where he falls before the next weave window. The board's healing items
	/// read the same.
	/// </summary>
	internal static float ThresholdHealthRatio() => FallsBeforeTheNextWeave() ? 0f : ObjectHelper.GetPlayerHealthRatio();

	/// <summary>
	/// With no healer alive the player falls before the next weave window, a GCD on: nobody else turns the measured fall
	/// around, and a potion that misses this window comes too late. A forecast that only crosses the threshold does not
	/// count: it came true in 6 of 25 cases within 2.5 s, and the potion would have healed the same a GCD later (A641).
	/// </summary>
	internal static bool FallsBeforeTheNextWeave()
		=> !DataCenter.AnyLivingHealer(false) && ObjectHelper.GetForecastPlayerHealthRatio() <= 0f;

	/// <summary>
	/// Names the first condition of the item itself that stops this potion - global setting, its switch, the bag, no
	/// player, the health threshold, missing health below what it heals, the game's refusal - or "ready". What
	/// UseHpPotion asks beyond it, such as combat, time to kill, a living healer or the feather, is not covered.
	/// </summary>
	public string DescribeBlock()
	{
		if (!Service.Config.UseHpPotions)
		{
			return "off: Use HP Potions is disabled";
		}

		if (!IsEnabled)
		{
			return "off: switched off in the action list (for every job)";
		}

		if (!HasIt)
		{
			return "none in the bag";
		}

		if (Player.Object == null || !Player.Available)
		{
			return "no player";
		}

		var ratio = ThresholdHealthRatio();
		if (ratio > Service.Config.UseHpPotionsPercent)
		{
			return $"health {ratio:P0} is above the threshold {Service.Config.UseHpPotionsPercent:P0}"
				+ (DataCenter.AnyLivingHealer(false) ? string.Empty : ", and no fall before the next weave is in sight");
		}

		var missing = Player.Object.MaxHp - Player.Object.CurrentHp;
		if (missing < MaxHp)
		{
			return $"missing {missing} HP is less than this potion heals ({MaxHp})";
		}

		return base.CanUse(out _) ? "ready" : "the game refuses it (cooldown, zone or level)";
	}
}
