using Domain;

namespace DAL.gameRepository;

public class GameRepositoryDb(AppDbContext dbContext) : IGameRepository {
    
    public List<string> GetSaveGameNames() {
        return dbContext.SaveGames
            .Select(saveGame => saveGame.Name)
            .ToList();
    }

    public void SaveGame(SaveGame saveGame) {
        dbContext.SaveGames.Add(saveGame);
        dbContext.SaveChanges();
    }

    public SaveGame GetSaveGameByName(string gameSaveName) {
        return dbContext.SaveGames
            .First(saveGame => saveGame.Name == gameSaveName);
    }
}