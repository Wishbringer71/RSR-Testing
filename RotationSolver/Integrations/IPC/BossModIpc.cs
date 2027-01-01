using Dalamud.Plugin.Ipc;
using ECommons.DalamudServices;
using ECommons.EzIpcManager;

namespace RotationSolver.Integrations.IPC;

/// <summary>
/// Concept 03, "Bewegungssperre beim Wirken und die KI von BossMod", interface under a new name (A1593): BossModReborn
/// renames every function after 7.5.8.39 from "BossMod." to "BossModReborn.". Bound to one name, RSR loses all of its
/// predictions with the other, and that looks like a quiet fight. Dalamud may update a plugin while the game runs, so the
/// name is asked again each frame and everything is bound anew when it changes.
/// </summary>
internal static class BossModIpc
{
	private const string Renamed = "BossModReborn";
	private const string Former = "BossMod";
	private const string Probe = ".HasActiveModule";

	private static readonly ICallGateSubscriber<bool> _renamedProbe = Svc.PluginInterface.GetIpcSubscriber<bool>(Renamed + Probe);
	private static readonly ICallGateSubscriber<bool> _formerProbe = Svc.PluginInterface.GetIpcSubscriber<bool>(Former + Probe);
	private static readonly List<(Type Type, SafeWrapper Wrapper)> _bound = [];

	/// <summary>The name BossModReborn's functions answer under, without the dot.</summary>
	internal static string Prefix { get; private set; } = Answering() ?? Former;

	/// <summary>
	/// True while the interface is bound under BossMod's former name, whose versions still have presets; the version
	/// that renames its functions drops them. Also true when no BossMod answers, as the former name is the default.
	/// </summary>
	internal static bool HasPresets => Prefix == Former;

	/// <summary>Binds the IPC fields of <paramref name="type"/> to the current name and to every later one.</summary>
	internal static EzIPCDisposalToken[] Bind(Type type, SafeWrapper wrapper)
	{
		_bound.Add((type, wrapper));
		return EzIPC.Init(type, Prefix, wrapper);
	}

	/// <summary>Follows a change of the name; true when everything was bound anew.</summary>
	internal static bool Update()
	{
		if (Answering() is not { } answering || answering == Prefix)
		{
			return false;
		}

		DefenseTrace.Line($"BossMod interface: answers as {answering}, was bound to {Prefix} - bound anew");
		Prefix = answering;
		foreach (var (type, wrapper) in _bound)
		{
			// Fields that call a function need no disposal; only events and own functions give a token.
			_ = EzIPC.Init(type, Prefix, wrapper);
		}

		return true;
	}

	// The new name goes first: under the former one the original BossMod may answer.
	private static string? Answering()
		=> _renamedProbe.HasFunction ? Renamed : _formerProbe.HasFunction ? Former : null;
}
