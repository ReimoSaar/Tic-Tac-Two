using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameBrain;
using Shared;

namespace Domain;

public class SaveGame {
    public int Id { get; set; }
    [MaxLength(128)]
    public string Name { get; set; } = null!;
    public GameMode GameMode { get; set; }
    public string? XUser { get; set; }
    public string? OUser { get; set; }
    public SavedGameState? SavedGameState { get; set; }
    public EPlayerPieceType FirstPlayerType { get; set; }
    public int GameConfigurationForeignKey { get; set; }
    [ForeignKey("GameConfigurationForeignKey")]
    public GameConfiguration? GameConfiguration { get; set; }
}