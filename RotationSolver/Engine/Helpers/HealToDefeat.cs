using Dalamud.Game.ClientState.Objects.Enums;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Figures that only single-target healing defeats: friendly battle figures outside the party that the fight brings in
/// to be healed to full - the Reiryu of Shinryu (Unreal), which appear at 1 HP, tether a player each and fly off at the
/// end of their cast unless healed to full first (concept 07, "Heilziele außerhalb der Gruppe", A516).
/// </summary>
/// <remarks>
/// <para>Recognition, per frame after the target lists: a battle figure that is neither a party nor an alliance member,
/// no pet, chocobo or NPC party member, that the game does not let the player attack, alive and below full health -
/// and that carries one of two signs: it was first seen at 1 HP, the least a living figure holds, or it tethers a party
/// member (the tether sits in its own effect list). A heal of the player's that lands for 0 on one that has gained nothing
/// takes that figure out, a second one its kind for this area; a gain seen on one of them later brings the kind back once
/// (A1640). The list is the figures' own: party values, area thresholds and mitigation do not read it.</para>
///
/// <para>The deadline for non-healers: the remaining time of a cast on a figure; the need, the health the figures still
/// miss; the rate, the health they gained over the time since the healing began - a GCD before the first gain. Behind when
/// the rate does not cover the need within the deadline. Before the first cast there is no deadline and nobody is behind,
/// nor before a GCD has passed since the first gain or, without one, since the cast began (A1608).</para>
/// </remarks>
internal static class HealToDefeat
{
	/// <summary>
	/// One friendly figure outside the party that must be healed to full: name, kind, HP when recognised and last seen,
	/// whether it stands this frame and when its cast ends.
	/// </summary>
	private sealed class Figure
	{
		public required string Name { get; init; }
		public required uint Kind { get; init; }
		public required uint FirstHp { get; init; }
		public uint LastHp { get; set; }
		public uint MaxHp { get; set; }
		public bool Present { get; set; }
		public DateTime CastEnds { get; set; }
	}

	private static readonly Dictionary<ulong, Figure> _figures = [];
	private static readonly HashSet<ulong> _seen = [];
	// Figures seen first at 1 HP and not full since.
	private static readonly HashSet<ulong> _appearedAtOne = [];
	// Per kind the figures a heal did nothing to, with the health they stood at.
	private static readonly Dictionary<uint, Dictionary<ulong, uint>> _refused = [];
	private static readonly HashSet<uint> _restoredKinds = [];
	private static ulong _neediest;
	private static uint _territory;
	private static DateTime _waveStart;
	private static int _waveFigures;
	private static int _waveHeals;
	private static double _waveGained;
	private static DateTime _waveFirstGain;
	private static bool _behindTraced;

	/// <summary>Whether the healing the figures receive does not finish them within the deadline of a cast on one.</summary>
	internal static bool Behind { get; private set; }

	/// <summary>
	/// Whether the healing they receive finishes them within the deadline of a cast on one even with a GCD of it going
	/// elsewhere: then a healer or tank under fire and below his threshold comes before them. False until it is measured.
	/// </summary>
	internal static bool InTime { get; private set; }

	/// <summary>
	/// Whether <paramref name="chara"/> is the figure that misses most: the one a last resort - Benediction, the last charge
	/// of Essential Dignity - goes to while the healing is behind (A1640).
	/// </summary>
	internal static bool IsNeediest(IBattleChara chara) => _neediest != 0 && chara.GameObjectId == _neediest;

	/// <summary>
	/// Whether this player, not a healer, is to help: the option is on, the healers are behind, and he can spare the attack.
	/// Under the curse of a figure's tether no heal reaches him and only his own attacks give him HP back, so below the
	/// single heal threshold he attacks and helps again once he stands above it (A1608).
	/// </summary>
	internal static bool CallsForNonHealer => Behind && Service.Config.HealToDefeatAsNonHealer
		&& DataCenter.Role != JobRole.Healer
		&& (Player.Object is not { } player || !player.HealingDoesNothing()
			|| ObjectHelper.GetForecastPlayerHealthRatio() > Service.Config.HealthSingleSpell);

