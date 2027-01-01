using System.Text.RegularExpressions;

using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// How much of the player's own healing reaches a member who carries a status that lowers HP recovery, measured in play,
/// and whether an area heal is worth anything to him (concept 07, "Heilung, die nur geschwächt ankommt", A544, A1609).
/// </summary>
/// <remarks>
/// <para>The status sheet names some fifty such statuses ("HP recovery is reduced", "Healing effects received are reduced"),
/// most without a figure. Their figure is measured on the player's own area heals: what reached a bearer against the
/// smallest of what the same heal brought, in the same set, to the members carrying none of them. Unmeasured, the full heal
/// is assumed - healing as before.</para>
///
/// <para>The share never shrinks a deficit: a member healing reaches less needs more of it, not later. It decides whether he
/// counts at all - for the area heal while its strongest brings him more than a tick of natural regeneration
/// (<see cref="AreaHealRatio"/>), for a single heal until nothing arrives (<see cref="HealingDoesNothing"/>) - and what a heal
/// is worth to him where two are compared.</para>
/// </remarks>
internal static partial class HealReduction
{
	private static HashSet<uint>? _reducing;
	private static readonly Dictionary<uint, (double Sum, int Count)> _measured = [];
	private static readonly HashSet<uint> _traced = [];

	// Those of the lowering statuses whose text nullifies healing, filled with them.
	private static readonly HashSet<uint> _nullifying = [];

	// Per lowering status the largest share of a heal that ever reached a bearer carrying no other one: against what the same
	// action brings a member without one, as a weak heal brings little by itself (A1560).
	private static readonly Dictionary<uint, float> _bestShare = [];

	// What each own heal last brought a member without a lowering status, not critical, and the strongest of them: per job and level.
	private static readonly Dictionary<uint, uint> _full = [];
	private static uint _strongest;

	// The strongest that reached several members: one that heals a single member in full says nothing about an area heal.
	private static uint _strongestArea;
	private static (uint Job, int Level) _measuredAs;

	// One tick of natural regeneration in combat, as a share of maximum HP: what a member gets without any heal.
	private const float NaturalRegenerationTick = 0.01f;
	private static readonly List<(uint Amount, bool Critical)> _amounts = [];
	private static readonly List<(IBattleChara Member, uint Amount, bool Critical)> _bearers = [];

	/// <summary>The statuses whose text says HP recovery is lowered or nullified, read once from the status sheet.</summary>
	internal static HashSet<uint> ReducingStatuses => _reducing ??= BuildReducing();

