using ECommons.ExcelServices;
using RotationSolver.Updaters;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 03, "Gegner, die deine Seite pariert" (A734, A1422): the enemies whose Directional Parry guards the side the
/// player stands on. A hit from there is nullified whole - no damage, no status (measured: 88 of 88 without damage, nine of
/// nine without their status) -, while damage over time already running goes through. The enemy stays in the hostile list;
/// each attack asks here.
/// </summary>
internal static class ParryWatch
{
	// Hits in full, with none parried between them, that refute the reading for one enemy: one alone may have been sent from
	// a free side just before the player crossed the diagonal.
	private const int RefutingHits = 2;

	/// <summary>
	/// What is known about one enemy with Directional Parry: since when it guards the player's side, when it was last
	/// seen, the full hits landed against that reading, and whether they refuted it or a parry confirmed it.
	/// </summary>
	private sealed class State
	{
		internal DateTime Since;
		internal DateTime LastSeen;
		internal int FullHits;
		internal bool Refuted;
		internal bool Confirmed;
	}

	private static readonly Dictionary<ulong, State> _states = [];
	private static readonly HashSet<ulong> _parrying = [];
	private static readonly List<ulong> _over = [];

	/// <summary>Whether any enemy parries the player's side now.</summary>
	internal static bool Any => _parrying.Count > 0;

	/// <summary>Whether an enemy carries Directional Parry, its reading refuted or not: own hits on it are judged.</summary>
	internal static bool Watching => _states.Count > 0;

	/// <summary>Whether this enemy nullifies what the player hits it with from where he stands.</summary>
	internal static bool Parries(IBattleChara enemy) => _parrying.Contains(enemy.GameObjectId);

	/// <summary>
	/// How far the job's attacks reach at most: for tanks and melee jobs their ranged attack once learned, from the action
	/// sheet; for a Monk, who has none, and every ranged job the job's range.
	/// </summary>
	internal static float RangedAttackReach
	{
		get
		{
			var ranged = DataCenter.Job switch
			{
				Job.PLD or Job.GLA => ActionID.ShieldLobPvE,
				Job.WAR or Job.MRD => ActionID.TomahawkPvE,
				Job.DRK => ActionID.UnmendPvE,
				Job.GNB => ActionID.LightningShotPvE,
				Job.DRG or Job.LNC => ActionID.PiercingTalonPvE,
				Job.NIN or Job.ROG => ActionID.ThrowingDaggerPvE,
				Job.SAM => ActionID.EnpiPvE,
				Job.RPR => ActionID.HarpePvE,
				Job.VPR => ActionID.WrithingSnapPvE,
				_ => ActionID.None,
			};
			return ranged != ActionID.None
				&& Service.GetSheet<Lumina.Excel.Sheets.Action>().TryGetRow((uint)ranged, out var row)
				&& row.ClassJobLevel <= DataCenter.PlayerSyncedLevel()
				? Math.Max(row.Range, DataCenter.JobRange)
				: DataCenter.JobRange;
		}
	}

	/// <summary>Reads every enemy of this update once; what it learned about one ends with its status.</summary>
	internal static void Update(List<IBattleChara> hostiles)
	{
		_parrying.Clear();
		var now = DateTime.UtcNow;
		foreach (var enemy in hostiles)
		{
			if (!enemy.HasStatus(false, StatusID.DirectionalParry))
			{
				continue;
			}

			if (!_states.TryGetValue(enemy.GameObjectId, out var state))
			{
				_states[enemy.GameObjectId] = state = new State();
			}

			state.LastSeen = now;
			if (state.Refuted || !enemy.ParriesPlayerSide())
			{
				state.Since = default;
				continue;
			}

			if (state.Since == default)
			{
				state.Since = now;
				DefenseTrace.Line($"target: {enemy.Name} parries the side you stand on - attacks go to another enemy, or only what costs nothing");
			}

			_ = _parrying.Add(enemy.GameObjectId);
		}

		_over.Clear();
		foreach (var (id, state) in _states)
		{
			if (state.LastSeen != now)
			{
				_over.Add(id);
			}
		}

		foreach (var id in _over)
		{
			_ = _states.Remove(id);
		}
	}

	/// <summary>
	/// An own attack landed on this enemy. In full while it counts as parrying for at least one GCD - earlier ones may have
	/// left from a free side -, it speaks against the reading; parried, for it.
	/// </summary>
	internal static void NoteHit(ulong enemyId, bool parried, uint amount)
	{
		if (!_states.TryGetValue(enemyId, out var state))
		{
			return;
		}

		if (parried && amount == 0)
		{
			state.FullHits = 0;
			state.Refuted = false;
			if (!state.Confirmed)
			{
				state.Confirmed = true;
				DefenseTrace.Line("target: Directional Parry nullified an attack, as read");
			}

			return;
		}

		if (amount == 0 || state.Since == default || (DateTime.UtcNow - state.Since).TotalSeconds < DataCenter.DefaultGCDTotal
			|| ++state.FullHits < RefutingHits)
		{
			return;
		}

		state.Refuted = true;
		DefenseTrace.Line("target: Directional Parry let attacks through in full from the side read as guarded - no longer passed over");
	}
}