	/// <summary>Whether the player is to heal the figures now: a healer whenever one stands, anyone else when called.</summary>
	internal static bool CallsForPlayer => DataCenter.HealToDefeatTargets.Count > 0
		&& (DataCenter.Role == JobRole.Healer || CallsForNonHealer);

	/// <summary>Whether <paramref name="chara"/> is one of the figures standing now.</summary>
	internal static bool IsFigure(IBattleChara? chara)
		=> chara != null && _figures.TryGetValue(chara.GameObjectId, out var figure) && figure.Present;

	/// <summary>Brings the figures up to date. Called once a frame after the target lists.</summary>
	internal static void Update()
	{
		var list = DataCenter.HealToDefeatTargets;
		list.Clear();

		if (DataCenter.TerritoryID != _territory)
		{
			_territory = DataCenter.TerritoryID;
			_figures.Clear();
			_seen.Clear();
			_appearedAtOne.Clear();
			_refused.Clear();
			_restoredKinds.Clear();
			ResetWave();
		}

		foreach (var figure in _figures.Values)
		{
			figure.Present = false;
		}

		if (!DataCenter.IsPvP && DataCenter.InCombat && DataCenter.AllTargets != null)
		{
			foreach (var chara in DataCenter.AllTargets)
			{
				Observe(chara, list);
			}
		}

		EndFiguresGone();
		UpdateDeadline(list);
	}

	/// <summary>
	/// Adds the character to the list if it is a wounded friendly figure to be healed to full, first recognising it as
	/// one that appeared at 1 HP or tethers a party member. One that heals did nothing to is left out.
	/// </summary>
	private static void Observe(IBattleChara chara, List<IBattleChara> list)
	{
		if (!IsFriendlyFigure(chara))
		{
			return;
		}

		// First sight is the first frame in combat the figure is seen at all, at whatever health: a friendly figure that
		// is brought down to 1 HP later did not appear that way.
		var id = chara.GameObjectId;
		var firstSight = _seen.Add(id);
		if (chara.IsDead || chara.CurrentHp == 0 || chara.CurrentHp >= chara.MaxHp)
		{
			_ = _appearedAtOne.Remove(id);
			return;
		}

		if (firstSight && chara.CurrentHp == 1)
		{
			_ = _appearedAtOne.Add(id);
		}

		if (TakesNoHealing(chara))
		{
			return;
		}

		if (!_figures.TryGetValue(id, out var figure))
		{
			string? sign = _appearedAtOne.Contains(id) ? "appeared at 1 HP" : null;
			if (sign == null && TetheredMember(chara) is { } member)
			{
				sign = $"tethers {member.Name.TextValue}";
			}

			if (sign == null)
			{
				return;
			}

			figure = new Figure { Name = chara.Name.TextValue, Kind = chara.BaseId, FirstHp = chara.CurrentHp };
			_figures[id] = figure;
			if (_waveFigures == 0)
			{
				_waveStart = DateTime.UtcNow;
			}

			_waveFigures++;
			DefenseTrace.Line($"figure only healing defeats: {figure.Name} (kind {figure.Kind}) at {chara.CurrentHp}/{chara.MaxHp} HP, "
				+ $"{sign} - single heals go to it after a member about to die");
		}

		figure.Present = true;
		figure.LastHp = chara.CurrentHp;
		figure.MaxHp = chara.MaxHp;
		if (chara.IsCasting)
		{
			figure.CastEnds = DateTime.UtcNow.AddSeconds(Math.Max(0f, chara.TotalCastTime - chara.CurrentCastTime));
		}

		list.Add(chara);
	}

