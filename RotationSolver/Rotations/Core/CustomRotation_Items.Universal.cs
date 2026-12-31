using ECommons.DalamudServices;
using ECommons.ExcelServices;
using Lumina.Excel.Sheets;

namespace RotationSolver.Rotations;

public partial class CustomRotation
{
	/// <summary>
	/// Whether "Tincture usage" allows a tincture in this content. A tincture is for a hard fight, to come through it and
	/// end it sooner; it costs money (A501). Under "high-end only" that is the game's own high-end flag and what asks for the
	/// running Savage tier's item level (A1455) - not a training dummy, where nothing is survived or ended.
	/// </summary>
	internal static bool TinctureAllowedHere => DataCenter.CurrentTinctureUseType switch
	{
		TinctureUseType.Anywhere => true,
		TinctureUseType.InHighEndDuty => DataCenter.Territory?.IsHardForNow ?? false,
		_ => false,
	};

	/// <summary>Why the general rule held a tincture in a fight (concept 03, "Warum keine kam", A881).</summary>
	internal enum TinctureHold : byte
	{
		None,
		NotAllowed,
		NoneHeld,
		SwitchedOff,
		LaterBurst,
		Pause,
	}

	// The reason written in this pull, and the combat time and last pull's length it was seen with: a lower combat time
	// or another last pull is the next pull (code review A883: a short pull left the combat time higher than before).
	private static TinctureHold _tinctureHoldWritten;
	private static float _tinctureHoldSeenAt;
	private static float _tinctureHoldLastPull = float.NaN;

	/// <summary>Whether a reason about the bags (none held, switched off) can still be written in this pull.</summary>
	private static bool TinctureBagsUnwritten()
	{
		ResetTinctureHoldOnNewPull();
		return _tinctureHoldWritten is not (TinctureHold.NoneHeld or TinctureHold.SwitchedOff);
	}

	/// <summary>
	/// Forgets which reason for a missing tincture was last written to the trace, when a new pull has begun.
	/// </summary>
	private static void ResetTinctureHoldOnNewPull()
	{
		var now = DataCenter.CombatTimeRaw;
		if (now < _tinctureHoldSeenAt || DataCenter.LastPullSeconds != _tinctureHoldLastPull)
		{
			_tinctureHoldWritten = TinctureHold.None;
		}

		_tinctureHoldSeenAt = now;
		_tinctureHoldLastPull = DataCenter.LastPullSeconds;
	}

	/// <summary>
	/// Writes to the trace why the tincture was held, whenever the reason differs from the last one written in this
	/// pull, so an earlier reason can be written again. Does nothing out of combat or for None. Formats the line only
	/// on a change: the rule asks every frame in a burst.
	/// </summary>
	private void TraceTinctureHold(TinctureHold reason)
	{
		if (!DataCenter.InCombat)
		{
			return;
		}

		ResetTinctureHoldOnNewPull();
		var now = DataCenter.CombatTimeRaw;
		if (reason == TinctureHold.None || reason == _tinctureHoldWritten)
		{
			return;
		}

		_tinctureHoldWritten = reason;
		var why = reason switch
		{
			TinctureHold.NotAllowed => $"\"Tincture usage\" {DataCenter.CurrentTinctureUseType} allows none here (high-end {DataCenter.Territory?.IsHardForNow ?? false})",
			TinctureHold.NoneHeld => $"no {MedicineType} tincture in the bags",
			TinctureHold.SwitchedOff => $"the {MedicineType} tincture held is switched off in the item list",
			TinctureHold.Pause => "the burst waits for the end of a pause",
			_ => "it waits for a later burst",
		};
		DefenseTrace.Line($"tincture held: {why} | {ECommons.GameHelpers.Player.Job} at {now:F0} s");
	}

	/// <summary>
	/// Whether the player has cleared the duty they are in, as the game keeps it (A779): a cleared duty is farmed, one not
	/// yet cleared is learned with wipes. A rotation may weigh a tincture in the opener by it; outside an instanced duty false.
	/// </summary>
	public static unsafe bool InClearedDuty
	{
		get
		{
			var finder = DataCenter.Territory?.ContentFinderConditionId ?? 0;
			return finder != 0 && Service.GetSheet<ContentFinderCondition>().GetRowOrDefault(finder) is { ContentLinkType: 1 } row
				&& FFXIVClientStructs.FFXIV.Client.Game.UI.UIState.IsInstanceContentCompleted(row.Content.RowId);
		}
	}

	/// <summary>
	/// Seconds the last combat in this territory lasted; 0 when the last combat was elsewhere or there was none (A779). A
	/// pull that wiped early tells a rotation that the opener of the next one may wipe early too.
	/// </summary>
	public static float LastPullTime => DataCenter.LastPullTerritoryId != 0 && DataCenter.LastPullTerritoryId == DataCenter.Territory?.Id
		? DataCenter.LastPullSeconds
		: 0f;

	// A780: per territory, the combat time of the second burst - the first ask for a tincture after a gap longer than
	// the tincture lasts. The asks are counted by the burst clock that every buff aligned to the burst reads (A885).
	private static readonly Dictionary<uint, float> _secondBurstAt = [];

