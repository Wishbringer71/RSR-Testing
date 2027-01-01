namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 21, "Wirkungen außerhalb der Skala", "Aufgehobene Treffer" (A1221): a hit on the player that a status on him
/// nullified - Blink the physical ones, Excellence every one - arrives as damage of 0. Measured over 18 ACT logs
/// (02.-16.12.2026): 26 such hits under Blink, all physical, and 4 under Excellence, physical and magic, every one of 0;
/// damage of 0 also comes without such a status, from mechanics that deal none. Left out, a nullified hit was missing from
/// the hits of the heaviest fight and from the fight's load: a worn piece granting Blink was weighed on hits it had already
/// taken away, and the load learned without gear lacked what the Tome of the Impervious nullified.
/// </summary>
/// <remarks>
/// A nullified hit counts with the mean of the hits of the same action and outcome that landed in the fight, else of the
/// same action, else of the same kind; without any it stays out. During the fight the hits so far set it, at the fight's
/// end the whole fight, and the load takes the difference before it is learned. 28 of the 30 nullified hits in the logs
/// had a landing hit of their action in their fight, 23 before them; 2 only their kind.
/// </remarks>
internal static partial class CrucibleBoard
{
	/// <summary>A1221: the outcome of a hit - the estimate of a nullified hit reads the hits of its own outcome first.</summary>
	private enum HitOutcome : byte
	{
		Plain,
		Blocked,
		Parried,
	}

	// A1221: what landed in this fight per action and outcome and per kind; the nullified hits of this fight - their place in
	// its hits, action, outcome, kind and the amount counted so far -; those of the fight just ended, for its trace line.
	private static readonly Dictionary<(uint Action, HitOutcome Outcome), (double Sum, int Hits)> _landedByAction = [];
	private static readonly (double Sum, int Hits)[] _landedByKind = new (double Sum, int Hits)[Enum.GetValues<HitKind>().Length];
	private static readonly List<(int Index, uint Action, HitOutcome Outcome, HitKind Kind, float Counted)> _nullified = [];
	private static (int Hits, int Counted, double Amount) _nullifiedSettled;

	private static HitOutcome Outcome(bool blocked, bool parried) => blocked ? HitOutcome.Blocked : parried ? HitOutcome.Parried : HitOutcome.Plain;

	private static HitKind KindOf(uint attackType) => AttackTypeKind.IsPhysical(attackType) ? HitKind.Physical
		: AttackTypeKind.IsMagic(attackType) ? HitKind.Magic
		: HitKind.Other;

	/// <summary>
	/// Adds the amount to the running fight's damage load of its kind, physical, magic or other; a negative amount
	/// corrects it.
	/// </summary>
	private static void AddLoad(HitKind kind, double amount)
	{
		_fightLoad = kind switch
		{
			HitKind.Physical => _fightLoad with { Physical = _fightLoad.Physical + amount },
			HitKind.Magic => _fightLoad with { Magic = _fightLoad.Magic + amount },
			_ => _fightLoad with { Other = _fightLoad.Other + amount },
		};
	}

	/// <summary>
	/// Appends a hit on the player to the running fight's hits, timed in seconds since the first of them.
	/// </summary>
	private static void AddFightHit(float amount, HitKind kind, bool blocked, byte aspect)
	{
		var now = DateTime.UtcNow;
		if (_fightHits.Count == 0)
		{
			_fightFirstHit = now;
		}

		_fightHits.Add(new Hit((now - _fightFirstHit).TotalSeconds, amount, kind, blocked, aspect));
	}

	/// <summary>
	/// Tells whether a hit of attackType on player that dealt 0 was nullified by a status on him: Blink for a physical
	/// one, Reflect for a magic one, Excellence for any. Does not check the amount; the caller asks only for a hit of
	/// 0.
	/// </summary>
	internal static bool Nullified(IBattleChara player, uint attackType)
	{
		return AttackTypeKind.IsPhysical(attackType) ? StatusHelper.Carries(player, StatusHelper.NullifiesPhysicalHit)
			: AttackTypeKind.IsMagic(attackType) ? StatusHelper.Carries(player, StatusHelper.NullifiesMagicHit)
			: StatusHelper.Carries(player, StatusHelper.NullifiesEveryHit);
	}

	// A1223 (concept 21, "Reflexion nach gemessener Rate"): the magic hits on the player under Reflect since RSR loaded -
	// turned away (damage of 0 from an action that landed with damage in the same fight) and landed. Measured over 18 ACT
	// logs (02.-16.12.2026): 0 of 19 turned away, magic auto-attacks under a standing Reflect and spells begun before it.
	private static (int Turned, int Landed) _reflected;

	/// <summary>
	/// A1223: the share of the magic hits on the player under Reflect that it turned away, as measured since RSR loaded; 0
	/// before the first. Reflect protects by this share only - the logs show it turning none away.
	/// </summary>
	internal static float ReflectRate => _reflected.Turned + _reflected.Landed > 0
		? _reflected.Turned / (float)(_reflected.Turned + _reflected.Landed) : 0f;