	// Whether heals did nothing to this figure or to two of its kind. A figure among them that gains health after all takes
	// healing: its kind comes back, once per area, since a figure that merely regenerates would cost a wasted heal each time.
	private static bool TakesNoHealing(IBattleChara chara)
	{
		if (!_refused.TryGetValue(chara.BaseId, out var figures))
		{
			return false;
		}

		if (!figures.TryGetValue(chara.GameObjectId, out var stoodAt))
		{
			if (figures.Count <= 1)
			{
				return false;
			}

			figures[chara.GameObjectId] = chara.CurrentHp;
			return true;
		}

		if (chara.CurrentHp <= stoodAt || !_restoredKinds.Add(chara.BaseId))
		{
			return true;
		}

		_ = _refused.Remove(chara.BaseId);
		DefenseTrace.Line($"figure only healing defeats: {chara.Name.TextValue} (kind {chara.BaseId}) gained health after all "
			+ "- single heals go to its kind again");
		return false;
	}

	// A battle figure on the party's side that is not in it: no party or alliance member, pet, chocobo or NPC party member,
	// and the game does not let the player attack it.
	private static bool IsFriendlyFigure(IBattleChara chara)
	{
		if (chara == null || chara.ObjectKind != ObjectKind.BattleNpc)
		{
			return false;
		}

		if (chara.GetBattleNPCSubKind() is BattleNpcSubKind.Pet or BattleNpcSubKind.Buddy or BattleNpcSubKind.NpcPartyMember)
		{
			return false;
		}

		return !chara.IsParty() && !chara.IsAllianceMember() && !chara.IsEnemy();
	}

	/// <summary>The party member a tether of the figure's own reaches, or null.</summary>
	// The game keeps a tether on its source (Reiryu -> player, tether 1 in BossModReborn's Un2Shinryu).
	internal static IBattleChara? TetheredMember(IBattleChara chara)
	{
		foreach (var member in DataCenter.PartyMembers)
		{
			if (ObjectHelper.HasTetherTo(chara, member))
			{
				return member;
			}
		}

		return null;
	}

	// A figure no longer in the table has died - healed to full - or flown off at the end of its cast. Gone after its cast
	// had ended, it was not healed in time. When the last one of a wave is gone, one line says how the wave went.
	private static void EndFiguresGone()
	{
		List<ulong>? gone = null;
		foreach (var (id, figure) in _figures)
		{
			if (!figure.Present)
			{
				(gone ??= []).Add(id);
			}
		}

		if (gone == null)
		{
			return;
		}

		List<string>? unhealed = null;
		var now = DateTime.UtcNow;
		foreach (var id in gone)
		{
			var figure = _figures[id];
			var outlivedCast = figure.CastEnds != default && now >= figure.CastEnds;
			if (outlivedCast && figure.MaxHp > 0)
			{
				(unhealed ??= []).Add($"{figure.Name} at {(float)figure.LastHp / figure.MaxHp:P0}");
			}

			// Its gain stays in the wave's rate: gone before its cast ended it was healed to full - all it missed -, else, and
			// for one given up, what it had gained when last seen (A726).
			var givenUp = _refused.TryGetValue(figure.Kind, out var refused) && refused.ContainsKey(id);
			var reached = outlivedCast || givenUp ? figure.LastHp : figure.MaxHp;
			_waveGained += reached > figure.FirstHp ? reached - figure.FirstHp : 0;
			_ = _figures.Remove(id);
		}

		if (_figures.Count == 0 && _waveFigures > 0)
		{
			DefenseTrace.Line($"figures only healing defeats: {_waveFigures} gone after {(DateTime.UtcNow - _waveStart).TotalSeconds:F1} s, "
				+ $"{_waveHeals} heal(s) of yours on them, "
				+ (unhealed == null ? "none outlived its cast" : $"outlived its cast, unhealed: {string.Join(", ", unhealed)}"));
			ResetWave();
		}
	}

