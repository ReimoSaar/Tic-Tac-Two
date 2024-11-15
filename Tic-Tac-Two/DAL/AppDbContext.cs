using System.Text.Json;
using Domain;
using GameBrain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DAL;

public class AppDbContext : DbContext {
    private static readonly JsonSerializerOptions JsonSerializerOptions = new();

    private static readonly ValueComparer<EGamePieceType[][]> ValueComparer = new(
        (c1, c2) => c1.SequenceEqual(c2),
        c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
        c => c.ToArray());

    public DbSet<GameConfiguration> GameConfigurations { get; set; }
    public DbSet<SaveGame> SaveGames { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder
            .Entity<SaveGame>()
            .Property(saveGame => saveGame.GamePieces)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions),
                v => JsonSerializer.Deserialize<EGamePieceType[][]>(v, JsonSerializerOptions)!,
                ValueComparer
            );
        modelBuilder
            .Entity<SaveGame>()
            .Property(saveGame => saveGame.GameConfig)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions),
                v => JsonSerializer.Deserialize<GameConfiguration>(v, JsonSerializerOptions)!
            );
    }
}