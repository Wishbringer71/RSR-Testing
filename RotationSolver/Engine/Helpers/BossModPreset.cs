using RotationSolver.Integrations.IPC;

namespace RotationSolver.Engine.Helpers;

/// <summary>
/// One of RSR's own BossMod presets and what happens to it over a session: created on first use, refused or not, and
/// switched off once when an earlier session left it on. Shared by the moves through BossMod (concept 24).
/// </summary>
/// <param name="name">The preset's name in BossMod.</param>
/// <param name="json">The preset as BossMod reads it.</param>
/// <param name="move">What the trace calls the move it serves.</param>
internal sealed class BossModPreset(string name, string json, string move)
{
	internal const string RefusedReason = "BossMod refused the preset";

	private bool _created, _leftoverChecked;

	/// <summary>Whether BossMod refused the preset in this session.</summary>
	internal bool Refused { get; private set; }

	/// <summary>
	/// Switches the preset off once in a session when BossMod still has it active though the move is not: a session that
	/// ended without closing it (a crash) left it on.
	/// </summary>
	internal void SwitchOffLeftover(bool moveActive)
	{
		if (_leftoverChecked || !BMRInfo_IPCSubscriber.IsEnabled)
		{
			return;
		}

		_leftoverChecked = true;
		if (!moveActive && BossModIpc.HasPresets && BMRInfo_IPCSubscriber.PresetsGetActive?.Invoke() == name)
		{
			BossModMove.Clear(name, move);
			DefenseTrace.Line($"{move}: {name} was still active from an earlier session - switched off");
		}
	}

	/// <summary>
	/// Whether the preset can be used, created in BossMod where it is not yet; the reason where it cannot. A BossMod
	/// without presets needs none. One without the preset interface decides nothing and is asked again next time; a
	/// refusal stands for the session.
	/// </summary>
	internal bool Ready(out string why)
	{
		why = string.Empty;
		if (BossModIpc.HasPresets && !_created)
		{
			if (BMRInfo_IPCSubscriber.PresetsCreate?.Invoke(json, true) is not { } created)
			{
				why = "BossMod has no preset interface";
				return false;
			}

			_created = true;
			Refused = !created;
			if (Refused)
			{
				why = RefusedReason;
				DefenseTrace.Line($"{move}: BossMod refused the preset {name} - its modules or options have other names now");
				return false;
			}
		}

		return true;
	}
}
