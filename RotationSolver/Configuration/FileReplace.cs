using System.Runtime.InteropServices;

namespace RotationSolver.Configuration;

/// <summary>
/// Concept 24, "Schreiben von Dateien: verweigert ist kein Fehler" (A1233): writes a file beside the old one and puts it in
/// its place. On Windows a virus scanner or the indexer that holds either file has the replacement refused for a moment.
/// <see cref="File.Move(string, string, bool)"/> throws then, and <see cref="ExceptionTrace"/> reports every exception of
/// RSR as an error; MoveFileEx answers with an error code, so a refusal that the next attempt cures stays no error.
/// </summary>
internal static partial class FileReplace
{
	/// <summary>How often a file is written before the save counts as failed, and the pause between two attempts.</summary>
	internal const int Attempts = 3;
	internal const int PauseMs = 1000;

	private const uint ReplaceExisting = 0x1; // MOVEFILE_REPLACE_EXISTING

	[LibraryImport("kernel32.dll", EntryPoint = "MoveFileExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static partial bool MoveFileEx(string existing, string target, uint flags);

	/// <summary>Writes <paramref name="text"/> to <paramref name="path"/> in one attempt.</summary>
	/// <param name="path">The file to replace or create.</param>
	/// <param name="text">Its whole new content.</param>
	/// <param name="refusal">Why it was not written, without the path: it holds the Windows user's folder.</param>
	/// <returns>Whether the file holds the text now; if not, it is as it was.</returns>
	internal static bool TryWrite(string path, string text, out string refusal)
	{
		// A temporary file of its own for each attempt: two saves of one file never write the same one.
		var tempPath = $"{path}.{Guid.NewGuid():N}.tmp";
		refusal = string.Empty;
		try
		{
			File.WriteAllText(tempPath, text);
			if (MoveFileEx(tempPath, path, ReplaceExisting))
			{
				return true;
			}

			refusal = $"Windows error {Marshal.GetLastPInvokeError()}";
		}
		catch (Exception ex)
		{
			// A full disk or a missing folder: a fault, reported as one by ExceptionTrace.
			refusal = ex.GetType().Name;
		}

		try
		{
			// Without a file there, Delete does nothing.
			File.Delete(tempPath);
		}
		catch
		{
			// Whoever holds it now leaves it behind; no save reads it.
		}

		return false;
	}

	/// <summary>The trace line of a refused attempt, and of the one that ended it.</summary>
	internal static void TraceRefused(string path, int attempt, string refusal)
		=> DefenseTrace.Line($"save: {Path.GetFileName(path)} refused on attempt {attempt} of {Attempts} ({refusal})");

	internal static void TraceWritten(string path, int attempt)
		=> DefenseTrace.Line($"save: {Path.GetFileName(path)} written on attempt {attempt} of {Attempts}");
}
