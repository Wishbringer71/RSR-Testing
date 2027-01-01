using RotationSolver.Engine.Helpers;

namespace RotationSolver.Configuration;

// Concept 13, "Stufe 7: Gelernte Listen außerhalb der Schadenstabellen": the outcomes of sleeps on a cast.
internal partial class OtherConfiguration
{
	/// <summary>
	/// Returns a deep copy of the sleep outcomes, taken under their lock: the readings change on the game thread while the
	/// save writes off it.
	/// </summary>
	private static Dictionary<uint, SleepReading> CopySleepOutcomes()
	{
		lock (SleepStoreGate)
		{
			var copy = new Dictionary<uint, SleepReading>(SleepOutcomes.Count);
			foreach (var (action, reading) in SleepOutcomes)
			{
				copy[action] = SleepReading.Higher(reading, reading);
			}

			return copy;
		}
	}
}
