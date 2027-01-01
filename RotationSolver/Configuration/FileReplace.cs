using ECommons.Logging;
using System.Runtime.InteropServices;

namespace RotationSolver.Configuration;

/// <summary>
/// Concept 24, "Schreiben von Dateien: verweigert ist kein Fehler" (A1233): writes a file beside the old one and puts it in
/// its place. On Windows a virus scanner or the indexer that holds either file has the replacement refused for a moment.
/// <see cref="File.Move(string, string, bool)"/> throws then, and <see cref="ExceptionTrace"/> reports every exception of
/// RSR as an error; MoveFileEx answers with an error code, so a refusal that the next attempt cures stays no error. The one
/// way of every file RSR keeps: settings, lists and learned tables.
/// </summary>
internal static partial class FileReplace
{
	/// <summary>How often a file is written before the save counts as failed, and the pause between two attempts.</summary>
	private const int Attempts = 3;
	private const int PauseMs = 1000;

	private const uint ReplaceExisting = 0x1; // MOVEFILE_REPLACE_EXISTING

	/// <summary>
	/// Moves or renames a file through the Windows API; returns false on refusal instead of throwing, with the reason
	/// in the last system error.
	/// </summary>
	[LibraryImport("kernel32.dll", EntryPoint = "MoveFileExW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static partial bool MoveFileEx(string existing, string target, uint flags);

	/// <summary>
	/// Copies a file through the Windows API; returns false on refusal instead of throwing, or when the target exists
	/// and overwriting is ruled out.
	/// </summary>
	[LibraryImport("kernel32.dll", EntryPoint = "CopyFileW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static partial bool CopyFile(string existing, string target, [MarshalAs(UnmanagedType.Bool)] bool failIfExists);

	/// <summary>
	/// Writes a file, an attempt refused by another program made again after a pause: only on a pool thread, where the pause
	/// holds no frame. After the last one the state stays in memory, and the next save writes all of it.
	/// </summary>
	/// <param name="path">The file to replace or create.</param>
	/// <param name="text">Its whole new content.</param>
	/// <param name="keepCopies">
	/// Whether the state before stays beside it as <c>.bak</c> and this one as <c>.standard.json</c> (upstream's settings store
	/// and lists). The old file is copied, not renamed away: a crash in between would leave none.
	/// </param>
	/// <returns>Whether the file holds the text now.</returns>
	internal static bool Write(string path, string text, bool keepCopies = false)
	{
		for (var attempt = 1; ; attempt++)
		{
			// Without a file there, or with the copy itself held, the last copy stays; the write does not hang on it.
			_ = keepCopies && attempt == 1 && File.Exists(path) && CopyFile(path, ConfigFiles.BackupPath(path), false);
			if (TryWrite(path, text, out var refusal))
			{
				if (attempt > 1)
				{
					TraceWritten(path, attempt);
				}

				if (keepCopies && !TryWrite(ConfigFiles.StandardCopyPath(path), text, out var copyRefusal))
				{
					DefenseTrace.Line($"save: the copy of {Path.GetFileName(path)} not written ({copyRefusal})");
				}

				return true;
			}

			TraceRefused(path, attempt, refusal);
			if (attempt == Attempts)
			{
				PluginLog.Warning($"Failed to save the file to {path}: {refusal}");
				DefenseTrace.Line($"save: {Path.GetFileName(path)} NOT written ({refusal}) - kept in memory, written with the next save");
				return false;
			}

			Thread.Sleep(PauseMs);
		}
	}

	/// <summary>
	/// The content of a file, or none where there is none. Another program holding it denies the read as it denies the
	/// write: tried again after the same pause. Still denied, the answer is none with the file still in its place, and
	/// whoever asks must not write over it this session.
	/// </summary>
	internal static string? ReadText(string path)
	{
		for (var attempt = 1; File.Exists(path); attempt++)
		{
			try
			{
				return File.ReadAllText(path);
			}
			catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
			{
				return null;
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
			{
				if (attempt == Attempts)
				{
					PluginLog.Warning($"Could not open {path}, left as it is: {ex.Message}");
					return null;
				}

				PluginLog.Warning($"Failed to open {path}. Retrying in 1s...: {ex.Message}");
				Thread.Sleep(PauseMs);
			}
		}

		return null;
	}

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

	/// <summary>
	/// Writes the trace line of a refused write attempt: file name, attempt number and the reason. The line of the
	/// attempt that ended the refusal is written by TraceWritten.
	/// </summary>
	private static void TraceRefused(string path, int attempt, string refusal)
		=> DefenseTrace.Line($"save: {Path.GetFileName(path)} refused on attempt {attempt} of {Attempts} ({refusal})");

	private static void TraceWritten(string path, int attempt)
		=> DefenseTrace.Line($"save: {Path.GetFileName(path)} written on attempt {attempt} of {Attempts}");
}
