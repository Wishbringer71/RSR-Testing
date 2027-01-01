namespace RotationSolver.Configuration;

/// <summary>
/// The value of a switch in a chat command (concept 03, "Chatbefehle: was RSR nicht versteht, ändert nichts").
/// </summary>
internal static class SwitchText
{
	/// <summary>
	/// Reads what a command sets a switch to: true, false, on or off, and the opposite of <paramref name="current"/> without
	/// a text. False for any other text: a macro that means "off" must never turn a switch on.
	/// </summary>
	internal static bool TryRead(string? text, bool current, out bool value)
	{
		text = text?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			value = !current;
			return true;
		}

		if (text.Equals("on", StringComparison.OrdinalIgnoreCase))
		{
			value = true;
			return true;
		}

		if (text.Equals("off", StringComparison.OrdinalIgnoreCase))
		{
			value = false;
			return true;
		}

		return bool.TryParse(text, out value);
	}
}
