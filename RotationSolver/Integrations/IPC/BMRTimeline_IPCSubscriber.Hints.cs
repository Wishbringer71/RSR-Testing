using System.Text.Json.Serialization;
using ECommons.EzIpcManager;

#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value

namespace RotationSolver.Integrations.IPC;

/// <summary>What BossModReborn sends as lists since 7.5.8.40 (concept 08, "Die ganze Trefferliste").</summary>
internal static partial class BMRTimeline_IPCSubscriber
{
	/// <summary>
	/// One entry of <c>Hints.GetPredictedDamage</c>, named as BossModReborn names its fields: the kind by its enum member's
	/// name, the seconds until it lands, the entity ids of those it hits. check_bmr_contract.py holds the names.
	/// </summary>
	internal sealed record PredictedDamage(string Type, float In, List<ulong> Players);

	[EzIPC("Hints.GetPredictedDamage", true)]
	internal static Func<string>? GetPredictedDamage;

	/// <summary>One enemy of <c>Hints.GetTargets</c>, the fields RSR reads (concept 03, "BossModReborns Reihenfolge und Sperren").</summary>
	internal sealed record Target(ulong ID, int Priority, bool ShouldBeInterrupted, bool ShouldBeStunned);

	[EzIPC("Hints.GetTargets", true)]
	internal static Func<string>? GetTargets;

	// BossModReborn writes with the same setting: an infinite time is a named literal.
	private static readonly System.Text.Json.JsonSerializerOptions _listFormat = new() { NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals };

	/// <summary>Reads one of BossModReborn's lists from its JSON text; empty for an empty text.</summary>
	internal static List<T> ReadList<T>(string? json)
	{
		return string.IsNullOrEmpty(json) ? [] : System.Text.Json.JsonSerializer.Deserialize<List<T>>(json, _listFormat) ?? [];
	}
}
