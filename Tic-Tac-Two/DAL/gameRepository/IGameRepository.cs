using Domain;

namespace DAL.gameRepository;

public interface IGameRepository {
    List<string> GetSaveGameNames();
    void SaveGame(SaveGame saveGame);
    SaveGame GetSaveGameByName(string gameSaveName);
    SaveGame GetSaveGameById(int id);
}