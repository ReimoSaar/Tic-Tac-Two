using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Domain;
using GameBrain;
using Shared;

public class SaveGame {
    public int Id { get; set; }
    [MaxLength(128)]
    public string Name { get; set; } = null!;
    public GameConfiguration GameConfig { get; set; } = null!;
    public EGamePieceType[][] GamePieces { get; set; } = null!;
    public EGamePieceType ActivePieceType { get; set; }
    public int GridStartPointX { get; set; }
    public int GridStartPointY { get; set; }
};