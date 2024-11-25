using GameBrain;
using Shared;

namespace Domain;

public record SavedGameState(
    EGamePieceType[][] GamePieces,
    EGamePieceType ActivePieceType,
    Vector2 GridStartPoint
);