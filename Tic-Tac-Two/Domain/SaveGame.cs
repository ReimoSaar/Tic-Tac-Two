using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using GameBrain;

namespace Domain;

public class SaveGame {
    public int Id { get; set; }
    [MaxLength(128)]
    public string Name { get; set; } = null!;
    public SavedGameState SavedGameState { get; set; } = null!;
    public int GameConfigurationForeignKey { get; set; }
    [ForeignKey("GameConfigurationForeignKey")]
    public GameConfiguration GameConfiguration { get; set; } = null!;
}