using Shared;

namespace GameBrain;

public record SavedGameState(
    EGamePieceType[][] GamePieces,
    EGamePieceType ActivePieceType,
    Vector2 GridStartPoint
);