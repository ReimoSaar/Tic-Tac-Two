using System.Text.Json;
using Domain;
using GameBrain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DAL;

public class AppDbContext : DbContext {
    private static readonly JsonSerializerOptions JsonSerializerOptions = new();

    public DbSet<GameConfiguration> GameConfigurations { get; set; }
    public DbSet<SaveGame> SaveGames { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder
            .Entity<SaveGame>()
            .Property(saveGame => saveGame.SavedGameState)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions),
                v => JsonSerializer.Deserialize<SavedGameState>(v, JsonSerializerOptions)!
            );
        modelBuilder
            .Entity<SaveGame>()
            .HasOne(s => s.GameConfiguration)
            .WithMany(gameConfiguration => gameConfiguration.SaveGames);
    }
}