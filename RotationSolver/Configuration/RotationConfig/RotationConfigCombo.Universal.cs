namespace RotationSolver.Configuration.RotationConfig;

internal partial class RotationConfigCombo
{
	/// <summary>
	/// The value the window shows and the parent check reads: the stored one while it names a choice, otherwise the
	/// default the rotation runs with (concept 03, "Ein gespeicherter Wert, den die Rotation nicht nehmen kann", A1071).
	/// </summary>
	internal string ShownValue => FindIndex(Value) >= 0 ? Value : AppliedValue ?? Value;
}
