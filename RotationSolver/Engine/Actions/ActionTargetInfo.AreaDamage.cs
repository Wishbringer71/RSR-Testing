namespace RotationSolver.Engine.Actions;



public partial struct ActionTargetInfo
{
	/// <summary>
	/// "Don't pull new enemies" (concept 03, A826; concept 23, A834): whether this attack's area, centred on
	/// <paramref name="centre"/> - around the player with <paramref name="aroundPlayer"/> -, would reach an enemy that is not
	/// fighting yet. Read over every enemy figure, not the list of targets: an engage setting that skips enemies not fighting
	/// yet leaves them out of that list, while the area hits them all the same (A834).
	/// </summary>
	/// <summary>
	/// Concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen" (A1035): whether this friendly area - one that heals or
	/// protects and whose effect text states damage to enemies, as Earthly Star - placed at <paramref name="spot"/> would
	/// reach an enemy that is not fighting yet and that the pull guard spares. False for every other action.
	/// </summary>
	internal readonly bool PullsAt(Vector3 spot)
	{
		// The cheap reads first: this runs for each spot a friendly ground area weighs.
		if (!action.Setting.IsFriendly || EffectRange <= 0 || !DataCenter.AreaMaySparePull(true)
			|| !ActionTooltip.TryStatedPotency(action.ID, out _) || !ActionTooltip.Text(action.ID).Contains("enemies", StringComparison.Ordinal))
		{
			return false;
		}

		foreach (var t in DataCenter.AllTargets)
		{
			if (t == null || t.IsDead || !DataCenter.NotFightingYet(t) || !t.IsEnemy() || !DataCenter.PullsIfHit(t, true)
				|| Vector3.Distance(spot, t.Position) - t.HitboxRadius > EffectRange)
			{
				continue;
			}

			DeepDungeonCrowd.TraceWait(action.ID, t);
			return true;
		}

		return false;
	}

	/// <summary>
	/// Concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen" (A1425): whether "AoE usage: Off" keeps
	/// this action back - every area attack but one that also heals the party (Assize, Macrocosmos, Pneuma), which goes where
	/// it hits no enemy that is not fighting yet.
	/// </summary>
	private readonly bool BarredByAoEOff
		=> Service.Config.AoEType == ConfigTypes.AoEType.Off && !action.Setting.IsFriendly && !ActionTooltip.HealsToo(action.ID);

	/// <summary>
	/// Concept 03, "Flächen, die Gegner treffen, und Gegner, die noch nicht kämpfen" (A1428): whether a Dancer's finish - an
	/// attack on every enemy around him that counts as friendly, because it ends the dance and gives its buff without one -
	/// would reach an enemy it has to spare now: one that is not fighting yet and that the pull guard spares, or one no
	/// attack may hit. The enemy RSR attacks does not count, the next single-target GCD pulls it as well.
	/// </summary>
	internal readonly bool FinishHitsSpared()
	{
		var healsToo = !DataCenter.IsInDeepDungeons;
		if (EffectRange <= 0 || DataCenter.IsPvP)
		{
			return false;
		}

		foreach (var enemy in DataCenter.UntouchableHostiles)
		{
			if (enemy is { IsDead: false } && enemy.DistanceToPlayer() <= EffectRange)
			{
				return true;
			}
		}

		if (!DataCenter.AreaMaySparePull(healsToo))
		{
			return false;
		}

		var attacked = DataCenter.HostileTarget?.GameObjectId;
		foreach (var t in DataCenter.AllTargets)
		{
			if (t is { IsDead: false } && t.GameObjectId != attacked && t.DistanceToPlayer() <= EffectRange
				&& DataCenter.NotFightingYet(t) && t.IsEnemy() && DataCenter.PullsIfHit(t, healsToo))
			{
				if (_sparedByFinish != t.GameObjectId)
				{
					_sparedByFinish = t.GameObjectId;
					DefenseTrace.Line($"dance: held back - the finish would reach {t.Name.TextValue} (kind {t.BaseId}), not fighting yet");
				}

				return true;
			}
		}

		return false;
	}

	// The enemy last written to the trace, so that one waiting dance is one line.
	private static ulong _sparedByFinish;

	/// <summary>
	/// True when the attack's area around the centre (or around the player, by his facing) would hit another enemy that
	/// is not fighting yet, while the settings spare such enemies. Always false for friendly actions; writes the wait
	/// to the trace.
	/// </summary>
	private readonly bool PullsAround(IBattleChara centre, bool aroundPlayer)
	{
		var healsToo = ActionTooltip.HealsToo(action.ID);
		if (centre == null || action.Setting.IsFriendly || !DataCenter.AreaMaySparePull(healsToo))
		{
			return false;
		}

		// Over the list itself, not an iterator: this runs for every area evaluated in a frame. The cheap reads first; the
		// enemy test reads the game's object and only for a figure in reach that is not fighting.
		List<IBattleChara>? caught = null;
		foreach (var t in DataCenter.AllTargets)
		{
			if (t == null || t.GameObjectId == centre.GameObjectId || t.IsDead
				|| (aroundPlayer && t.DistanceToPlayer() > EffectRange)
				|| !DataCenter.NotFightingYet(t) || !t.IsEnemy() || !DataCenter.PullsIfHit(t, healsToo))
			{
				continue;
			}

			if (!aroundPlayer)
			{
				if (GetCanTarget(centre, t))
				{
					DeepDungeonCrowd.TraceWait(action.ID, t);
					return true;
				}

				continue;
			}

			(caught ??= []).Add(t);
		}

		if (caught == null)
		{
			return false;
		}

		var reached = FilterAffectsByFacing(caught);
		if (reached.Count == 0)
		{
			return false;
		}

		DeepDungeonCrowd.TraceWait(action.ID, reached[0]);
		return true;
	}

	/// <summary>
	/// Concept 03, "F · Über den Augenblick hinaus", K5 (A917): whether an enemy in an area attack's reach still lives when
	/// the hit lands - its estimated time to kill against the cast time plus, for a GCD, the rest of the running GCD. An
	/// enemy that falls before counts toward no area threshold. Without an estimate, for a single target and for friendly
	/// actions it counts as before.
	/// </summary>
	private readonly bool LivesUntilItLands(IBattleChara enemy)
	{
		if (action.Setting.IsFriendly || IsSingleTarget || EffectRange <= 0)
		{
			return true;
		}

		var time = enemy.GetTTK();
		return float.IsNaN(time) || time >= action.Info.NeededStatusMargin;
	}
}