	/// <summary>The rotation's bursts as a tincture sees them: a new one after a gap longer than a tincture lasts.</summary>
	internal static readonly BurstClock TinctureClock = new(TinctureSeconds);

	// The longest effect of the tinctures known (all last the same today); 0 before the item list is read - then every
	// ask after another is a new burst, as with no tincture to cover them.
	/// <summary>
	/// Returns the longest effect in seconds of the tinctures known (all last the same today); 0 only when the item
	/// sheet gives none - then every ask after another is a new burst, as with no tincture to cover them.
	/// </summary>
	internal static float TinctureSeconds()
	{
		var longest = 0f;
		foreach (var medicine in Medicines)
		{
			longest = Math.Max(longest, medicine.EffectSeconds);
		}

		return longest;
	}

	// A781 (concept 03, "Opener oder später"): the jobs whose two-minute burst carries more of their own damage than the
	// opener, measured on FFLogs with the tincture taken out at 0 % and at its upper bound (tincture_windows.py,
	// 14.11.2026). For the others the opener is stronger or the measure does not tell.
	private static readonly HashSet<Job> TwoMinutePeakJobs = [Job.DRG, Job.RPR, Job.VPR, Job.BRD, Job.DNC];

	/// <summary>
	/// Whether the tincture of the pull's first burst waits for a later burst (concept 03, A780, A781). While learning a
	/// fight (not cleared, the last pull here short of the second burst), a wipe before the second burst would waste it.
	/// For a job whose two-minute burst is stronger, it waits when starting there gives as many tinctures as starting in
	/// the opener over every length this session's victories here lead to expect (A1456). A burst counts as later when the rotation asks
	/// again after a gap longer than the tincture lasts.
	/// </summary>
	internal static bool TinctureWaitsForLaterBurst(float effectSeconds, float recastSeconds)
	{
		// The first burst seen in a fight joined at load is not the pull's (concept 03, "Ein Kampf, der vor dem Laden begann").
		if (DataCenter.CombatStartUnknown)
		{
			return false;
		}

		var territory = DataCenter.Territory?.Id ?? 0;
		var at = TinctureClock.LaterBurstAt;
		if (!float.IsNaN(at))
		{
			if (territory != 0 && (!_secondBurstAt.TryGetValue(territory, out var known) || at < known))
			{
				_secondBurstAt[territory] = at;
			}

			return false;
		}

		var knowsSecond = _secondBurstAt.TryGetValue(territory, out var second);
		var reachedSecond = knowsSecond && LastPullTime >= second;
		if (!InClearedDuty && !reachedSecond)
		{
			return true;
		}

		if (!TwoMinutePeakJobs.Contains(DataCenter.Job) || !knowsSecond || recastSeconds <= 0f
			|| !_victories.TryGetValue(territory, out var won) || won.Count <= 1)
		{
			return false;
		}

		// Both counts only rise with the length: equal at both ends, and to each other, they are equal in between. A victory
		// sooner than expected would cost a whole tincture, the later window brings a tenth of one at most.
		var shortest = won.Shortest - (won.Longest - won.Shortest);
		var count = Tinctures(0f, second, recastSeconds, effectSeconds, won.Longest);
		return count > 0
			&& count == Tinctures(0f, second, recastSeconds, effectSeconds, shortest)
			&& count == Tinctures(second, second, recastSeconds, effectSeconds, shortest);
	}

	// A1456: how many fights were won in a territory this session, and how long the shortest and the longest took.
	private static readonly Dictionary<uint, (int Count, float Shortest, float Longest)> _victories = [];

	/// <summary>
	/// Records the length of the fight running, or just ended, as a victory in this territory when the duty is
	/// completed: count, shortest and longest of the session. Records nothing without a length or for a running fight
	/// joined at plugin load. A wipe says nothing about how long the next victory takes.
	/// </summary>
	internal static void NoteVictory()
	{
		var territory = DataCenter.Territory?.Id ?? 0;
		var length = DataCenter.InCombat ? DataCenter.CombatTimeRaw : LastPullTime;
		if (territory == 0 || length <= 0f || (DataCenter.InCombat && DataCenter.CombatStartUnknown))
		{
			return;
		}

		_victories[territory] = _victories.TryGetValue(territory, out var won)
			? (won.Count + 1, Math.Min(won.Shortest, length), Math.Max(won.Longest, length))
			: (1, length, length);
	}

	// How many tinctures a fight of <length> seconds holds when the first goes at <first> and each next one at the first
	// burst (every <cadence> seconds) after the recast.
	private static int Tinctures(float first, float cadence, float recast, float effect, float length)
	{
		var count = 0;
		for (var at = first; at + effect <= length; at = MathF.Ceiling((at + recast) / cadence) * cadence)
		{
			count++;
		}

		return count;
	}

