using Shared;

namespace GameBrain;

public record struct GameConfiguration(Vector2 BoardDim, Vector2 GridDim, int MaximumPiecesForPlayer);