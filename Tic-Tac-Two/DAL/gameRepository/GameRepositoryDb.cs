using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.gameRepository;

public class GameRepositoryDb(AppDbContext dbContext) : IGameRepository {
    public List<string> GetSaveGameNames() {
        return dbContext.SaveGames
            .Select(saveGame => saveGame.Name)
            .ToList();
    }

    public void SaveGame(SaveGame saveGame) {
        if (dbContext.Find(typeof(SaveGame), saveGame.Id) != null) {
            dbContext.Update(saveGame);
        }
        else {
            dbContext.SaveGames.Add(saveGame);
        }

        dbContext.SaveChanges();
    }

    public SaveGame GetSaveGameByName(string gameSaveName) {
        SaveGame saveGame = dbContext.SaveGames
            .Include(saveGame => saveGame.GameConfiguration)
            .First(saveGame => saveGame.Name == gameSaveName);
        return saveGame;
    }

    public SaveGame GetSaveGameById(int id) {
        SaveGame saveGame = dbContext.SaveGames
            .Include(saveGame => saveGame.GameConfiguration)
            .First(saveGame => saveGame.Id == id);
        return saveGame;
    }
}