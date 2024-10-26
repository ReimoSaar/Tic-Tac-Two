using System.ComponentModel.DataAnnotations.Schema;
using Shared;

namespace Domain;

public class GameConfiguration {
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public Vector2 BoardDim { get; set; } = null!;
    public Vector2 GridDim { get; set; } = null!;
    public int MaximumPiecesForPlayer { get; set; }
}