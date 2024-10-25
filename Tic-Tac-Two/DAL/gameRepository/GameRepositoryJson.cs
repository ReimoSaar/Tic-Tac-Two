namespace DAL;

public class GameRepositoryJson : IGameRepository {
    public List<string> GetSaveGameNames() {
        return Directory
            .GetFiles(FileHelper.BasePath, "*" + FileHelper.GameExtension)
            .Select(fullFileName =>
                Path.GetFileNameWithoutExtension(
                    Path.GetFileNameWithoutExtension(fullFileName)
                )
            )
            .ToList();
    }
    
    public void SaveGame(SaveGame saveGame) {
        var optionJsonStr = System.Text.Json.JsonSerializer.Serialize(saveGame);
        System.IO.File.WriteAllText(FileHelper.BasePath + saveGame.Name + FileHelper.GameExtension,
            optionJsonStr);
    }

    public SaveGame GetSaveGameByName(string name) {
        var saveGameJsonStr = System.IO.File.ReadAllText(FileHelper.BasePath + name + FileHelper.GameExtension);
        var saveGame = System.Text.Json.JsonSerializer.Deserialize<SaveGame>(saveGameJsonStr);
        return saveGame;
    }
}