	// What a status says of the healing its bearer receives, in one sentence: "HP recovery via healing magic is reduced",
	// "Healing effects received are reduced", "All HP restoration is nullified". Not the potency of the heals he casts
	// ("potency of all HP restoration actions"), nor a sentence whose "reducing" is about damage (A1315).
	[GeneratedRegex(@"(?:hp recovery|hp recovered|hp restoration(?! actions)|hp restored by|healing effects received)"
		+ @"(?:(?! increased)[^.])*? (?:is|are) (?:reduced|nullified)|reducing hp recovery",
		RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex LowersHealingReceived();

	// Healing nullified outright: "All HP restoration is nullified", "HP recovery is reduced by 100%". Not "HP recovered via
	// most healing actions is nullified" (A1317).
	[GeneratedRegex(@"hp (?:recovery|restoration)(?! actions)(?:(?! increased)[^.])*? (?:is|are) (?:nullified|reduced by 100%)",
		RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
	private static partial Regex NullifiesHealingReceived();

	/// <summary>
	/// Collects the ids of all statuses whose English text says the healing received is reduced or nullified, and adds
	/// the nullifying ones to their own set as well; empty when the sheet is missing.
	/// </summary>
	private static HashSet<uint> BuildReducing()
	{
		var result = new HashSet<uint>();
		// The English sheet whatever the client's language: the phrases below are English, and a German client read its own
		// texts, in which none of them stands - no status was found, and the area heals counted every bearer in full (A547).
		var sheet = Svc.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>(Dalamud.Game.ClientLanguage.English);
		if (sheet == null)
		{
			return result;
		}

		foreach (var row in sheet)
		{
			var text = row.Description.ToString();
			if (text.Length == 0)
			{
				continue;
			}

			if (LowersHealingReceived().IsMatch(text))
			{
				_ = result.Add(row.RowId);
				if (NullifiesHealingReceived().IsMatch(text))
				{
					_ = _nullifying.Add(row.RowId);
				}
			}
		}

		return result;
	}

	/// <summary>
	/// The share of the player's healing that reaches <paramref name="member"/>: the smallest measured share over the
	/// lowering statuses he carries, one when none is measured or he carries none.
	/// </summary>
	internal static float Factor(IBattleChara member)
	{
		if (member == null || _measured.Count == 0)
		{
			return 1f;
		}

		var factor = 1f;
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (status.StatusId != 0 && _measured.TryGetValue(status.StatusId, out var m) && m.Count > 0)
			{
				factor = Math.Min(factor, (float)(m.Sum / m.Count));
			}
		}

		return factor;
	}

	/// <summary>
	/// Whether a heal on <paramref name="member"/> is wasted, so he is no heal target: a status of
	/// <see cref="StatusHelper.HealingIneffectiveStatus"/>, one whose text nullifies healing, or one that lets so little through
	/// that even the strongest own heal would bring less than a tick of natural regeneration. He stayed the lowest otherwise and took every heal while
	/// another, whom it would have saved, went without (concept 07, "Heilung, die nur geschwächt ankommt", A1317).
	/// </summary>
	internal static bool HealingDoesNothing(this IBattleChara member)
	{
		if (member.HasStatus(false, StatusHelper.HealingIneffectiveStatus))
		{
			return true;
		}

		var reducing = ReducingStatuses;
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (status.StatusId != 0 && reducing.Contains(status.StatusId)
				&& (_nullifying.Contains(status.StatusId)
					|| (_bestShare.TryGetValue(status.StatusId, out var best) && BringsNothing(best, member))))
			{
				return true;
			}
		}

		return false;
	}

	private static bool BringsNothing(float share, IBattleChara member)
		=> _strongest > 0 && share * _strongest < member.MaxHp * NaturalRegenerationTick;

	// What an own heal brought a bearer of exactly one lowering status; with two, it is not known which one lowered it.
	private static void NoteArrived(IBattleChara member, uint amount, uint full)
	{
		var only = 0u;
		foreach (ref readonly var status in member.GetStatuses())
		{
			if (status.StatusId == 0 || status.StatusId == only || !ReducingStatuses.Contains(status.StatusId))
			{
				continue;
			}

			if (only != 0)
			{
				return;
			}

			only = status.StatusId;
		}

		if (only == 0)
		{
			return;
		}

		var share = Math.Min(1f, amount / (float)full);
		var known = _bestShare.TryGetValue(only, out var best);
		if (known && share <= best)
		{
			return;
		}

		_bestShare[only] = share;
		var nothing = BringsNothing(share, member);
		if (nothing ? !known : known && BringsNothing(best, member))
		{
			DefenseTrace.Line($"heal reduction: status #{only} on {member.Name.TextValue} let {amount} of a heal of {full} arrive"
				+ (nothing ? " - the strongest heal would bring less than natural regeneration, no heal target while it lasts" : " - a heal target again"));
		}
	}

	/// <summary>
	/// The health ratio <paramref name="member"/> counts with where the party's need for an area heal is asked: his own, or
	/// full where an area heal brings him nothing - no heal target at all, or even the strongest own area heal would bring less
	/// than a tick of natural regeneration.
	/// </summary>
	internal static float AreaHealRatio(IBattleChara member, float ratio)
	{
		if (ratio >= 1f)
		{
			return ratio;
		}

		var factor = Factor(member);
		return member.HealingDoesNothing()
			|| (factor < 1f && _strongestArea > 0 && factor * _strongestArea < member.MaxHp * NaturalRegenerationTick)
			? 1f
			: ratio;
	}

	/// <summary>
	/// Records the player's own heal on one or several members: the share that reached each bearer of a lowering status
	/// against the smallest of the same kind, critical or not, on members without one, into that status's figure. With
	/// heal (nobody was struck) also what the action heals in full, the strongest heal that brought less than the
	/// member's maximum, and what arrived at each bearer.
	/// </summary>
	internal static void RecordOwnHeal(uint action, IReadOnlyList<(ulong Target, uint Amount, bool Critical)> heals, bool heal)
	{
		var reducing = ReducingStatuses;
		var measuredAs = ((uint)DataCenter.Job, DataCenter.PlayerSyncedLevel());
		if (_measuredAs != measuredAs)
		{
			_measuredAs = measuredAs;
			_full.Clear();
			_strongest = 0;
			_strongestArea = 0;
		}

		_amounts.Clear();
		_bearers.Clear();
		foreach (var (target, amount, critical) in heals)
		{
			if (Svc.Objects.SearchById(target) is not IBattleChara member)
			{
				continue;
			}

			var bears = false;
			foreach (ref readonly var status in member.GetStatuses())
			{
				if (status.StatusId != 0 && reducing.Contains(status.StatusId))
				{
					bears = true;
					break;
				}
			}

			if (bears)
			{
				_bearers.Add((member, amount, critical));
			}
			else if (amount > 0)
			{
				_amounts.Add((amount, critical));
				if (heal && !critical)
				{
					_full[action] = amount;
					// A heal of his whole maximum (Benediction, a healer's limit break) measures the member, not what healing brings:
					// 2 % of it lie above a tick, where nothing of any other heal arrives (A1777).
					if (amount < member.MaxHp)
					{
						_strongest = Math.Max(_strongest, amount);
						if (heals.Count > 1)
						{
							_strongestArea = Math.Max(_strongestArea, amount);
						}
					}
				}
			}
		}

		if (heal && _bearers.Count > 0 && _full.TryGetValue(action, out var full))
		{
			foreach (var (member, amount, _) in _bearers)
			{
				NoteArrived(member, amount, full);
			}
		}

		if (_bearers.Count == 0 || _amounts.Count == 0)
		{
			return;
		}

		foreach (var (member, amount, critical) in _bearers)
		{
			// The smallest heal of the same kind, critical or not, on a member without such a status: against a critical one an
			// ordinary heal would look smaller than it is, and the area heal would come later than without this rule. Without
			// one of the same kind the cast measures nothing on this bearer.
			var baseline = 0u;
			foreach (var (reference, referenceCritical) in _amounts)
			{
				if (referenceCritical == critical && (baseline == 0 || reference < baseline))
				{
					baseline = reference;
				}
			}

			if (baseline == 0)
			{
				continue;
			}

			var share = Math.Min(1.0, amount / (double)baseline);
			foreach (ref readonly var status in member.GetStatuses())
			{
				if (status.StatusId == 0 || !reducing.Contains(status.StatusId))
				{
					continue;
				}

				var m = _measured.TryGetValue(status.StatusId, out var known) ? known : (0.0, 0);
				m = (m.Item1 + share, m.Item2 + 1);
				_measured[status.StatusId] = m;
				Trace(status.StatusId, (float)(m.Item1 / m.Item2), member);
			}
		}
	}

	// A line when a status is first measured in the session.
	private static void Trace(uint status, float factor, IBattleChara member)
	{
		if (!_traced.Add(status))
		{
			return;
		}

		var name = Service.GetSheet<Lumina.Excel.Sheets.Status>()?.GetRowOrDefault(status) is { } row
			? row.Name.ToString()
			: string.Empty;
		DefenseTrace.Line($"heal reduction: {name} #{status} on {member.Name.TextValue} lets {factor:P0} of own heals through"
			+ " - area heals count its bearers only while more than a tick of natural regeneration arrives");
	}
}
