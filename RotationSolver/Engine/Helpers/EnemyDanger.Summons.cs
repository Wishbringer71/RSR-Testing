using ECommons.DalamudServices;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// Concept 21, K3 (A1237): in the Crucible whoever becomes attackable only during a fight is gone with the last enemy that stood
/// there from its start - measured in 18 logs: none of 97 summoned ones still alive acted after that fall, and the fight
/// ended within half a second. The last starter therefore carries their danger as well as its own.
/// </summary>
internal static partial class EnemyDanger
{
	// The enemies attackable within a GCD of the fight's start; the last of them alive, 0 while several live or none.
	private static readonly HashSet<ulong> _starters = [];
	private static DateTime _fightBegan = DateTime.MinValue;
	private static ulong _lastStarter;
	private static uint _lastStarterKind;

	// Self-check: since when no starter lives while a summoned enemy stands, and the kinds a summoned one outlived here.
	private static DateTime _startersGone = DateTime.MinValue;
	private static readonly HashSet<uint> _outlived = [];
	private static uint _outlivedIn;

	/// <summary>
	/// Follows, in a fight in the Crucible only, which enemies stood there from the start and which of them is the last
	/// alive; notes the kinds that summoned enemies outlived, whose fall then no longer counts as ending the summons.
	/// Elsewhere it only resets this.
	/// </summary>
	private static void FollowSummons(List<IBattleChara> hostiles)
	{
		_lastStarter = 0;
		if (!DataCenter.IsInCrucible || !DataCenter.InCombat)
		{
			_starters.Clear();
			_fightBegan = DateTime.MinValue;
			_lastStarterKind = 0;
			_startersGone = DateTime.MinValue;
			return;
		}

		var now = DateTime.UtcNow;
		if (_fightBegan == DateTime.MinValue)
		{
			_fightBegan = now;
		}

		// Every attackable figure, not the hostile list: that one leaves out an enemy a rule holds back at the start.
		if ((now - _fightBegan).TotalSeconds <= DataCenter.DefaultGCDTotal)
		{
			foreach (var figure in DataCenter.AllTargets)
			{
				if (figure.IsEnemySideFigure())
				{
					_ = _starters.Add(figure.GameObjectId);
				}
			}
		}

		// From the object table: a starter that cannot be targeted for a while still lives.
		var living = 0;
		foreach (var id in _starters)
		{
			if (Svc.Objects.SearchById(id) is IBattleChara { CurrentHp: > 0 } starter)
			{
				living++;
				_lastStarter = id;
				_lastStarterKind = starter.NameId;
			}
		}

		if (living != 1)
		{
			_lastStarter = 0;
		}

		if (living > 0 || _starters.Count == 0 || hostiles.Count == 0)
		{
			_startersGone = DateTime.MinValue;
			return;
		}

		if (_startersGone == DateTime.MinValue)
		{
			_startersGone = now;
		}
		else if ((now - _startersGone).TotalSeconds > DataCenter.DefaultGCDTotal && _lastStarterKind != 0)
		{
			if (_outlivedIn != DataCenter.TerritoryID)
			{
				_outlived.Clear();
				_outlivedIn = DataCenter.TerritoryID;
			}

			if (_outlived.Add(_lastStarterKind))
			{
				DefenseTrace.Line($"targeting by danger: {hostiles[0].Name.TextValue} outlived the last enemy from the fight's start - "
					+ "summoned ones no longer count with that enemy here");
			}
		}
	}

	private static bool EndsSummons(IBattleChara enemy)
	{
		return _lastStarter != 0 && enemy.GameObjectId == _lastStarter
			&& (_outlivedIn != DataCenter.TerritoryID || !_outlived.Contains(enemy.NameId));
	}

	// The danger of every summoned enemy on top of the last starter's; the uncertainties of independent counts add in squares.
	private static void AddSummons(IBattleChara enemy, ref float rate, ref float uncertainty)
	{
		if (!EndsSummons(enemy))
		{
			return;
		}

		var spread = rate * uncertainty;
		var squares = spread * spread;
		foreach (var other in DataCenter.AllHostileTargets)
		{
			if (other.GameObjectId == enemy.GameObjectId)
			{
				continue;
			}

			var danger = OwnDanger(other, out var share);
			rate += danger;
			squares += danger * share * (danger * share);
		}

		uncertainty = rate > 0f ? MathF.Sqrt(squares) / rate : 0f;
	}

	/// <summary>
	/// Returns the trace text on how many summoned enemies end with this enemy's fall; empty when it is not the one
	/// whose fall ends them or no other enemy is there.
	/// </summary>
	private static string SummonsNote(IBattleChara lead)
	{
		var summoned = DataCenter.AllHostileTargets.Count - 1;
		return summoned > 0 && EndsSummons(lead) ? $"; its fall ends {summoned} summoned with it" : string.Empty;
	}
}
