namespace RotationSolver.Engine.Helpers;

internal static partial class ActionHelper
{
	/// <summary>
	/// The largest of what <paramref name="of"/> reads from these actions' rows, from the action sheet (concept 24); kept in
	/// <paramref name="known"/> once read. 0 while none can be read, and asked again next time.
	/// </summary>
	internal static float Longest(ref float known, Func<Lumina.Excel.Sheets.Action, float> of, params ReadOnlySpan<ActionID> actions)
	{
		if (known > 0f)
		{
			return known;
		}

		var sheet = Service.GetSheet<Lumina.Excel.Sheets.Action>();
		foreach (var action in actions)
		{
			if (sheet.TryGetRow((uint)action, out var row))
			{
				known = Math.Max(known, of(row));
			}
		}

		return known;
	}
}