	/// <summary>
	/// Sets the neediest figure and whether the healing so far, in HP per second, will finish all figures before the
	/// first of their casts ends: Behind if not, InTime if even with a GCD to spare. Both are false without a cast or
	/// before a GCD of healing or casting.
	/// </summary>
	private static void UpdateDeadline(List<IBattleChara> list)
	{
		var deadline = float.MaxValue;
		var castFor = 0f;
		uint missing = 0;
		uint most = 0;
		_neediest = 0;
		foreach (var chara in list)
		{
			var lacks = chara.MaxHp - chara.CurrentHp;
			missing += lacks;
			if (lacks > most)
			{
				most = lacks;
				_neediest = chara.GameObjectId;
			}

			if (chara.IsCasting)
			{
				deadline = Math.Min(deadline, Math.Max(0f, chara.TotalCastTime - chara.CurrentCastTime));
				castFor = Math.Max(castFor, chara.CurrentCastTime);
			}
		}

		// What the wave's figures have gained since it began, those already healed to full included.
		var gained = _waveGained;
		foreach (var figure in _figures.Values)
		{
			gained += figure.LastHp > figure.FirstHp ? figure.LastHp - figure.FirstHp : 0;
		}

		// The first heal was under way for a GCD before it landed, so the healing began that long before the first gain.
		var now = DateTime.UtcNow;
		if (gained > 0 && _waveFirstGain == default)
		{
			_waveFirstGain = now;
		}

		var gcd = DataCenter.DefaultGCDTotal;
		var sinceGain = _waveFirstGain == default ? 0 : (now - _waveFirstGain).TotalSeconds;
		if (list.Count == 0 || deadline == float.MaxValue || (gained > 0 ? sinceGain : castFor) < gcd)
		{
			Behind = false;
			InTime = false;
			return;
		}

		var elapsed = sinceGain + gcd;
		var rate = gained / elapsed;
		Behind = rate <= 0 || missing > rate * deadline;
		InTime = !Behind && missing <= rate * (deadline - gcd);
		if (Behind && !_behindTraced)
		{
			_behindTraced = true;
			DefenseTrace.Line($"figures only healing defeats: behind - {missing} HP missing, {rate:F0} HP/s so far, {deadline:F1} s left "
				+ $"of the cast; non-healers {(Service.Config.HealToDefeatAsNonHealer ? "help" : "do not help (option off)")}");
		}
	}

	/// <summary>
	/// Records the heals of one own action: a heal on a figure counts for the wave's line, and a heal that lands for 0 on one
	/// that has gained nothing since it appeared takes it out, and the second such figure its kind for this area.
	/// </summary>
	internal static void NoteOwnHeals(IReadOnlyDictionary<ulong, uint>? amounts)
	{
		if (amounts == null || amounts.Count == 0 || _figures.Count == 0)
		{
			return;
		}

		foreach (var (id, amount) in amounts)
		{
			if (!_figures.TryGetValue(id, out var figure))
			{
				continue;
			}

			if (amount > 0)
			{
				_waveHeals++;
				continue;
			}

			// One that has gained health takes healing: this one came too late or was nullified for a moment.
			if (figure.LastHp > figure.FirstHp)
			{
				continue;
			}

			if (!_refused.TryGetValue(figure.Kind, out var refused))
			{
				_refused[figure.Kind] = refused = [];
			}

			if (refused.TryAdd(id, figure.LastHp))
			{
				DefenseTrace.Line($"figure only healing defeats: a heal of yours did nothing to {figure.Name} (kind {figure.Kind}) "
					+ (refused.Count > 1 ? "- no more single heals on this kind in this area" : "- no more single heals on this one"));
			}
		}
	}

	/// <summary>
	/// Clears the counters and verdicts of the current group of figures; the figures themselves and the refused kinds
	/// stay.
	/// </summary>
	private static void ResetWave()
	{
		_waveFigures = 0;
		_waveHeals = 0;
		_waveGained = 0;
		_waveFirstGain = default;
		_behindTraced = false;
		Behind = false;
		InTime = false;
	}
}
