using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared;

namespace Domain;

public class GameConfiguration {
    public int Id { get; set; }
    [MaxLength(128)]
    public string Name { get; set; } = null!;
    public int BoardDimX { get; set; }
    public int BoardDimY { get; set; }
    public int GridDimX { get; set; }
    public int GridDimY { get; set; }
    public int MaximumPiecesForPlayer { get; set; }
}