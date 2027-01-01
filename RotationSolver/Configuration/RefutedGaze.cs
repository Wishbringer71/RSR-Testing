namespace RotationSolver.Configuration;

/// <summary>
/// A gaze cast whose own packet refuted how RSR reads it (<see cref="OtherConfiguration.RefutedGazes"/>, concept 03,
/// "Blickangriffe: nicht in einen Blick drehen"): in which game version, and as which kind RSR read it. It holds only while
/// both are the same. A change of where RSR places an eye renames the store, or the old verdict outlives it.
/// </summary>
/// <param name="Game">The game version the packet came in.</param>
/// <param name="Inverted">Whether RSR read it as one to look at, not away from.</param>
internal sealed record RefutedGaze(string Game, bool Inverted);
