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
            .First(saveGame => saveGame.Name == gameSaveName);
        GameConfiguration gameConfiguration = dbContext.GameConfigurations
            .First(gameConfig => gameConfig.Id == saveGame.GameConfigurationForeignKey);
        saveGame.GameConfiguration = gameConfiguration;
        return saveGame;
    }

    public SaveGame GetSaveGameById(int id) {
        SaveGame saveGame = dbContext.SaveGames
            .First(saveGame => saveGame.Id == id);
        GameConfiguration gameConfiguration = dbContext.GameConfigurations
            .First(gameConfig => gameConfig.Id == saveGame.GameConfigurationForeignKey);
        saveGame.GameConfiguration = gameConfiguration;
        return saveGame;
    }
}