	/// <summary>
	/// True in combat while a raid buff another member set lies on the player or the enemy attacked, or nobody in the
	/// party brings one; always false out of combat. The tincture's window for a job without a burst of its own at its
	/// level. Not all buffs at once (HasBuffs): they overlapped in 37 % of 489 burst phases.
	/// </summary>
	private protected static bool GroupBurstWindow
	{
		get
		{
			if (!InCombat || GroupBurstWatch.ActiveOn(Player, AttackTarget))
			{
				return InCombat;
			}

			StatusList();
			return Buffs.Count == 0;
		}
	}

	/// <summary>Set once this rotation has asked for a tincture in a fight; a rotation that never does holds no potion.</summary>
	private bool _asksForTinctureInCombat;

	/// <summary>
	/// Under "Hold HP and MP potions for the tincture" (A502, A1453): the seconds until the burst the tincture goes in, NaN when
	/// it would come at a time not known, null when none would come or the option is off.
	/// </summary>
	/// <remarks>
	/// Every medicine shares one recast (cooldown group 59), so a potion that can go now finds the tincture ready too: it goes
	/// in the burst running now, else in the next one. A tincture would come where the rotation asks for one in a fight, the
	/// content allows it, and one of the job's type is enabled and in the inventory (concept 03, "Vorrang: Tränke warten auf
	/// die Tinktur"). With the burst switched off none comes once the running one is over; a first burst missing for longer
	/// than a tincture lasts is no longer the pull's, and its time is not known (A1546).
	/// </remarks>
	private float? TinctureDueIn()
	{
		if (!Service.Config.HoldPotionsForTincture || !_asksForTinctureInCombat || !TinctureAllowedHere)
		{
			return null;
		}

		foreach (var medicine in Medicines)
		{
			if (medicine.Type != MedicineType || !medicine.IsEnabled || !medicine.HasIt)
			{
				continue;
			}

			var waits = TinctureWaitsForLaterBurst(medicine.EffectSeconds, medicine.RecastSeconds);
			if (!waits && BurstClock.InBurstNow)
			{
				return 0f;
			}

			if (!IsBurst)
			{
				return null;
			}

			if (!waits && TinctureClock.StartsThisFight == 0 && DataCenter.CombatTimeRaw <= medicine.EffectSeconds)
			{
				return 0f;
			}

			var next = TinctureClock.SecondsToNext;
			if (!float.IsNaN(next) || !waits || !_secondBurstAt.TryGetValue(DataCenter.Territory?.Id ?? 0, out var second))
			{
				return next;
			}

			var due = second - DataCenter.CombatTimeRaw;
			return due < -DataCenter.DefaultGCDTotal ? float.NaN : Math.Max(0f, due);
		}

		return null;
	}

	/// <summary>
	/// Whether a tankbuster on its way to the player calls for a potion above the potion's own threshold (concept 08,
	/// "HP-Trank im Notfall", A1664): one the tankbuster table measured only when it would leave the player in the critical
	/// class; one it cannot rate - never measured, predicted by BossModReborn, or on a player who is no tank - always.
	/// </summary>
	/// <remarks>
	/// The potion heals a quarter of the maximum HP at best and blocks every other medicine and Phoenix Down for its recast;
	/// the median of 188 measured tankbusters takes 33 %, which a healer restores.
	/// </remarks>
	private static bool TankbusterCallsForPotion()
	{
		if (!DataCenter.IsHostileCastingTankBusterAtMe && !DataCenter.BMRTankbusterReachesPlayer)
		{
			return false;
		}

		return Player is not { } player || !DataCenter.AimedTankbusterLeaves(player, out _, out _, out var left)
			|| left <= HealthForDyingTanks;
	}

	/// <summary>Whether an HP potion would still be on its recast when the tincture's burst begins; not while that is not known.</summary>
	private static bool CostsTheTincture(BaseItem potion, float? tinctureDue)
		=> tinctureDue is { } due && !float.IsNaN(due) && potion.RecastSeconds > due;

	/// <summary>
	/// With no healer alive the player falls before the next weave window (the forecast of the potion's own threshold): the
	/// tincture is lost with the player, so the potion goes.
	/// </summary>
	private static bool FallsBeforeTheNextWeave()
		=> !DataCenter.AnyLivingHealer(false) && ObjectHelper.GetForecastPlayerHealthRatio() <= 0f;

	private static HashSet<uint>? _rehabilitationIds;

	/// <summary>
	/// Whether a Rehabilitation runs on the player - the regeneration of a content potion, any of the status rows of that
	/// name, read from the English sheet so the client language does not matter (A613).
	/// </summary>
	private static bool PlayerRegenerates()
	{
		if (_rehabilitationIds == null)
		{
			var ids = new HashSet<uint>();
			var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
			if (sheet != null)
			{
				foreach (var row in sheet)
				{
					if (row.Name.ToString() == "Rehabilitation")
					{
						_ = ids.Add(row.RowId);
					}
				}
			}

			_rehabilitationIds = ids;
		}

		foreach (ref readonly var status in ECommons.GameHelpers.Player.Object.GetStatuses())
		{
			if (_rehabilitationIds.Contains(status.StatusId))
			{
				return true;
			}
		}

		return false;
	}
}
