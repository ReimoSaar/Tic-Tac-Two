using Shared;

namespace DAL;

public record struct GameConfiguration(string Name, Vector2 BoardDim, Vector2 GridDim, int MaximumPiecesForPlayer);