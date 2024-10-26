using Domain;

namespace DAL.gameRepository;

public class GameRepositoryDb : IGameRepository {
    
    private static readonly AppDbContext DbContext = new();
    
    public List<string> GetSaveGameNames() {
        return DbContext.SaveGames
            .Select(saveGame => saveGame.Name)
            .ToList();
    }

    public void SaveGame(SaveGame saveGame) {
        DbContext.SaveGames.Add(saveGame);
        DbContext.SaveChanges();
    }

    public SaveGame GetSaveGameByName(string gameSaveName) {
        return DbContext.SaveGames
            .First(saveGame => saveGame.Name == gameSaveName);
    }
}