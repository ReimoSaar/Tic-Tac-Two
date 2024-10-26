using System.Text.Json;
using Domain;
using GameBrain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace DAL;

public class AppDbContext : DbContext {
    private static readonly string ConnectionString = $"Data Source={FileHelper.BasePath}app.db";

    private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions();

    private static readonly ValueComparer<EGamePieceType[][]> ValueComparer = new ValueComparer<EGamePieceType[][]>(
        (c1, c2) => c1.SequenceEqual(c2),
        c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
        c => c.ToArray());

    public DbSet<GameConfiguration> GameConfigurations { get; set; }
    public DbSet<SaveGame> SaveGames { get; set; }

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

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        optionsBuilder
            .UseSqlite(ConnectionString)
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging();
    }

    public AppDbContext() {
        base.Database.Migrate();
    }
}