	/// <summary>
	/// A1223: a magic hit of <paramref name="amount"/> on <paramref name="player"/> while Reflect stands on him - turned away
	/// when it dealt 0 and its action landed with damage in this fight before, landed when it dealt damage; a hit of 0
	/// without such a comparison does not count, as mechanics without damage arrive alike. Effect handler, game thread.
	/// </summary>
	internal static void NoteReflect(IBattleChara player, uint attackType, uint amount, uint action)
	{
		if (_fight == 0 || !AttackTypeKind.IsMagic(attackType) || !StatusHelper.Carries(player, StatusHelper.ReflectsMagic))
		{
			return;
		}

		if (amount > 0)
		{
			_reflected.Landed++;
			return;
		}

		for (var outcome = HitOutcome.Plain; outcome <= HitOutcome.Parried; outcome++)
		{
			if (_landedByAction.TryGetValue((action, outcome), out var landed) && landed.Hits > 0 && landed.Sum > 0d)
			{
				_reflected.Turned++;
				return;
			}
		}
	}

	/// <summary>
	/// Returns the trace text on how many magic hits Reflect turned away since RSR loaded; empty while none was seen
	/// under it.
	/// </summary>
	private static string ReflectNote() => _reflected.Turned + _reflected.Landed == 0 ? string.Empty
		: $"; reflect turned {_reflected.Turned} of {_reflected.Turned + _reflected.Landed} magic hits under it since RSR loaded";

	/// <summary>
	/// A1221: a hit on the player in a fight of the Crucible that a status on him nullified - into the fight's hits and load
	/// with the estimate from the hits landed so far, settled at the fight's end; not into the block share or the block cut,
	/// which need a landed amount. Effect handler, game thread.
	/// </summary>
	internal static void RecordNullified(uint attackType, bool blocked, bool parried, byte aspect, uint action)
	{
		if (_fight == 0)
		{
			return;
		}

		var kind = KindOf(attackType);
		var outcome = Outcome(blocked, parried);
		var counted = NullifiedEstimate(action, outcome, kind);
		AddLoad(kind, counted);
		_nullified.Add((_fightHits.Count, action, outcome, kind, counted));
		AddFightHit(counted, kind, blocked, aspect);
	}

	// A1221: the mean of the landed hits of this action and outcome in this fight, else of this action, else of this kind;
	// 0 without any.
	/// <summary>
	/// Estimates what a nullified hit would have dealt in HP: the mean of this fight's landed hits of the same action
	/// and outcome, else of the action, else of the kind; 0 without any.
	/// </summary>
	private static float NullifiedEstimate(uint action, HitOutcome outcome, HitKind kind)
	{
		if (_landedByAction.TryGetValue((action, outcome), out var same) && same.Hits > 0)
		{
			return (float)(same.Sum / same.Hits);
		}

		double sum = 0d;
		var hits = 0;
		for (var each = HitOutcome.Plain; each <= HitOutcome.Parried; each++)
		{
			if (_landedByAction.TryGetValue((action, each), out var landed))
			{
				sum += landed.Sum;
				hits += landed.Hits;
			}
		}

		if (hits > 0)
		{
			return (float)(sum / hits);
		}

		var byKind = _landedByKind[(int)kind];
		return byKind.Hits > 0 ? (float)(byKind.Sum / byKind.Hits) : 0f;
	}

	// A1221: at the fight's end, each nullified hit with the whole fight's estimate - the load takes the difference, a hit
	// without any estimate leaves the hits.
	private static void SettleNullified()
	{
		var counted = 0;
		var amount = 0d;
		for (var i = _nullified.Count - 1; i >= 0; i--)
		{
			var (index, action, outcome, kind, before) = _nullified[i];
			var settled = NullifiedEstimate(action, outcome, kind);
			AddLoad(kind, settled - before);
			if (index >= _fightHits.Count)
			{
				continue;
			}

			if (settled > 0f)
			{
				_fightHits[index] = _fightHits[index] with { Amount = settled };
				counted++;
				amount += settled;
			}
			else
			{
				_fightHits.RemoveAt(index);
			}
		}

		_nullifiedSettled = (_nullified.Count, counted, amount);
	}

	// A1221: the part of the trace line "crucible hits:" on the fight just ended.
	private static string NullifiedNote() => (_nullifiedSettled.Hits == 0 ? string.Empty
		: $"; {_nullifiedSettled.Hits} hits on you nullified in this fight, {_nullifiedSettled.Counted} counted with {_nullifiedSettled.Amount:F0} HP estimated")
		+ ReflectNote();

	/// <summary>
	/// Empties what the fight gathered for estimating nullified hits, the summary of the last fight included; the
	/// Reflect count stays.
	/// </summary>
	private static void ClearNullified()
	{
		_landedByAction.Clear();
		Array.Clear(_landedByKind);
		_nullified.Clear();
		_nullifiedSettled = default;
	}
}
