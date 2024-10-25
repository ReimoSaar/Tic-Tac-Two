using GameBrain;
using Shared;

namespace DAL;

public record struct SaveGame(
    string Name,
    GameConfiguration GameConfig,
    EGamePieceType[][] GamePieces,
    EGamePieceType ActivePieceType,
    Vector2 GridStartPoint
);