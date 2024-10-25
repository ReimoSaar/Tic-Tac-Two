namespace DAL;

public interface IGameRepository {
    List<string> GetSaveGameNames();
    void SaveGame(SaveGame saveGame);
    SaveGame GetSaveGameByName(string gameConfigName);
}